using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.ReviewDTOs;
using StoreDataAccess.DTOs.UserDTOs;
using StoreDataAccess.Models;

namespace StoreDataAccess.Repositories.UserReposetories
{
    public class UserRepo : IUserRepo
    {
        private readonly StoreDbContext _context;

        public UserRepo(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<UserDetailsDTO?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users
                       .AsNoTracking()
                       .Where(u => u.UserId == id)
                       .Select(u => new UserDetailsDTO
                       {
                           UserId = u.UserId,
                           FullName = $"{u.FirstName} {u.LastName}",
                           Email = u.Email,
                           UserName = u.UserName,
                           RoleId = u.RoleId,
                           IsActive = u.IsActive
                       })
                       .FirstOrDefaultAsync();

            return user;
        }
        public async Task<bool> IsUserExistAsync(int userId)
        {
            return await _context.Users.AnyAsync(u => u.UserId == userId);
        }


        public async Task<IEnumerable<UserDetailsDTO>> GetAllUsersAsync()
        {
            var users = await _context.Users
                       .AsNoTracking()
                       .Select(u => new UserDetailsDTO
                       {
                           UserId = u.UserId,
                           FullName = $"{u.FirstName} {u.LastName}",
                           Email = u.Email,
                           UserName = u.UserName,
                           RoleId = u.RoleId,
                           IsActive = u.IsActive
                       })
                       .ToListAsync();

            return users;
        }

        public async Task<int> CreateUserAsync(AddUserDTO user)
        {
            bool IsUserExist = await _context.Users.AnyAsync(u => u.Email == user.Email || u.UserName == user.UserName);
            
            if (IsUserExist)
            {
                return 0;
            }

            var newUser = new User
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                UserName = user.UserName,
                Password = BCrypt.Net.BCrypt.HashPassword(user.Password),
                RoleId = user.RoleId
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return newUser.UserId;
        }

        public async Task<bool> BlockUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return false;
            }
            if (!user.IsActive)
            {
                return true;
            }

            user.IsActive = false;

            return (await _context.SaveChangesAsync()) > 0;
        }

        public async Task<bool> UnBlockUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return false;
            }
            if (user.IsActive)
            {
                return true;
            }

            user.IsActive = true;

            return (await _context.SaveChangesAsync()) > 0;
        }


        public async Task<bool> UpdateUserAsync(int userId, UpdateUserDTO updatedUser)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null || updatedUser.Email == null)
            {
                return false;
            }

            if ((await _context.Users.AnyAsync(u => u.UserId != userId && (u.Email == updatedUser.Email 
                            || u.UserName == updatedUser.UserName))))
            {
                return false;
            }       

            user.FirstName = updatedUser.FirstName;
            user.LastName = updatedUser.LastName;
            user.Email = updatedUser.Email;
            user.UserName = updatedUser.UserName;


            return (await _context.SaveChangesAsync() > 0);
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null || currentPassword == null || newPassword == null)
            {
                return false;
            }

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.Password))
            {
                return false;
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);

            return (await _context.SaveChangesAsync() > 0);
        }


        public async Task<User?> Login(string email)
        {
            var user = await _context.Users
                             .AsNoTracking()
                             .Where(u => u.Email == email)
                             .Select(u => new User
                             {
                                 UserId = u.UserId,
                                 UserName = u.UserName,
                                 RoleId = u.RoleId,
                                 IsActive = u.IsActive,
                                 Password = u.Password
                             })
                             .FirstOrDefaultAsync();

            return user;
        }



    }
}
