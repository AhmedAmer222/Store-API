using System;
using System.Collections.Generic;

namespace StoreDataAccess.Models;

public partial class FavoriteItem
{
    public int FavoriteItemId { get; set; }

    public int FavoriteId { get; set; }

    public int ProductId { get; set; }

    public virtual Favorite Favorite { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
