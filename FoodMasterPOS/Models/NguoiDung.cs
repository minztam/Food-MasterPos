using System.ComponentModel.DataAnnotations;

namespace FoodMasterPOS.Models
{
    public class NguoiDung
    {
        [Key, StringLength(20)]
        public string MaNguoiDung { get; set; } = null!;

        [Required, StringLength(150)]
        public string Email { get; set; } = null!;

        [Required]
        public string MatKhauHash { get; set; } = null!;

        public bool TrangThai { get; set; } = true;

        [Required, StringLength(20)]
        public string VaiTro { get; set; } = "NhanVien";

        // 1-1 với NhanVien
        public NhanVien? NhanVien { get; set; }
    }

}
