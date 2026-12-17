using System.Drawing.Drawing2D;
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
    private readonly Panel _pnlUserBadge = new();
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

        // ==================== SIDEBAR GRADIENT HIỆN ĐẠI ====================
        _pnlSidebar.Dock = DockStyle.Left;
        _pnlSidebar.Width = 272;
        _pnlSidebar.BackColor = UiHelper.SidebarBg;
        _pnlSidebar.Paint += (_, e) =>
        {
            using var grad = new LinearGradientBrush(
                _pnlSidebar.ClientRectangle,
                UiHelper.SidebarBg,
                UiHelper.SidebarBgEnd,
                90f);
            e.Graphics.FillRectangle(grad, _pnlSidebar.ClientRectangle);
        };

        var pnlBrand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 84,
            BackColor = Color.FromArgb(11, 18, 34),
            Padding = new Padding(16, 14, 12, 10)
        };
        pnlBrand.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Logo tròn XM gradient
            var logoRect = new Rectangle(16, 18, 44, 44);
            using (var grad = new LinearGradientBrush(logoRect, Color.FromArgb(56, 189, 248), UiHelper.Primary, 45f))
                g.FillEllipse(grad, logoRect);
            using (var f = new Font("Segoe UI", 12.5f, FontStyle.Bold))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString("XM", f, Brushes.White, logoRect, sf);

            using (var tFont = new Font("Segoe UI", 11.5f, FontStyle.Bold))
                g.DrawString("XE MÁY ĐÀ NẴNG", tFont, Brushes.White, new PointF(70, 18));
            using (var sFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var sBrush = new SolidBrush(Color.FromArgb(96, 165, 250)))
                g.DrawString("XML Showroom System", sFont, sBrush, new PointF(71, 42));

            using var linePen = new Pen(Color.FromArgb(30, 58, 138), 1f);
            g.DrawLine(linePen, 0, pnlBrand.Height - 1, pnlBrand.Width, pnlBrand.Height - 1);
        };

        var pnlMenu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(12, 16, 12, 10),
            BackColor = Color.Transparent,
            AutoScroll = true
        };

        AddNavButton(pnlMenu, "dashboard", "■  Tổng quan");
        AddNavButton(pnlMenu, "xemay", "◈  Quản lý Xe máy");
        AddNavButton(pnlMenu, "hoadon", "▤  Quản lý Hóa đơn");
        AddNavButton(pnlMenu, "khachhang", "◉  Quản lý Khách hàng");
        AddNavButton(pnlMenu, "thongke", "▥  Thống kê Doanh thu");
        if (AppSession.IsAdmin)
        {
            AddNavButton(pnlMenu, "nhanvien", "◎  Quản lý Nhân viên");
            AddNavButton(pnlMenu, "taikhoan", "◐  Quản lý Tài khoản");
        }
        AddNavButton(pnlMenu, "xmltools", "✦  Tra cứu XSLT / XSD");

        pnlMenu.SizeChanged += (_, _) =>
        {
            int targetW = Math.Max(180, pnlMenu.ClientSize.Width - pnlMenu.Padding.Horizontal - 4);
            foreach (Control c in pnlMenu.Controls)
                c.Width = targetW;
        };

        var pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 112,
            Padding = new Padding(14, 12, 14, 12),
            BackColor = Color.FromArgb(11, 18, 34)
        };
        pnlBottom.Paint += (_, e) =>
        {
            using var linePen = new Pen(Color.FromArgb(30, 58, 138), 1f);
            e.Graphics.DrawLine(linePen, 0, 0, pnlBottom.Width, 0);
        };

        var btnChangePassword = UiHelper.CreateButton("Đổi mật khẩu", UiHelper.Accent, 180, 38);
        btnChangePassword.AutoSize = false;
        btnChangePassword.Dock = DockStyle.Top;
        btnChangePassword.Margin = Padding.Empty;
        btnChangePassword.Click += (_, _) => ShowChangePassword();
        pnlBottom.Controls.Add(btnChangePassword);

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

        _pnlSidebar.Controls.Add(pnlMenu);
        _pnlSidebar.Controls.Add(pnlBrand);
        _pnlSidebar.Controls.Add(pnlBottom);

        // ==================== HEADER TRẮNG SÁNG + USER PILL BADGE ====================
        _pnlHeader.Dock = DockStyle.Top;
        _pnlHeader.Height = 66;
        _pnlHeader.BackColor = Color.White;
        _pnlHeader.Padding = new Padding(22, 6, 22, 4);
        _pnlHeader.Paint += (_, e) =>
        {
            using var topGrad = new LinearGradientBrush(
                new Rectangle(0, 0, Math.Max(1, _pnlHeader.Width), 3),
                UiHelper.Primary,
                UiHelper.Accent,
                0f);
            e.Graphics.FillRectangle(topGrad, 0, 0, _pnlHeader.Width, 3);

            using var pen = new Pen(UiHelper.BorderColor);
            e.Graphics.DrawLine(pen, 0, _pnlHeader.Height - 1, _pnlHeader.Width, _pnlHeader.Height - 1);
        };

        var headerGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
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

        // Huy hiệu User bo tròn màu xanh dương (Admin) / xanh ngọc (Nhân viên)
        Color badgeBg = AppSession.IsAdmin ? Color.FromArgb(239, 246, 255) : Color.FromArgb(236, 253, 245);
        Color badgeBorder = AppSession.IsAdmin ? Color.FromArgb(147, 197, 253) : Color.FromArgb(110, 231, 183);
        Color badgeFg = AppSession.IsAdmin ? UiHelper.PrimaryDark : Color.FromArgb(5, 150, 105);

        _pnlUserBadge.AutoSize = true;
        _pnlUserBadge.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _pnlUserBadge.Padding = new Padding(14, 7, 14, 7);
        _pnlUserBadge.Margin = new Padding(12, 9, 0, 9);
        _pnlUserBadge.BackColor = Color.White;
        _pnlUserBadge.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, _pnlUserBadge.Width - 1, _pnlUserBadge.Height - 1);
            if (r.Width < 4 || r.Height < 4) return;
            using var path = UiHelper.CreateRoundedRectPath(r, 16);
            using var bg = new SolidBrush(badgeBg);
            using var pen = new Pen(badgeBorder, 1.2f);
            e.Graphics.FillPath(bg, path);
            e.Graphics.DrawPath(pen, path);
        };

        _lblUser.Text = $"●  {AppSession.DisplayName}  |  {AppSession.RoleLabel}";
        _lblUser.Font = UiHelper.FontBold;
        _lblUser.ForeColor = badgeFg;
        _lblUser.BackColor = Color.Transparent;
        _lblUser.AutoSize = true;
        _lblUser.Dock = DockStyle.Fill;
        _pnlUserBadge.Controls.Add(_lblUser);
        headerGrid.Controls.Add(_pnlUserBadge, 1, 0);
        _pnlHeader.Controls.Add(headerGrid);

        // ==================== CONTENT CONTAINER ====================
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
            Width = 244,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 9.6f, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 8, 0),
            Margin = new Padding(0, 0, 0, 6),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = UiHelper.SidebarHover;
        btn.Paint += (s, e) =>
        {
            if (s is not Button b) return;
            if (_currentModule == key)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var bar = new SolidBrush(Color.FromArgb(56, 189, 248));
                e.Graphics.FillRectangle(bar, 0, 6, 4, b.Height - 12);
            }
        };
        btn.SizeChanged += (_, _) =>
        {
            if (btn.Width > 4 && btn.Height > 4)
            {
                using var path = UiHelper.CreateRoundedRectPath(new Rectangle(0, 0, btn.Width, btn.Height), 8);
                btn.Region = new Region(path);
            }
        };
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
            kv.Value.BackColor = active ? UiHelper.SidebarActive : Color.Transparent;
            kv.Value.ForeColor = active ? Color.White : Color.FromArgb(203, 213, 225);
            kv.Value.Font = new Font("Segoe UI", 9.6f, active ? FontStyle.Bold : FontStyle.Regular);
            kv.Value.Invalidate();
        }

        _pnlContent.SuspendLayout();
        foreach (Control c in _pnlContent.Controls)
            c.Dispose();
        _pnlContent.Controls.Clear();

        (string title, UserControl view) = CreateModuleView(moduleKey);
        _lblPageTitle.Text = title;
        _lblUser.Text = $"●  {AppSession.DisplayName}  |  {AppSession.RoleLabel}";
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
