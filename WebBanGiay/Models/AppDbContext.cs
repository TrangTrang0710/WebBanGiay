using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using WebBanGiay.Models;

namespace WebBanGiay.Models
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<Loai> Loais { get; set; }
        public DbSet<HangGiay> HangGiays { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<ProductSize> ProductSizes { get; set; }

        // Các bảng từ code cũ giữ lại
        public DbSet<DonHangLog> DonHangLogs { get; set; }
        public DbSet<CauHinh> CauHinhs { get; set; }

        // Bảng mới thêm
        public DbSet<DanhGia> DanhGias { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Bắt buộc khi dùng Identity

            // ============================
            // Cấu hình bảng Đánh Giá (Mới thêm)
            // ============================
            modelBuilder.Entity<DanhGia>()
                .HasOne(dg => dg.DonHang)
                .WithMany(dh => dh.DanhGias)
                .HasForeignKey(dg => dg.MaDonHang)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DanhGia>()
                .HasOne(dg => dg.SanPham)
                .WithMany(sp => sp.DanhGias)
                .HasForeignKey(dg => dg.MaSP)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DanhGia>()
                .HasOne(dg => dg.User)
                .WithMany()
                .HasForeignKey(dg => dg.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ============================
            // Seed Hãng Giày
            // ============================
            modelBuilder.Entity<HangGiay>().HasData(
                new HangGiay { MaHang = 1, TenHang = "Adidas", QuocGia = "Đức" },
                new HangGiay { MaHang = 2, TenHang = "Nike", QuocGia = "Mỹ" },
                new HangGiay { MaHang = 3, TenHang = "Puma", QuocGia = "Đức" }
            );

            // ============================
            // Seed Loại Giày
            // ============================
            modelBuilder.Entity<Loai>().HasData(
                new Loai { MaLoai = 1, TenLoai = "Giày thể thao" },
                new Loai { MaLoai = 2, TenLoai = "Giày chạy bộ" },
                new Loai { MaLoai = 3, TenLoai = "Giày sneaker" }
            );

            // ============================
            // Seed Sản Phẩm (40 sản phẩm + GiaNhap)
            // ============================
            modelBuilder.Entity<SanPham>().HasData(
                new SanPham
                {
                    MaSP = 1,
                    TenSP = "Adidas Duramo Nữ",
                    Gia = 3500000,
                    GiaNhap = 2500000, // Mới thêm
                    MoTa = "adidas Duramo – Gọn Nhẹ, Linh Hoạt, Chuẩn Phong Cách Năng Động",
                    HinhAnh = "/image/Adidas/adidas_Duramo_Nu.jpg",
                    MaLoai = 1,
                    MaHang = 1,
                    SoLuongTon = 350
                },
                new SanPham
                {
                    MaSP = 2,
                    TenSP = "Adidas Grand Court Base",
                    Gia = 3600000,
                    GiaNhap = 2600000,
                    MoTa = "Giày adidas Grand Court Base 2.0 phiên bản nâng cấp rất được ưu chuộng của dòng Grand Court Base",
                    HinhAnh = "/image/Adidas/adidas_Grand_Court_Base.jpg",
                    MaLoai = 1,
                    MaHang = 1,
                    SoLuongTon = 500
                },
                new SanPham
                {
                    MaSP = 3,
                    TenSP = "Adidas Ultrarun Nam Trắng ",
                    Gia = 3700000,
                    GiaNhap = 2700000,
                    MoTa = "Adidas Ultrarun 5 không chỉ là đôi giày chạy bộ, mà còn là lựa chọn lý tưởng cho mọi nhu cầu hàng ngày của bạn",
                    HinhAnh = "/image/Adidas/adidas_Ultrarun.jpg",
                    MaLoai = 2,
                    MaHang = 1,
                    SoLuongTon = 1000
                },
                new SanPham
                {
                    MaSP = 4,
                    TenSP = "Adidas Adizero Nữ",
                    Gia = 3800000,
                    GiaNhap = 2800000,
                    MoTa = "Adidas Adizero SL 2 là đôi giày chạy bộ siêu nhẹ, được thiết kế cho những vận động viên yêu thích tốc độ và sự linh hoạt mỗi ngày",
                    HinhAnh = "/image/Adidas/giay-adidas-adizero-nu-hong.jpg",
                    MaLoai = 2,
                    MaHang = 1,
                    SoLuongTon = 850
                },
                new SanPham
                {
                    MaSP = 5,
                    TenSP = "Adidas Breakent Nam",
                    Gia = 3900000,
                    GiaNhap = 2900000,
                    MoTa = "Giày Adidas Breaknet là sự kết hợp hoàn hảo giữa phong cách thể thao cổ điển và tinh thần hiện đại, mang đến vẻ ngoài năng động, trẻ trung và đậm chất đường phố",
                    HinhAnh = "/image/Adidas/giay-adidas-breaknet-3-nam.jpg",
                    MaLoai = 3,
                    MaHang = 1,
                    SoLuongTon = 100
                },
                new SanPham
                {
                    MaSP = 6,
                    TenSP = "Adidas Duramo Speed Nam",
                    Gia = 4000000,
                    GiaNhap = 3000000,
                    MoTa = "Giày adidas Duramo Speed là mẫu giày thể thao vừa ra mắt của adidas có thiết kế đẹp, công nghệ cao phù hợp cho tất cả mọi người",
                    HinhAnh = "/image/Adidas/giay-adidas-duramo-speed-nam.jpg",
                    MaLoai = 3,
                    MaHang = 1,
                    SoLuongTon = 1278
                },
                new SanPham
                {
                    MaSP = 7,
                    TenSP = "Adidas Galaxy Nữ",
                    Gia = 4100000,
                    GiaNhap = 3100000,
                    MoTa = "Adidas Galaxy 7 là đôi giày thể thao lý tưởng dành cho những ai muốn chinh phục từng bước chạy với sự thoải mái và hỗ trợ vượt trội",
                    HinhAnh = "/images/Adidas/giay-adidas-galaxy-7-nu.jpg",
                    MaLoai = 1,
                    MaHang = 1,
                    SoLuongTon = 800
                },
                new SanPham
                {
                    MaSP = 8,
                    TenSP = "Adidas Jogit Nam",
                    Gia = 4200000,
                    GiaNhap = 3200000,
                    MoTa = "Giày Adidas Jogit là mẫu giày thể thao đa dụng, được thiết kế để mang lại sự thoải mái tối đa cho cả vận động và sinh hoạt hằng ngày",
                    HinhAnh = "/image/Adidas/giay-adidas-jogit-nam.jpg",
                    MaLoai = 2,
                    MaHang = 1,
                    SoLuongTon = 750
                },
                new SanPham
                {
                    MaSP = 9,
                    TenSP = "Adidas Pureboost Nam",
                    Gia = 4300000,
                    GiaNhap = 3300000,
                    MoTa = "Adidas Pureboost 5 là đôi giày thể thao lý tưởng cho cả ngày năng động, từ chạy bộ buổi sáng đến các hoạt động thường nhật",
                    HinhAnh = "/image/Adidas/giay-adidas-pureboost-5-nam.jpg",
                    MaLoai = 3,
                    MaHang = 1,
                    SoLuongTon = 80
                },
                new SanPham
                {
                    MaSP = 10,
                    TenSP = "Adidas Ultrarun Nam Đen",
                    Gia = 4400000,
                    GiaNhap = 3400000,
                    MoTa = "Adidas Ultrarun 5 không chỉ là đôi giày chạy bộ, mà còn là lựa chọn lý tưởng cho mọi nhu cầu hàng ngày của bạn",
                    HinhAnh = "/image/Adidas/giay-adidas-ultrarun-5-nam.jpg",
                    MaLoai = 1,
                    MaHang = 1,
                    SoLuongTon = 850
                },

                // Nike
                new SanPham
                {
                    MaSP = 11,
                    TenSP = "Nike Pegausus Nữ",
                    Gia = 4000000,
                    GiaNhap = 3000000,
                    MoTa = "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay",
                    HinhAnh = "/images/Nike/giay-nike-pegasus-nu.jpg",
                    MaLoai = 1,
                    MaHang = 2,
                    SoLuongTon = 150
                },
                new SanPham
                {
                    MaSP = 12,
                    TenSP = "Nike Air Max Alpha Nam",
                    Gia = 4100000,
                    GiaNhap = 3100000,
                    MoTa = "Nike Air Max Alpha Trainer 6 là đôi giày lý tưởng cho những buổi tập luyện cường độ cao, kết hợp hoàn hảo giữa độ bền và sự thoải mái",
                    HinhAnh = "/image/Nike/Nike_Air_Max_Alpha_Nam.jpg",
                    MaLoai = 1,
                    MaHang = 2,
                    SoLuongTon = 800
                },
                new SanPham
                {
                    MaSP = 13,
                    TenSP = "Nike Air Max Ap Nữ",
                    Gia = 4200000,
                    GiaNhap = 3200000,
                    MoTa = "Giày Nike Air Max AP là mẫu giày với thiết kế vô cùng thời trang của Nike với sự kết hợp hài hòa giữa quá khứ và hiện đại",
                    HinhAnh = "/image/Nike/Nike_Air_Max_Ap_Nu.jpg",
                    MaLoai = 2,
                    MaHang = 2,
                    SoLuongTon = 705
                },
                new SanPham
                {
                    MaSP = 14,
                    TenSP = "Nike Air Max Command Nam",
                    Gia = 4300000,
                    GiaNhap = 3300000,
                    MoTa = "Giày nam Nike Air Max Command là một trong những sản phẩm kinh điển của hãng thể thao Nike, trải qua gần 30 năm lịch sử Nike Air Max Command đã làm say đắm hàng triệu người yêu giày trên thế giới",
                    HinhAnh = "/image/Nike/Nike_Air_Max_Command_Nam.jpg",
                    MaLoai = 2,
                    MaHang = 2,
                    SoLuongTon = 100
                },
                new SanPham
                {
                    MaSP = 15,
                    TenSP = "Nike Air Max Intrlk Nữ",
                    Gia = 4400000,
                    GiaNhap = 3400000,
                    MoTa = "Giày Nike Air Max INTRLK là mẫu giày với thiết kế vô cùng thời trang của Nike với sự kết hợp hài hòa giữa quá khứ và hiện đại",
                    HinhAnh = "/image/Nike/Nike_Air_Max_Intrlk_Nu.jpg",
                    MaLoai = 3,
                    MaHang = 2,
                    SoLuongTon = 80
                },
                new SanPham
                {
                    MaSP = 16,
                    TenSP = "Nike Pegasus Nam",
                    Gia = 4500000,
                    GiaNhap = 3500000,
                    MoTa = "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất\r\nNike Pegasus 41 là siêu phẩm giày thể thao mới nhất nhà Nike trong năm nay",
                    HinhAnh = "/image/Nike/Nike_Pegasus_41Nam.jpg",
                    MaLoai = 3,
                    MaHang = 2,
                    SoLuongTon = 100
                },
                new SanPham
                {
                    MaSP = 17,
                    TenSP = "Nike Reactx Insinty Nữ",
                    Gia = 4600000,
                    GiaNhap = 3600000,
                    MoTa = "Giày Nike ReactX Infinity 4  là siêu phẩm giày thể thao cao cấp nhất của Nike trong năm nay, một mẫu giày khiến bạn không thể rời mắt khi nhìn thấy nó ở bất cứ nơi đâu",
                    HinhAnh = "/image/Nike/Nike_Reactx_Insinty_Nu.jpg",
                    MaLoai = 1,
                    MaHang = 2,
                    SoLuongTon = 50
                },
                new SanPham
                {
                    MaSP = 18,
                    TenSP = "Nike Run Defy Nữ",
                    Gia = 4700000,
                    GiaNhap = 3700000,
                    MoTa = "Nike Run Defy là đôi giày thể thao dành cho những ai muốn tự định hình phong cách và tốc độ của riêng mình",
                    HinhAnh = "/image/Nike/Nike_Run_Defy_Nu.jpg",
                    MaLoai = 2,
                    MaHang = 2,
                    SoLuongTon = 100
                },
                new SanPham
                {
                    MaSP = 19,
                    TenSP = "Nike Vome18 Nam",
                    Gia = 4800000,
                    GiaNhap = 3800000,
                    MoTa = "Giày Nike Vomero 18 không chỉ là một đôi giày chạy bộ hiệu suất cao, mà còn là lựa chọn hoàn hảo cho phong cách sống năng động hiện đại",
                    HinhAnh = "/image/Nike/Nike_Vome18_Nam.jpg",
                    MaLoai = 3,
                    MaHang = 2,
                    SoLuongTon = 50
                },
                new SanPham
                {
                    MaSP = 20,
                    TenSP = "Nike Vomero Nữ",
                    Gia = 4900000,
                    GiaNhap = 3900000,
                    MoTa = "Giày Nike Vomero 18 không chỉ là một đôi giày chạy bộ hiệu suất cao, mà còn là lựa chọn hoàn hảo cho phong cách sống năng động hiện đại",
                    HinhAnh = "/image/Nike/Nike_Vomero_Nu.jpg",
                    MaLoai = 1,
                    MaHang = 2,
                    SoLuongTon = 12
                },

                // Puma
                new SanPham
                {
                    MaSP = 21,
                    TenSP = "Puma Caven Nam ",
                    Gia = 3200000,
                    GiaNhap = 2200000,
                    MoTa = "Giày Puma Caven mẫu giày cổ điển được phát triển từ những năm 1980 của Puma. Chất liệu da cao cấp và đế cao su bền bỉ chắc chắn sẽ làm hài lòng những khách hàng khó tính nhất",
                    HinhAnh = "/image/Puma/giay-puma-caven-2-0-lux-sd-nam.jpg",
                    MaLoai = 1,
                    MaHang = 3,
                    SoLuongTon = 100
                },
                new SanPham
                {
                    MaSP = 22,
                    TenSP = "Puma Caven Mix Nam ",
                    Gia = 3300000,
                    GiaNhap = 2300000,
                    MoTa = "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng. Với đường nét tinh tế, kiểu dáng cool ngầu, cùng các chi tiết hiện đại, đôi giày này dễ dàng phù hợp với mọi trang phục và hoàn cảnh",
                    HinhAnh = "/image/Puma/giay-puma-caven-mix-nam.jpg",
                    MaLoai = 1,
                    MaHang = 3,
                    SoLuongTon = 25
                },
                new SanPham
                {
                    MaSP = 23,
                    TenSP = "Puma Caven Mix Nữ ",
                    Gia = 3400000,
                    GiaNhap = 2400000,
                    MoTa = "Giày Puma Caven Mix là sự kết hợp hoàn hảo giữa nét hoài cổ và phong cách thời thượng",
                    HinhAnh = "/image/Puma/giay-puma-caven-mix-nu.jpg",
                    MaLoai = 2,
                    MaHang = 3,
                    SoLuongTon = 150
                },
                new SanPham
                {
                    MaSP = 24,
                    TenSP = "Puma Cilia Nữ",
                    Gia = 3500000,
                    GiaNhap = 2500000,
                    MoTa = "Giày Puma Cilia Mode Coquette – Ngọt Ngào, Trẻ Trung, Chuẩn Phong Cách\r\nPuma Cilia Mode Coquette là đôi sneaker mang đậm hơi thở thập niên 90 với thiết kế nữ tính, hiện đại và cực kỳ dễ thương",
                    HinhAnh = "/image/Puma/giay-puma-cilia-mode-coquett-nu.jpg",
                    MaLoai = 2,
                    MaHang = 3,
                    SoLuongTon = 100
                },
                new SanPham
                {
                    MaSP = 25,
                    TenSP = "Puma Electrify Nam",
                    Gia = 3600000,
                    GiaNhap = 2600000,
                    MoTa = "Giày Puma Electrify NITRO™ 4 – Năng Lượng Bùng Nổ, Êm Ái Mỗi Bước Chạy\r\nPuma Electrify NITRO™ 4 được thiết kế để mang đến trải nghiệm chạy bộ nhẹ nhàng, linh hoạt và đầy sức bật",
                    HinhAnh = "/image/Puma/giay-puma-electrify-nitro-4-nam.jpg",
                    MaLoai = 3,
                    MaHang = 3,
                    SoLuongTon = 50
                },
                new SanPham
                {
                    MaSP = 26,
                    TenSP = "Puma Fiexfocus Nam",
                    Gia = 3700000,
                    GiaNhap = 2700000,
                    MoTa = "Puma FlexFocus Lite Modern là mẫu giày nhanh và nhẹ nhất trong dòng PUMA Lite...",
                    HinhAnh = "/image/Puma/giay-puma-flexfocus-lite-modern-nam.jpg",
                    MaLoai = 3,
                    MaHang = 3,
                    SoLuongTon = 80
                },
                new SanPham
                {
                    MaSP = 27,
                    TenSP = "Puma Skye Clean Distressed Nữ",
                    Gia = 3800000,
                    GiaNhap = 2800000,
                    MoTa = "Giày Puma Skye Clean Distressed là sự kết hợp hoàn hảo giữa thiết kế cổ điển và hơi thở hiện đại...",
                    HinhAnh = "/image/Puma/giay-puma-skye-clean-distressed-nu.jpg",
                    MaLoai = 1,
                    MaHang = 3,
                    SoLuongTon = 20
                },
                new SanPham
                {
                    MaSP = 28,
                    TenSP = "Puma Slipstream Archive Nam",
                    Gia = 3900000,
                    GiaNhap = 2900000,
                    MoTa = "Giày Puma Slipstream Archive Remastered mẫu giày sneaker rất nổi tiếng của Puma...",
                    HinhAnh = "/image/Puma/giay-puma-slipstream-archie-remastered-nam.jpg",
                    MaLoai = 2,
                    MaHang = 3,
                    SoLuongTon = 15
                },
                new SanPham
                {
                    MaSP = 29,
                    TenSP = "Puma Slipstream Everywhere",
                    Gia = 4000000,
                    GiaNhap = 3000000,
                    MoTa = "Giày Puma Slipstream Everywhere mẫu giày sneaker rất nổi tiếng của Puma...",
                    HinhAnh = "/image/Puma/giay-puma-slipstream-everywhere-nam-nu.jpg",
                    MaLoai = 3,
                    MaHang = 3,
                    SoLuongTon = 200
                },
                new SanPham
                {
                    MaSP = 30,
                    TenSP = "Puma Softride Enzo Nữ",
                    Gia = 4100000,
                    GiaNhap = 3100000,
                    MoTa = "Giày Puma Softride Enzo NXT là sự kết hợp hoàn hảo giữa hiệu năng thể thao và phong cách thời trang hiện đại...",
                    HinhAnh = "/image/Puma/giay-puma-softride-enzo-nxt-nu.jpg",
                    MaLoai = 1,
                    MaHang = 3,
                    SoLuongTon = 75
                },

                // Mix
                new SanPham
                {
                    MaSP = 31,
                    TenSP = "Lacoste Evo Nữ ",
                    Gia = 4200000,
                    GiaNhap = 3200000,
                    MoTa = "Giày Lacoste L002 Evo là mẫu sneaker hiện đại...",
                    HinhAnh = "/image/TheThao/giay-lacoste-I002-evo-nu.jpg",
                    MaLoai = 1,
                    MaHang = 1,
                    SoLuongTon = 25
                },
                new SanPham
                {
                    MaSP = 32,
                    TenSP = "Lacoste Clip Leather Nam",
                    Gia = 4300000,
                    GiaNhap = 3300000,
                    MoTa = "Giày Lacoste T-Clip Velcro 224 là mẫu giày thời trang...",
                    HinhAnh = "/image/TheThao/giay-lacoste-t-clip-224-leather-nam.jpg",
                    MaLoai = 2,
                    MaHang = 2,
                    SoLuongTon = 12
                },
                new SanPham
                {
                    MaSP = 33,
                    TenSP = "Nike Air Jordan Nam ",
                    Gia = 4400000,
                    GiaNhap = 3400000,
                    MoTa = "Giày Nike Air Jordan 1 High OG – Biểu Tượng Vượt Thời Gian...",
                    HinhAnh = "/image/TheThao/giay-nike-air-jordan-1-high-og-nam.jpg",
                    MaLoai = 3,
                    MaHang = 3,
                    SoLuongTon = 350
                },
                new SanPham
                {
                    MaSP = 34,
                    TenSP = "Nike Air Max Nuaxis Nữ ",
                    Gia = 4500000,
                    GiaNhap = 3500000,
                    MoTa = "Giày Nike Air Max Nuaxis là đôi giày lý tưởng cho cuộc sống hàng ngày...",
                    HinhAnh = "/image/TheThao/giay-nike-air-max-nuaxis-nu.jpg",
                    MaLoai = 2,
                    MaHang = 1,
                    SoLuongTon = 55
                },
                new SanPham
                {
                    MaSP = 35,
                    TenSP = "Nike Court Legacy Nữ ",
                    Gia = 4600000,
                    GiaNhap = 3600000,
                    MoTa = "Nike Court Legacy Lift mang đến sự kết hợp hoàn hảo giữa vẻ đẹp cổ điển và phong cách hiện đại...",
                    HinhAnh = "/image/TheThao/giay-nike-court-legacy-lift-nu.jpg",
                    MaLoai = 3,
                    MaHang = 2,
                    SoLuongTon = 30
                },
                new SanPham
                {
                    MaSP = 36,
                    TenSP = "Nike Metcon Nam ",
                    Gia = 4700000,
                    GiaNhap = 3700000,
                    MoTa = "Giày Nike Metcon 10 là thế hệ mới nhất trong dòng giày training nổi tiếng của Nike...",
                    HinhAnh = "/image/TheThao/giay-nike-metcon-10-nam.jpg",
                    MaLoai = 1,
                    MaHang = 3,
                    SoLuongTon = 77
                },
                new SanPham
                {
                    MaSP = 37,
                    TenSP = "Nike Pegasus Nữ ",
                    Gia = 4800000,
                    GiaNhap = 3800000,
                    MoTa = "Giày Nike Pegasus 41: Đỉnh Cao Của Công Nghệ Và Hiệu Suất...",
                    HinhAnh = "/image/TheThao/giay-nike-pegasus-41-nu.jpg",
                    MaLoai = 3,
                    MaHang = 1,
                    SoLuongTon = 15
                },
                new SanPham
                {
                    MaSP = 38,
                    TenSP = "Nike Structure Nam",
                    Gia = 4900000,
                    GiaNhap = 3900000,
                    MoTa = "Nike Structure 26 – Giày thể thao công nghệ cao...",
                    HinhAnh = "/image/TheThao/giay-nike-structure-26-nam.jpg",
                    MaLoai = 1,
                    MaHang = 2,
                    SoLuongTon = 250
                },
                new SanPham
                {
                    MaSP = 39,
                    TenSP = "Puma Caven Mix Nam ",
                    Gia = 5000000,
                    GiaNhap = 4000000,
                    MoTa = "Giày Puma Caven Mix là sự kết hợp hoàn hảo...",
                    HinhAnh = "/image/TheThao/giay-puma-caven-mix-nam.jpg",
                    MaLoai = 2,
                    MaHang = 3,
                    SoLuongTon = 200
                },
                new SanPham
                {
                    MaSP = 40,
                    TenSP = "Puma Cilia Mode Coquett Nữ ",
                    Gia = 5100000,
                    GiaNhap = 4100000,
                    MoTa = "Giày Puma Cilia Mode Coquette – Ngọt Ngào, Trẻ Trung, Chuẩn Phong Cách...",
                    HinhAnh = "/image/TheThao/giay-puma-cilia-mode-coquett-nu.jpg",
                    MaLoai = 1,
                    MaHang = 1,
                    SoLuongTon = 1200
                }
            );

            // ============================
            // Seed Identity Role & User
            // ============================
            var adminRoleId = "11111111-1111-1111-1111-111111111111";
            var adminUserId = "22222222-2222-2222-2222-222222222222";
            var normalUserId = "33333333-3333-3333-3333-333333333333";

            var adminRole = new IdentityRole
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN"
            };
            modelBuilder.Entity<IdentityRole>().HasData(adminRole);

            var hasher = new PasswordHasher<IdentityUser>();
            var adminUser = new IdentityUser
            {
                Id = adminUserId,
                UserName = "admin@myshoes.vn",
                NormalizedUserName = "ADMIN@MYSHOES.VN",
                Email = "admin@myshoes.vn",
                NormalizedEmail = "ADMIN@MYSHOES.VN",
                EmailConfirmed = true,
                PhoneNumber = "0123456789",
                PasswordHash = hasher.HashPassword(null, "123456")
            };
            modelBuilder.Entity<IdentityUser>().HasData(adminUser);

            var normalUser = new IdentityUser
            {
                Id = normalUserId,
                UserName = "nhatminh",
                NormalizedUserName = "NHATMINH",
                Email = "nhatminh@gmail.com",
                NormalizedEmail = "NHATMINH@GMAIL.COM",
                EmailConfirmed = true,
                PhoneNumber = "0987654321",
                PasswordHash = hasher.HashPassword(null, "123456")
            };
            modelBuilder.Entity<IdentityUser>().HasData(normalUser);

            // Gán Role Admin cho AdminUser
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                UserId = adminUserId,
                RoleId = adminRoleId
            });

            // Seed ProductSizes
            var productSizes = new List<ProductSize>();
            int idCounter = 1;

            // Sản phẩm 1-20 có size 35-42
            for (int spId = 1; spId <= 20; spId++)
            {
                for (int size = 35; size <= 42; size++)
                {
                    productSizes.Add(new ProductSize
                    {
                        Id = idCounter++,
                        MaSP = spId,
                        Size = size.ToString(),
                        SoLuong = 25
                    });
                }
            }

            // Sản phẩm 21-40 có size 37-42
            for (int spId = 21; spId <= 40; spId++)
            {
                for (int size = 37; size <= 42; size++)
                {
                    productSizes.Add(new ProductSize
                    {
                        Id = idCounter++,
                        MaSP = spId,
                        Size = size.ToString(),
                        SoLuong = 20
                    });
                }
            }
            modelBuilder.Entity<ProductSize>().HasData(productSizes);

            // ============================
            // Seed Đơn Hàng
            // ============================
            modelBuilder.Entity<DonHang>().HasData(
                new DonHang
                {
                    MaDonHang = 1,
                    NgayDat = new DateTime(2025, 11, 21),
                    TongTien = 7500000,
                    TrangThai = "Hoàn thành",
                    UserId = normalUserId
                }
            );

            // ============================
            // Seed Chi Tiết Đơn Hàng
            // ============================
            modelBuilder.Entity<ChiTietDonHang>().HasData(
                new ChiTietDonHang { MaCTDH = 1, MaDonHang = 1, MaSP = 1, SoLuong = 1, DonGia = 3500000 },
                new ChiTietDonHang { MaCTDH = 2, MaDonHang = 1, MaSP = 2, SoLuong = 1, DonGia = 4000000 }
            );
        }
    }
}