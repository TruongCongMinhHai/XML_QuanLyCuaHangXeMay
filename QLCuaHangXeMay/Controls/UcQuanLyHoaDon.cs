using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Controls;

public class UcQuanLyHoaDon : UserControl
{
    private readonly XmlDataService _xmlService = new();
    private readonly XmlValidatorService _validator = new();

    // Form lập hóa đơn mới
    private readonly TextBox _txtMaHD = new();
    private readonly ComboBox _cboKhachHang = new();
    private readonly ComboBox _cboNhanVien = new();
    private readonly DateTimePicker _dtpNgayLap = new();
    private readonly TextBox _txtGhiChu = new();
    private readonly ComboBox _cboXeMay = new();
    private readonly NumericUpDown _numSoLuong = new();
    private readonly DataGridView _dgvCart = new();
    private readonly Label _lblTongTien = new();

    // Danh sách & chi tiết hóa đơn đã lưu
    private readonly TextBox _txtSearchHD = new();
    private readonly DataGridView _dgvHoaDon = new();
    private readonly DataGridView _dgvChiTiet = new();
    private readonly Label _lblSelectedHD = new();

    private List<XeMay> _bikes = new();
    private List<KhachHang> _customers = new();
    private List<NhanVien> _employees = new();
    private List<HoaDon> _invoices = new();
    private readonly List<CartItem> _cart = new();

