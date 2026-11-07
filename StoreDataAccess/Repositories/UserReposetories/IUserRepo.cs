using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.UserDTOs;
using StoreDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.Repositories.UserReposetories
{
    public interface IUserRepo
    {
        Task<UserDetailsDTO?> GetUserByIdAsync(int id);
        public Task<bool> IsUserExistAsync(int userId);
        Task<IEnumerable<UserDetailsDTO>> GetAllUsersAsync();
        Task<int> CreateUserAsync(AddUserDTO user);

        public Task<bool> BlockUserAsync(int userId);
        public Task<bool> UnBlockUserAsync(int userId);

        public Task<bool> UpdateUserAsync(int userId, UpdateUserDTO updatedUser);

        public Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

        public Task<User?> Login(string email);
    }
}
