using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Data;

public class AppDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // >>> SỬA CHUỖI KẾT NỐI NÀY CHO ĐÚNG MÁY CỦA BẠN <<<
        // - SQL Server cài mặc định:      Server=.;
        // - SQL Server Express:           Server=.\\SQLEXPRESS;
        // - LocalDB (đi kèm Visual Studio): Server=(localdb)\\MSSQLLocalDB;
        optionsBuilder.UseSqlServer(
            "Server=.;" +
            "Database=QuanLyThuVien;" +
            "Trusted_Connection=True;TrustServerCertificate=True;");
    }
}
