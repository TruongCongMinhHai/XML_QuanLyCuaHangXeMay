using System.Globalization;
using System.Text.RegularExpressions;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Controls;

public class UcQuanLyNhanVien : UserControl
{
    private readonly XmlDataService _xmlService = new();
    private readonly XmlValidatorService _validator = new();

    private readonly TextBox _txtMaNV = new();
    private readonly TextBox _txtHoTen = new();
    private readonly ComboBox _cboChucVu = new();
    private readonly TextBox _txtDiaChi = new();
    private readonly TextBox _txtSDT = new();
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtSearch = new();
    private readonly DataGridView _dgv = new();

    private List<NhanVien> _all = new();

    public UcQuanLyNhanVien()
    {
        InitializeUi();
        LoadData();
        ResetForm();
    }

    private void InitializeUi()
    {
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Form
        var pnlForm = UiHelper.CreateCard(new Padding(14), UiHelper.Purple);
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Margin = new Padding(0, 0, 0, 10);

        var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 122, ColumnCount = 4, RowCount = 3 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (int i = 0; i < 3; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        _cboChucVu.Items.AddRange(new object[] { "Quản lý cửa hàng", "Nhân viên bán hàng", "Kỹ thuật viên", "Kế toán" });
        _cboChucVu.MaxLength = 60;

        _txtMaNV.ReadOnly = true;
        _txtMaNV.BackColor = Color.FromArgb(241, 245, 249);
        _txtMaNV.TabStop = false;

        _txtHoTen.MaxLength = 100;
        _txtDiaChi.MaxLength = 200;
        _txtSDT.MaxLength = 11;
        _txtEmail.MaxLength = 100;

        AddField(grid, 0, 0, "Mã NV (tự động):", _txtMaNV);
        AddField(grid, 0, 2, "Họ tên (*):", _txtHoTen);
        AddField(grid, 1, 0, "Chức vụ:", _cboChucVu);
        AddField(grid, 1, 2, "Số ĐT (*):", _txtSDT);
        AddField(grid, 2, 0, "Địa chỉ:", _txtDiaChi);
        AddField(grid, 2, 2, "Email (*):", _txtEmail);
        pnlForm.Controls.Add(grid);

        var flowBtn = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelper.CreateButton("Thêm NV", UiHelper.Success, 105, 34);
        var btnUpdate = UiHelper.CreateButton("Cập nhật", UiHelper.Primary, 105, 34);
        var btnDelete = UiHelper.CreateButton("Xóa NV", UiHelper.Danger, 100, 34);
        var btnReset = UiHelper.CreateButton("Làm mới", UiHelper.Secondary, 100, 34);

        btnAdd.Click += (_, _) => HandleSave(false);
        btnUpdate.Click += (_, _) => HandleSave(true);
        btnDelete.Click += (_, _) => HandleDelete();
        btnReset.Click += (_, _) => ResetForm();

        flowBtn.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnReset });
        pnlForm.Controls.Add(flowBtn);
        layout.Controls.Add(pnlForm, 0, 0);

        // Search
        var pnlSearch = UiHelper.CreateCard(new Padding(12, 8, 12, 8));
        pnlSearch.Dock = DockStyle.Fill;
        pnlSearch.Margin = new Padding(0, 0, 0, 10);
        var flowSearch = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        flowSearch.Controls.Add(new Label { Text = "Tìm nhân viên (Mã / Tên / SĐT):", AutoSize = true, Margin = new Padding(0, 7, 8, 0), Font = UiHelper.FontBold });
        _txtSearch.Width = 280;
        _txtSearch.Margin = new Padding(0, 3, 0, 0);
        _txtSearch.TextChanged += (_, _) => ApplyFilter();
        flowSearch.Controls.Add(_txtSearch);
        pnlSearch.Controls.Add(flowSearch);
        layout.Controls.Add(pnlSearch, 0, 1);

