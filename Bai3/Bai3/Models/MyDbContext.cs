using Microsoft.EntityFrameworkCore;

namespace Bai3.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        public DbSet<Loai> Loais { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Loai>().ToTable("Loai");
            modelBuilder.Entity<SanPham>().ToTable("SanPham");
        }
    }
}
