using System;
using System.Collections.Generic;

namespace BookstoreManager.Models;

public partial class Postorter
{
    public string Postnummer { get; set; } = null!;

    public string Ort { get; set; } = null!;

    public virtual ICollection<Butiker> Butikers { get; set; } = new List<Butiker>();
}
