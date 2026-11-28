namespace QuanLyThuVien.Models;

// Entity "Sách" - phía "n" trong quan hệ 1-n (Bài 5, 6)
public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public int Year { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    // Khóa ngoại (cho phép null = sách chưa phân loại)
    public int? CategoryId { get; set; }
    // Navigation Property
    public Category? Category { get; set; }
}
