using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class CongThuc
    {
        [Key, Column(Order = 0)]
        [StringLength(20)]
        public string MaMonAn { get; set; } = null!;

        [Key, Column(Order = 1)]
        [StringLength(20)]
        public string MaNguyenLieu { get; set; } = null!;

        [Column(TypeName = "decimal(18,3)")]
        public decimal SoLuong { get; set; }

        [ForeignKey("MaMonAn")]
        public MonAn MonAn { get; set; } = null!;

        [ForeignKey("MaNguyenLieu")]
        public NguyenLieu NguyenLieu { get; set; } = null!;
    }
}
