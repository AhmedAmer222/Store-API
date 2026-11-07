using System;
using System.Collections.Generic;

namespace StoreDataAccess.Models;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public int UserId { get; set; }

    public int OrderId { get; set; }

    public decimal PaymentAmount { get; set; }

    public DateTime Timestamp { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
