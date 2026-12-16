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
    private readonly Dictionary<string, Button> _navButtons = new();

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
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        // Sidebar
        _pnlSidebar.Dock = DockStyle.Left;
        _pnlSidebar.Width = 235;
        _pnlSidebar.BackColor = UiHelper.SidebarBg;

        var pnlBrand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(16, 14, 12, 10)
        };
        pnlBrand.Controls.Add(new Label
        {
            Text = "XE MÁY ĐÀ NẴNG",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 14)
        });
        pnlBrand.Controls.Add(new Label
        {
            Text = "XML Management System",
            ForeColor = Color.FromArgb(96, 165, 250),
            Font = new Font("Segoe UI", 8.5f),
            AutoSize = true,
            Location = new Point(17, 42)
        });

        var pnlMenu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(10, 14, 10, 10),
            AutoScroll = true
        };

        AddNavButton(pnlMenu, "dashboard", "  Tổng quan (Dashboard)");
        AddNavButton(pnlMenu, "xemay", "  Quản lý Xe máy");
        AddNavButton(pnlMenu, "hoadon", "  Quản lý Hóa đơn");
        AddNavButton(pnlMenu, "khachhang", "  Quản lý Khách hàng");
        if (AppSession.IsAdmin)
        {
            AddNavButton(pnlMenu, "nhanvien", "  Quản lý Nhân viên");
            AddNavButton(pnlMenu, "taikhoan", "  Quản lý Tài khoản");
        }
        AddNavButton(pnlMenu, "xmltools", "  Tra cứu XSLT / XSD / DB");

        var pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 64,
            Padding = new Padding(12, 12, 12, 12),
            BackColor = Color.FromArgb(15, 23, 42)
        };
        var btnLogout = UiHelper.CreateButton("Đăng xuất", UiHelper.Danger, 210, 38);
        btnLogout.Dock = DockStyle.Fill;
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

        _pnlSidebar.Controls.Add(pnlMenu);
        _pnlSidebar.Controls.Add(pnlBrand);
        _pnlSidebar.Controls.Add(pnlBottom);

        // Header
        _pnlHeader.Dock = DockStyle.Top;
        _pnlHeader.Height = 62;
        _pnlHeader.BackColor = Color.White;
        _pnlHeader.Padding = new Padding(22, 0, 22, 0);
        _pnlHeader.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.BorderColor);
            e.Graphics.DrawLine(pen, 0, _pnlHeader.Height - 1, _pnlHeader.Width, _pnlHeader.Height - 1);
        };

        _lblPageTitle.Font = UiHelper.FontHeading;
        _lblPageTitle.ForeColor = UiHelper.TextDark;
        _lblPageTitle.AutoSize = true;
        _lblPageTitle.Location = new Point(22, 16);
        _pnlHeader.Controls.Add(_lblPageTitle);

        var lblUser = new Label
        {
            Text = $"{AppSession.DisplayName}  |  {AppSession.RoleLabel}",
            Font = UiHelper.FontBold,
            ForeColor = UiHelper.Primary,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _pnlHeader.Controls.Add(lblUser);
        _pnlHeader.Resize += (_, _) => lblUser.Location = new Point(_pnlHeader.Width - lblUser.Width - 24, 21);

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
            Width = 212,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            BackColor = UiHelper.SidebarBg,
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI", 10f, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 0, 6),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = UiHelper.SidebarHover;
        btn.Click += (_, _) => NavigateTo(key);

        _navButtons[key] = btn;
        container.Controls.Add(btn);
    }

    public void NavigateTo(string moduleKey)
    {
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
        "nhanvien" => ("Quản lý Nhân viên", new UcQuanLyNhanVien()),
        "taikhoan" => ("Quản lý Tài khoản & Phân quyền", new UcQuanLyTaiKhoan()),
        _ => ("Đang phát triển", CreatePlaceholder(key))
    };

    private static UserControl CreatePlaceholder(string key)
    {
        var uc = new UserControl { BackColor = UiHelper.PageBg };
        uc.Controls.Add(new Label
        {
            Text = $"Module '{key}' sẽ được hoàn thiện ở nhánh tính năng tương ứng.",
            Font = UiHelper.FontSubHeading,
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Location = new Point(20, 20)
        });
        return uc;
    }
}
