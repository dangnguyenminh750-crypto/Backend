
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _87243020288_NguyenMinhDang.Models;

namespace _87243020288_NguyenMinhDang.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }

    // Bảng hóa đơn
    public DbSet<HoaDon> HoaDons { get; set; }

    // Bảng chi tiết hóa đơn
    public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    public DbSet<ShippingDetail> ShippingDetails { get; set; }
}
