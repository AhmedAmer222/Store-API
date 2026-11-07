using Microsoft.EntityFrameworkCore;
using StoreDataAccess.DTOs.ReviewDTOs;
using StoreDataAccess.Models;

namespace StoreDataAccess.Repositories.ReviewRepositories
{
    public class ReviewRepo : IReviewRepo
    {
        private readonly StoreDbContext _context;
        public ReviewRepo(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<ReviewDetailsDTO?> GetReviewByIdAsync(int id)
        {
            var review = await _context.Reviews
                               .AsNoTracking()
                               .Where(r => r.ReviewId == id)
                               .Select(r => new ReviewDetailsDTO
                               {
                                   ReviewId = r.ReviewId,
                                   UserId = r.UserId,
                                   UserName = r.User.UserName,
                                   ProductId = r.ProductId,
                                   ProductName = r.Product.ProductName,
                                   ReviewText = r.ReviewText,
                                   RatingScore = r.RatingScore,
                                   ReviewDate = r.ReviewDate,
                                   UpdatedAt = r.UpdatedAt
                               }).FirstOrDefaultAsync();

            return review;
        }

        public async Task<IEnumerable<ReviewDetailsDTO>> GetAllReviewsAsync()
        {
            var review = await _context.Reviews
                               .AsNoTracking()
                               .Select(r => new ReviewDetailsDTO
                               {
                                   ReviewId = r.ReviewId,
                                   UserId = r.UserId,
                                   UserName = r.User.UserName,
                                   ProductId = r.ProductId,
                                   ProductName = r.Product.ProductName,
                                   ReviewText = r.ReviewText,
                                   RatingScore = r.RatingScore,
                                   ReviewDate = r.ReviewDate,
                                   UpdatedAt = r.UpdatedAt
                               }).ToListAsync();

            return review;
        }
        public async Task<IEnumerable<ReviewDetailsDTO>> GetAllProductReviewsAsync(int productId)
        {
            var review = await _context.Reviews
                               .AsNoTracking()
                               .Where(r => r.ProductId == productId)
                               .Select(r => new ReviewDetailsDTO
                               {
                                   ReviewId = r.ReviewId,
                                   UserId = r.UserId,
                                   UserName = r.User.UserName,
                                   ProductId = r.ProductId,
                                   ProductName = r.Product.ProductName,
                                   ReviewText = r.ReviewText,
                                   RatingScore = r.RatingScore,
                                   ReviewDate = r.ReviewDate,
                                   UpdatedAt = r.UpdatedAt
                               }).ToListAsync();

            return review;
        }
        public async Task<IEnumerable<ReviewDetailsDTO>> GetAllUserReviewsAsync(int userId)
        {
            var review = await _context.Reviews
                              .AsNoTracking()
                              .Where(r => r.UserId == userId)
                              .Select(r => new ReviewDetailsDTO
                              {
                                  ReviewId = r.ReviewId,
                                  UserId = r.UserId,
                                  UserName = r.User.UserName,
                                  ProductId = r.ProductId,
                                  ProductName = r.Product.ProductName,
                                  ReviewText = r.ReviewText,
                                  RatingScore = r.RatingScore,
                                  ReviewDate = r.ReviewDate,
                                  UpdatedAt = r.UpdatedAt
                              }).ToListAsync();

            return review;
        }

     
        public async Task<int> AddReviewAsync(AddReviewDTO review)
        {
            if (review.RatingScore > 5 || review.RatingScore < 1)
            {
                return 0;
            }

            bool IsUserExists = await _context.Users.AnyAsync(u => u.UserId == review.UserId);

            if (!IsUserExists)
            {
                return 0;
            }

            bool IsProductExists = await _context.Products.AnyAsync(p => p.ProductId == review.ProductId);

            if (!IsProductExists)
            {
                return 0;
            }

            bool IsAlreadyReviewed = await _context.Reviews.AnyAsync(r => r.UserId == review.UserId 
                                        && r.ProductId == review.ProductId);
            if (IsAlreadyReviewed)
            {
                return 0;
            }

            var newReview = new Review
            {
                UserId = review.UserId,
                ProductId = review.ProductId,
                ReviewText = review.ReviewText,
                RatingScore = review.RatingScore,
                ReviewDate = review.ReviewDate
            };

            await _context.Reviews.AddAsync(newReview);
            await _context.SaveChangesAsync();
            return newReview.ReviewId;
        }

        public async Task<bool> UpdateReviewAsync(UpdateReviewDTO review)
        {
            if (review.RatingScore > 5 || review.RatingScore < 1)
            {
                return false;
            }

            var existingReview = await _context.Reviews.FindAsync(review.ReviewId);
           
            if (existingReview == null)
            {
                return false;
            }

            existingReview.ReviewText = review.ReviewText;
            existingReview.RatingScore = review.RatingScore;
            existingReview.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return false;
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