    private sealed class CartItem
    {
        public string MaXe { get; set; } = string.Empty;
        public string TenXe { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    public UcQuanLyHoaDon()
    {
        InitializeUi();
        ReloadMasterData();
        ResetNewInvoice();
    }

    private void InitializeUi()
    {
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        // Chia đều 2 khu vực Trái (Lập hóa đơn) và Phải (Danh sách & Chi tiết) đúng tỉ lệ 50% / 50%
        var mainColumns = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiHelper.PageBg
        };
        mainColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        mainColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        mainColumns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // ==================== PANEL TRÁI: LẬP HÓA ĐƠN MỚI ====================
        var leftCard = UiHelper.CreateCard(new Padding(14), UiHelper.Success);
        leftCard.Dock = DockStyle.Fill;
        leftCard.Margin = new Padding(0, 0, 6, 0);

        var leftLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 5, ColumnCount = 1 };
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 178));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));

        leftLayout.Controls.Add(new Label
        {
            Text = "Lập Hóa Đơn Bán Xe Mới",
            Font = UiHelper.FontSubHeading,
            ForeColor = UiHelper.Primary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        // Thông tin chung hóa đơn
        var infoGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5 };
        infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        infoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 5; i++) infoGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

        _txtMaHD.ReadOnly = true;
        _txtMaHD.BackColor = Color.FromArgb(241, 245, 249);
        _txtMaHD.TabStop = false;
        _cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboNhanVien.Enabled = AppSession.IsAdmin;
        _dtpNgayLap.Format = DateTimePickerFormat.Custom;
        _dtpNgayLap.CustomFormat = "yyyy-MM-dd";
        _dtpNgayLap.MinDate = new DateTime(2000, 1, 1);
        _dtpNgayLap.MaxDate = DateTime.Today;
        _txtGhiChu.MaxLength = 250;

        AddRow(infoGrid, 0, "Mã hóa đơn:", _txtMaHD);
        AddRow(infoGrid, 1, "Khách hàng:", _cboKhachHang);
        AddRow(infoGrid, 2, "Nhân viên:", _cboNhanVien);
        AddRow(infoGrid, 3, "Ngày lập:", _dtpNgayLap);
        AddRow(infoGrid, 4, "Ghi chú:", _txtGhiChu);
        leftLayout.Controls.Add(infoGrid, 0, 1);

        // Chọn xe thêm vào giỏ (TableLayoutPanel 3 cột thẳng hàng, không lệch nút)
        var pickGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            Padding = new Padding(0, 4, 0, 4)
        };
        pickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        pickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 74));
        pickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pickGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        pickGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        pickGrid.Controls.Add(new Label { Text = "Chọn xe máy:", Font = UiHelper.FontBold, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 0);
        pickGrid.Controls.Add(new Label { Text = "SL:", Font = UiHelper.FontBold, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 1, 0);

        _cboXeMay.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboXeMay.Dock = DockStyle.Fill;
        _cboXeMay.Margin = new Padding(0, 4, 8, 0);
        pickGrid.Controls.Add(_cboXeMay, 0, 1);

        _numSoLuong.Minimum = 1;
        _numSoLuong.Maximum = 100;
        _numSoLuong.Value = 1;
        _numSoLuong.Dock = DockStyle.Fill;
        _numSoLuong.Margin = new Padding(0, 4, 8, 0);
        pickGrid.Controls.Add(_numSoLuong, 1, 1);

        var btnAddCart = UiHelper.CreateButton("+ Thêm xe", UiHelper.Success, 100, 32);
        btnAddCart.Margin = new Padding(0, 2, 0, 0);
        btnAddCart.Click += (_, _) => HandleAddToCart();
        pickGrid.Controls.Add(btnAddCart, 2, 1);
        leftLayout.Controls.Add(pickGrid, 0, 2);

        // Bảng giỏ hàng
        _dgvCart.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvCart, allowSort: false);
        leftLayout.Controls.Add(_dgvCart, 0, 3);

        // Tổng tiền & nút lưu
        var pnlFooter = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        _lblTongTien.Text = "Tổng tiền: 0 ₫";
        _lblTongTien.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        _lblTongTien.ForeColor = UiHelper.Danger;
        _lblTongTien.Dock = DockStyle.Top;
        _lblTongTien.Height = 32;
        _lblTongTien.TextAlign = ContentAlignment.MiddleLeft;
        pnlFooter.Controls.Add(_lblTongTien);

        var flowSave = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, WrapContents = false };
        var btnSaveHD = UiHelper.CreateButton("Lưu Hóa đơn", UiHelper.Primary, 120, 35);
        var btnRemoveLine = UiHelper.CreateButton("Xóa dòng chọn", UiHelper.Warning, 120, 35);
        var btnClearCart = UiHelper.CreateButton("Hủy / Mới", UiHelper.Secondary, 95, 35);

        btnSaveHD.Click += (_, _) => HandleSaveInvoice();
        btnRemoveLine.Click += (_, _) => HandleRemoveCartLine();
        btnClearCart.Click += (_, _) => ResetNewInvoice();

        flowSave.Controls.AddRange(new Control[] { btnSaveHD, btnRemoveLine, btnClearCart });
        pnlFooter.Controls.Add(flowSave);
        leftLayout.Controls.Add(pnlFooter, 0, 4);

        leftCard.Controls.Add(leftLayout);
        mainColumns.Controls.Add(leftCard, 0, 0);

        // ==================== PANEL PHẢI: DANH SÁCH & CHI TIẾT ====================
        var rightLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            Margin = new Padding(6, 0, 0, 0)
        };
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        // Danh sách hóa đơn
        var pnlInvoices = UiHelper.CreateCard(new Padding(12), UiHelper.Primary);
        pnlInvoices.Dock = DockStyle.Fill;
        pnlInvoices.Margin = new Padding(0, 0, 0, 10);

        var topInvBar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 44,
            ColumnCount = 4,
            RowCount = 1,
            Padding = new Padding(0, 0, 0, 6)
        };
        topInvBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topInvBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        topInvBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topInvBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        topInvBar.Controls.Add(new Label
        {
            Text = "Danh sách Hóa đơn:",
            Font = UiHelper.FontSubHeading,
            AutoSize = true,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 10, 0)
        }, 0, 0);

        _txtSearchHD.PlaceholderText = "Tìm Mã HD / Khách hàng...";
        _txtSearchHD.Dock = DockStyle.Fill;
        _txtSearchHD.Margin = new Padding(0, 5, 10, 0);
        _txtSearchHD.TextChanged += (_, _) => BindInvoiceGrid();
        topInvBar.Controls.Add(_txtSearchHD, 1, 0);

        var btnPrintXslt = UiHelper.CreateButton("In HĐ (XSLT)", Color.FromArgb(14, 116, 144), 110, 32);
        btnPrintXslt.Margin = new Padding(0, 2, 6, 0);
        btnPrintXslt.Click += (_, _) =>
        {
            string maHd = _dgvHoaDon.CurrentRow?.Cells["MaHD"].Value?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(maHd))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trong danh sách để xem/in (XSLT).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try { new XsltReportService().TransformAndOpenBrowser("CTHoaDon", maHd); }
            catch (Exception ex) { MessageBox.Show($"Lỗi xuất XSLT:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };
        topInvBar.Controls.Add(btnPrintXslt, 2, 0);

        var btnDeleteHD = UiHelper.CreateButton("Xóa HĐ", UiHelper.Danger, 82, 32);
        btnDeleteHD.Margin = new Padding(0, 2, 0, 0);
        btnDeleteHD.Enabled = AppSession.IsAdmin;
        btnDeleteHD.Click += (_, _) => HandleDeleteInvoice();
        topInvBar.Controls.Add(btnDeleteHD, 3, 0);

        _dgvHoaDon.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvHoaDon);
        _dgvHoaDon.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0) ShowInvoiceDetails(e.RowIndex);
        };
        _dgvHoaDon.SelectionChanged += (_, _) =>
        {
            if (_dgvHoaDon.CurrentRow != null && _dgvHoaDon.CurrentRow.Index >= 0)
                ShowInvoiceDetails(_dgvHoaDon.CurrentRow.Index);
        };

        pnlInvoices.Controls.Add(_dgvHoaDon);
        pnlInvoices.Controls.Add(topInvBar);
        _dgvHoaDon.BringToFront();
        rightLayout.Controls.Add(pnlInvoices, 0, 0);

        // Chi tiết hóa đơn
        var pnlDetails = UiHelper.CreateCard(new Padding(12));
        pnlDetails.Dock = DockStyle.Fill;

        _lblSelectedHD.Text = "Chi tiết Hóa đơn (chọn 1 hóa đơn ở bảng trên)";
        _lblSelectedHD.Font = UiHelper.FontSubHeading;
        _lblSelectedHD.ForeColor = UiHelper.TextDark;
        _lblSelectedHD.Dock = DockStyle.Top;
        _lblSelectedHD.Height = 32;

        _dgvChiTiet.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvChiTiet);

        pnlDetails.Controls.Add(_dgvChiTiet);
        pnlDetails.Controls.Add(_lblSelectedHD);
        _dgvChiTiet.BringToFront();
        rightLayout.Controls.Add(pnlDetails, 0, 1);

        mainColumns.Controls.Add(rightLayout, 1, 0);
        Controls.Add(mainColumns);
    }

    private static void AddRow(TableLayoutPanel grid, int row, string label, Control ctrl)
    {
        grid.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = UiHelper.FontBold
        }, 0, row);
        ctrl.Dock = DockStyle.Fill;
        ctrl.Margin = new Padding(0, 3, 0, 3);
        grid.Controls.Add(ctrl, 1, row);
    }

    private void ReloadMasterData()
    {
        _bikes = _xmlService.GetAllXeMay();
        _customers = _xmlService.GetAllKhachHang();
        _employees = _xmlService.GetAllNhanVien();
        _invoices = _xmlService.GetAllHoaDon();

        _cboKhachHang.DataSource = null;
        _cboKhachHang.DataSource = _customers.Select(c => new { c.MaKH, Display = $"{c.MaKH} - {c.HoTen} ({c.SDT})" }).ToList();
        _cboKhachHang.ValueMember = "MaKH";
        _cboKhachHang.DisplayMember = "Display";

        _cboNhanVien.DataSource = null;
        _cboNhanVien.DataSource = _employees.Select(e => new { e.MaNV, Display = $"{e.MaNV} - {e.HoTen}" }).ToList();
        _cboNhanVien.ValueMember = "MaNV";
        _cboNhanVien.DisplayMember = "Display";
        if (AppSession.CurrentEmployee != null)
            _cboNhanVien.SelectedValue = AppSession.CurrentEmployee.MaNV;

        _cboXeMay.DataSource = null;
        _cboXeMay.DataSource = _bikes.Select(b => new
        {
            b.MaXe,
            Display = $"{b.MaXe} - {b.TenXe} | Tồn: {b.SoLuongTon} | {UiHelper.FormatVnd(b.GiaBan)}"
        }).ToList();
        _cboXeMay.ValueMember = "MaXe";
        _cboXeMay.DisplayMember = "Display";

        BindInvoiceGrid();
    }

    private void BindInvoiceGrid()
    {
        string kw = _txtSearchHD.Text.Trim();
        var custMap = _customers.ToDictionary(c => c.MaKH, c => c.HoTen);
        var empMap = _employees.ToDictionary(e => e.MaNV, e => e.HoTen);

        var rows = _invoices
            .OrderByDescending(h => h.MaHD)
            .Select(h => new
            {
                h.MaHD,
                h.NgayLap,
                KhachHang = custMap.GetValueOrDefault(h.MaKH, h.MaKH),
                NhanVien = empMap.GetValueOrDefault(h.MaNV, h.MaNV),
                TongTien = UiHelper.FormatVnd(h.TongTien),
                h.GhiChu
            })
            .Where(r => string.IsNullOrEmpty(kw) ||
                        r.MaHD.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        r.KhachHang.Contains(kw, StringComparison.OrdinalIgnoreCase))
            .ToList();

        _dgvHoaDon.DataSource = rows;
        UiHelper.ConfigureColumns(_dgvHoaDon, new()
        {
            ["MaHD"] = ("Mã HĐ", 68, DataGridViewContentAlignment.MiddleLeft),
            ["NgayLap"] = ("Ngày lập", 88, DataGridViewContentAlignment.MiddleCenter),
            ["KhachHang"] = ("Khách hàng", 135, DataGridViewContentAlignment.MiddleLeft),
            ["NhanVien"] = ("Nhân viên", 130, DataGridViewContentAlignment.MiddleLeft),
            ["TongTien"] = ("Tổng tiền", 115, DataGridViewContentAlignment.MiddleRight),
            ["GhiChu"] = ("Ghi chú", 160, DataGridViewContentAlignment.MiddleLeft)
        });
        if (rows.Count > 0)
            ShowInvoiceDetails(0);
        else
            _dgvChiTiet.DataSource = null;
    }

    private void ShowInvoiceDetails(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _dgvHoaDon.Rows.Count) return;
        string? maHD = _dgvHoaDon.Rows[rowIndex].Cells["MaHD"].Value?.ToString();
        if (string.IsNullOrEmpty(maHD)) return;

        var bikeMap = _bikes.ToDictionary(b => b.MaXe, b => b.TenXe);
        var details = _xmlService.GetAllCTHoaDon(maHD);
        _lblSelectedHD.Text = $"Chi tiết Hóa đơn: {maHD} ({details.Count} dòng xe)";
        _dgvChiTiet.DataSource = details.Select(d => new
        {
            d.MaHD,
            d.MaXe,
            TenXe = bikeMap.GetValueOrDefault(d.MaXe, d.MaXe),
            d.SoLuong,
            DonGia = UiHelper.FormatVnd(d.DonGia),
            ThanhTien = UiHelper.FormatVnd(d.ThanhTien)
        }).ToList();

        UiHelper.ConfigureColumns(_dgvChiTiet, new()
        {
            ["MaHD"] = ("Mã HĐ", 70, DataGridViewContentAlignment.MiddleLeft),
            ["MaXe"] = ("Mã xe", 68, DataGridViewContentAlignment.MiddleLeft),
            ["TenXe"] = ("Tên xe máy", 195, DataGridViewContentAlignment.MiddleLeft),
            ["SoLuong"] = ("SL", 50, DataGridViewContentAlignment.MiddleCenter),
            ["DonGia"] = ("Đơn giá", 115, DataGridViewContentAlignment.MiddleRight),
            ["ThanhTien"] = ("Thành tiền", 120, DataGridViewContentAlignment.MiddleRight)
        });
    }

    private void ResetNewInvoice()
    {
        _txtMaHD.Text = _xmlService.GenerateSequentialId("HoaDon", "MaHD", "HD");
        _dtpNgayLap.Value = DateTime.Today;
        _txtGhiChu.Text = string.Empty;
        _numSoLuong.Value = 1;
        _cart.Clear();
        RefreshCart();
    }

    private void HandleAddToCart()
    {
        string maXe = _cboXeMay.SelectedValue?.ToString() ?? string.Empty;
        var bike = _bikes.FirstOrDefault(b => b.MaXe == maXe);
        if (bike == null) return;

        if (bike.SoLuongTon <= 0)
        {
            MessageBox.Show($"Xe '{bike.TenXe}' hiện đã hết hàng (tồn kho = 0)!", "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int qty = (int)_numSoLuong.Value;
        var existing = _cart.FirstOrDefault(c => c.MaXe == maXe);
        int totalQty = (existing?.SoLuong ?? 0) + qty;

        if (totalQty > bike.SoLuongTon)
        {
            MessageBox.Show($"Xe '{bike.TenXe}' chỉ còn tồn {bike.SoLuongTon} chiếc, không đủ số lượng {totalQty}!", "Không đủ tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (existing != null)
            existing.SoLuong = totalQty;
        else
            _cart.Add(new CartItem { MaXe = bike.MaXe, TenXe = bike.TenXe, SoLuong = qty, DonGia = bike.GiaBan });

        _numSoLuong.Value = 1;
        RefreshCart();
    }

    private void HandleRemoveCartLine()
    {
        if (_cart.Count == 0 || _dgvCart.CurrentRow == null)
        {
            MessageBox.Show("Giỏ hàng chưa có dòng nào được chọn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string? maXe = _dgvCart.CurrentRow.Cells["MaXe"].Value?.ToString();
        _cart.RemoveAll(c => c.MaXe == maXe);
        RefreshCart();
    }

    private void RefreshCart()
    {
        _dgvCart.DataSource = null;
        _dgvCart.DataSource = _cart.Select(c => new
        {
            c.MaXe,
            c.TenXe,
            SL = c.SoLuong,
            DonGia = UiHelper.FormatVnd(c.DonGia),
            ThanhTien = UiHelper.FormatVnd(c.ThanhTien)
        }).ToList();

        UiHelper.ConfigureColumns(_dgvCart, new()
        {
            ["MaXe"] = ("Mã xe", 68, DataGridViewContentAlignment.MiddleLeft),
            ["TenXe"] = ("Tên xe máy", 195, DataGridViewContentAlignment.MiddleLeft),
            ["SL"] = ("SL", 48, DataGridViewContentAlignment.MiddleCenter),
            ["DonGia"] = ("Đơn giá", 110, DataGridViewContentAlignment.MiddleRight),
            ["ThanhTien"] = ("Thành tiền", 115, DataGridViewContentAlignment.MiddleRight)
        });

        decimal total = _cart.Sum(c => c.ThanhTien);
        _lblTongTien.Text = $"Tổng tiền: {UiHelper.FormatVnd(total)}";
    }

    private void HandleSaveInvoice()
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Giỏ hàng đang trống. Vui lòng thêm ít nhất 1 xe máy!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string maKH = _cboKhachHang.SelectedValue?.ToString() ?? string.Empty;
        string maNV = _cboNhanVien.SelectedValue?.ToString() ?? string.Empty;
        if (string.IsNullOrEmpty(maKH) || string.IsNullOrEmpty(maNV))
        {
            MessageBox.Show("Vui lòng chọn Khách hàng và Nhân viên lập hóa đơn.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_dtpNgayLap.Value.Date > DateTime.Today)
        {
            MessageBox.Show("Ngày lập hóa đơn không được lớn hơn ngày hiện tại.", "Kiểm tra hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Kiểm tra lại tồn kho thực tế từ XeMay.xml ngay trước khi lưu để đảm bảo không âm kho
        foreach (var item in _cart)
        {
            var latestBike = _xmlService.GetXeMayByMa(item.MaXe);
            if (latestBike == null || latestBike.SoLuongTon < item.SoLuong)
            {
                int avail = latestBike?.SoLuongTon ?? 0;
                MessageBox.Show($"Xe '{item.TenXe}' chỉ còn tồn {avail} chiếc trong kho, không đủ bán {item.SoLuong} chiếc!", "Không đủ tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ReloadMasterData();
                return;
            }
        }

        var hd = new HoaDon
        {
            MaHD = _txtMaHD.Text.Trim(),
            MaNV = maNV,
            MaKH = maKH,
            NgayLap = _dtpNgayLap.Value.ToString("yyyy-MM-dd"),
            TongTien = _cart.Sum(c => c.ThanhTien),
            GhiChu = _txtGhiChu.Text.Trim()
        };

        var details = _cart.Select(c => new CTHoaDon
        {
            MaHD = hd.MaHD,
            MaXe = c.MaXe,
            SoLuong = c.SoLuong,
            DonGia = c.DonGia,
            ThanhTien = c.ThanhTien
        }).ToList();

        _xmlService.CreateHoaDonWithDetails(hd, details);

        var checkHd = _validator.ValidateTable("HoaDon");
        var checkCt = _validator.ValidateTable("CTHoaDon");
        string msg = $"Đã lưu Hóa đơn {hd.MaHD} ({UiHelper.FormatVnd(hd.TongTien)}) và cập nhật tồn kho XeMay.xml!";
        if (!checkHd.IsValid || !checkCt.IsValid)
            msg += "\nCảnh báo XSD: " + string.Join("; ", checkHd.Errors.Concat(checkCt.Errors));

        MessageBox.Show(msg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ReloadMasterData();
        ResetNewInvoice();
    }

    private void HandleDeleteInvoice()
    {
        if (_dgvHoaDon.CurrentRow == null)
        {
            MessageBox.Show("Vui lòng chọn hóa đơn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string? maHD = _dgvHoaDon.CurrentRow.Cells["MaHD"].Value?.ToString();
        if (string.IsNullOrEmpty(maHD)) return;

        var confirm = MessageBox.Show(
            $"Xóa hóa đơn '{maHD}' và tự động hoàn lại số lượng xe vào tồn kho?",
            "Xác nhận xóa hóa đơn",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        _xmlService.DeleteHoaDonWithDetails(maHD, restoreStock: true);
        MessageBox.Show($"Đã xóa hóa đơn {maHD} và hoàn tồn kho.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ReloadMasterData();
        ResetNewInvoice();
    }
}
