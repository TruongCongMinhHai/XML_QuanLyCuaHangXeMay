using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Forms;

/// <summary>
/// Đổi mật khẩu cho tài khoản đang đăng nhập: ghi vào TaiKhoan.xml, sau đó cập nhật SQL Server nếu kết nối được.
/// </summary>
public partial class FrmDoiMatKhau : Form
{
    private readonly XmlDataService _xmlService = new();
    private readonly DatabaseSyncService _syncService = new();

    public FrmDoiMatKhau()
    {
        InitializeComponent();
        ApplyRuntimeBehavior();
    }

    private void ApplyRuntimeBehavior()
    {
        _lblHeaderSub.Text = $"Tài khoản: {AppSession.CurrentAccount?.TenDangNhap} ({AppSession.DisplayName})";
        _chkShow.CheckedChanged += (_, _) =>
        {
            foreach (var box in new[] { _txtOld, _txtNew, _txtConfirm })
                box.UseSystemPasswordChar = !_chkShow.Checked;
        };
        _btnSave.Click += (_, _) => HandleSave();
    }

    private void HandleSave()
    {
        string username = AppSession.CurrentAccount?.TenDangNhap ?? string.Empty;
        string oldPass = _txtOld.Text;
        string newPass = _txtNew.Text;

        try
        {
            var account = _xmlService.GetAllTaiKhoan().FirstOrDefault(a => a.TenDangNhap == username);
            if (account == null)
            {
                Warn("Không tìm thấy tài khoản đang đăng nhập trong TaiKhoan.xml.", _txtOld);
                return;
            }
            if (oldPass != account.MatKhau)
            {
                Warn("Mật khẩu cũ không đúng.", _txtOld);
                return;
            }
            if (newPass.Length < 4 || newPass != newPass.Trim())
            {
                Warn("Mật khẩu mới phải từ 4 ký tự và không có khoảng trắng ở đầu hoặc cuối.", _txtNew);
                return;
            }
            if (newPass == oldPass)
            {
                Warn("Mật khẩu mới phải khác mật khẩu cũ.", _txtNew);
                return;
            }
            if (newPass != _txtConfirm.Text)
            {
                Warn("Xác nhận mật khẩu không khớp.", _txtConfirm);
                return;
            }

            account.MatKhau = newPass;
            _xmlService.SaveTaiKhoan(account, isUpdate: true);
            AppSession.SignIn(account, AppSession.CurrentEmployee);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không lưu được mật khẩu:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Cursor = Cursors.WaitCursor;
        var (synced, detail) = _syncService.UpdatePassword(_syncService.LoadConfig(), username, newPass);
        Cursor = Cursors.Default;

        string message = "Đã đổi mật khẩu trong TaiKhoan.xml.\n" +
                         (synced ? "Đã cập nhật SQL Server." : $"Chưa cập nhật được SQL Server: {detail}");
        MessageBox.Show(message, "Đổi mật khẩu", MessageBoxButtons.OK,
            synced ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        DialogResult = DialogResult.OK;
        Close();
    }

    private static void Warn(string message, TextBox focus)
    {
        MessageBox.Show(message, "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
        focus.SelectAll();
    }
}
