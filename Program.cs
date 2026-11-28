using QuanLyThuVien.Data;
using QuanLyThuVien.Forms;

namespace QuanLyThuVien;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            // Tạo database + dữ liệu mẫu trước khi mở giao diện
            DbSeeder.InitAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không kết nối được SQL Server.\nHãy kiểm tra chuỗi kết nối trong Data/AppDbContext.cs\n\nChi tiết: " + ex.Message,
                "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new FormMain());
    }
}
