
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StoreDataAccess.DTOs.TokensDTOs;
using StoreDataAccess.DTOs.UserDTOs;
using StoreDataAccess.Models;
using StoreDataAccess.Repositories.RefreshTokenRepositories;
using StoreDataAccess.Repositories.UserReposetories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace StoreBusiness.TokenServicies
{
    public class TokenService : ITokenService
    {
        private readonly IUserRepo _userRepo;
        private readonly IRefreshTokenRepo _refreshTokenRepo;
        private readonly IConfiguration _configuration;
        private readonly StoreDbContext _context;



        public TokenService(
            IUserRepo userRepo,
            IRefreshTokenRepo refreshTokenRepo,
            IConfiguration configuration,
            StoreDbContext context)
        {
            _userRepo = userRepo;
            _refreshTokenRepo = refreshTokenRepo;
            _configuration = configuration;
            _context = context;
        }


        public string GenerateAccessToken(LoginResponseDTO user)
        {
            var claims = new[]
           {
                // Unique identifier for the student
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),


                // Student userName 
                new Claim(ClaimTypes.Name, user.UserName),


                // Role (Student or Admin) used later for authorization
                new Claim(ClaimTypes.Role, user.Role)
            };


            // Step 4: Create the symmetric security key used to sign the JWT.
            // This key must match the key used in JWT validation middleware.
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                 _configuration["Jwt:Key"]!));


            // Step 5: Define the signing credentials.
            // This specifies the algorithm used to sign the token.
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            // Step 6: Create the JWT token.
            // The token includes issuer, audience, claims, expiration, and signature.
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    double.Parse(_configuration["Jwt:AccessTokenExpirationMinutes"]!)),
                signingCredentials: creds
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

            return accessToken;
        }

        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }


        
        
        public async Task<string?> AddRefreshTokenAsync(int userId)
        {
            bool isUserExist = await _userRepo.IsUserExistAsync(userId);

            if (!isUserExist)
            {
                return null;
            }

            string newRefreshToken = GenerateRefreshToken();

            var refreshToken = new AddRefreshTokenDTO
            {
                UserId = userId,
                TokenHash = BCrypt.Net.BCrypt.HashPassword(newRefreshToken),
                ExpiresAt = DateTime.UtcNow.AddDays(
                    double.Parse(_configuration["Jwt:RefreshTokenExpirationDays"]!))
            };

            return await _refreshTokenRepo.AddRefreshTokenAsync(refreshToken)
                  ? newRefreshToken
                  : null;
        }




        public async Task<int> ValidateRefreshTokenAsync(int userId, string refreshToken)
        {
            var UserRefreshTokens = await _refreshTokenRepo.GetActiveRefreshTokensAsync(userId);

            if (UserRefreshTokens.Count == 0)
            {
                return 0;
            }

            foreach (var token in UserRefreshTokens)
            {
                if (BCrypt.Net.BCrypt.Verify(refreshToken, token.TokenHash))
                {
                    return token.RefreshTokenId;
                }
            }

            return 0;
        }

        public async Task<bool> RevokeRefreshTokenAsync(int userId, string refreshToken)
        {
            int refreshTokenId = await ValidateRefreshTokenAsync(userId, refreshToken);

            if (refreshTokenId == 0)
            {
                return false;
            }

            return await _refreshTokenRepo.RevokeRefreshTokenAsync(refreshTokenId);
        }


        public async Task<TokenResponseDTO?> RefreshTokenAsync(int userId, string refreshToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Validate old refresh token
                int refreshTokenId =
                    await ValidateRefreshTokenAsync(userId, refreshToken);

                if (refreshTokenId == 0)
                {
                    return null;
                }

                // 2. Revoke old token
                bool revoked =
                    await _refreshTokenRepo.RevokeRefreshTokenAsync(refreshTokenId);

                if (!revoked)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                // 3. Generate new refresh token
                string? newRefreshToken =
                    await AddRefreshTokenAsync(userId);

                if (newRefreshToken == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                // 4. Generate new access token
                var user = await _userRepo.GetUserByIdAsync(userId);
                if (user == null || !user.IsActive)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                var accessTokenClaims = new LoginResponseDTO
                {
                    UserId = user.UserId,
                    UserName = user.UserName,
                    Role = user.RoleId == 1 ? "Admin" : "Customer",
                    IsActive = user.IsActive
                };

                string newAccessToken = GenerateAccessToken(accessTokenClaims);



                await transaction.CommitAsync();

                return new TokenResponseDTO
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


    }
}
