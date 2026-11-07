using StoreDataAccess.DTOs.TokensDTOs;
using StoreDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.Repositories.RefreshTokenRepositories
{
    public interface IRefreshTokenRepo
    {
        Task<bool> AddRefreshTokenAsync(AddRefreshTokenDTO refreshToken);

        Task<List<RefreshTokenDetailsDTO>> GetActiveRefreshTokensAsync(int userId);

        Task<bool> RevokeRefreshTokenAsync(int refreshTokenId);
    }
}
