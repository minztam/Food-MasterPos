using System.ComponentModel.DataAnnotations;

namespace FoodMasterPOS.Models
{
    public class DanhMucMonAn
    {
        [Key]
        [StringLength(20)]
        public string MaDanhMuc { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string TenDanhMuc { get; set; } = null!;

        public bool TrangThai { get; set; } = true;

        public ICollection<MonAn> MonAns { get; set; } = new List<MonAn>();
    }
}
