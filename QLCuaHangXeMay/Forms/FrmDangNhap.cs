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
        Size = new Size(460, 420);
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
            Height = 105,
            BackColor = UiHelper.SidebarBg,
            Padding = new Padding(24, 18, 24, 12)
        };
        pnlTop.Controls.Add(new Label
        {
            Text = "CỬA HÀNG XE MÁY ĐÀ NẴNG",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 18)
        });
        pnlTop.Controls.Add(new Label
        {
            Text = "Hệ thống Quản lý Bán hàng & Kho xe — Công nghệ XML",
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9.5f),
            AutoSize = true,
            Location = new Point(26, 52)
        });
        Controls.Add(pnlTop);

        // Card form
        var pnlCard = new Panel
        {
            BackColor = Color.White,
            Location = new Point(28, 125),
            Size = new Size(388, 238),
            BorderStyle = BorderStyle.FixedSingle
        };

        pnlCard.Controls.Add(new Label
        {
            Text = "Tên đăng nhập:",
            Font = UiHelper.FontBold,
            ForeColor = UiHelper.TextDark,
            Location = new Point(24, 20),
            AutoSize = true
        });
        _txtUsername.Location = new Point(24, 43);
        _txtUsername.Size = new Size(336, 28);
        _txtUsername.Font = new Font("Segoe UI", 10.5f);
        _txtUsername.Text = "admin";
        pnlCard.Controls.Add(_txtUsername);

        pnlCard.Controls.Add(new Label
        {
            Text = "Mật khẩu:",
            Font = UiHelper.FontBold,
            ForeColor = UiHelper.TextDark,
            Location = new Point(24, 80),
            AutoSize = true
        });
        _txtPassword.Location = new Point(24, 103);
        _txtPassword.Size = new Size(336, 28);
        _txtPassword.Font = new Font("Segoe UI", 10.5f);
        _txtPassword.UseSystemPasswordChar = true;
        _txtPassword.Text = "123456";
        pnlCard.Controls.Add(_txtPassword);

        _chkShowPassword.Text = "Hiện mật khẩu";
        _chkShowPassword.Location = new Point(24, 136);
        _chkShowPassword.AutoSize = true;
        _chkShowPassword.CheckedChanged += (_, _) => _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
        pnlCard.Controls.Add(_chkShowPassword);

        _lblError.ForeColor = UiHelper.Danger;
        _lblError.Location = new Point(24, 160);
        _lblError.Size = new Size(336, 20);
        _lblError.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
        pnlCard.Controls.Add(_lblError);

        var btnLogin = UiHelper.CreateButton("Đăng nhập", UiHelper.Primary, 160, 36);
        btnLogin.Location = new Point(24, 186);
        btnLogin.Click += (_, _) => HandleLogin();
        pnlCard.Controls.Add(btnLogin);

        var btnExit = UiHelper.CreateButton("Thoát", UiHelper.Secondary, 160, 36);
        btnExit.Location = new Point(200, 186);
        btnExit.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        pnlCard.Controls.Add(btnExit);

        Controls.Add(pnlCard);

        Controls.Add(new Label
        {
            Text = "Tài khoản mẫu: admin / 123456 (Admin)  |  nv001 / 123456 (Nhân viên)",
            ForeColor = UiHelper.TextMuted,
            Font = new Font("Segoe UI", 8.5f),
            AutoSize = true,
            Location = new Point(30, 368)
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
