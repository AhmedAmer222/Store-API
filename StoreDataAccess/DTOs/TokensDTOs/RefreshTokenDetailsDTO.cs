using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.TokensDTOs
{
    public class RefreshTokenDetailsDTO
    {
        public int RefreshTokenId { get; set; }
        public string TokenHash { get; set; } = null!;
    }
}
