using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;

namespace TD1.Models.EntityFramework;

public partial class AppDbContext : DbContext
{
    public DbSet<Produit> Produits { get; set; } = null!;
    public DbSet<Marque> Marques { get; set; } = null!;
    public DbSet<TypeProduit> TypeProduit { get; set; } = null!;

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Server=localhost;port=5432;Database=R508;uid=postgres;password=postgres;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);

        modelBuilder.HasDefaultSchema("public");

        modelBuilder.Entity<Produit>(entity =>
        {
            entity.HasKey(e => e.IdProduit).HasName("pk_produit");

            entity.HasOne(entity => entity.MarqueNav)
            .WithMany(m => m.Produits)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("fk_produit_marque");

            entity.HasOne(entity => entity.TypeProduitsNav)
            .WithMany(m => m.Produits)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("fk_produit_typeproduit");
        });

        modelBuilder.Entity<Marque>(entity =>
        {
            entity.HasKey(e => e.IdMarque).HasName("pk_marque");

            entity.HasMany(entity => entity.Produits)
            .WithOne(m => m.MarqueNav)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_produit_marque");
        });

        modelBuilder.Entity<TypeProduit>(entity =>
        {
            entity.HasKey(e => e.IdTypeProduit).HasName("pk_typeproduit");

            entity.HasMany(entity => entity.Produits)
            .WithOne(m => m.TypeProduitsNav)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_produit_typeproduit");
        });


    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

public DbSet<Produit> Produit { get; set; } = default!;
}
