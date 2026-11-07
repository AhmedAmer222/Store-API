using StoreDataAccess.DTOs.UserDTOs;
using StoreDataAccess.Repositories.UserReposetories;

namespace StoreBusiness.UserServicies
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _userRepo;

        public UserService(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<UserDetailsDTO?> GetUserByIdAsync(int id)
        {
            return await _userRepo.GetUserByIdAsync(id);
        }

        public async Task<IEnumerable<UserDetailsDTO>> GetAllUsersAsync()
        {
            return await _userRepo.GetAllUsersAsync();
        }

        public async Task<int> CreateUserAsync(AddUserDTO user)
        {
            return await _userRepo.CreateUserAsync(user);
        }

        public async Task<bool> BlockUserAsync(int userId)
        {
            return await _userRepo.BlockUserAsync(userId);
        }
        public async Task<bool> UnBlockUserAsync(int userId)
        {
            return await _userRepo.UnBlockUserAsync(userId);
        }

        public async Task<bool> UpdateUserAsync(int userId, UpdateUserDTO updatedUser)
        {
            return await _userRepo.UpdateUserAsync(userId, updatedUser);
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDTO newPasswordDTO)
        {
            if (newPasswordDTO.NewPassword != newPasswordDTO.ConfirmNewPassword 
                        || newPasswordDTO.CurrentPassword == newPasswordDTO.NewPassword)
            {
                return false;
            }

            return await _userRepo.ChangePasswordAsync(userId, newPasswordDTO.CurrentPassword, 
            newPasswordDTO.NewPassword);

        }


        public async Task<LoginResponseDTO?> Login(LoginRequistDTO loginRequist)
        {
            var user = await _userRepo.Login(loginRequist.Email);

            if (user == null)
                return null;

            if (!user.IsActive)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(loginRequist.Password, user.Password))
                return null;

                string userRole = user.RoleId == 1 ? "Admin" : "Customer";

            return new LoginResponseDTO
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Role = userRole,
                IsActive = user.IsActive
            };
        }



    }
}
