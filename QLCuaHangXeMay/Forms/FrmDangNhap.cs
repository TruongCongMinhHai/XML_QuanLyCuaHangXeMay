using System.Drawing.Drawing2D;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Forms;

public class FrmDangNhap : Form
{
    private readonly XmlDataService _xmlService = new();
    private readonly TextBox _txtUsername = new();
    private readonly TextBox _txtPassword = new();
    private readonly CheckBox _chkShowPassword = new();
    private readonly Label _lblError = new();

    public FrmDangNhap()
    {
        InitializeUi();
    }

    private void InitializeUi()
    {
        Text = "Đăng nhập — Quản Lý Cửa Hàng Xe Máy (Công Nghệ XML)";
        ClientSize = new Size(1080, 660);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiHelper.FontRegular;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 460));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ==================== BÊN TRÁI: HERO BANNER GRADIENT ====================
        var pnlHero = new HeroBrandPanel { Dock = DockStyle.Fill };
        root.Controls.Add(pnlHero, 0, 0);

        // ==================== BÊN PHẢI: FORM ĐĂNG NHẬP ====================
        var pnlRight = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(44, 34, 44, 26),
            AutoScroll = true
        };

        var formStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 10
        };
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));  // 0: Heading
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));  // 1: Subheading
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));  // 2: Label User
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));  // 3: Input User
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));  // 4: Label Pass
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));  // 5: Input Pass
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));  // 6: Checkbox
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));  // 7: Error
        formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));  // 8: Buttons
        formStack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 9: Quick demo box

        formStack.Controls.Add(new Label
        {
            Text = "Đăng nhập hệ thống",
            Font = new Font("Segoe UI", 18f, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);

        formStack.Controls.Add(new Label
        {
            Text = "Vui lòng nhập tài khoản được cấp để truy cập phần mềm",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = UiHelper.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft
        }, 0, 1);

        formStack.Controls.Add(new Label
        {
            Text = "Tên đăng nhập",
            Font = UiHelper.FontBold,
            ForeColor = UiHelper.TextDark,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 2);

        _txtUsername.Text = "admin";
        _txtUsername.PlaceholderText = "Nhập tên đăng nhập (vd: admin, nv001)...";
        formStack.Controls.Add(WrapModernInput(_txtUsername), 0, 3);

        formStack.Controls.Add(new Label
        {
            Text = "Mật khẩu",
            Font = UiHelper.FontBold,
            ForeColor = UiHelper.TextDark,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 4);

        _txtPassword.Text = "123456";
        _txtPassword.UseSystemPasswordChar = true;
        _txtPassword.PlaceholderText = "Nhập mật khẩu...";
        formStack.Controls.Add(WrapModernInput(_txtPassword), 0, 5);

        _chkShowPassword.Text = "Hiện mật khẩu";
        _chkShowPassword.ForeColor = UiHelper.TextMuted;
        _chkShowPassword.Font = UiHelper.FontRegular;
        _chkShowPassword.Dock = DockStyle.Fill;
        _chkShowPassword.CheckedChanged += (_, _) => _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
        formStack.Controls.Add(_chkShowPassword, 0, 6);

        _lblError.ForeColor = UiHelper.Danger;
        _lblError.Dock = DockStyle.Fill;
        _lblError.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
        _lblError.TextAlign = ContentAlignment.MiddleLeft;
        formStack.Controls.Add(_lblError, 0, 7);

        // Nút Đăng nhập + Thoát
        var btnGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 4, 0, 4)
        };
        btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

        var btnLogin = UiHelper.CreateButton("ĐĂNG NHẬP", UiHelper.Primary, 160, 42);
        btnLogin.AutoSize = false;
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btnLogin.Margin = new Padding(0, 0, 8, 0);
        btnLogin.Click += (_, _) => HandleLogin();
        btnGrid.Controls.Add(btnLogin, 0, 0);

        var btnExit = UiHelper.CreateButton("Thoát", UiHelper.Secondary, 100, 42);
        btnExit.AutoSize = false;
        btnExit.Dock = DockStyle.Fill;
        btnExit.Margin = new Padding(6, 0, 0, 0);
        btnExit.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        btnGrid.Controls.Add(btnExit, 1, 0);
        formStack.Controls.Add(btnGrid, 0, 8);

        // Hộp chọn nhanh tài khoản demo (TableLayoutPanel 50/50 không bao giờ bị tràn nút)
        var pnlDemo = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 106,
            BackColor = Color.FromArgb(239, 246, 255),
            Padding = new Padding(16, 12, 16, 12)
        };
        pnlDemo.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.CreateRoundedRectPath(new Rectangle(0, 0, pnlDemo.Width - 1, pnlDemo.Height - 1), 10);
            using var bg = new SolidBrush(Color.FromArgb(239, 246, 255));
            using var pen = new Pen(Color.FromArgb(191, 219, 254), 1f);
            e.Graphics.FillPath(bg, path);
            e.Graphics.DrawPath(pen, path);
        };

        pnlDemo.Controls.Add(new Label
        {
            Text = "Tài khoản dùng thử nhanh (dữ liệu TaiKhoan.xml):",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = UiHelper.PrimaryDark,
            BackColor = Color.Transparent,
            Dock = DockStyle.Top,
            Height = 26
        });

        var quickGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 44,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 4, 0, 0)
        };
        quickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        quickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var btnFillAdmin = UiHelper.CreateButton("Admin (admin / 123456)", UiHelper.Primary, 120, 36);
        btnFillAdmin.AutoSize = false;
        btnFillAdmin.Dock = DockStyle.Fill;
        btnFillAdmin.Margin = new Padding(0, 0, 6, 0);
        btnFillAdmin.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnFillAdmin.Click += (_, _) => { _txtUsername.Text = "admin"; _txtPassword.Text = "123456"; _lblError.Text = string.Empty; };

        var btnFillStaff = UiHelper.CreateButton("Nhân viên (nv001 / 123456)", UiHelper.Success, 120, 36);
        btnFillStaff.AutoSize = false;
        btnFillStaff.Dock = DockStyle.Fill;
        btnFillStaff.Margin = new Padding(6, 0, 0, 0);
        btnFillStaff.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnFillStaff.Click += (_, _) => { _txtUsername.Text = "nv001"; _txtPassword.Text = "123456"; _lblError.Text = string.Empty; };

        quickGrid.Controls.Add(btnFillAdmin, 0, 0);
        quickGrid.Controls.Add(btnFillStaff, 1, 0);
        pnlDemo.Controls.Add(quickGrid);

        var demoHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 14, 0, 0) };
        demoHost.Controls.Add(pnlDemo);
        formStack.Controls.Add(demoHost, 0, 9);

        pnlRight.Controls.Add(formStack);
        root.Controls.Add(pnlRight, 1, 0);
        Controls.Add(root);

        AcceptButton = btnLogin;
        CancelButton = btnExit;
    }

    private static Panel WrapModernInput(TextBox txt)
    {
        bool isFocused = false;
        var wrapper = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 4),
            Padding = new Padding(12, 8, 12, 6),
            BackColor = Color.FromArgb(248, 250, 252)
        };

        txt.BorderStyle = BorderStyle.None;
        txt.BackColor = Color.FromArgb(248, 250, 252);
        txt.Font = new Font("Segoe UI", 10.5f);
        txt.ForeColor = UiHelper.TextDark;
        txt.Dock = DockStyle.Fill;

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
        wrapper.Controls.Add(txt);
        return wrapper;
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

    private sealed class HeroBrandPanel : Panel
    {
        public HeroBrandPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Nền gradient chéo Midnight Navy -> Royal Blue -> Deep Indigo
            using (var grad = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(15, 23, 42),
                Color.FromArgb(49, 46, 129),
                45f))
            {
                var blend = new ColorBlend
                {
                    Colors = new[]
                    {
                        Color.FromArgb(15, 23, 42),
                        Color.FromArgb(30, 58, 138),
                        Color.FromArgb(67, 56, 202)
                    },
                    Positions = new[] { 0f, 0.55f, 1f }
                };
                grad.InterpolationColors = blend;
                g.FillRectangle(grad, ClientRectangle);
            }

            // Các vòng tròn ánh sáng trang trí mờ
            using (var b1 = new SolidBrush(Color.FromArgb(26, 56, 189, 248)))
                g.FillEllipse(b1, -60, -70, 260, 260);
            using (var b2 = new SolidBrush(Color.FromArgb(24, 16, 185, 129)))
                g.FillEllipse(b2, Width - 160, Height - 170, 240, 240);
            using (var b3 = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
                g.FillEllipse(b3, Width - 110, 60, 150, 150);

            // Biểu tượng Logo tròn "XM" nổi bật
            var logoRect = new Rectangle(38, 44, 62, 62);
            using (var logoGrad = new LinearGradientBrush(logoRect, Color.FromArgb(56, 189, 248), Color.FromArgb(37, 99, 235), 45f))
                g.FillEllipse(logoGrad, logoRect);
            using (var logoFont = new Font("Segoe UI", 18f, FontStyle.Bold))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString("XM", logoFont, Brushes.White, logoRect, sf);

            // Tag nhỏ "CÔNG NGHỆ XML"
            var pillRect = new Rectangle(38, 124, 198, 28);
            using (var pillPath = UiHelper.CreateRoundedRectPath(pillRect, 14))
            using (var pillBg = new SolidBrush(Color.FromArgb(45, 56, 189, 248)))
            using (var pillPen = new Pen(Color.FromArgb(120, 56, 189, 248), 1f))
            {
                g.FillPath(pillBg, pillPath);
                g.DrawPath(pillPen, pillPath);
            }
            using (var tagFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var tagBrush = new SolidBrush(Color.FromArgb(186, 230, 253)))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString("HỆ THỐNG CÔNG NGHỆ XML", tagFont, tagBrush, pillRect, sf);

            // Tiêu đề Showroom lớn
            using (var titleFont = new Font("Segoe UI", 21f, FontStyle.Bold))
                g.DrawString("SHOWROOM XE MÁY\nĐÀ NẴNG", titleFont, Brushes.White, new RectangleF(36, 170, Width - 72, 92));

            // Phụ đề
            using (var subFont = new Font("Segoe UI", 10f))
            using (var subBrush = new SolidBrush(Color.FromArgb(203, 213, 225)))
                g.DrawString("Quản lý kho xe, hóa đơn bán hàng, thống kê doanh thu\nvà đồng bộ dữ liệu XML / SQL Server toàn diện.",
                    subFont, subBrush, new RectangleF(38, 272, Width - 76, 56));

            // 3 thẻ tính năng nổi bật bán trong suốt
            string[] features =
            {
                "✦  Kiểm chuẩn W3C XSD báo lỗi dòng / cột",
                "✦  Truy vấn XPath & In hóa đơn XSLT chuẩn A4",
                "✦  Đồng bộ 2 chiều SQL Server & RSS 2.0 XML"
            };
            int y = 354;
            using var featFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            using var featBg = new SolidBrush(Color.FromArgb(28, 255, 255, 255));
            using var featBorder = new Pen(Color.FromArgb(55, 255, 255, 255), 1f);
            using var featText = new SolidBrush(Color.FromArgb(241, 245, 249));
            using var featSf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
            foreach (string f in features)
            {
                var cardRect = new Rectangle(38, y, Width - 76, 48);
                using var cardPath = UiHelper.CreateRoundedRectPath(cardRect, 10);
                g.FillPath(featBg, cardPath);
                g.DrawPath(featBorder, cardPath);
                g.DrawString(f, featFont, featText, new RectangleF(52, y, cardRect.Width - 24, cardRect.Height), featSf);
                y += 60;
            }

            // Footer
            using var footFont = new Font("Segoe UI", 9f);
            using var footBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
            g.DrawString("Đồ án môn Công nghệ XML  •  Nhóm Hải & Tín", footFont, footBrush, new PointF(38, Height - 42));
        }
    }
}
