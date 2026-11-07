using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.UserDTOs
{
    public class LoginRequistDTO
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
