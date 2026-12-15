using System;
using System.Collections.Generic;

namespace BookstoreManager.Models;

public partial class Ordrar
{
    public int Id { get; set; }

    public int KundId { get; set; }

    public int ButikId { get; set; }

    public DateTime Orderdatum { get; set; }

    public virtual Butiker Butik { get; set; } = null!;

    public virtual Kunder Kund { get; set; } = null!;

    public virtual ICollection<Orderrader> Orderraders { get; set; } = new List<Orderrader>();
}
