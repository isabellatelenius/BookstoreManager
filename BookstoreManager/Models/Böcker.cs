using System;
using System.Collections.Generic;

namespace BookstoreManager.Models;

public partial class Böcker
{
    public string Isbn13 { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string Språk { get; set; } = null!;

    public decimal Pris { get; set; }

    public DateOnly Utgivningsdatum { get; set; }

    public int FörlagId { get; set; }

    public int GenreId { get; set; }

    public int? AntalSidor { get; set; }

    public virtual Förlag Förlag { get; set; } = null!;

    public virtual Genrer Genre { get; set; } = null!;

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();

    public virtual ICollection<Orderrader> Orderraders { get; set; } = new List<Orderrader>();

    public virtual ICollection<Författare> Författares { get; set; } = new List<Författare>();
}
