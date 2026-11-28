using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Data;

// Tạo database (nếu chưa có) và thêm dữ liệu mẫu lần đầu chạy
public static class DbSeeder
{
    public static async Task InitAsync()
    {
        using var context = new AppDbContext();

        // Tự tạo database + bảng từ Entity (thay cho Add-Migration / Update-Database cho gọn)
        await context.Database.EnsureCreatedAsync();

        if (await context.Categories.AnyAsync()) return;

        var vanHoc = new Category { Name = "Văn học" };
        var khoaHoc = new Category { Name = "Khoa học" };
        var cntt = new Category { Name = "Công nghệ thông tin" };
        var thieuNhi = new Category { Name = "Thiếu nhi" };

        context.Categories.AddRange(vanHoc, khoaHoc, cntt, thieuNhi);

        context.Books.AddRange(
            new Book { Title = "Dế Mèn phiêu lưu ký", Author = "Tô Hoài", Year = 1941, Price = 45000, Quantity = 12, Category = thieuNhi },
            new Book { Title = "Tắt đèn", Author = "Ngô Tất Tố", Year = 1939, Price = 38000, Quantity = 8, Category = vanHoc },
            new Book { Title = "Số đỏ", Author = "Vũ Trọng Phụng", Year = 1936, Price = 52000, Quantity = 3, Category = vanHoc },
            new Book { Title = "Lược sử thời gian", Author = "Stephen Hawking", Year = 1988, Price = 120000, Quantity = 6, Category = khoaHoc },
            new Book { Title = "Lập trình C# căn bản", Author = "Nguyễn Văn A", Year = 2022, Price = 150000, Quantity = 20, Category = cntt },
            new Book { Title = "Entity Framework Core", Author = "Trần Thị B", Year = 2024, Price = 180000, Quantity = 4, Category = cntt },
            new Book { Title = "Truyện cổ Grimm", Author = "Anh em nhà Grimm", Year = 1812, Price = 60000, Quantity = 15, Category = thieuNhi },
            new Book { Title = "Sách chưa phân loại mẫu", Author = "Khuyết danh", Year = 2000, Price = 30000, Quantity = 2 }
        );

        await context.SaveChangesAsync();
    }
}
