using System;
using System.Collections.Generic;

namespace BookstoreManager.Models;

public partial class FörsäljningPerKund
{
    public string Namn { get; set; } = null!;

    public string Epost { get; set; } = null!;

    public int? AntalOrdrar { get; set; }

    public int? AntalBöcker { get; set; }

    public decimal? TotalFörsäljning { get; set; }
}
