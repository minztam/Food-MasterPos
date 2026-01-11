using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class OrderTam
    {
        [Key]
        public int Id { get; set; }

        [StringLength(20)]
        public string MaBan { get; set; } = null!;

        [StringLength(20)]
        public string MaMonAn { get; set; } = null!;

        [StringLength(100)]
        public string TenMonAn { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Gia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SoLuong { get; set; } = 1;
    }
}
