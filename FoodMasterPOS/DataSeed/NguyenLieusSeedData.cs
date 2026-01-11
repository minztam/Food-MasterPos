using FoodMasterPOS.Models;

namespace FoodMasterPOS.DataSeed
{
    public class NguyenLieusSeedData
    {
        public static NguyenLieu[] GetSeedData()
        {
            return new NguyenLieu[]
            {
                                new NguyenLieu
                {
                    MaNguyenLieu = "NL001",
                    TenNguyenLieu = "Đường",
                    DonViTinh = "kg",
                    GiaNhap = 20000m
                },
                new NguyenLieu
                {
                    MaNguyenLieu = "NL002",
                    TenNguyenLieu = "Muối",
                    DonViTinh = "kg",
                    GiaNhap = 10000m
                },
                new NguyenLieu
                {
                    MaNguyenLieu = "NL003",
                    TenNguyenLieu = "Trứng",
                    DonViTinh = "quả",
                    GiaNhap = 3500m
                },
                new NguyenLieu
                {
                    MaNguyenLieu = "NL004",
                    TenNguyenLieu = "Bột mì",
                    DonViTinh = "kg",
                    GiaNhap = 18000m
                },
                new NguyenLieu
                {
                    MaNguyenLieu = "NL005",
                    TenNguyenLieu = "Sữa tươi",
                    DonViTinh = "lít",
                    GiaNhap = 25000m
                }

            };
        }
    }
}
