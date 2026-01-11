using System.ComponentModel.DataAnnotations;

namespace FoodMasterPOS.Models
{
    public class Ban
    {
        [Key]
        [StringLength(20)]
        public string MaBan { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string TenBan { get; set; } = null!;

        [StringLength(50)]
        public string? ViTri { get; set; }

        [StringLength(20)]
        public string TrangThai { get; set; } = "Trống";

        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}
