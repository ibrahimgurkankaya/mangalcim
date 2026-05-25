using Microsoft.EntityFrameworkCore;
using MangalcimWeb.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MangalcimWeb.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<GalleryImage> GalleryImages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Product>()
            .Property(p => p.Name).HasMaxLength(500);
        modelBuilder.Entity<Product>()
            .Property(p => p.Description).HasMaxLength(2000);
        modelBuilder.Entity<Product>()
            .Property(p => p.Category).HasMaxLength(200);
        modelBuilder.Entity<Product>()
            .Property(p => p.ImageUrl).HasMaxLength(1000);

        modelBuilder.Entity<GalleryImage>()
            .Property(g => g.Title).HasMaxLength(500);
        modelBuilder.Entity<GalleryImage>()
            .Property(g => g.ImageUrl).HasMaxLength(1000);
    }
}
