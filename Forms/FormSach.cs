using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Forms;

// FORM 2 - Danh sách sách (MDI Child): xem, tìm kiếm, lọc, thêm, sửa, xóa, thống kê
public class FormSach : Form
{
    private readonly TextBox txtTim = new TextBox { PlaceholderText = "Nhập tên sách hoặc tác giả...", Width = 280 };
    private readonly ComboBox cboLoc = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly Button btnTim = new Button { Text = "Tìm / Lọc", AutoSize = true };
    private readonly DataGridView dgv = new DataGridView();
    private readonly BindingSource bindingSource = new BindingSource();
    private readonly Label lblThongKe = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

    public FormSach()
    {
        Text = "Quản lý sách";
        Width = 950;
        Height = 560;
        Font = new Font("Segoe UI", 10F);

        BuildUI();

        Load += async (s, e) =>
        {
            await TaiTheLoaiAsync();
            await TaiSachAsync();
        };

        // Khi quay lại form này (ví dụ vừa sửa thể loại ở form khác) thì tải lại
        Activated += async (s, e) =>
        {
            await TaiTheLoaiAsync();
            await TaiSachAsync();
        };
    }

    private void BuildUI()
    {
        // --- Thanh tìm kiếm phía trên ---
        var pnlTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10, 10, 10, 0) };
        pnlTop.Controls.Add(new Label { Text = "Tìm:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) });
        pnlTop.Controls.Add(txtTim);
        pnlTop.Controls.Add(new Label { Text = "Thể loại:", AutoSize = true, Margin = new Padding(10, 6, 0, 0) });
        pnlTop.Controls.Add(cboLoc);
        pnlTop.Controls.Add(btnTim);

        // --- Nút chức năng phía dưới ---
        var pnlBottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 90, Padding = new Padding(10) };
        var btnThem = new Button { Text = "➕ Thêm", AutoSize = true };
        var btnSua = new Button { Text = "✏ Sửa", AutoSize = true };
        var btnXoa = new Button { Text = "🗑 Xóa", AutoSize = true };
        var btnThongKe = new Button { Text = "📊 Thống kê theo thể loại", AutoSize = true };
        pnlBottom.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnThongKe });
        pnlBottom.Controls.Add(lblThongKe);
        lblThongKe.Margin = new Padding(20, 8, 0, 0);

        // --- DataGridView ---
        dgv.Dock = DockStyle.Fill;
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.AutoGenerateColumns = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã", DataPropertyName = "Id", FillWeight = 40 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên sách", DataPropertyName = "Title", FillWeight = 160 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tác giả", DataPropertyName = "Author", FillWeight = 100 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Năm XB", DataPropertyName = "Year", FillWeight = 50 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thể loại", DataPropertyName = "CategoryName", FillWeight = 90 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Giá (VNĐ)",
            DataPropertyName = "Price",
            FillWeight = 70,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số lượng", DataPropertyName = "Quantity", FillWeight = 55 });
        dgv.DataSource = bindingSource;

        // Thứ tự Add: Fill trước, Top/Bottom sau
        Controls.Add(dgv);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);

        // --- Sự kiện ---
        btnTim.Click += async (s, e) => await TaiSachAsync();
        txtTim.KeyDown += async (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await TaiSachAsync();
            }
        };
        btnThem.Click += BtnThem_Click;
        btnSua.Click += BtnSua_Click;
        btnXoa.Click += BtnXoa_Click;
        btnThongKe.Click += BtnThongKe_Click;
        dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnSua_Click(s, EventArgs.Empty); };
    }

    // ===== READ: tải danh sách thể loại cho ComboBox lọc =====
    private async Task TaiTheLoaiAsync()
    {
        try
        {
            int dangChon = cboLoc.SelectedValue is int v ? v : 0;

            using var context = new AppDbContext();
            var ds = await context.Categories.OrderBy(c => c.Name).ToListAsync();
            ds.Insert(0, new Category { Id = 0, Name = "-- Tất cả --" });

            cboLoc.DisplayMember = "Name";
            cboLoc.ValueMember = "Id";
            cboLoc.DataSource = ds;
            cboLoc.SelectedValue = dangChon;
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    // ===== READ: tải sách (LINQ to Entities: Where + Select + OrderBy) =====
    private async Task TaiSachAsync()
    {
        try
        {
            string tuKhoa = txtTim.Text.Trim();
            int maLoai = cboLoc.SelectedValue is int v ? v : 0;

            using var context = new AppDbContext();
            IQueryable<Book> query = context.Books;

            if (tuKhoa != "")
                query = query.Where(b => b.Title.Contains(tuKhoa) || b.Author.Contains(tuKhoa));
            if (maLoai > 0)
                query = query.Where(b => b.CategoryId == maLoai);

            List<BookRow> ds = await query
                .OrderBy(b => b.Title)
                .Select(b => new BookRow
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Year = b.Year,
                    Price = b.Price,
                    Quantity = b.Quantity,
                    CategoryName = b.Category != null ? b.Category.Name : "(Chưa phân loại)"
                })
                .ToListAsync();

            bindingSource.DataSource = ds;

            int tongCuon = ds.Sum(b => b.Quantity);
            int sapHet = ds.Count(b => b.Quantity < 5);
            lblThongKe.Text = $"Tổng: {ds.Count} đầu sách | {tongCuon} cuốn | Sắp hết (<5): {sapHet}";
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    // ===== CREATE =====
    private async void BtnThem_Click(object? sender, EventArgs e)
    {
        using var form = new FormChiTietSach();
        if (form.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var context = new AppDbContext();
            context.Books.Add(form.KetQua!);
            await context.SaveChangesAsync();
            await TaiSachAsync();
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    // ===== UPDATE =====
    private async void BtnSua_Click(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not BookRow dong)
        {
            MessageBox.Show("Vui lòng chọn một cuốn sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Book? sach;
            using (var context = new AppDbContext())
            {
                sach = await context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == dong.Id);
            }
            if (sach == null) return;

            // Truyền dữ liệu sang Form con qua constructor (Bài 4)
            using var form = new FormChiTietSach(sach);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            Book moi = form.KetQua!;
            using var context2 = new AppDbContext();
            Book? capNhat = await context2.Books.FindAsync(dong.Id);
            if (capNhat == null) return;

            capNhat.Title = moi.Title;
            capNhat.Author = moi.Author;
            capNhat.Year = moi.Year;
            capNhat.Price = moi.Price;
            capNhat.Quantity = moi.Quantity;
            capNhat.CategoryId = moi.CategoryId;
            await context2.SaveChangesAsync();
            await TaiSachAsync();
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    // ===== DELETE =====
    private async void BtnXoa_Click(object? sender, EventArgs e)
    {
        if (bindingSource.Current is not BookRow dong)
        {
            MessageBox.Show("Vui lòng chọn một cuốn sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult kq = MessageBox.Show($"Bạn có chắc muốn xóa sách \"{dong.Title}\"?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (kq != DialogResult.Yes) return;

        try
        {
            using var context = new AppDbContext();
            Book? sach = await context.Books.FindAsync(dong.Id);
            if (sach != null)
            {
                context.Books.Remove(sach);
                await context.SaveChangesAsync();
            }
            await TaiSachAsync();
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    // ===== GroupBy: thống kê số đầu sách / số cuốn theo thể loại (Bài 6) =====
    private async void BtnThongKe_Click(object? sender, EventArgs e)
    {
        try
        {
            using var context = new AppDbContext();
            var thongKe = await context.Books
                .GroupBy(b => b.Category != null ? b.Category.Name : "(Chưa phân loại)")
                .Select(g => new
                {
                    TenLoai = g.Key,
                    SoDauSach = g.Count(),
                    TongSoCuon = g.Sum(b => b.Quantity)
                })
                .OrderByDescending(x => x.SoDauSach)
                .ToListAsync();

            string noiDung = string.Join("\n", thongKe.Select(x => $"• {x.TenLoai}: {x.SoDauSach} đầu sách ({x.TongSoCuon} cuốn)"));
            MessageBox.Show(noiDung == "" ? "Chưa có dữ liệu." : noiDung, "Thống kê theo thể loại",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            HienLoi(ex);
        }
    }

    private static void HienLoi(Exception ex)
    {
        MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
