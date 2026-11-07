using System;
using System.Collections.Generic;
using System.Text;

namespace StoreDataAccess.DTOs.ReviewDTOs
{
    public class AddReviewDTO
    {
        public int UserId { get; set; }

        public int ProductId { get; set; }

        public string? ReviewText { get; set; }

        public int RatingScore { get; set; }

        public DateTime ReviewDate { get; set; }

    }
}
