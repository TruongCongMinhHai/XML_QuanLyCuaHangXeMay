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

            if (string.IsNullOrEmpty(oldPass)) { Warn("Vui lòng nhập mật khẩu cũ.", _txtOld); return; }
            if (account.MatKhau != oldPass) { Warn("Mật khẩu cũ không đúng.", _txtOld); return; }
            if (string.IsNullOrWhiteSpace(newPass) || newPass.Length < 4)
            {
                Warn("Mật khẩu mới phải có ít nhất 4 ký tự.", _txtNew);
                return;
            }
            if (newPass == oldPass) { Warn("Mật khẩu mới phải khác mật khẩu cũ.", _txtNew); return; }
            if (newPass != _txtConfirm.Text) { Warn("Xác nhận mật khẩu mới không khớp.", _txtConfirm); return; }

            account.MatKhau = newPass;
            _xmlService.SaveTaiKhoan(account, isNew: false);

            if (AppSession.CurrentAccount != null)
                AppSession.CurrentAccount.MatKhau = newPass;

            var sync = _syncService.TryUpsertTaiKhoan(account);
            string msg = sync.Ok
                ? "Đổi mật khẩu thành công (đã lưu TaiKhoan.xml và đồng bộ SQL Server)."
                : $"Đổi mật khẩu thành công trong TaiKhoan.xml.\n(SQL Server chưa đồng bộ: {sync.Message})";

            MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi đổi mật khẩu:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void Warn(string message, Control focusTarget)
    {
        MessageBox.Show(message, "Kiểm tra mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focusTarget.Focus();
    }
}
