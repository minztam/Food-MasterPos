using System.ComponentModel.DataAnnotations;

namespace FoodMasterPOS.Models
{
    public class KhachHang
    {
        [Key]
        [StringLength(20)]
        public string MaKhachHang { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string TenKhachHang { get; set; } = null!;

        public DateTime NgayThamGia { get; set; } = DateTime.Now;
        [StringLength(15)]
        public string? SDT { get; set; }

        [StringLength(200)]
        public string? DiaChi { get; set; }

        public int DiemTichLuy { get; set; } = 0;

        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}
