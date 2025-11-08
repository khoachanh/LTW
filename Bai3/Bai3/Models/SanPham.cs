using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bai3.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        public int MaSanPham { get; set; }

        [Required]
        public string TenSanPham { get; set; }

        public string HinhAnh { get; set; }

        public double Gia { get; set; }

        public string MoTa { get; set; }

        [ForeignKey("Loai")]
        public int MaLoai { get; set; }

        public Loai Loai { get; set; }
    }
}
