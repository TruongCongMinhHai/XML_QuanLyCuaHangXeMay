using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Forms;

/// <summary>
/// Đổi mật khẩu cho tài khoản đang đăng nhập: ghi vào TaiKhoan.xml, sau đó cập nhật SQL Server nếu kết nối được.
/// </summary>
public class FrmDoiMatKhau : Form
{
    private readonly XmlDataService _xmlService = new();
    private readonly DatabaseSyncService _syncService = new();

    private readonly TextBox _txtOld = new();
    private readonly TextBox _txtNew = new();
    private readonly TextBox _txtConfirm = new();

    public FrmDoiMatKhau()
    {
        InitializeUi();
    }

    private void InitializeUi()
    {
        Text = "Đổi mật khẩu";
        Font = UiHelper.FontRegular;
        BackColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(460, 290);

        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = UiHelper.SidebarBg,
            Padding = new Padding(18, 10, 18, 8)
        };
        pnlHeader.Controls.Add(new Label
        {
            Text = "ĐỔI MẬT KHẨU TÀI KHOẢN",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 24
        });
        pnlHeader.Controls.Add(new Label
        {
            Text = $"Tài khoản: {AppSession.CurrentAccount?.TenDangNhap} ({AppSession.DisplayName})",
            ForeColor = Color.FromArgb(147, 197, 253),
            Font = new Font("Segoe UI", 8.5f),
            Dock = DockStyle.Bottom,
            Height = 18
        });

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(18) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        AddField(grid, 0, "Mật khẩu cũ:", _txtOld);
        AddField(grid, 1, "Mật khẩu mới:", _txtNew);
        AddField(grid, 2, "Xác nhận mật khẩu:", _txtConfirm);

        var chkShow = new CheckBox { Text = "Hiện mật khẩu", AutoSize = true };
        chkShow.CheckedChanged += (_, _) =>
        {
            foreach (var box in new[] { _txtOld, _txtNew, _txtConfirm })
                box.UseSystemPasswordChar = !chkShow.Checked;
        };
        grid.Controls.Add(chkShow, 1, 3);

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var btnCancel = UiHelper.CreateButton("Hủy", UiHelper.Secondary, 90, 34);
        var btnSave = UiHelper.CreateButton("Lưu mật khẩu", UiHelper.Primary, 125, 34);
        btnCancel.DialogResult = DialogResult.Cancel;
        btnSave.Click += (_, _) => HandleSave();
        flow.Controls.AddRange(new Control[] { btnCancel, btnSave });
        grid.Controls.Add(flow, 0, 4);
        grid.SetColumnSpan(flow, 2);

        Controls.Add(grid);
        Controls.Add(pnlHeader);
        AcceptButton = btnSave;
        CancelButton = btnCancel;
    }

    private static void AddField(TableLayoutPanel grid, int row, string label, TextBox box)
    {
        grid.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = UiHelper.FontBold
        }, 0, row);
        box.Dock = DockStyle.Fill;
        box.MaxLength = 100;
        box.UseSystemPasswordChar = true;
        grid.Controls.Add(box, 1, row);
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
