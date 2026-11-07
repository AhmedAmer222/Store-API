using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.TokensDTOs
{
    public class TokenResponseDTO
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
    }
}
