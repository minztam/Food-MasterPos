using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class ChiTietNK
    {
        [Key, Column(Order = 0)]
        [StringLength(20)]
        public string MaPhieuNK { get; set; } = null!;

        [Key, Column(Order = 1)]
        [StringLength(20)]
        public string MaNguyenLieu { get; set; } = null!;

        [Column(TypeName = "decimal(18,3)")]
        public decimal SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }

        [ForeignKey("MaPhieuNK")]
        public PhieuNK PhieuNK { get; set; } = null!;

        [ForeignKey("MaNguyenLieu")]
        public NguyenLieu NguyenLieu { get; set; } = null!; 
    }
}
