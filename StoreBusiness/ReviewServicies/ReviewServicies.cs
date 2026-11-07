using StoreDataAccess.DTOs.ReviewDTOs;
using StoreDataAccess.Repositories.ReviewRepositories;

namespace StoreBusiness.ReviewServicies
{
    public class ReviewServicies : IReviewService
    {
        private  readonly IReviewRepo _reviewRepo;  
        
        public ReviewServicies(IReviewRepo reviewRepo)
        {
            _reviewRepo = reviewRepo;
        }


        public async Task<ReviewDetailsDTO?> GetReviewByIdAsync(int id)
        {
            return await _reviewRepo.GetReviewByIdAsync(id);
        }


        public async Task<IEnumerable<ReviewDetailsDTO>> GetAllReviewsAsync()
        {
            return await _reviewRepo.GetAllReviewsAsync();
        }
        public async Task<IEnumerable<ReviewDetailsDTO>> GetAllProductReviewsAsync(int productId)
        {
            return await _reviewRepo.GetAllProductReviewsAsync(productId);
        }
        public async Task<IEnumerable<ReviewDetailsDTO>> GetAllUserReviewsAsync(int userId)
        {
            return await _reviewRepo.GetAllUserReviewsAsync(userId);
        }


        public async Task<int> AddReviewAsync(AddReviewDTO review)
        {
            return await _reviewRepo.AddReviewAsync(review);
        }

        public async Task<bool> UpdateReviewAsync(UpdateReviewDTO review)
        {
            return await _reviewRepo.UpdateReviewAsync(review);
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            return await _reviewRepo.DeleteReviewAsync(id);
        }



    }
}
