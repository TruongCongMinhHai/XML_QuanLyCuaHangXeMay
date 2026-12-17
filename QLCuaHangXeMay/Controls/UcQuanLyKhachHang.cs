using System.Globalization;
using System.Text.RegularExpressions;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Controls;

public class UcQuanLyKhachHang : UserControl
{
    private readonly XmlDataService _xmlService = new();
    private readonly XmlValidatorService _validator = new();

    private readonly TextBox _txtMaKH = new();
    private readonly TextBox _txtHoTen = new();
    private readonly TextBox _txtCCCD = new();
    private readonly TextBox _txtSDT = new();
    private readonly TextBox _txtDiaChi = new();
    private readonly TextBox _txtSearch = new();
    private readonly DataGridView _dgv = new();

    private List<KhachHang> _all = new();

    public UcQuanLyKhachHang()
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

        var pnlForm = UiHelper.CreateCard(new Padding(14), UiHelper.Accent);
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Margin = new Padding(0, 0, 0, 10);

        var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 122, ColumnCount = 4, RowCount = 3 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (int i = 0; i < 3; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        _txtMaKH.ReadOnly = true;
        _txtMaKH.BackColor = Color.FromArgb(241, 245, 249);
        _txtMaKH.TabStop = false;

        _txtHoTen.MaxLength = 100;
        _txtCCCD.MaxLength = 12;
        _txtSDT.MaxLength = 11;
        _txtDiaChi.MaxLength = 200;

        AddField(grid, 0, 0, "Mã KH (tự động):", _txtMaKH);
        AddField(grid, 0, 2, "Họ tên (*):", _txtHoTen);
        AddField(grid, 1, 0, "CCCD (*):", _txtCCCD);
        AddField(grid, 1, 2, "Số ĐT (*):", _txtSDT);
        grid.Controls.Add(new Label { Text = "Địa chỉ:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = UiHelper.FontBold }, 0, 2);
        _txtDiaChi.Dock = DockStyle.Fill;
        _txtDiaChi.Margin = new Padding(0, 4, 14, 4);
        grid.Controls.Add(_txtDiaChi, 1, 2);
        grid.SetColumnSpan(_txtDiaChi, 3);
        pnlForm.Controls.Add(grid);

        var flowBtn = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(0, 6, 0, 0) };
        var btnAdd = UiHelper.CreateButton("Thêm KH", UiHelper.Success, 105, 34);
        var btnUpdate = UiHelper.CreateButton("Cập nhật", UiHelper.Primary, 105, 34);
        var btnDelete = UiHelper.CreateButton("Xóa KH", UiHelper.Danger, 100, 34);
        var btnReset = UiHelper.CreateButton("Làm mới", UiHelper.Secondary, 100, 34);

        btnAdd.Click += (_, _) => HandleSave(false);
        btnUpdate.Click += (_, _) => HandleSave(true);
        btnDelete.Click += (_, _) => HandleDelete();
        btnDelete.Enabled = AppSession.IsAdmin;
        btnReset.Click += (_, _) => ResetForm();

        flowBtn.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnReset });
        pnlForm.Controls.Add(flowBtn);
        layout.Controls.Add(pnlForm, 0, 0);

        var pnlSearch = UiHelper.CreateCard(new Padding(12, 8, 12, 8));
        pnlSearch.Dock = DockStyle.Fill;
        pnlSearch.Margin = new Padding(0, 0, 0, 10);
        var flowSearch = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        flowSearch.Controls.Add(new Label { Text = "Tìm khách hàng (Mã / Họ tên / CCCD / SĐT):", AutoSize = true, Margin = new Padding(0, 7, 8, 0), Font = UiHelper.FontBold });
        _txtSearch.Width = 280;
        _txtSearch.Margin = new Padding(0, 3, 0, 0);
        _txtSearch.TextChanged += (_, _) => ApplyFilter();
        flowSearch.Controls.Add(_txtSearch);
        pnlSearch.Controls.Add(flowSearch);
        layout.Controls.Add(pnlSearch, 0, 1);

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
        _all = _xmlService.GetAllKhachHang();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string kw = _txtSearch.Text.Trim();
        _dgv.DataSource = _all.Where(x =>
            string.IsNullOrEmpty(kw) ||
            x.MaKH.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
            x.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
            x.CCCD.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
            x.SDT.Contains(kw, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.MaKH, StringComparer.OrdinalIgnoreCase)
            .ToList();

        UiHelper.ConfigureColumns(_dgv, new()
        {
            ["MaKH"] = ("Mã KH", 75, DataGridViewContentAlignment.MiddleLeft),
            ["HoTen"] = ("Họ và tên", 160, DataGridViewContentAlignment.MiddleLeft),
            ["CCCD"] = ("Số CCCD", 115, DataGridViewContentAlignment.MiddleCenter),
            ["DiaChi"] = ("Địa chỉ", 220, DataGridViewContentAlignment.MiddleLeft),
            ["SDT"] = ("Số điện thoại", 110, DataGridViewContentAlignment.MiddleCenter)
        });
    }

