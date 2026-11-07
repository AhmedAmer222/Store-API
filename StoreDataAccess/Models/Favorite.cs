using System;
using System.Collections.Generic;

namespace StoreDataAccess.Models;

public partial class Favorite
{
    public int FavoriteId { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<FavoriteItem> FavoriteItems { get; set; } = new List<FavoriteItem>();

    public virtual User User { get; set; } = null!;
}
