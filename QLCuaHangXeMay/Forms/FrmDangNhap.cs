using System.Drawing.Drawing2D;
using System.Reflection;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Forms;

public partial class FrmDangNhap : Form
{
    private readonly XmlDataService _xmlService = new();

    public FrmDangNhap()
    {
        InitializeComponent();
        ApplyRuntimeStyling();
    }

    private void ApplyRuntimeStyling()
    {
        typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(_pnlHero, true);
        _pnlHero.Resize += (_, _) => _pnlHero.Invalidate();
        _pnlHero.Paint += PnlHero_Paint;

        AttachInputFocusEffect(_pnlUserWrap, _txtUsername);
        AttachInputFocusEffect(_pnlPassWrap, _txtPassword);

        _chkShowPassword.CheckedChanged += (_, _) => _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
        _btnLogin.Click += (_, _) => HandleLogin();
        _btnExit.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Shown += (_, _) => _txtUsername.Focus();
    }

    private static void AttachInputFocusEffect(Panel wrapper, TextBox txt)
    {
        bool isFocused = false;
        txt.Enter += (_, _) => { isFocused = true; wrapper.BackColor = Color.White; txt.BackColor = Color.White; wrapper.Invalidate(); };
        txt.Leave += (_, _) => { isFocused = false; wrapper.BackColor = Color.FromArgb(248, 250, 252); txt.BackColor = Color.FromArgb(248, 250, 252); wrapper.Invalidate(); };
        wrapper.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
            using var path = UiHelper.CreateRoundedRectPath(rect, 8);
            using var bg = new SolidBrush(wrapper.BackColor);
            using var pen = new Pen(isFocused ? UiHelper.Primary : UiHelper.BorderColor, isFocused ? 1.8f : 1f);
            e.Graphics.FillPath(bg, path);
            e.Graphics.DrawPath(pen, path);
        };
        wrapper.Click += (_, _) => txt.Focus();
    }

    private void HandleLogin()
    {
        _lblError.Text = string.Empty;
        string user = _txtUsername.Text.Trim();
        string pass = _txtPassword.Text.Trim();

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            _lblError.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
            return;
        }

        try
        {
            var account = _xmlService.Authenticate(user, pass);
            if (account == null)
            {
                _lblError.Text = "Sai tên đăng nhập hoặc mật khẩu (kiểm tra trong TaiKhoan.xml).";
                return;
            }

            if (!string.Equals(account.TrangThai, "Hoạt động", StringComparison.OrdinalIgnoreCase))
            {
                _lblError.Text = "Tài khoản này đang bị khóa. Vui lòng liên hệ quản trị viên.";
                return;
            }

            var nv = _xmlService.GetNhanVienByMa(account.MaNV);
            AppSession.SignIn(account, nv);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi đọc dữ liệu đăng nhập XML:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PnlHero_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = _pnlHero.ClientRectangle;
        if (rect.Width <= 0 || rect.Height <= 0) return;

        using (var grad = new LinearGradientBrush(rect, Color.FromArgb(15, 23, 42), Color.FromArgb(49, 46, 129), 45f))
        {
            grad.InterpolationColors = new ColorBlend
            {
                Colors = new[] { Color.FromArgb(15, 23, 42), Color.FromArgb(30, 58, 138), Color.FromArgb(67, 56, 202) },
                Positions = new[] { 0f, 0.55f, 1f }
            };
            g.FillRectangle(grad, rect);
        }

        using (var b1 = new SolidBrush(Color.FromArgb(26, 56, 189, 248)))
            g.FillEllipse(b1, -60, -70, 260, 260);
        using (var b2 = new SolidBrush(Color.FromArgb(24, 16, 185, 129)))
            g.FillEllipse(b2, _pnlHero.Width - 160, _pnlHero.Height - 170, 240, 240);
        using (var b3 = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
            g.FillEllipse(b3, _pnlHero.Width - 110, 60, 150, 150);

        float dpi = DeviceDpi > 0 ? DeviceDpi / 96f : 1f;
        int padX = (int)Math.Round(34 * dpi);
        float contentW = Math.Max(180f, _pnlHero.Width - padX * 2);
        float y = 32 * dpi;

        int logoSize = (int)Math.Round(56 * dpi);
        var logoRect = new Rectangle(padX, (int)y, logoSize, logoSize);
        using (var logoGrad = new LinearGradientBrush(logoRect, Color.FromArgb(56, 189, 248), Color.FromArgb(37, 99, 235), 45f))
            g.FillEllipse(logoGrad, logoRect);
        using (var logoFont = new Font("Segoe UI", 16f, FontStyle.Bold))
        using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            g.DrawString("XM", logoFont, Brushes.White, logoRect, sf);
        y += logoSize + 16 * dpi;

        const string tagText = "HỆ THỐNG CÔNG NGHỆ XML";
        using (var tagFont = new Font("Segoe UI", 8.2f, FontStyle.Bold))
        using (var tagBrush = new SolidBrush(Color.FromArgb(186, 230, 253)))
        using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        {
            SizeF tagSize = g.MeasureString(tagText, tagFont);
            int pillW = Math.Min((int)contentW, (int)Math.Ceiling(tagSize.Width + 26 * dpi));
            int pillH = (int)Math.Ceiling(tagSize.Height + 10 * dpi);
            var pillRect = new Rectangle(padX, (int)y, pillW, pillH);
            using var pillPath = UiHelper.CreateRoundedRectPath(pillRect, pillH / 2);
            using var pillBg = new SolidBrush(Color.FromArgb(45, 56, 189, 248));
            using var pillPen = new Pen(Color.FromArgb(120, 56, 189, 248), 1f);
            g.FillPath(pillBg, pillPath);
            g.DrawPath(pillPen, pillPath);
            g.DrawString(tagText, tagFont, tagBrush, pillRect, sf);
            y += pillH + 14 * dpi;
        }

        const string titleText = "SHOWROOM XE MÁY\nĐÀ NẴNG";
        using (var titleFont = new Font("Segoe UI", 19f, FontStyle.Bold))
        {
            SizeF titleSize = g.MeasureString(titleText, titleFont, (int)contentW);
            g.DrawString(titleText, titleFont, Brushes.White, new RectangleF(padX - 2, y, contentW + 4, titleSize.Height + 6));
            y += titleSize.Height + 10 * dpi;
        }

        const string subText = "Quản lý kho xe, hóa đơn bán hàng, thống kê doanh thu và đồng bộ dữ liệu XML / SQL Server toàn diện.";
        using (var subFont = new Font("Segoe UI", 9.5f))
        using (var subBrush = new SolidBrush(Color.FromArgb(203, 213, 225)))
        {
            SizeF subSize = g.MeasureString(subText, subFont, (int)contentW);
            g.DrawString(subText, subFont, subBrush, new RectangleF(padX, y, contentW, subSize.Height + 6));
            y += subSize.Height + 20 * dpi;
        }

        string[] features =
        {
            "✦  Kiểm chuẩn W3C XSD báo lỗi dòng / cột",
            "✦  Truy vấn XPath & In hóa đơn XSLT chuẩn A4",
            "✦  Đồng bộ 2 chiều SQL Server & RSS 2.0 XML"
        };
        using var featFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var featBg = new SolidBrush(Color.FromArgb(28, 255, 255, 255));
        using var featBorder = new Pen(Color.FromArgb(55, 255, 255, 255), 1f);
        using var featText = new SolidBrush(Color.FromArgb(241, 245, 249));
        using var featSf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
        float textPadX = 14 * dpi;
        foreach (string f in features)
        {
            SizeF fSize = g.MeasureString(f, featFont, (int)(contentW - textPadX * 2));
            int cardH = (int)Math.Ceiling(Math.Max(40 * dpi, fSize.Height + 16 * dpi));
            var cardRect = new Rectangle(padX, (int)y, (int)contentW, cardH);
            using var cardPath = UiHelper.CreateRoundedRectPath(cardRect, 10);
            g.FillPath(featBg, cardPath);
            g.DrawPath(featBorder, cardPath);
            g.DrawString(f, featFont, featText, new RectangleF(padX + textPadX, y, contentW - textPadX * 2, cardH), featSf);
            y += cardH + 10 * dpi;
        }

        const string footText = "Đồ án môn Công nghệ XML  •  Nhóm Hải & Tín";
        using var footFont = new Font("Segoe UI", 8.8f);
        using var footBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
        SizeF footSize = g.MeasureString(footText, footFont);
        float footY = Math.Max(y + 8 * dpi, _pnlHero.Height - footSize.Height - 18 * dpi);
        g.DrawString(footText, footFont, footBrush, new PointF(padX, footY));
    }
}
