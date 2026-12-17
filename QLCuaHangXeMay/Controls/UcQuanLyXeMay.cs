using System.Globalization;
using System.Text.RegularExpressions;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Controls;

public class UcQuanLyXeMay : UserControl
{
    private readonly XmlDataService _xmlService = new();
    private readonly XmlValidatorService _validator = new();

    private readonly TextBox _txtMaXe = new();
    private readonly TextBox _txtTenXe = new();
    private readonly ComboBox _cboHangSX = new();
    private readonly ComboBox _cboLoaiXe = new();
    private readonly TextBox _txtMauSac = new();
    private readonly NumericUpDown _numCC = new();
    private readonly NumericUpDown _numNamSX = new();
    private readonly NumericUpDown _numTon = new();
    private readonly NumericUpDown _numGia = new();
    private readonly TextBox _txtMoTa = new();

    private readonly TextBox _txtSearch = new();
    private readonly ComboBox _cboFilterHang = new();
    private readonly DataGridView _dgv = new();
    private readonly Label _lblCount = new();

    private List<XeMay> _allBikes = new();

    public UcQuanLyXeMay()
    {
        InitializeUi();
        LoadData();
        ResetForm();
    }

    private void InitializeUi()
    {
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 252));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // 1. Form nhập liệu
        var pnlForm = UiHelper.CreateCard(new Padding(14), UiHelper.Primary);
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Margin = new Padding(0, 0, 0, 10);

        var gridForm = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 160,
            ColumnCount = 6,
            RowCount = 4
        };
        gridForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126));
        gridForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        gridForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        gridForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        gridForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122));
        gridForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        for (int r = 0; r < 4; r++)
            gridForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        _cboHangSX.Items.AddRange(new object[] { "Honda", "Yamaha", "Suzuki", "Piaggio", "VinFast", "SYM", "Kawasaki" });
        _cboLoaiXe.Items.AddRange(new object[] { "Xe tay ga", "Xe số", "Xe côn tay", "Xe điện", "Xe phân khối lớn" });
        _cboLoaiXe.SelectedIndexChanged += (_, _) => SyncEngineFieldByBikeType();
        _cboLoaiXe.TextChanged += (_, _) => SyncEngineFieldByBikeType();

        _cboHangSX.MaxLength = 60;
        _cboLoaiXe.MaxLength = 50;
        _txtTenXe.MaxLength = 150;
        _txtMauSac.MaxLength = 50;
        _txtMoTa.MaxLength = 300;

        _numCC.Minimum = 0; _numCC.Maximum = 2500; _numCC.Value = 125;
        _numNamSX.Minimum = 2000; _numNamSX.Maximum = DateTime.Now.Year; _numNamSX.Value = DateTime.Now.Year;
        _numTon.Minimum = 0; _numTon.Maximum = 10000; _numTon.Value = 5;
        _numGia.Minimum = 1000000; _numGia.Maximum = 2000000000; _numGia.Increment = 500000; _numGia.ThousandsSeparator = true; _numGia.Value = 35000000;

        _txtMaXe.ReadOnly = true;
        _txtMaXe.BackColor = Color.FromArgb(241, 245, 249);
        _txtMaXe.TabStop = false;

        AddField(gridForm, 0, 0, "Mã xe (tự động):", _txtMaXe);
        AddField(gridForm, 0, 2, "Tên xe (*):", _txtTenXe);
        AddField(gridForm, 0, 4, "Hãng SX (*):", _cboHangSX);

        AddField(gridForm, 1, 0, "Loại xe:", _cboLoaiXe);
        AddField(gridForm, 1, 2, "Màu sắc:", _txtMauSac);
        AddField(gridForm, 1, 4, "Dung tích (cc):", _numCC);

        AddField(gridForm, 2, 0, "Năm SX:", _numNamSX);
        AddField(gridForm, 2, 2, "Số lượng tồn:", _numTon);
        AddField(gridForm, 2, 4, "Giá bán (VNĐ):", _numGia);

        gridForm.Controls.Add(MakeLabel("Mô tả:"), 0, 3);
        _txtMoTa.Dock = DockStyle.Fill;
        _txtMoTa.Margin = new Padding(0, 4, 8, 4);
        gridForm.Controls.Add(_txtMoTa, 1, 3);
        gridForm.SetColumnSpan(_txtMoTa, 5);

        pnlForm.Controls.Add(gridForm);

        var flowActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 46,
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 0)
        };
        var btnAdd = UiHelper.CreateButton("Thêm xe", UiHelper.Success, 105, 34);
        var btnUpdate = UiHelper.CreateButton("Cập nhật", UiHelper.Primary, 105, 34);
        var btnDelete = UiHelper.CreateButton("Xóa xe", UiHelper.Danger, 95, 34);
        var btnReset = UiHelper.CreateButton("Làm mới", UiHelper.Secondary, 95, 34);
        var btnXslt = UiHelper.CreateButton("Xuất Web (XSLT)", Color.FromArgb(14, 116, 144), 140, 34);

        btnAdd.Click += (_, _) => HandleSave(isUpdate: false);
        btnUpdate.Click += (_, _) => HandleSave(isUpdate: true);
        btnDelete.Click += (_, _) => HandleDelete();
        btnReset.Click += (_, _) => ResetForm();
        btnXslt.Click += (_, _) =>
        {
            try { new XsltReportService().TransformAndOpenBrowser("XeMay", _txtSearch.Text.Trim()); }
            catch (Exception ex) { MessageBox.Show($"Lỗi xuất XSLT:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };

        bool canEdit = AppSession.IsAdmin;
        btnAdd.Enabled = canEdit;
        btnUpdate.Enabled = canEdit;
        btnDelete.Enabled = canEdit;
        _txtTenXe.ReadOnly = !canEdit;
        _txtMauSac.ReadOnly = !canEdit;
        _txtMoTa.ReadOnly = !canEdit;
        _cboHangSX.Enabled = canEdit;
        _cboLoaiXe.Enabled = canEdit;
        _numCC.Enabled = canEdit;
        _numNamSX.Enabled = canEdit;
        _numTon.Enabled = canEdit;
        _numGia.Enabled = canEdit;

        flowActions.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnReset, btnXslt });

        if (!canEdit)
        {
            flowActions.Controls.Add(new Label
            {
                Text = "  (Chế độ Nhân viên: chỉ được xem & tra cứu danh sách xe)",
                ForeColor = UiHelper.Warning,
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                AutoSize = true,
                Padding = new Padding(8, 8, 0, 0)
            });
        }

        pnlForm.Controls.Add(flowActions);
        layout.Controls.Add(pnlForm, 0, 0);

        // 2. Thanh tìm kiếm & lọc
        var pnlFilter = UiHelper.CreateCard(new Padding(12, 10, 12, 8));
        pnlFilter.Dock = DockStyle.Fill;
        pnlFilter.Margin = new Padding(0, 0, 0, 10);

        var flowFilter = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        flowFilter.Controls.Add(new Label { Text = "Tìm kiếm (Mã / Tên xe):", AutoSize = true, Margin = new Padding(0, 8, 6, 0), Font = UiHelper.FontBold });
        _txtSearch.Width = 230;
        _txtSearch.Margin = new Padding(0, 4, 8, 0);
        _txtSearch.TextChanged += (_, _) => ApplyFilter();
        flowFilter.Controls.Add(_txtSearch);

        flowFilter.Controls.Add(new Label { Text = "Hãng:", AutoSize = true, Margin = new Padding(6, 8, 6, 0), Font = UiHelper.FontBold });
        _cboFilterHang.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboFilterHang.Width = 140;
        _cboFilterHang.Margin = new Padding(0, 4, 8, 0);
        _cboFilterHang.SelectedIndexChanged += (_, _) => ApplyFilter();
        flowFilter.Controls.Add(_cboFilterHang);

        var btnClearFilter = UiHelper.CreateButton("Hiện tất cả", UiHelper.Secondary, 100, 30);
        btnClearFilter.Margin = new Padding(4, 2, 10, 0);
        btnClearFilter.Click += (_, _) =>
        {
            _txtSearch.Text = string.Empty;
            if (_cboFilterHang.Items.Count > 0) _cboFilterHang.SelectedIndex = 0;
        };
        flowFilter.Controls.Add(btnClearFilter);

        _lblCount.AutoSize = true;
        _lblCount.Font = UiHelper.FontBold;
        _lblCount.ForeColor = UiHelper.Primary;
        _lblCount.Margin = new Padding(6, 8, 0, 0);
        flowFilter.Controls.Add(_lblCount);

        pnlFilter.Controls.Add(flowFilter);
        layout.Controls.Add(pnlFilter, 0, 1);

        // 3. DataGridView
        var pnlGrid = UiHelper.CreateCard(new Padding(10));
        pnlGrid.Dock = DockStyle.Fill;
        _dgv.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgv);
        _dgv.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0) BindSelectedRow(e.RowIndex);
        };
        pnlGrid.Controls.Add(_dgv);
        layout.Controls.Add(pnlGrid, 0, 2);

        Controls.Add(layout);
    }

    private static Label MakeLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = UiHelper.FontBold,
        ForeColor = UiHelper.TextDark
    };

    private static void AddField(TableLayoutPanel panel, int row, int col, string label, Control input)
    {
        panel.Controls.Add(MakeLabel(label), col, row);
        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(0, 4, 12, 4);
        panel.Controls.Add(input, col + 1, row);
    }

    private void LoadData()
    {
        _allBikes = _xmlService.GetAllXeMay();

        string currentBrand = _cboFilterHang.SelectedItem?.ToString() ?? "Tất cả";
        _cboFilterHang.Items.Clear();
        _cboFilterHang.Items.Add("Tất cả");
        foreach (string brand in _allBikes.Select(x => x.HangSX).Distinct().OrderBy(x => x))
            _cboFilterHang.Items.Add(brand);
        _cboFilterHang.SelectedItem = _cboFilterHang.Items.Contains(currentBrand) ? currentBrand : "Tất cả";

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string keyword = _txtSearch.Text.Trim();
        string brand = _cboFilterHang.SelectedItem?.ToString() ?? "Tất cả";

        var filtered = _allBikes.Where(x =>
            (brand == "Tất cả" || x.HangSX.Equals(brand, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(keyword) ||
             x.MaXe.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             x.TenXe.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             x.LoaiXe.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             x.MauSac.Contains(keyword, StringComparison.OrdinalIgnoreCase))
        ).OrderBy(x => x.MaXe, StringComparer.OrdinalIgnoreCase).ToList();

        _dgv.DataSource = filtered.Select(x => new
        {
            x.MaXe,
            x.TenXe,
            x.HangSX,
            x.LoaiXe,
            x.MauSac,
            DungTich = x.DungTichCC == 0 ? "Điện" : $"{x.DungTichCC} cc",
            x.NamSX,
            TonKho = x.SoLuongTon,
            GiaBan = UiHelper.FormatVnd(x.GiaBan),
            x.MoTa
        }).ToList();

        UiHelper.ConfigureColumns(_dgv, new()
        {
            ["MaXe"] = ("Mã xe", 68, DataGridViewContentAlignment.MiddleLeft),
            ["TenXe"] = ("Tên xe", 175, DataGridViewContentAlignment.MiddleLeft),
            ["HangSX"] = ("Hãng SX", 82, DataGridViewContentAlignment.MiddleLeft),
            ["LoaiXe"] = ("Loại xe", 88, DataGridViewContentAlignment.MiddleLeft),
            ["MauSac"] = ("Màu sắc", 85, DataGridViewContentAlignment.MiddleLeft),
            ["DungTich"] = ("Dung tích", 78, DataGridViewContentAlignment.MiddleCenter),
            ["NamSX"] = ("Năm SX", 68, DataGridViewContentAlignment.MiddleCenter),
            ["TonKho"] = ("Tồn kho", 68, DataGridViewContentAlignment.MiddleRight),
            ["GiaBan"] = ("Giá bán", 115, DataGridViewContentAlignment.MiddleRight),
            ["MoTa"] = ("Mô tả", 175, DataGridViewContentAlignment.MiddleLeft)
        });

        _lblCount.Text = $"Hiển thị: {filtered.Count}/{_allBikes.Count} mẫu xe";
    }

    private void BindSelectedRow(int rowIndex)
    {
        string? maXe = _dgv.Rows[rowIndex].Cells["MaXe"].Value?.ToString();
        if (string.IsNullOrEmpty(maXe)) return;
        var xe = _allBikes.FirstOrDefault(x => x.MaXe == maXe);
        if (xe == null) return;

        _txtMaXe.Text = xe.MaXe;
        _txtMaXe.ReadOnly = true;
        _txtTenXe.Text = xe.TenXe;
        _cboHangSX.Text = xe.HangSX;
        _cboLoaiXe.Text = xe.LoaiXe;
        _txtMauSac.Text = xe.MauSac;
        _numCC.Value = Math.Clamp(xe.DungTichCC, (int)_numCC.Minimum, (int)_numCC.Maximum);
        _numNamSX.Value = Math.Clamp(xe.NamSX, (int)_numNamSX.Minimum, (int)_numNamSX.Maximum);
        _numTon.Value = Math.Clamp(xe.SoLuongTon, (int)_numTon.Minimum, (int)_numTon.Maximum);
        _numGia.Value = Math.Clamp(xe.GiaBan, _numGia.Minimum, _numGia.Maximum);
        _txtMoTa.Text = xe.MoTa;
    }

    private void ResetForm()
    {
        _txtMaXe.ReadOnly = true;
        _txtMaXe.Text = _xmlService.GenerateNextId("XeMay", "MaXe", "XE");
        _txtTenXe.Text = string.Empty;
        _cboHangSX.SelectedIndex = 0;
        _cboLoaiXe.SelectedIndex = 0;
        _txtMauSac.Text = string.Empty;
        _numCC.Value = 125;
        _numNamSX.Value = DateTime.Now.Year;
        _numTon.Value = 5;
        _numGia.Value = 35000000;
        _txtMoTa.Text = string.Empty;
    }

    private void HandleSave(bool isUpdate)
    {
        string maXe = _txtMaXe.Text.Trim().ToUpper(CultureInfo.InvariantCulture);
        if (!Regex.IsMatch(maXe, @"^XE[0-9]{3,}$"))
        {
            MessageBox.Show("Mã xe phải theo định dạng XE + ít nhất 3 chữ số (ví dụ: XE011).", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_txtTenXe.Text) || _txtTenXe.Text.Trim().Length < 2)
        {
            MessageBox.Show("Vui lòng nhập Tên xe (tối thiểu 2 ký tự).", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_cboHangSX.Text))
        {
            MessageBox.Show("Vui lòng chọn hoặc nhập Hãng sản xuất.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        int currentYear = DateTime.Now.Year;
        if ((int)_numNamSX.Value < 2000 || (int)_numNamSX.Value > currentYear)
        {
            MessageBox.Show($"Năm sản xuất phải từ 2000 đến năm hiện tại ({currentYear}).", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        bool isElectric = string.Equals(_cboLoaiXe.Text.Trim(), "Xe điện", StringComparison.OrdinalIgnoreCase);
        if (!isElectric && (int)_numCC.Value < 50)
        {
            MessageBox.Show("Xe máy sử dụng động cơ xăng phải có dung tích từ 50 cc trở lên (chỉ Xe điện mới để 0 cc).", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool exists = _xmlService.ExistsByKey("XeMay", "MaXe", maXe);
        if (!isUpdate && exists)
        {
            MessageBox.Show($"Mã xe '{maXe}' đang tồn tại trong hệ thống!\nHãy nhấn 'Làm mới' để sinh mã tự động mới khi thêm, hoặc nhấn 'Cập nhật' để sửa xe đang chọn.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (isUpdate && !exists)
        {
            MessageBox.Show($"Không tìm thấy mã xe '{maXe}' để cập nhật.", "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var xe = new XeMay
        {
            MaXe = maXe,
            TenXe = _txtTenXe.Text.Trim(),
            HangSX = _cboHangSX.Text.Trim(),
            LoaiXe = string.IsNullOrWhiteSpace(_cboLoaiXe.Text) ? "Xe tay ga" : _cboLoaiXe.Text.Trim(),
            MauSac = string.IsNullOrWhiteSpace(_txtMauSac.Text) ? "Đen" : _txtMauSac.Text.Trim(),
            DungTichCC = (int)_numCC.Value,
            NamSX = (int)_numNamSX.Value,
            SoLuongTon = (int)_numTon.Value,
            GiaBan = _numGia.Value,
            MoTa = _txtMoTa.Text.Trim()
        };

        _xmlService.SaveXeMay(xe, isUpdate);

        var check = _validator.ValidateTable("XeMay");
        string msg = isUpdate ? $"Đã cập nhật xe {maXe} vào XeMay.xml." : $"Đã thêm xe {maXe} vào XeMay.xml.";
        if (!check.IsValid)
            msg += "\nCảnh báo XSD: " + string.Join("; ", check.Errors);

        MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadData();
        ResetForm();
    }

    private void SyncEngineFieldByBikeType()
    {
        bool isElectric = string.Equals(_cboLoaiXe.Text.Trim(), "Xe điện", StringComparison.OrdinalIgnoreCase);
        if (isElectric)
        {
            _numCC.Value = 0;
            _numCC.Enabled = false;
        }
        else
        {
            _numCC.Enabled = AppSession.IsAdmin;
            if (_numCC.Value == 0) _numCC.Value = 125;
        }
    }

    private void HandleDelete()
    {
        string maXe = _txtMaXe.Text.Trim();
        if (string.IsNullOrEmpty(maXe) || !_xmlService.ExistsByKey("XeMay", "MaXe", maXe))
        {
            MessageBox.Show("Vui lòng chọn một xe máy trong bảng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_xmlService.ExistsByKey("CTHoaDon", "MaXe", maXe))
        {
            MessageBox.Show($"Không thể xóa xe '{maXe}' vì đã phát sinh trong Chi tiết Hóa đơn (CTHoaDon.xml).", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Bạn có chắc chắn muốn xóa xe '{maXe}' khỏi XeMay.xml?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _xmlService.DeleteRecord("XeMay", "MaXe", maXe);
        MessageBox.Show($"Đã xóa xe {maXe}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadData();
        ResetForm();
    }
}
