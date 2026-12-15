using System;
using System.Collections.Generic;

namespace BookstoreManager.Models;

public partial class Orderrader
{
    public int OrderId { get; set; }

    public string Isbn { get; set; } = null!;

    public int Antal { get; set; }

    public decimal Styckpris { get; set; }

    public virtual Böcker IsbnNavigation { get; set; } = null!;

    public virtual Ordrar Order { get; set; } = null!;
}
