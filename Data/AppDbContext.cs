using Microsoft.EntityFrameworkCore;
using kutuphane.Models;

namespace kutuphane.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Kitap> Kitaplar { get; set; }
    public DbSet<Kategori> Kategoriler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Kitap>()
            .HasIndex(k => k.ISBN)
            .IsUnique();

        modelBuilder.Entity<Kitap>()
            .HasOne(k => k.Kategori)
            .WithMany(k => k.Kitaplar)
            .HasForeignKey(k => k.KategoriId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
