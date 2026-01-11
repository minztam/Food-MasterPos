using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class MonAn
    {
        [Key]
        [StringLength(20)]
        public string MaMonAn { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string TenMonAn { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaBan { get; set; }

        [StringLength(255)]
        public string? HinhAnh { get; set; }

        [StringLength(500)]
        public string? MoTa { get; set; }

        public bool TrangThai { get; set; } = true;

        // Foreign Key
        [StringLength(20)]
        public string MaDanhMuc { get; set; } = null!;

        // Navigation
        [ForeignKey("MaDanhMuc")]
        public DanhMucMonAn DanhMuc { get; set; } = null!;

        public ICollection<ChiTietHD> ChiTietHDs { get; set; } = new List<ChiTietHD>();
        public ICollection<CongThuc> CongThucs { get; set; } = new List<CongThuc>();
    }
}
