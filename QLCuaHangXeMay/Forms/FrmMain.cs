using QLCuaHangXeMay.Controls;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Forms;

public class FrmMain : Form
{
    private readonly Panel _pnlSidebar = new();
    private readonly Panel _pnlHeader = new();
    private readonly Panel _pnlContent = new();
    private readonly Label _lblPageTitle = new();
    private readonly Label _lblUser = new();
    private readonly Dictionary<string, Button> _navButtons = new();
    private string _currentModule = string.Empty;

    public bool IsLogoutRequested { get; private set; }

    public FrmMain()
    {
        InitializeUi();
        NavigateTo("dashboard");
    }

    private void InitializeUi()
    {
        Text = "Quản Lý Cửa Hàng Xe Máy — Công Nghệ XML";
        Size = new Size(1280, 780);
        MinimumSize = new Size(1060, 660);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        // Sidebar
        _pnlSidebar.Dock = DockStyle.Left;
        _pnlSidebar.Width = 252;
        _pnlSidebar.BackColor = UiHelper.SidebarBg;

        var pnlBrand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 78,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(18, 12, 12, 10)
        };
        pnlBrand.Controls.Add(new Label
        {
            Text = "XE MÁY ĐÀ NẴNG",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 30,
            TextAlign = ContentAlignment.MiddleLeft
        });
        pnlBrand.Controls.Add(new Label
        {
            Text = "XML Management System",
            ForeColor = Color.FromArgb(96, 165, 250),
            Font = new Font("Segoe UI", 8.5f),
            Dock = DockStyle.Bottom,
            Height = 22,
            TextAlign = ContentAlignment.MiddleLeft
        });

