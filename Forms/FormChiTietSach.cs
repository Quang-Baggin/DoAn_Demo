using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Forms;

// FORM 3 - Hộp thoại thêm / sửa sách (mở bằng ShowDialog) - Bài 4, Bài 6
public class FormChiTietSach : Form
{
    private readonly TextBox txtTieuDe = new TextBox { Dock = DockStyle.Fill };
    private readonly TextBox txtTacGia = new TextBox { Dock = DockStyle.Fill };
    private readonly NumericUpDown numNam = new NumericUpDown { Dock = DockStyle.Left, Width = 120, Minimum = 1000, Maximum = DateTime.Now.Year, Value = DateTime.Now.Year };
    private readonly TextBox txtGia = new TextBox { Dock = DockStyle.Fill };
    private readonly NumericUpDown numSoLuong = new NumericUpDown { Dock = DockStyle.Left, Width = 120, Minimum = 0, Maximum = 100000 };
    private readonly ComboBox cboTheLoai = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ErrorProvider errorProvider = new ErrorProvider();
    private readonly Button btnLuu = new Button { Text = "Lưu", Width = 90, Height = 32 };
    private readonly Button btnHuy = new Button { Text = "Hủy", Width = 90, Height = 32, DialogResult = DialogResult.Cancel, CausesValidation = false };

    private readonly Book? _sachDangSua;

    // Kết quả trả về cho Form gọi (đọc sau khi ShowDialog() kết thúc)
    public Book? KetQua { get; private set; }

    // Không truyền gì = chế độ THÊM; truyền Book = chế độ SỬA
    public FormChiTietSach(Book? sach = null)
    {
        _sachDangSua = sach;

        Text = sach == null ? "Thêm sách mới" : "Sửa thông tin sách";
        Font = new Font("Segoe UI", 10F);
        Width = 480;
        Height = 380;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoValidate = AutoValidate.EnableAllowFocusChange;   // lỗi ở 1 ô không chặn nút Hủy
        AcceptButton = btnLuu;
        CancelButton = btnHuy;

        BuildUI();

        Load += FormChiTietSach_Load;
        btnLuu.Click += BtnLuu_Click;
        txtTieuDe.Validating += TxtTieuDe_Validating;
        txtTacGia.Validating += TxtTacGia_Validating;
        txtGia.Validating += TxtGia_Validating;
    }

    private void BuildUI()
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 7,
            Padding = new Padding(15)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void ThemDong(string nhan, Control c)
        {
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            int dong = table.RowStyles.Count - 1;
            table.Controls.Add(new Label { Text = nhan, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 0, 0) }, 0, dong);
            table.Controls.Add(c, 1, dong);
        }

        ThemDong("Tên sách:", txtTieuDe);
        ThemDong("Tác giả:", txtTacGia);
        ThemDong("Năm XB:", numNam);
        ThemDong("Giá (VNĐ):", txtGia);
        ThemDong("Số lượng:", numSoLuong);
        ThemDong("Thể loại:", cboTheLoai);

        var pnlNut = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        pnlNut.Controls.Add(btnHuy);
        pnlNut.Controls.Add(btnLuu);
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        table.Controls.Add(pnlNut, 1, 6);

        Controls.Add(table);
    }

    private async void FormChiTietSach_Load(object? sender, EventArgs e)
    {
        try
        {
            using var context = new AppDbContext();
            var ds = await context.Categories.OrderBy(c => c.Name).ToListAsync();
            ds.Insert(0, new Category { Id = 0, Name = "(Chưa phân loại)" });

            cboTheLoai.DisplayMember = "Name";
            cboTheLoai.ValueMember = "Id";
            cboTheLoai.DataSource = ds;

            // Chế độ sửa: điền sẵn dữ liệu vào các ô
            if (_sachDangSua != null)
            {
                txtTieuDe.Text = _sachDangSua.Title;
                txtTacGia.Text = _sachDangSua.Author;
                numNam.Value = Math.Clamp(_sachDangSua.Year, (int)numNam.Minimum, (int)numNam.Maximum);
                txtGia.Text = _sachDangSua.Price.ToString();
                numSoLuong.Value = Math.Clamp(_sachDangSua.Quantity, 0, (int)numSoLuong.Maximum);
                cboTheLoai.SelectedValue = _sachDangSua.CategoryId ?? 0;
            }
            else
            {
                txtGia.Text = "0";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ===== Validate từng ô (ErrorProvider + Validating - Bài 6) =====
    private void TxtTieuDe_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTieuDe.Text))
        {
            errorProvider.SetError(txtTieuDe, "Tên sách không được để trống!");
            e.Cancel = true;
        }
        else errorProvider.SetError(txtTieuDe, "");
    }

    private void TxtTacGia_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTacGia.Text))
        {
            errorProvider.SetError(txtTacGia, "Tác giả không được để trống!");
            e.Cancel = true;
        }
        else errorProvider.SetError(txtTacGia, "");
    }

    private void TxtGia_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (!double.TryParse(txtGia.Text, out double gia) || gia <= 0)
        {
            errorProvider.SetError(txtGia, "Giá phải là số lớn hơn 0!");
            e.Cancel = true;
        }
        else errorProvider.SetError(txtGia, "");
    }

    private void BtnLuu_Click(object? sender, EventArgs e)
    {
        // Chốt chặn cuối: validate toàn bộ Form
        if (!ValidateChildren())
        {
            MessageBox.Show("Vui lòng kiểm tra lại thông tin đã nhập!", "Dữ liệu chưa hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int maLoai = cboTheLoai.SelectedValue is int v ? v : 0;

        KetQua = new Book
        {
            Id = _sachDangSua?.Id ?? 0,
            Title = txtTieuDe.Text.Trim(),
            Author = txtTacGia.Text.Trim(),
            Year = (int)numNam.Value,
            Price = double.Parse(txtGia.Text),
            Quantity = (int)numSoLuong.Value,
            CategoryId = maLoai == 0 ? null : maLoai
        };

        DialogResult = DialogResult.OK;   // tự đóng Form và báo kết quả OK cho Form gọi
    }
}
