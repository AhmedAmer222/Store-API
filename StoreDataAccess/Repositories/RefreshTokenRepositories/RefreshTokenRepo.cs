using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.TokensDTOs;
using StoreDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.Repositories.RefreshTokenRepositories
{
    public class RefreshTokenRepo : IRefreshTokenRepo
    {
        private readonly StoreDbContext _context;

        public RefreshTokenRepo(StoreDbContext context)
        {
            _context = context;
        }


        public async Task<bool> AddRefreshTokenAsync(AddRefreshTokenDTO refreshToken)
        {
            if (refreshToken.UserId <= 0 ||
                string.IsNullOrEmpty(refreshToken.TokenHash) ||
                refreshToken.ExpiresAt <= DateTime.UtcNow)
            {
                return false;
            }

            var newRefreshToken = new RefreshToken
            {
                UserId = refreshToken.UserId,
                TokenHash = refreshToken.TokenHash,
                ExpiresAt = refreshToken.ExpiresAt,
                CreatedAt = DateTime.UtcNow
            };

            await _context.RefreshTokens.AddAsync(newRefreshToken);

            return (await _context.SaveChangesAsync()) > 0;
        }


        public async Task<List<RefreshTokenDetailsDTO>> GetActiveRefreshTokensAsync(int userId)
        {
            var refreshTokens = await _context.RefreshTokens
                                .AsNoTracking()
                                .Where(t => t.UserId == userId && t.RevokedAt == null 
                                        && t.ExpiresAt > DateTime.UtcNow)
                                .Select(t => new RefreshTokenDetailsDTO
                                {
                                    RefreshTokenId = t.RefreshTokenId,
                                    TokenHash = t.TokenHash,
                                }).ToListAsync();

            return refreshTokens;
        }



        public async Task<bool> RevokeRefreshTokenAsync(int refreshTokenId)
        {
            var refreshToken = await _context.RefreshTokens.FindAsync(refreshTokenId);

            if (refreshToken == null)
            {
                return false;
            }

            if (refreshToken.RevokedAt != null)
            {
                return true;
            }

            refreshToken.RevokedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync() > 0;
        }




    }
}
