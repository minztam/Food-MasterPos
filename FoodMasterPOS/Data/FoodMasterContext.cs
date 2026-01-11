using FoodMasterPOS.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodMasterPOS.Data
{
    public class FoodMasterContext : DbContext
    {
        public FoodMasterContext(DbContextOptions<FoodMasterContext> options) : base(options) { }

        public DbSet<Ban> Bans { get; set; } = null!;
        public DbSet<KhachHang> KhachHangs { get; set; } = null!;
        public DbSet<DanhMucMonAn> DanhMucMonAns { get; set; } = null!;
        public DbSet<MonAn> MonAns { get; set; } = null!;
        public DbSet<NguyenLieu> NguyenLieus { get; set; } = null!;
        public DbSet<Kho> Khos { get; set; } = null!;
        public DbSet<NhanVien> NhanViens { get; set; } = null!;
        public DbSet<NguoiDung> NguoiDungs { get; set; } = null!;
        public DbSet<HoaDon> HoaDons { get; set; } = null!;
        public DbSet<ChiTietHD> ChiTietHDs { get; set; } = null!;
        public DbSet<PhieuNK> PhieuNKs { get; set; } = null!;
        public DbSet<ChiTietNK> ChiTietNKs { get; set; } = null!;
        public DbSet<CongThuc> CongThucs { get; set; } = null!;
        public DbSet<Voucher> Vouchers { get; set; } = null!;
        public DbSet<OrderTam> OrderTam { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed bàn
            modelBuilder.Entity<Ban>().HasData(DataSeed.BanSeedData.GetSeedData());
            modelBuilder.Entity<DanhMucMonAn>().HasData(DataSeed.DanhMucMonAnSeedData.GetSeedData());
            modelBuilder.Entity<NguyenLieu>().HasData(DataSeed.NguyenLieusSeedData.GetSeedData());

            // Khóa chính composite
            modelBuilder.Entity<ChiTietHD>().HasKey(c => new { c.MaHoaDon, c.MaMonAn });
            modelBuilder.Entity<ChiTietNK>().HasKey(c => new { c.MaPhieuNK, c.MaNguyenLieu });
            modelBuilder.Entity<CongThuc>().HasKey(c => new { c.MaMonAn, c.MaNguyenLieu });

            // Quan hệ 1-1
            modelBuilder.Entity<Kho>()
                .HasOne(k => k.NguyenLieu)
                .WithOne(nl => nl.Kho)
                .HasForeignKey<Kho>(k => k.MaNguyenLieu)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<NhanVien>()
                .HasOne(nv => nv.NguoiDung)
                .WithOne(nd => nd.NhanVien)
                .HasForeignKey<NhanVien>(nv => nv.MaNguoiDung)
                .OnDelete(DeleteBehavior.SetNull);

            // Quan hệ tự tham chiếu
            modelBuilder.Entity<NhanVien>()
                .HasOne(nv => nv.QuanLy)
                .WithMany()
                .HasForeignKey(nv => nv.MaQuanLy)
                .OnDelete(DeleteBehavior.Restrict);

            // Quan hệ món ăn → danh mục
            modelBuilder.Entity<MonAn>()
                .HasOne(ma => ma.DanhMuc)
                .WithMany(dm => dm.MonAns)
                .HasForeignKey(ma => ma.MaDanhMuc)
                .OnDelete(DeleteBehavior.Restrict);

            // Quan hệ hóa đơn → bàn, khách, voucher
            modelBuilder.Entity<HoaDon>()
                .HasOne(hd => hd.Ban)
                .WithMany(b => b.HoaDons)
                .HasForeignKey(hd => hd.MaBan)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<HoaDon>()
                .HasOne(hd => hd.KhachHang)
                .WithMany(kh => kh.HoaDons)
                .HasForeignKey(hd => hd.MaKhachHang)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<HoaDon>()
                .HasOne(hd => hd.Voucher)
                .WithMany(v => v.HoaDons)
                .HasForeignKey(hd => hd.MaVoucher)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
