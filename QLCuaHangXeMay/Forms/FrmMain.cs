using System.Drawing.Drawing2D;
using QLCuaHangXeMay.Controls;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Forms;

public partial class FrmMain : Form
{
    private readonly Dictionary<string, Button> _navButtons = new();
    private string _currentModule = string.Empty;

    public bool IsLogoutRequested { get; private set; }

    public FrmMain()
    {
        InitializeComponent();
        ApplyRuntimeBehavior();
        NavigateTo("dashboard");
    }

    private void ApplyRuntimeBehavior()
    {
        _pnlSidebar.Paint += (_, e) =>
        {
            using var grad = new LinearGradientBrush(_pnlSidebar.ClientRectangle, UiHelper.SidebarBg, UiHelper.SidebarBgEnd, 90f);
            e.Graphics.FillRectangle(grad, _pnlSidebar.ClientRectangle);
        };

        _pnlBrand.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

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
            g.DrawLine(linePen, 0, _pnlBrand.Height - 1, _pnlBrand.Width, _pnlBrand.Height - 1);
        };

        _pnlBottom.Paint += (_, e) =>
        {
            using var linePen = new Pen(Color.FromArgb(30, 58, 138), 1f);
            e.Graphics.DrawLine(linePen, 0, 0, _pnlBottom.Width, 0);
        };

        _pnlHeader.Paint += (_, e) =>
        {
            using var topGrad = new LinearGradientBrush(
                new Rectangle(0, 0, Math.Max(1, _pnlHeader.Width), 3),
                UiHelper.Primary, UiHelper.Accent, 0f);
            e.Graphics.FillRectangle(topGrad, 0, 0, _pnlHeader.Width, 3);

            using var pen = new Pen(UiHelper.BorderColor);
            e.Graphics.DrawLine(pen, 0, _pnlHeader.Height - 1, _pnlHeader.Width, _pnlHeader.Height - 1);
        };

        Color badgeBg = AppSession.IsAdmin ? Color.FromArgb(239, 246, 255) : Color.FromArgb(236, 253, 245);
        Color badgeBorder = AppSession.IsAdmin ? Color.FromArgb(147, 197, 253) : Color.FromArgb(110, 231, 183);
        Color badgeFg = AppSession.IsAdmin ? UiHelper.PrimaryDark : Color.FromArgb(5, 150, 105);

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
        _lblUser.ForeColor = badgeFg;
        _lblUser.Text = $"●  {AppSession.DisplayName}  |  {AppSession.RoleLabel}";

        RegisterNav("dashboard", _btnNavDashboard);
        RegisterNav("xemay", _btnNavXeMay);
        RegisterNav("hoadon", _btnNavHoaDon);
        RegisterNav("khachhang", _btnNavKhachHang);
        RegisterNav("thongke", _btnNavThongKe);
        RegisterNav("nhanvien", _btnNavNhanVien);
        RegisterNav("taikhoan", _btnNavTaiKhoan);
        RegisterNav("xmltools", _btnNavXmlTools);

        _btnNavNhanVien.Visible = AppSession.IsAdmin;
        _btnNavTaiKhoan.Visible = AppSession.IsAdmin;

        _pnlMenu.SizeChanged += (_, _) =>
        {
            int targetW = Math.Max(180, _pnlMenu.ClientSize.Width - _pnlMenu.Padding.Horizontal - 4);
            foreach (Control c in _pnlMenu.Controls)
                c.Width = targetW;
        };

        _btnChangePassword.Click += (_, _) => ShowChangePassword();
        _btnLogout.Click += (_, _) =>
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AppSession.SignOut();
                IsLogoutRequested = true;
                Close();
            }
        };
    }

    private void RegisterNav(string key, Button btn)
    {
        btn.Tag = key;
        btn.Paint += (_, e) =>
        {
            if (_currentModule == key)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var bar = new SolidBrush(Color.FromArgb(56, 189, 248));
                e.Graphics.FillRectangle(bar, 0, 6, 4, btn.Height - 12);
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
