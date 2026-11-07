using StoreDataAccess.DTOs.TokensDTOs;
using StoreDataAccess.DTOs.UserDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreBusiness.TokenServicies
{
    public interface ITokenService
    {
        Task<string?> AddRefreshTokenAsync(int userId);

        Task<int> ValidateRefreshTokenAsync(int userId, string refreshToken);

        Task<bool> RevokeRefreshTokenAsync(int userId, string refreshToken);

        string GenerateAccessToken(LoginResponseDTO user);

        public Task<TokenResponseDTO?> RefreshTokenAsync(int userId, string refreshToken);
    }
}
