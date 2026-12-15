using System;
using System.Collections.Generic;
using BookstoreManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreManager.Data;

public partial class BookstoreContext : DbContext
{
    public BookstoreContext(DbContextOptions<BookstoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Anställdum> Anställda { get; set; }

    public virtual DbSet<Butiker> Butikers { get; set; }

    public virtual DbSet<Böcker> Böckers { get; set; }

    public virtual DbSet<Författare> Författares { get; set; }

    public virtual DbSet<Förlag> Förlags { get; set; }

    public virtual DbSet<FörsäljningPerKund> FörsäljningPerKunds { get; set; }

    public virtual DbSet<Genrer> Genrers { get; set; }

    public virtual DbSet<Kunder> Kunders { get; set; }

    public virtual DbSet<LagerSaldo> LagerSaldos { get; set; }

    public virtual DbSet<Orderrader> Orderraders { get; set; }

    public virtual DbSet<Ordrar> Ordrars { get; set; }

    public virtual DbSet<Postorter> Postorters { get; set; }

    public virtual DbSet<TitlarPerFörfattare> TitlarPerFörfattares { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Anställdum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Anställd__3214EC270B428647");

            entity.HasIndex(e => e.Epost, "UQ__Anställd__0CCE4D17A2C199A4").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Befattning).HasMaxLength(50);
            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Epost).HasMaxLength(255);
            entity.Property(e => e.Förnamn).HasMaxLength(50);

            entity.HasOne(d => d.Butik).WithMany(p => p.Anställda)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Anställda_Butiker");
        });

        modelBuilder.Entity<Butiker>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Butiker__3214EC273926DAD4");

            entity.ToTable("Butiker");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Butiksnamn).HasMaxLength(100);
            entity.Property(e => e.Gatuadress).HasMaxLength(100);
            entity.Property(e => e.Postnummer)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.PostnummerNavigation).WithMany(p => p.Butikers)
                .HasForeignKey(d => d.Postnummer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Butiker_Postorter");
        });

        modelBuilder.Entity<Böcker>(entity =>
        {
            entity.HasKey(e => e.Isbn13).HasName("PK__Böcker__3BF79E037CF81018");

            entity.ToTable("Böcker");

            entity.Property(e => e.Isbn13)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN13");
            entity.Property(e => e.FörlagId).HasColumnName("FörlagID");
            entity.Property(e => e.GenreId).HasColumnName("GenreID");
            entity.Property(e => e.Pris).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Språk).HasMaxLength(50);
            entity.Property(e => e.Titel).HasMaxLength(200);

            entity.HasOne(d => d.Förlag).WithMany(p => p.Böckers)
                .HasForeignKey(d => d.FörlagId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Böcker_Förlag");

            entity.HasOne(d => d.Genre).WithMany(p => p.Böckers)
                .HasForeignKey(d => d.GenreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Böcker_Genrer");

            entity.HasMany(d => d.Författares).WithMany(p => p.Isbns)
                .UsingEntity<Dictionary<string, object>>(
                    "Bokförfattare",
                    r => r.HasOne<Författare>().WithMany()
                        .HasForeignKey("FörfattareId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BokFörfattare_Författare"),
                    l => l.HasOne<Böcker>().WithMany()
                        .HasForeignKey("Isbn")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BokFörfattare_Böcker"),
                    j =>
                    {
                        j.HasKey("Isbn", "FörfattareId").HasName("PK_BokFörfattare");
                        j.ToTable("Bokförfattare");
                        j.IndexerProperty<string>("Isbn")
                            .HasMaxLength(13)
                            .IsUnicode(false)
                            .IsFixedLength()
                            .HasColumnName("ISBN");
                        j.IndexerProperty<int>("FörfattareId").HasColumnName("FörfattareID");
                    });
        });

        modelBuilder.Entity<Författare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Författa__3214EC2787FCDA98");

            entity.ToTable("Författare");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Förnamn).HasMaxLength(50);
        });

        modelBuilder.Entity<Förlag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Förlag__3214EC27F924C4B6");

            entity.ToTable("Förlag");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Hemsida).HasMaxLength(255);
            entity.Property(e => e.Land).HasMaxLength(50);
            entity.Property(e => e.Namn).HasMaxLength(100);
        });

        modelBuilder.Entity<FörsäljningPerKund>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("FörsäljningPerKund");

            entity.Property(e => e.Epost).HasMaxLength(255);
            entity.Property(e => e.Namn).HasMaxLength(101);
            entity.Property(e => e.TotalFörsäljning).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<Genrer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Genrer__3214EC2705A07C18");

            entity.ToTable("Genrer");

            entity.HasIndex(e => e.Namn, "UQ__Genrer__737584FD7BDE54A4").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Beskrivning).HasMaxLength(500);
            entity.Property(e => e.Namn).HasMaxLength(50);
        });

        modelBuilder.Entity<Kunder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kunder__3214EC2790A770A9");

            entity.ToTable("Kunder");

            entity.HasIndex(e => e.Epost, "UQ_Kunder_Epost").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Epost).HasMaxLength(255);
            entity.Property(e => e.Förnamn).HasMaxLength(50);
            entity.Property(e => e.Registreringsdatum).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Telefonnummer).HasMaxLength(20);
        });

        modelBuilder.Entity<LagerSaldo>(entity =>
        {
            entity.HasKey(e => new { e.ButikId, e.Isbn });

            entity.ToTable("LagerSaldo");

            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.Isbn)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN");

            entity.HasOne(d => d.Butik).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LagerSaldo_Butiker");

            entity.HasOne(d => d.IsbnNavigation).WithMany(p => p.LagerSaldos)
                .HasForeignKey(d => d.Isbn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LagerSaldo_Böcker");
        });

        modelBuilder.Entity<Orderrader>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.Isbn });

            entity.ToTable("Orderrader");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Isbn)
                .HasMaxLength(13)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ISBN");
            entity.Property(e => e.Styckpris).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IsbnNavigation).WithMany(p => p.Orderraders)
                .HasForeignKey(d => d.Isbn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orderrader_Böcker");

            entity.HasOne(d => d.Order).WithMany(p => p.Orderraders)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orderrader_Ordrar");
        });

        modelBuilder.Entity<Ordrar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ordrar__3214EC2725CDF2ED");

            entity.ToTable("Ordrar");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ButikId).HasColumnName("ButikID");
            entity.Property(e => e.KundId).HasColumnName("KundID");
            entity.Property(e => e.Orderdatum)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Butik).WithMany(p => p.Ordrars)
                .HasForeignKey(d => d.ButikId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ordrar_Butiker");

            entity.HasOne(d => d.Kund).WithMany(p => p.Ordrars)
                .HasForeignKey(d => d.KundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ordrar_Kunder");
        });

        modelBuilder.Entity<Postorter>(entity =>
        {
            entity.HasKey(e => e.Postnummer).HasName("PK__Postorte__C72C134785E36155");

            entity.ToTable("Postorter");

            entity.Property(e => e.Postnummer)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Ort).HasMaxLength(50);
        });

        modelBuilder.Entity<TitlarPerFörfattare>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TitlarPerFörfattare");

            entity.Property(e => e.Lagervärde).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.Namn).HasMaxLength(101);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
