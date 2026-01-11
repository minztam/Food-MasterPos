using FoodMasterPOS.Models;

namespace FoodMasterPOS.DataSeed
{
    public class DanhMucMonAnSeedData
    {
        public static DanhMucMonAn[] GetSeedData()
        {
            return new DanhMucMonAn[]
            {
                new DanhMucMonAn { MaDanhMuc = "DM001", TenDanhMuc = "Món chính", TrangThai = true},
                new DanhMucMonAn { MaDanhMuc = "DM002", TenDanhMuc = "Đồ uống", TrangThai = true},
                new DanhMucMonAn { MaDanhMuc = "DM003", TenDanhMuc = "Tráng miệng", TrangThai = false},
                new DanhMucMonAn { MaDanhMuc = "DM004", TenDanhMuc = "Salad & Rau củ", TrangThai = true},
                new DanhMucMonAn { MaDanhMuc = "DM005", TenDanhMuc = "Pizza & Pasta", TrangThai = true},
                new DanhMucMonAn { MaDanhMuc = "DM006", TenDanhMuc = "Hải sản", TrangThai = true},
                new DanhMucMonAn { MaDanhMuc = "DM007", TenDanhMuc = "Bánh mì & Snack", TrangThai = false},
                new DanhMucMonAn { MaDanhMuc = "DM008", TenDanhMuc = "Súp & Canh", TrangThai = true}
            };
        }
    }
}
