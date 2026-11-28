namespace QuanLyThuVien.Models;

// Dòng hiển thị trên DataGridView của FormSach (có thêm tên thể loại)
public class BookRow
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Year { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public string CategoryName { get; set; } = "";
}

// Dòng hiển thị trên DataGridView của FormTheLoai
public class CategoryRow
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int BookCount { get; set; }
}
