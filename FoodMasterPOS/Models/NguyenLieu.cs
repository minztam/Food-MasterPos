using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class NguyenLieu
    {
        [Key]
        [StringLength(20)]
        public string MaNguyenLieu { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string TenNguyenLieu { get; set; } = null!;

        [StringLength(20)]
        public string DonViTinh { get; set; } = "kg";

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaNhap { get; set; }

        public ICollection<CongThuc> CongThucs { get; set; } = new List<CongThuc>();
        public Kho? Kho { get; set; }
    }
}
