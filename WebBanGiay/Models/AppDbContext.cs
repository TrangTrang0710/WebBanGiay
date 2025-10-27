using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
namespace WebBanGiay.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<Loai> Loais { get; set; }
        public DbSet<HangGiay> HangGiays { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // === SEED DỮ LIỆU MẪU ===

            // Hãng giày
            modelBuilder.Entity<HangGiay>().HasData(
                new HangGiay { MaHang = 1, TenHang = "Adidas", QuocGia = "Đức" },
                new HangGiay { MaHang = 2, TenHang = "Nike", QuocGia = "Mỹ" },
                new HangGiay { MaHang = 3, TenHang = "Puma", QuocGia = "Đức" }
            );

            // Loại giày
            modelBuilder.Entity<Loai>().HasData(
                new Loai { MaLoai = 1, TenLoai = "Giày thể thao" },
                new Loai { MaLoai = 2, TenLoai = "Giày chạy bộ" },
                new Loai { MaLoai = 3, TenLoai = "Giày sneaker" }
            );

            // Người dùng
            modelBuilder.Entity<NguoiDung>().HasData(
                new NguoiDung
                {
                    MaNguoiDung = 1,
                    HoTen = "Quản trị viên",
                    Email = "admin@myshoes.vn",
                    MatKhau = "123456",
                    DienThoai = "0909009009",
                    DiaChi = "TP. Hồ Chí Minh",
                    LaAdmin = true
                },
                new NguoiDung
                {
                    MaNguoiDung = 2,
                    HoTen = "Nguyễn Văn A",
                    Email = "vana@gmail.com",
                    MatKhau = "123456",
                    DienThoai = "0911222333",
                    DiaChi = "Hà Nội",
                    LaAdmin = false
                }
            );

            // Sản phẩm
            modelBuilder.Entity<SanPham>().HasData(
                new SanPham
                {
                    MaSP = 1,
                    TenSP = "Giày Adidas Ultraboost",
                    Gia = 3500000,
                    MoTa = "Giày chạy bộ Adidas chính hãng",
                    HinhAnh = "/images/adidas1.jpg",
                    MaLoai = 1,
                    MaHang = 1
                },
                new SanPham
                {
                    MaSP = 2,
                    TenSP = "Giày Nike Air Zoom",
                    Gia = 4000000,
                    MoTa = "Giày Nike thể thao cao cấp",
                    HinhAnh = "/images/nike1.jpg",
                    MaLoai = 1,
                    MaHang = 2
                },
                new SanPham
                {
                    MaSP = 3,
                    TenSP = "Giày Puma RS-X",
                    Gia = 3200000,
                    MoTa = "Giày Puma phong cách trẻ trung",
                    HinhAnh = "/images/puma1.jpg",
                    MaLoai = 3,
                    MaHang = 3
                }
            );

            // Đơn hàng
            modelBuilder.Entity<DonHang>().HasData(
                new DonHang
                {
                    MaDonHang = 1,
                    NgayDat = DateTime.Now,
                    TongTien = 7500000,
                    TrangThai = "Hoàn thành",
                    MaNguoiDung = 2
                }
            );

            // Chi tiết đơn hàng
            modelBuilder.Entity<ChiTietDonHang>().HasData(
                new ChiTietDonHang { MaCTDH = 1, MaDonHang = 1, MaSP = 1, SoLuong = 1, DonGia = 3500000 },
                new ChiTietDonHang { MaCTDH = 2, MaDonHang = 1, MaSP = 2, SoLuong = 1, DonGia = 4000000 }
            );
        }
    }
}

