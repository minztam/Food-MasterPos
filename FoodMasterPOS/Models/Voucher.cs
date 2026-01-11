using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class Voucher
    {
        [Key]
        [StringLength(20)]
        public string MaVoucher { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string MoTa { get; set; } = null!;
        [Column(TypeName = "decimal(5,2)")]
        public decimal PhanTramGiam { get; set; }

        public int SoLuong { get; set; }

        public DateTime HanSuDung { get; set; }

        public int DiemCanDoi { get; set; } = 0;

        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}
