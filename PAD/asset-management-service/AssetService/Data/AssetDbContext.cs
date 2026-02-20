using Microsoft.EntityFrameworkCore;
using AssetService.Models;

namespace AssetService.Data
{
    public class AssetDbContext : DbContext
    {
        public AssetDbContext(DbContextOptions<AssetDbContext> options) : base(options) {}

        public DbSet<AssetItem> Assets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AssetItem>()
                .HasKey(a => a.Id);

            modelBuilder.Entity<AssetItem>()
                .Property(a => a.Uploader)
                .IsRequired()
                .HasMaxLength(120);

            modelBuilder.Entity<AssetItem>()
                .Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<AssetItem>()
                .Property(a => a.Tags)
                .HasMaxLength(500);

            modelBuilder.Entity<AssetItem>()
                .Property(a => a.OriginalFileName)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<AssetItem>()
                .Property(a => a.StoredFileName)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<AssetItem>()
                .Property(a => a.ContentType)
                .HasMaxLength(120);
        }
    }
}
