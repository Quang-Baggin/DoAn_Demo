namespace QuanLyThuVien.Models;

// Entity "Thể loại" - phía "1" trong quan hệ 1-n (Bài 6)
public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }

    // Navigation Property: một thể loại có nhiều sách
    public List<Book> Books { get; set; } = new List<Book>();

    public override string ToString() => Name;
}
