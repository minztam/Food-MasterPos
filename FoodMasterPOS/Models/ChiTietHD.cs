using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class ChiTietHD
    {
        [Key, Column(Order = 0)]
        [StringLength(20)]
        public string MaHoaDon { get; set; } = null!;

        [Key, Column(Order = 1)]
        [StringLength(20)]
        public string MaMonAn { get; set; } = null!;

        [Column(TypeName = "decimal(18,3)")]
        public decimal SoLuong { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }

        [ForeignKey("MaHoaDon")]
        public HoaDon HoaDon { get; set; } = null!;

        [ForeignKey("MaMonAn")]
        public MonAn MonAn { get; set; } = null!;
    }
}
