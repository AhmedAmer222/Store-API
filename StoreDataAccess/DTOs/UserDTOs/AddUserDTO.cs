using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.UserDTOs
{
    public class AddUserDTO
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string Password { get; set; } = null!;

        public int RoleId { get; set; }
    }
}
