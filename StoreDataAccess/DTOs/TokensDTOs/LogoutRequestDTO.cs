using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.TokensDTOs
{
    public class LogoutRequestDTO
    {
        public int UserId { get; set; }

        public string RefreshToken { get; set; } = null!;
    }
}
