using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace LTWeb_Lab10.Models
{
    public partial class QL_SanPham : DbContext
    {
        public QL_SanPham()
            : base("name=QL_SanPham")
        {
        }

        public virtual DbSet<tblChiTiet> tblChiTiets { get; set; }
        public virtual DbSet<tblHoaDon> tblHoaDons { get; set; }
        public virtual DbSet<tblKhachHang> tblKhachHangs { get; set; }
        public virtual DbSet<tblSanPham> tblSanPhams { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tblHoaDon>()
                .HasMany(e => e.tblChiTiets)
                .WithRequired(e => e.tblHoaDon)
                .HasForeignKey(e => e.MaHD)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tblKhachHang>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<tblKhachHang>()
                .Property(e => e.TenDangNhap)
                .IsUnicode(false);

            modelBuilder.Entity<tblKhachHang>()
                .Property(e => e.MatKhau)
                .IsUnicode(false);

            modelBuilder.Entity<tblSanPham>()
                .HasMany(e => e.tblChiTiets)
                .WithRequired(e => e.tblSanPham)
                .WillCascadeOnDelete(false);
        }
    }
}
