using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.ReviewDTOs
{
    public class UpdateReviewDTO
    {
        public int ReviewId { get; set; }

        public string? ReviewText { get; set; }

        public int RatingScore { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
