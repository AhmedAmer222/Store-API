using StoreDataAccess.DTOs.ReviewDTOs;

namespace StoreDataAccess.Repositories.ReviewRepositories
{
    public interface IReviewRepo
    {
        public Task<ReviewDetailsDTO?> GetReviewByIdAsync(int id);
       
        public Task<IEnumerable<ReviewDetailsDTO>> GetAllReviewsAsync();
        public Task<IEnumerable<ReviewDetailsDTO>> GetAllProductReviewsAsync(int productId);
        public Task<IEnumerable<ReviewDetailsDTO>> GetAllUserReviewsAsync(int userId);
        
        public Task<int> AddReviewAsync(AddReviewDTO review);
        public Task<bool> UpdateReviewAsync(UpdateReviewDTO review);
        public Task<bool> DeleteReviewAsync(int id);
    }
}
