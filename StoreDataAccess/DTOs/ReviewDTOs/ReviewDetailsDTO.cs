using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.ReviewDTOs
{
    public class ReviewDetailsDTO
    {
        public int ReviewId { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; } = null!;

        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;


        public string? ReviewText { get; set; }

        public int RatingScore { get; set; }

        public DateTime ReviewDate { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
