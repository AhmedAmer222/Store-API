using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.TokensDTOs
{
    public class AddRefreshTokenDTO
    {
        public int UserId { get; set; }

        public string TokenHash { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }

    }
}