    private void BindRow(int rowIndex)
    {
        string? ma = _dgv.Rows[rowIndex].Cells["MaKH"].Value?.ToString();
        var kh = _all.FirstOrDefault(x => x.MaKH == ma);
        if (kh == null) return;

        _txtMaKH.Text = kh.MaKH;
        _txtMaKH.ReadOnly = true;
        _txtHoTen.Text = kh.HoTen;
        _txtCCCD.Text = kh.CCCD;
        _txtSDT.Text = kh.SDT;
        _txtDiaChi.Text = kh.DiaChi;
    }

    private void ResetForm()
    {
        _txtMaKH.ReadOnly = true;
        _txtMaKH.Text = _xmlService.GenerateNextId("KhachHang", "MaKH", "KH");
        _txtHoTen.Text = string.Empty;
        _txtCCCD.Text = string.Empty;
        _txtSDT.Text = string.Empty;
        _txtDiaChi.Text = string.Empty;
    }

    private void HandleSave(bool isUpdate)
    {
        string ma = _txtMaKH.Text.Trim().ToUpper(CultureInfo.InvariantCulture);
        if (!Regex.IsMatch(ma, @"^KH[0-9]{3,}$"))
        {
            MessageBox.Show("Mã khách hàng phải có dạng KH001, KH002...", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_txtHoTen.Text) || _txtHoTen.Text.Trim().Length < 2)
        {
            MessageBox.Show("Vui lòng nhập họ tên khách hàng.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string cccd = _txtCCCD.Text.Trim();
        if (!Regex.IsMatch(cccd, @"^[0-9]{9,12}$"))
        {
            MessageBox.Show("Số CCCD/CMND phải gồm từ 9 đến 12 chữ số.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_all.Any(x => x.CCCD.Equals(cccd, StringComparison.OrdinalIgnoreCase) && !x.MaKH.Equals(ma, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show($"Số CCCD '{cccd}' đã tồn tại ở khách hàng khác!", "Trùng CCCD", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string sdt = _txtSDT.Text.Trim();
        if (!Regex.IsMatch(sdt, @"^0[0-9]{9,10}$"))
        {
            MessageBox.Show("Số điện thoại không hợp lệ (bắt đầu bằng 0, 10-11 chữ số).", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_all.Any(x => x.SDT.Equals(sdt, StringComparison.OrdinalIgnoreCase) && !x.MaKH.Equals(ma, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show($"Số điện thoại '{sdt}' đã tồn tại ở khách hàng khác!", "Trùng số điện thoại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool exists = _xmlService.ExistsByKey("KhachHang", "MaKH", ma);
        if (!isUpdate && exists)
        {
            MessageBox.Show($"Mã khách hàng '{ma}' đang tồn tại!\nHãy nhấn 'Làm mới' để sinh mã mới trước khi thêm, hoặc nhấn 'Cập nhật' để sửa.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (isUpdate && !exists)
        {
            MessageBox.Show($"Không tìm thấy khách hàng '{ma}'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var kh = new KhachHang
        {
            MaKH = ma,
            HoTen = _txtHoTen.Text.Trim(),
            CCCD = _txtCCCD.Text.Trim(),
            DiaChi = string.IsNullOrWhiteSpace(_txtDiaChi.Text) ? "Đà Nẵng" : _txtDiaChi.Text.Trim(),
            SDT = _txtSDT.Text.Trim()
        };

        _xmlService.SaveKhachHang(kh, isUpdate);
        var check = _validator.ValidateTable("KhachHang");
        string msg = isUpdate ? $"Đã cập nhật khách hàng {ma}." : $"Đã thêm khách hàng {ma}.";
        if (!check.IsValid) msg += "\nCảnh báo XSD: " + string.Join("; ", check.Errors);
        MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadData();
        ResetForm();
    }

    private void HandleDelete()
    {
        string ma = _txtMaKH.Text.Trim();
        if (string.IsNullOrEmpty(ma) || !_xmlService.ExistsByKey("KhachHang", "MaKH", ma))
        {
            MessageBox.Show("Vui lòng chọn khách hàng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_xmlService.ExistsByKey("HoaDon", "MaKH", ma))
        {
            MessageBox.Show($"Không thể xóa khách hàng '{ma}' vì đã có hóa đơn mua xe.", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show($"Xác nhận xóa khách hàng '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _xmlService.DeleteRecord("KhachHang", "MaKH", ma);
        LoadData();
        ResetForm();
    }
}
