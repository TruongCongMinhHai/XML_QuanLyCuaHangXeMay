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
        Text = "Đăng nhập - Quản Lý Cửa Hàng Xe Máy (XML)";
        ClientSize = new Size(470, 425);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        // Banner header
        var pnlTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 98,
            BackColor = UiHelper.SidebarBg,
            Padding = new Padding(24, 16, 24, 12)
        };
        pnlTop.Controls.Add(new Label
        {
            Text = "CỬA HÀNG XE MÁY ĐÀ NẴNG",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 36,
            TextAlign = ContentAlignment.MiddleLeft
        });
        pnlTop.Controls.Add(new Label
        {
            Text = "Hệ thống Quản lý Bán hàng & Kho xe — Công nghệ XML",
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9.5f),
            Dock = DockStyle.Bottom,
            Height = 26,
            TextAlign = ContentAlignment.MiddleLeft
        });
        Controls.Add(pnlTop);

        // Card form
        var pnlCard = new Panel
        {
            BackColor = Color.White,
            Location = new Point(26, 118),
            Size = new Size(418, 260),
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(24, 18, 24, 18)
        };

        var formLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7
        };
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        formLayout.Controls.Add(new Label
        {
            Text = "Tên đăng nhập:",
            Font = UiHelper.FontBold,
            ForeColor = UiHelper.TextDark,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);

        _txtUsername.Dock = DockStyle.Fill;
        _txtUsername.Font = new Font("Segoe UI", 10.5f);
        _txtUsername.Text = "admin";
        formLayout.Controls.Add(_txtUsername, 0, 1);

        formLayout.Controls.Add(new Label
        {
            Text = "Mật khẩu:",
            Font = UiHelper.FontBold,
            ForeColor = UiHelper.TextDark,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 2);

        _txtPassword.Dock = DockStyle.Fill;
        _txtPassword.Font = new Font("Segoe UI", 10.5f);
        _txtPassword.UseSystemPasswordChar = true;
        _txtPassword.Text = "123456";
        formLayout.Controls.Add(_txtPassword, 0, 3);

        _chkShowPassword.Text = "Hiện mật khẩu";
        _chkShowPassword.Dock = DockStyle.Fill;
        _chkShowPassword.CheckedChanged += (_, _) => _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
        formLayout.Controls.Add(_chkShowPassword, 0, 4);

        _lblError.ForeColor = UiHelper.Danger;
        _lblError.Dock = DockStyle.Fill;
        _lblError.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
        _lblError.TextAlign = ContentAlignment.MiddleLeft;
        formLayout.Controls.Add(_lblError, 0, 5);

        var btnGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var btnLogin = UiHelper.CreateButton("Đăng nhập", UiHelper.Primary, 120, 36);
        btnLogin.AutoSize = false;
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.Margin = new Padding(0, 2, 6, 2);
        btnLogin.Click += (_, _) => HandleLogin();
        btnGrid.Controls.Add(btnLogin, 0, 0);

        var btnExit = UiHelper.CreateButton("Thoát", UiHelper.Secondary, 120, 36);
        btnExit.AutoSize = false;
        btnExit.Dock = DockStyle.Fill;
        btnExit.Margin = new Padding(6, 2, 0, 2);
        btnExit.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        btnGrid.Controls.Add(btnExit, 1, 0);

        formLayout.Controls.Add(btnGrid, 0, 6);
        pnlCard.Controls.Add(formLayout);
        Controls.Add(pnlCard);

        Controls.Add(new Label
        {
            Text = "Tài khoản mẫu: admin / 123456 (Admin)  |  nv001 / 123456 (Nhân viên)",
            ForeColor = UiHelper.TextMuted,
            Font = new Font("Segoe UI", 8.5f),
            Dock = DockStyle.Bottom,
            Height = 36,
            TextAlign = ContentAlignment.MiddleCenter
        });

        AcceptButton = btnLogin;
        CancelButton = btnExit;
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
}
