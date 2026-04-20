using laptoponline.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SanPham> SanPhams { get; set; }
    public DbSet<TaiKhoan> TaiKhoans { get; set; }
    public DbSet<KhachHang> KhachHangs { get; set; }
    public DbSet<NhanVien> NhanViens { get; set; }
    public DbSet<DonHang> DonHangs { get; set; }
    public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
    public DbSet<GioHang> GioHangs { get; set; }
    public DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; }

    public DbSet<SanPhamAnh> SanPhamAnhs { get; set; }

    // 👉 THÊM MỚI (QUAN TRỌNG)
    public DbSet<ThanhToan> ThanhToans { get; set; }
    public DbSet<HoaDon> HoaDons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SanPham>().ToTable("SanPham").HasKey(x => x.MaSP);
        modelBuilder.Entity<TaiKhoan>().ToTable("TaiKhoan").HasKey(x => x.MaTaiKhoan);
        modelBuilder.Entity<KhachHang>().ToTable("KhachHang").HasKey(x => x.MaKH);
        modelBuilder.Entity<NhanVien>().ToTable("NhanVien").HasKey(x => x.MaNV);
        modelBuilder.Entity<DonHang>().ToTable("DonHang").HasKey(x => x.MaDon);

        modelBuilder.Entity<ChiTietDonHang>()
            .ToTable("ChiTietDonHang")
            .HasKey(x => new { x.MaDon, x.MaSP });

        modelBuilder.Entity<ChiTietGioHang>()
            .ToTable("ChiTietGioHang")
            .HasKey(x => new { x.MaGioHang, x.MaSP });
        modelBuilder.Entity<SanPhamAnh>()
            .ToTable("SanPhamAnh")
            .HasKey(x => x.MaAnh);

        modelBuilder.Entity<SanPhamAnh>()
            .HasOne(x => x.SanPham)
            .WithMany(x => x.AnhSanPhams)
            .HasForeignKey(x => x.MaSP);
        // 👉 THÊM NẾU CẦN CHẶT CHẼ
        modelBuilder.Entity<ThanhToan>()
            .ToTable("ThanhToan")
            .HasKey(x => x.MaThanhToan);

        modelBuilder.Entity<HoaDon>()
            .ToTable("HoaDon")
            .HasKey(x => x.MaHoaDon);
    }
}