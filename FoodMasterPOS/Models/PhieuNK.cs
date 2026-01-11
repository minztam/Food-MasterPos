using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class PhieuNK
    {
        [Key]
        [StringLength(20)]
        public string MaPhieuNK { get; set; } = null!;

        public DateTime NgayNhap { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string MaNhanVien { get; set; } = null!;

        [ForeignKey("MaNhanVien")]
        public NhanVien NhanVien { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        public ICollection<ChiTietNK> ChiTietNKs { get; set; } = new List<ChiTietNK>();
    }
}