        var pnlMenu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(10, 14, 10, 10),
            AutoScroll = true
        };

        AddNavButton(pnlMenu, "dashboard", "Tổng quan (Dashboard)");
        AddNavButton(pnlMenu, "xemay", "Quản lý Xe máy");
        AddNavButton(pnlMenu, "hoadon", "Quản lý Hóa đơn");
        AddNavButton(pnlMenu, "khachhang", "Quản lý Khách hàng");
        AddNavButton(pnlMenu, "thongke", "Thống kê");
        if (AppSession.IsAdmin)
        {
            AddNavButton(pnlMenu, "nhanvien", "Quản lý Nhân viên");
            AddNavButton(pnlMenu, "taikhoan", "Quản lý Tài khoản");
        }
        AddNavButton(pnlMenu, "xmltools", "Tra cứu XSLT / XSD / DB");

        var pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 110,
            Padding = new Padding(12),
            BackColor = Color.FromArgb(15, 23, 42)
        };
        var btnLogout = UiHelper.CreateButton("Đăng xuất", UiHelper.Danger, 180, 38);
        btnLogout.AutoSize = false;
        btnLogout.Dock = DockStyle.Bottom;
        btnLogout.Margin = Padding.Empty;
        btnLogout.Click += (_, _) =>
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AppSession.SignOut();
                IsLogoutRequested = true;
                Close();
            }
        };
        pnlBottom.Controls.Add(btnLogout);

        var btnChangePassword = UiHelper.CreateButton("Đổi mật khẩu", UiHelper.SidebarHover, 180, 38);
        btnChangePassword.AutoSize = false;
        btnChangePassword.Dock = DockStyle.Top;
        btnChangePassword.Margin = Padding.Empty;
        btnChangePassword.Click += (_, _) => ShowChangePassword();
        pnlBottom.Controls.Add(btnChangePassword);

        _pnlSidebar.Controls.Add(pnlMenu);
        _pnlSidebar.Controls.Add(pnlBrand);
        _pnlSidebar.Controls.Add(pnlBottom);

        // Header
        _pnlHeader.Dock = DockStyle.Top;
        _pnlHeader.Height = 62;
        _pnlHeader.BackColor = Color.White;
        _pnlHeader.Padding = new Padding(20, 0, 20, 0);
        _pnlHeader.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.BorderColor);
            e.Graphics.DrawLine(pen, 0, _pnlHeader.Height - 1, _pnlHeader.Width, _pnlHeader.Height - 1);
        };

        var headerGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _lblPageTitle.Font = UiHelper.FontHeading;
        _lblPageTitle.ForeColor = UiHelper.TextDark;
        _lblPageTitle.Dock = DockStyle.Fill;
        _lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
        _lblPageTitle.AutoEllipsis = true;
        _lblPageTitle.UseMnemonic = false;
        headerGrid.Controls.Add(_lblPageTitle, 0, 0);

        _lblUser.Text = $"{AppSession.DisplayName}  |  {AppSession.RoleLabel}";
        _lblUser.Font = UiHelper.FontBold;
        _lblUser.ForeColor = UiHelper.Primary;
        _lblUser.AutoSize = true;
        _lblUser.Dock = DockStyle.Fill;
        _lblUser.TextAlign = ContentAlignment.MiddleRight;
        _lblUser.Padding = new Padding(12, 0, 0, 0);
        headerGrid.Controls.Add(_lblUser, 1, 0);
        _pnlHeader.Controls.Add(headerGrid);

        // Content container
        _pnlContent.Dock = DockStyle.Fill;
        _pnlContent.BackColor = UiHelper.PageBg;
        _pnlContent.Padding = new Padding(18);

        Controls.Add(_pnlContent);
        Controls.Add(_pnlHeader);
        Controls.Add(_pnlSidebar);
    }

    private void AddNavButton(FlowLayoutPanel container, string key, string label)
    {
        var btn = new Button
        {
            Text = label,
            Tag = key,
            Width = 228,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            BackColor = UiHelper.SidebarBg,
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI", 10f, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 8, 0),
            Margin = new Padding(0, 0, 0, 6),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = UiHelper.SidebarHover;
        btn.Click += (_, _) => NavigateTo(key);

        _navButtons[key] = btn;
        container.Controls.Add(btn);
    }

    private void ShowChangePassword()
    {
        using var dialog = new FrmDoiMatKhau();
        if (dialog.ShowDialog(this) == DialogResult.OK && _currentModule == "taikhoan")
            NavigateTo(_currentModule);
    }

    public void NavigateTo(string moduleKey)
    {
        _currentModule = moduleKey;
        foreach (var kv in _navButtons)
        {
            bool active = kv.Key == moduleKey;
            kv.Value.BackColor = active ? UiHelper.SidebarActive : UiHelper.SidebarBg;
            kv.Value.ForeColor = active ? Color.White : Color.FromArgb(226, 232, 240);
            kv.Value.Font = new Font("Segoe UI", 10f, active ? FontStyle.Bold : FontStyle.Regular);
        }

        _pnlContent.SuspendLayout();
        foreach (Control c in _pnlContent.Controls)
            c.Dispose();
        _pnlContent.Controls.Clear();

        (string title, UserControl view) = CreateModuleView(moduleKey);
        _lblPageTitle.Text = title;
        _lblUser.Text = $"{AppSession.DisplayName}  |  {AppSession.RoleLabel}";
        view.Dock = DockStyle.Fill;
        _pnlContent.Controls.Add(view);
        _pnlContent.ResumeLayout();
    }

    private (string Title, UserControl View) CreateModuleView(string key) => key switch
    {
        "dashboard" => ("Tổng quan hệ thống", new UcDashboard(NavigateTo)),
        "xemay" => ("Quản lý Xe máy", new UcQuanLyXeMay()),
        "hoadon" => ("Quản lý Hóa đơn bán xe", new UcQuanLyHoaDon()),
        "khachhang" => ("Quản lý Khách hàng", new UcQuanLyKhachHang()),
        "thongke" => ("Thống kê Doanh thu & Tồn kho", new UcThongKe()),
        "nhanvien" => ("Quản lý Nhân viên", new UcQuanLyNhanVien()),
        "taikhoan" => ("Quản lý Tài khoản & Phân quyền", new UcQuanLyTaiKhoan()),
        "xmltools" => ("Tra cứu XSLT / XSD / RSS & Đồng bộ DB", new UcTimKiemXslt()),
        _ => ("Tổng quan hệ thống", new UcDashboard(NavigateTo))
    };
}
