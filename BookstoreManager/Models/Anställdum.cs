using System;
using System.Collections.Generic;

namespace BookstoreManager.Models;

public partial class Anställdum
{
    public int Id { get; set; }

    public string Förnamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string Epost { get; set; } = null!;

    public string Befattning { get; set; } = null!;

    public DateOnly Anställningsdatum { get; set; }

    public int ButikId { get; set; }

    public virtual Butiker Butik { get; set; } = null!;
}
