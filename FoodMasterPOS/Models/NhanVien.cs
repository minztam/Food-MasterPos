using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodMasterPOS.Models
{
    public class NhanVien
    {
        [Key]
        [StringLength(20)]
        public string MaNhanVien { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = null!;

        public DateTime? NgaySinh { get; set; }

        [StringLength(10)]
        public string? GioiTinh { get; set; }

        [StringLength(15)]
        public string? SDT { get; set; }

        [StringLength(200)]
        public string? DiaChi { get; set; }

        [StringLength(255)]
        public string? HinhAnh { get; set; } // NULL được → upload avatar

        // FK tới NguoiDung (tài khoản đăng nhập)
        [StringLength(20)]
        public string? MaNguoiDung { get; set; }

        [ForeignKey("MaNguoiDung")]
        public NguoiDung? NguoiDung { get; set; }

        // Quản lý (tự tham chiếu)
        [StringLength(20)]
        public string? MaQuanLy { get; set; }

        [ForeignKey("MaQuanLy")]
        public NhanVien? QuanLy { get; set; }

        public ICollection<PhieuNK> PhieuNKs { get; set; } = new List<PhieuNK>();
    }
}
