using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class Kho
    {
        [Key]
        [StringLength(20)]
        public string MaNguyenLieu { get; set; } = null!;

        [ForeignKey("MaNguyenLieu")]
        public NguyenLieu NguyenLieu { get; set; } = null!;

        [Column(TypeName = "decimal(18,3)")]
        public decimal SoLuongTon { get; set; } = 0;
    }
}
