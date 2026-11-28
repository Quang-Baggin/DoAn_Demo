namespace QuanLyThuVien.Forms;

// FORM 1 - Form chính (MDI Parent) - Bài 4
public class FormMain : Form
{
    private readonly MenuStrip menu = new MenuStrip();
    private readonly ToolStrip toolStrip = new ToolStrip();
    private readonly StatusStrip statusStrip = new StatusStrip();
    private readonly ToolStripStatusLabel tsslTenThuVien = new ToolStripStatusLabel("Thư viện Sách - Đồ án Lập trình Windows");
    private readonly ToolStripStatusLabel tsslThoiGian = new ToolStripStatusLabel();
    private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

    public FormMain()
    {
        Text = "QUẢN LÝ THƯ VIỆN";
        Width = 1100;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;
        IsMdiContainer = true;          // biến Form này thành MDI Parent
        Font = new Font("Segoe UI", 10F);

        // ----- MenuStrip -----
        var mnuQuanLy = new ToolStripMenuItem("Quản lý");
        var mnuSach = new ToolStripMenuItem("Sách", null, (s, e) => MoFormCon<FormSach>()) { ShortcutKeys = Keys.Control | Keys.B };
        var mnuTheLoai = new ToolStripMenuItem("Thể loại", null, (s, e) => MoFormCon<FormTheLoai>()) { ShortcutKeys = Keys.Control | Keys.T };
        mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuSach, mnuTheLoai });

        var mnuCuaSo = new ToolStripMenuItem("Cửa sổ");
        mnuCuaSo.DropDownItems.Add(new ToolStripMenuItem("Xếp chồng", null, (s, e) => LayoutMdi(MdiLayout.Cascade)));
        mnuCuaSo.DropDownItems.Add(new ToolStripMenuItem("Chia dọc", null, (s, e) => LayoutMdi(MdiLayout.TileVertical)));
        mnuCuaSo.DropDownItems.Add(new ToolStripMenuItem("Chia ngang", null, (s, e) => LayoutMdi(MdiLayout.TileHorizontal)));
        mnuCuaSo.DropDownItems.Add(new ToolStripSeparator());

        var mnuHeThong = new ToolStripMenuItem("Hệ thống");
        mnuHeThong.DropDownItems.Add(new ToolStripMenuItem("Thoát", null, (s, e) => Close()) { ShortcutKeys = Keys.Alt | Keys.F4 });

        menu.Items.AddRange(new ToolStripItem[] { mnuQuanLy, mnuCuaSo, mnuHeThong });
        menu.MdiWindowListItem = mnuCuaSo;   // menu "Cửa sổ" tự liệt kê các Form con đang mở
        MainMenuStrip = menu;

        // ----- ToolStrip (gọi lại cùng method với menu) -----
        toolStrip.Items.Add(new ToolStripButton("📚 Sách", null, (s, e) => MoFormCon<FormSach>()) { DisplayStyle = ToolStripItemDisplayStyle.Text });
        toolStrip.Items.Add(new ToolStripButton("🏷 Thể loại", null, (s, e) => MoFormCon<FormTheLoai>()) { DisplayStyle = ToolStripItemDisplayStyle.Text });

        // ----- StatusStrip -----
        tsslThoiGian.Alignment = ToolStripItemAlignment.Right;
        statusStrip.Items.AddRange(new ToolStripItem[] { tsslTenThuVien, new ToolStripStatusLabel { Spring = true }, tsslThoiGian });

        // Thứ tự Add: status -> toolStrip -> menu (menu nằm trên cùng)
        Controls.Add(statusStrip);
        Controls.Add(toolStrip);
        Controls.Add(menu);

        // ----- Đồng hồ thời gian thực -----
        timer.Interval = 1000;
        timer.Tick += (s, e) => tsslThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        timer.Start();
        tsslThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        FormClosing += FormMain_FormClosing;
        Load += (s, e) => MoFormCon<FormSach>();   // mở sẵn form Sách khi khởi động
    }

    // Mở Form con, không mở trùng nếu đã có (kiểm tra MdiChildren)
    private void MoFormCon<T>() where T : Form, new()
    {
        foreach (Form f in MdiChildren)
        {
            if (f is T)
            {
                f.Activate();
                return;
            }
        }

        var formMoi = new T();
        formMoi.MdiParent = this;
        formMoi.Show();     // MDI Child chỉ dùng Show(), không dùng ShowDialog()
    }

    private void FormMain_FormClosing(object? sender, FormClosingEventArgs e)
    {
        DialogResult kq = MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận thoát",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (kq == DialogResult.No) e.Cancel = true;
    }
}