        // Grid
        var pnlGrid = UiHelper.CreateCard(new Padding(10));
        pnlGrid.Dock = DockStyle.Fill;
        _dgv.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgv);
        _dgv.CellClick += (_, e) => { if (e.RowIndex >= 0) BindRow(e.RowIndex); };
        pnlGrid.Controls.Add(_dgv);
        layout.Controls.Add(pnlGrid, 0, 2);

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
        _all = _xmlService.GetAllNhanVien();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string kw = _txtSearch.Text.Trim();
        var filtered = _all.Where(x =>
            string.IsNullOrEmpty(kw) ||
            x.MaNV.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
            x.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
            x.SDT.Contains(kw, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.MaNV, StringComparer.OrdinalIgnoreCase)
            .ToList();

        _dgv.DataSource = filtered;

        UiHelper.ConfigureColumns(_dgv, new()
        {
            ["MaNV"] = ("Mã NV", 70, DataGridViewContentAlignment.MiddleLeft),
            ["HoTen"] = ("Họ và tên", 150, DataGridViewContentAlignment.MiddleLeft),
            ["ChucVu"] = ("Chức vụ", 125, DataGridViewContentAlignment.MiddleLeft),
            ["DiaChi"] = ("Địa chỉ", 200, DataGridViewContentAlignment.MiddleLeft),
            ["SDT"] = ("Số điện thoại", 105, DataGridViewContentAlignment.MiddleCenter),
            ["Email"] = ("Email", 155, DataGridViewContentAlignment.MiddleLeft)
        });
    }

    private void BindRow(int rowIndex)
    {
        string? ma = _dgv.Rows[rowIndex].Cells["MaNV"].Value?.ToString();
        var nv = _all.FirstOrDefault(x => x.MaNV == ma);
        if (nv == null) return;

        _txtMaNV.Text = nv.MaNV;
        _txtMaNV.ReadOnly = true;
        _txtHoTen.Text = nv.HoTen;
        _cboChucVu.Text = nv.ChucVu;
        _txtDiaChi.Text = nv.DiaChi;
        _txtSDT.Text = nv.SDT;
        _txtEmail.Text = nv.Email;
    }

    private void ResetForm()
    {
        _txtMaNV.ReadOnly = true;
        _txtMaNV.Text = _xmlService.GenerateNextId("NhanVien", "MaNV", "NV");
        _txtHoTen.Text = string.Empty;
        _cboChucVu.SelectedIndex = 1;
        _txtDiaChi.Text = string.Empty;
        _txtSDT.Text = string.Empty;
        _txtEmail.Text = string.Empty;
    }

    private void HandleSave(bool isUpdate)
    {
        string ma = _txtMaNV.Text.Trim().ToUpper(CultureInfo.InvariantCulture);
        if (!Regex.IsMatch(ma, @"^NV[0-9]{3,}$"))
        {
            MessageBox.Show("Mã nhân viên phải có dạng NV001, NV002...", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_txtHoTen.Text) || _txtHoTen.Text.Trim().Length < 2)
        {
            MessageBox.Show("Vui lòng nhập họ tên nhân viên.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string sdt = _txtSDT.Text.Trim();
        if (!Regex.IsMatch(sdt, @"^0[0-9]{9,10}$"))
        {
            MessageBox.Show("Số điện thoại không hợp lệ (bắt đầu bằng 0, gồm 10-11 chữ số).", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_all.Any(x => x.SDT.Equals(sdt, StringComparison.OrdinalIgnoreCase) && !x.MaNV.Equals(ma, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show($"Số điện thoại '{sdt}' đã được sử dụng cho nhân viên khác!", "Trùng số điện thoại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string email = _txtEmail.Text.Trim();
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            MessageBox.Show("Địa chỉ Email không hợp lệ.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_all.Any(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && !x.MaNV.Equals(ma, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show($"Email '{email}' đã được sử dụng cho nhân viên khác!", "Trùng Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool exists = _xmlService.ExistsByKey("NhanVien", "MaNV", ma);
        if (!isUpdate && exists)
        {
            MessageBox.Show($"Mã nhân viên '{ma}' đang tồn tại!\nHãy nhấn 'Làm mới' để sinh mã mới trước khi thêm, hoặc nhấn 'Cập nhật' để sửa.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (isUpdate && !exists)
        {
            MessageBox.Show($"Không tìm thấy nhân viên '{ma}' để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var nv = new NhanVien
        {
            MaNV = ma,
            HoTen = _txtHoTen.Text.Trim(),
            ChucVu = string.IsNullOrWhiteSpace(_cboChucVu.Text) ? "Nhân viên bán hàng" : _cboChucVu.Text.Trim(),
            DiaChi = string.IsNullOrWhiteSpace(_txtDiaChi.Text) ? "Đà Nẵng" : _txtDiaChi.Text.Trim(),
            SDT = _txtSDT.Text.Trim(),
            Email = _txtEmail.Text.Trim()
        };

        _xmlService.SaveNhanVien(nv, isUpdate);
        if (isUpdate && AppSession.CurrentAccount != null &&
            string.Equals(nv.MaNV, AppSession.CurrentAccount.MaNV, StringComparison.OrdinalIgnoreCase))
        {
            AppSession.SignIn(AppSession.CurrentAccount, nv);
        }
        var check = _validator.ValidateTable("NhanVien");
        string msg = isUpdate ? $"Đã cập nhật nhân viên {ma}." : $"Đã thêm nhân viên {ma}.";
        if (!check.IsValid) msg += "\nCảnh báo XSD: " + string.Join("; ", check.Errors);
        MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadData();
        ResetForm();
    }

    private void HandleDelete()
    {
        string ma = _txtMaNV.Text.Trim();
        if (string.IsNullOrEmpty(ma) || !_xmlService.ExistsByKey("NhanVien", "MaNV", ma))
        {
            MessageBox.Show("Vui lòng chọn nhân viên cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_xmlService.ExistsByKey("TaiKhoan", "MaNV", ma) || _xmlService.ExistsByKey("HoaDon", "MaNV", ma))
        {
            MessageBox.Show($"Không thể xóa nhân viên '{ma}' vì đang liên kết với Tài khoản hoặc Hóa đơn.", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show($"Xác nhận xóa nhân viên '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _xmlService.DeleteRecord("NhanVien", "MaNV", ma);
        LoadData();
        ResetForm();
    }
}
