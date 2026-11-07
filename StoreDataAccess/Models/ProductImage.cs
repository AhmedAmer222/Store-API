using System;
using System.Collections.Generic;

namespace StoreDataAccess.Models;

public partial class ProductImage
{
    public int ImageId { get; set; }

    public int ProductId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public int ImageOrder { get; set; }

    public bool IsMain { get; set; }

    public virtual Product Product { get; set; } = null!;
}
