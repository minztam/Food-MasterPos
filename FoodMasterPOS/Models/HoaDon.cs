using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class HoaDon
    {
        [Key, StringLength(20)]
        public string MaHoaDon { get; set; } = null!;

        [StringLength(20)]
        public string? MaKhachHang { get; set; }

        [ForeignKey("MaKhachHang")]
        public KhachHang? KhachHang { get; set; }

        [StringLength(20)]
        public string? MaBan { get; set; }

        [ForeignKey("MaBan")]
        public Ban? Ban { get; set; }

        public DateTime NgayLap { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        [StringLength(20)]
        public string? MaVoucher { get; set; }

        [ForeignKey("MaVoucher")]
        public Voucher? Voucher { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienGiam { get; set; } = 0;

        [StringLength(50)]
        public string TrangThai { get; set; } = "Đang order";

        public ICollection<ChiTietHD> ChiTietHDs { get; set; } = new List<ChiTietHD>();
    }

}
