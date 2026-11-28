using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Forms;

// FORM 4 - Quản lý thể loại (MDI Child): CRUD + Transaction khi xóa
public class FormTheLoai : Form
{
    private readonly DataGridView dgv = new DataGridView();
    private readonly BindingSource bindingSource = new BindingSource();
    private readonly TextBox txtTen = new TextBox { Width = 260 };
    private readonly ErrorProvider errorProvider = new ErrorProvider();
    private readonly Label lblTrangThai = new Label { AutoSize = true, Margin = new Padding(15, 8, 0, 0) };

    public FormTheLoai()
    {
        Text = "Quản lý thể loại";
        Width = 600;
        Height = 480;
        Font = new Font("Segoe UI", 10F);

        BuildUI();
        Load += async (s, e) => await TaiDanhSachAsync();
    }

    private void BuildUI()
    {
        // --- Khu vực nhập liệu + nút ---
        var pnlTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(10) };
        pnlTop.Controls.Add(new Label { Text = "Tên thể loại:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) });
        pnlTop.Controls.Add(txtTen);

        var btnThem = new Button { Text = "➕ Thêm", AutoSize = true };
        var btnSua = new Button { Text = "✏ Sửa", AutoSize = true };
        var btnXoa = new Button { Text = "🗑 Xóa", AutoSize = true };
        pnlTop.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa });
        pnlTop.Controls.Add(lblTrangThai);

        // --- DataGridView ---
        dgv.Dock = DockStyle.Fill;
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.AutoGenerateColumns = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã", DataPropertyName = "Id", FillWeight = 30 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên thể loại", DataPropertyName = "Name", FillWeight = 120 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số đầu sách", DataPropertyName = "BookCount", FillWeight = 50 });
        dgv.DataSource = bindingSource;

        Controls.Add(dgv);
        Controls.Add(pnlTop);

        // --- Sự kiện ---
        txtTen.Validating += TxtTen_Validating;
        bindingSource.CurrentChanged += (s, e) =>
        {
            if (bindingSource.Current is CategoryRow dong) txtTen.Text = dong.Name;
        };
        btnThem.Click += BtnThem_Click;
        btnSua.Click += BtnSua_Click;
        btnXoa.Click += BtnXoa_Click;
    }

    private void TxtTen_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTen.Text))
        {
            errorProvider.SetError(txtTen, "Tên thể loại không được để trống!");
            e.Cancel = true;
        }
        else errorProvider.SetError(txtTen, "");
    }

    // ===== READ =====
    private async Task TaiDanhSachAsync()
    {
        try
        {
            using var context = new AppDbContext();
            List<CategoryRow> ds = await context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryRow { Id = c.Id, Name = c.Name, BookCount = c.Books.Count })
                .ToListAsync();
            bindingSource.DataSource = ds;
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    // ===== CREATE =====
    private async void BtnThem_Click(object? sender, EventArgs e)
    {
        if (!ValidateChildren()) return;
        string ten = txtTen.Text.Trim();

        try
        {
            using var context = new AppDbContext();
            if (await context.Categories.AnyAsync(c => c.Name == ten))
            {
                errorProvider.SetError(txtTen, "Thể loại này đã tồn tại!");
                return;
            }

            context.Categories.Add(new Category { Name = ten });
            await context.SaveChangesAsync();

            ThongBao($"Đã thêm thể loại \"{ten}\".");
            txtTen.Clear();
            await TaiDanhSachAsync();
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    // ===== UPDATE =====
    private async void BtnSua_Click(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not CategoryRow dong)
        {
            MessageBox.Show("Vui lòng chọn một thể loại để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!ValidateChildren()) return;
        string tenMoi = txtTen.Text.Trim();

        try
        {
            using var context = new AppDbContext();
            Category? loai = await context.Categories.FindAsync(dong.Id);
            if (loai == null) return;

            loai.Name = tenMoi;
            await context.SaveChangesAsync();

            ThongBao("Đã cập nhật thể loại.");
            await TaiDanhSachAsync();
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    // ===== DELETE bằng Transaction (Bài 6.3) =====
    // Bước 1: đưa các sách của thể loại về "chưa phân loại"; Bước 2: xóa thể loại.
    // Hai bước phải cùng thành công hoặc cùng thất bại.
    private async void BtnXoa_Click(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not CategoryRow dong)
        {
            MessageBox.Show("Vui lòng chọn một thể loại để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string canhBao = dong.BookCount > 0
            ? $"Thể loại \"{dong.Name}\" đang có {dong.BookCount} đầu sách.\nCác sách này sẽ chuyển về \"Chưa phân loại\". Tiếp tục xóa?"
            : $"Bạn có chắc muốn xóa thể loại \"{dong.Name}\"?";

        if (MessageBox.Show(canhBao, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var context = new AppDbContext();
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                List<Book> dsSach = await context.Books.Where(b => b.CategoryId == dong.Id).ToListAsync();
                foreach (Book sach in dsSach)
                {
                    sach.CategoryId = null;
                }
                await context.SaveChangesAsync();

                Category? loai = await context.Categories.FindAsync(dong.Id);
                if (loai != null) context.Categories.Remove(loai);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();       // cả hai bước cùng được xác nhận
            }
            catch
            {
                await transaction.RollbackAsync();     // có lỗi: hủy toàn bộ
                throw;
            }

            ThongBao("Đã xóa thể loại.");
            txtTen.Clear();
            await TaiDanhSachAsync();
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    private void ThongBao(string noiDung)
    {
        lblTrangThai.ForeColor = Color.DarkGreen;
        lblTrangThai.Text = noiDung;
    }

    private static void HienLoi(Exception ex)
    {
        MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
