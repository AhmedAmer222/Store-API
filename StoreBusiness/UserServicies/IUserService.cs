using StoreDataAccess.DTOs.UserDTOs;

namespace StoreBusiness.UserServicies
{
    public interface IUserService
    {
        public Task<UserDetailsDTO?> GetUserByIdAsync(int id);
        public Task<IEnumerable<UserDetailsDTO>> GetAllUsersAsync();
        public Task<int> CreateUserAsync(AddUserDTO user);

        public Task<bool> BlockUserAsync(int userId);
        public Task<bool> UnBlockUserAsync(int userId);

        public Task<bool> UpdateUserAsync(int userId, UpdateUserDTO updatedUser);

        public Task<bool> ChangePasswordAsync(int userId, ChangePasswordDTO newPasswordDTO);

        public Task<LoginResponseDTO?> Login(LoginRequistDTO loginResquist);
    }
}
