using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.UserDTOs
{
    public class UserDetailsDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public int RoleId { get; set; }

        public bool IsActive { get; set; }
    }
}
