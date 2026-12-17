using System.Text.RegularExpressions;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Controls;

public class UcQuanLyTaiKhoan : UserControl
{
    private readonly XmlDataService _xmlService = new();
    private readonly XmlValidatorService _validator = new();

    private readonly TextBox _txtUsername = new();
    private readonly TextBox _txtPassword = new();
    private readonly ComboBox _cboQuyen = new();
    private readonly ComboBox _cboNhanVien = new();
    private readonly ComboBox _cboTrangThai = new();
    private readonly DataGridView _dgv = new();

    private List<TaiKhoan> _accounts = new();
    private List<NhanVien> _employees = new();

    public UcQuanLyTaiKhoan()
    {
        InitializeUi();
        LoadData();
        ResetForm();
    }

    private void InitializeUi()
    {
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 212));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var pnlForm = UiHelper.CreateCard(new Padding(14), UiHelper.Warning);
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Margin = new Padding(0, 0, 0, 12);

        var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 122, ColumnCount = 4, RowCount = 3 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (int i = 0; i < 3; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        _cboQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboQuyen.Items.AddRange(new object[] { "Admin", "NhanVien" });

        _cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;

        _cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Khóa" });

        _txtUsername.MaxLength = 50;
        _txtPassword.MaxLength = 100;
        _txtPassword.UseSystemPasswordChar = true;

        AddField(grid, 0, 0, "Tên đăng nhập:", _txtUsername);
        AddField(grid, 0, 2, "Mật khẩu:", _txtPassword);
        AddField(grid, 1, 0, "Quyền hạn:", _cboQuyen);
        AddField(grid, 1, 2, "Nhân viên:", _cboNhanVien);
        AddField(grid, 2, 0, "Trạng thái:", _cboTrangThai);
        var chkShowPass = new CheckBox
        {
            Text = "Hiện mật khẩu",
            AutoSize = true,
            Dock = DockStyle.Left,
            Margin = new Padding(0, 8, 0, 0)
        };
        chkShowPass.CheckedChanged += (_, _) => _txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;
        grid.Controls.Add(chkShowPass, 3, 2);
        pnlForm.Controls.Add(grid);

        var flowBtn = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelper.CreateButton("Thêm TK", UiHelper.Success, 105, 34);
        var btnUpdate = UiHelper.CreateButton("Cập nhật", UiHelper.Primary, 105, 34);
        var btnDelete = UiHelper.CreateButton("Xóa TK", UiHelper.Danger, 100, 34);
        var btnReset = UiHelper.CreateButton("Làm mới", UiHelper.Secondary, 100, 34);

        btnAdd.Click += (_, _) => HandleSave(false);
        btnUpdate.Click += (_, _) => HandleSave(true);
        btnDelete.Click += (_, _) => HandleDelete();
        btnReset.Click += (_, _) => ResetForm();

        flowBtn.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnReset });
        pnlForm.Controls.Add(flowBtn);
        layout.Controls.Add(pnlForm, 0, 0);

        var pnlGrid = UiHelper.CreateCard(new Padding(10));
        pnlGrid.Dock = DockStyle.Fill;
        _dgv.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgv);
        _dgv.CellClick += (_, e) => { if (e.RowIndex >= 0) BindRow(e.RowIndex); };
        pnlGrid.Controls.Add(_dgv);
        layout.Controls.Add(pnlGrid, 0, 1);

        Controls.Add(layout);
    }

    private static void AddField(TableLayoutPanel grid, int row, int col, string label, Control ctrl)
    {
        grid.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = UiHelper.FontBold
        }, col, row);
        ctrl.Dock = DockStyle.Fill;
        ctrl.Margin = new Padding(0, 4, 14, 4);
        grid.Controls.Add(ctrl, col + 1, row);
    }

    private void LoadData()
    {
        _employees = _xmlService.GetAllNhanVien();
        _accounts = _xmlService.GetAllTaiKhoan();

        _cboNhanVien.DataSource = null;
        _cboNhanVien.DataSource = _employees.Select(nv => new { nv.MaNV, Display = $"{nv.MaNV} - {nv.HoTen}" }).ToList();
        _cboNhanVien.ValueMember = "MaNV";
        _cboNhanVien.DisplayMember = "Display";

        var nvMap = _employees.ToDictionary(n => n.MaNV, n => n.HoTen);
        _dgv.DataSource = _accounts.Select(a => new
        {
            a.TenDangNhap,
            MatKhau = new string('•', a.MatKhau.Length),
            a.Quyen,
            a.MaNV,
            TenNhanVien = nvMap.GetValueOrDefault(a.MaNV, ""),
            a.TrangThai
        }).ToList();

        UiHelper.ConfigureColumns(_dgv, new()
        {
            ["TenDangNhap"] = ("Tên đăng nhập", 120, DataGridViewContentAlignment.MiddleLeft),
            ["MatKhau"] = ("Mật khẩu", 90, DataGridViewContentAlignment.MiddleCenter),
            ["Quyen"] = ("Quyền hạn", 95, DataGridViewContentAlignment.MiddleCenter),
            ["MaNV"] = ("Mã NV", 75, DataGridViewContentAlignment.MiddleCenter),
            ["TenNhanVien"] = ("Tên nhân viên", 170, DataGridViewContentAlignment.MiddleLeft),
            ["TrangThai"] = ("Trạng thái", 105, DataGridViewContentAlignment.MiddleCenter)
        });
    }

    private void BindRow(int rowIndex)
    {
        string? user = _dgv.Rows[rowIndex].Cells["TenDangNhap"].Value?.ToString();
        var tk = _accounts.FirstOrDefault(x => x.TenDangNhap == user);
        if (tk == null) return;

        _txtUsername.Text = tk.TenDangNhap;
        _txtUsername.ReadOnly = true;
        _txtPassword.Text = tk.MatKhau;
        _cboQuyen.SelectedItem = tk.Quyen;
        _cboNhanVien.SelectedValue = tk.MaNV;
        _cboTrangThai.SelectedItem = tk.TrangThai;
    }

    private void ResetForm()
    {
        _txtUsername.ReadOnly = false;
        _txtUsername.Text = string.Empty;
        _txtPassword.Text = "123456";
        _cboQuyen.SelectedIndex = 1;
        if (_cboNhanVien.Items.Count > 0) _cboNhanVien.SelectedIndex = 0;
        _cboTrangThai.SelectedIndex = 0;
    }

    private void HandleSave(bool isUpdate)
    {
        string user = _txtUsername.Text.Trim();
        string pass = _txtPassword.Text.Trim();
        if (!Regex.IsMatch(user, @"^[A-Za-z0-9_.-]{3,50}$"))
        {
            MessageBox.Show("Tên đăng nhập dài 3–50 ký tự, chỉ gồm chữ không dấu, số và ký tự (_ . -), không có khoảng trắng.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (pass.Length < 4)
        {
            MessageBox.Show("Mật khẩu phải có ít nhất 4 ký tự.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string quyen = _cboQuyen.SelectedItem?.ToString() ?? "NhanVien";
        string trangThai = _cboTrangThai.SelectedItem?.ToString() ?? "Hoạt động";
        if (isUpdate && string.Equals(user, AppSession.CurrentAccount?.TenDangNhap, StringComparison.OrdinalIgnoreCase))
        {
            if (!string.Equals(quyen, "Admin", StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(trangThai, "Hoạt động", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể tự khóa hoặc tự hạ quyền tài khoản Admin đang đăng nhập!", "Bảo vệ tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        string maNV = _cboNhanVien.SelectedValue?.ToString() ?? string.Empty;
        if (string.IsNullOrEmpty(maNV))
        {
            MessageBox.Show("Vui lòng chọn nhân viên sở hữu tài khoản.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var otherAccount = _accounts.FirstOrDefault(a =>
            a.MaNV.Equals(maNV, StringComparison.OrdinalIgnoreCase) &&
            !a.TenDangNhap.Equals(user, StringComparison.OrdinalIgnoreCase));
        if (otherAccount != null)
        {
            MessageBox.Show($"Nhân viên {maNV} đã có tài khoản '{otherAccount.TenDangNhap}'. Mỗi nhân viên chỉ được cấp 1 tài khoản.", "Trùng nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool exists = _xmlService.ExistsByKey("TaiKhoan", "TenDangNhap", user);
        if (!isUpdate && exists)
        {
            MessageBox.Show($"Tên đăng nhập '{user}' đã tồn tại!", "Trùng khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (isUpdate && !exists)
        {
            MessageBox.Show($"Không tìm thấy tài khoản '{user}'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var tk = new TaiKhoan
        {
            TenDangNhap = user,
            MatKhau = pass,
            Quyen = _cboQuyen.SelectedItem?.ToString() ?? "NhanVien",
            MaNV = maNV,
            TrangThai = _cboTrangThai.SelectedItem?.ToString() ?? "Hoạt động"
        };

        _xmlService.SaveTaiKhoan(tk, isUpdate);
        if (isUpdate && string.Equals(user, AppSession.CurrentAccount?.TenDangNhap, StringComparison.OrdinalIgnoreCase))
            AppSession.SignIn(tk, _xmlService.GetNhanVienByMa(tk.MaNV));
        var check = _validator.ValidateTable("TaiKhoan");
        string msg = isUpdate ? $"Đã cập nhật tài khoản '{user}'." : $"Đã tạo tài khoản '{user}'.";
        if (!check.IsValid) msg += "\nCảnh báo XSD: " + string.Join("; ", check.Errors);
        MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadData();
        ResetForm();
    }

    private void HandleDelete()
    {
        string user = _txtUsername.Text.Trim();
        if (string.IsNullOrEmpty(user) || !_xmlService.ExistsByKey("TaiKhoan", "TenDangNhap", user))
        {
            MessageBox.Show("Vui lòng chọn tài khoản cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.Equals(user, AppSession.CurrentAccount?.TenDangNhap, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Không thể xóa tài khoản đang đăng nhập hiện tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show($"Xác nhận xóa tài khoản '{user}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _xmlService.DeleteRecord("TaiKhoan", "TenDangNhap", user);
        LoadData();
        ResetForm();
    }
}
