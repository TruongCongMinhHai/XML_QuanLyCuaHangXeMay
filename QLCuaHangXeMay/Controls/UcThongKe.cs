using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Controls;

public class UcThongKe : UserControl
{
    private readonly ThongKeService _service = new();

    private readonly CheckBox _chkLoc = new() { Text = "Lọc theo ngày lập", AutoSize = true };
    private readonly DateTimePicker _dtTu = CreatePicker();
    private readonly DateTimePicker _dtDen = CreatePicker();

    private readonly Label _lblHoaDon = new();
    private readonly Label _lblXeBan = new();
    private readonly Label _lblDoanhThu = new();
    private readonly Label _lblTonKho = new();

    private readonly DataGridView _dgvThang = new();
    private readonly DataGridView _dgvXe = new();
    private readonly DataGridView _dgvTon = new();

    private readonly Panel _pnlTabHost = new();
    private readonly Dictionary<string, (Button Btn, Control View)> _tabs = new();
    private string _activeTabKey = "thang";

    private BaoCaoThongKe? _baoCao;

    public UcThongKe()
    {
        InitializeUi();
        LoadReport();
    }

    private void InitializeUi()
    {
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 114));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Hàng 1: bộ lọc và nút xuất báo cáo trong thẻ bo góc nhấn tím
        var barCard = UiHelper.CreateCard(new Padding(12, 10, 12, 8), UiHelper.Purple);
        barCard.Dock = DockStyle.Fill;
        barCard.Margin = new Padding(0, 0, 0, 12);

        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            BackColor = Color.Transparent
        };
        var today = DateTime.Today;
        _dtTu.Value = new DateTime(today.Year, today.Month, 1);
        _dtDen.Value = today;
        _dtTu.Enabled = _dtDen.Enabled = false;
        _chkLoc.Margin = new Padding(0, 7, 12, 0);
        _chkLoc.Font = UiHelper.FontBold;
        _chkLoc.CheckedChanged += (_, _) =>
        {
            _dtTu.Enabled = _dtDen.Enabled = _chkLoc.Checked;
            LoadReport();
        };

        var btnView = UiHelper.CreateButton("Xem thống kê", UiHelper.Primary, 120, 34);
        btnView.Click += (_, _) => LoadReport();
        var btnExport = UiHelper.CreateButton("Xuất HTML5 (XSLT)", UiHelper.Success, 160, 34);
        btnExport.Click += (_, _) => ExportReport();

        bar.Controls.AddRange(new Control[]
        {
            _chkLoc, CreateBarLabel("Từ"), _dtTu, CreateBarLabel("Đến"), _dtDen, btnView, btnExport
        });
        barCard.Controls.Add(bar);
        layout.Controls.Add(barCard, 0, 0);

        var kpi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 0, 0, 12) };
        kpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        for (int i = 0; i < 4; i++) kpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        kpi.Controls.Add(UiHelper.CreateKpiCard("SỐ HÓA ĐƠN", _lblHoaDon, UiHelper.Primary, Color.FromArgb(239, 246, 255), Color.FromArgb(219, 234, 254), "▤"), 0, 0);
        kpi.Controls.Add(UiHelper.CreateKpiCard("SỐ XE ĐÃ BÁN", _lblXeBan, UiHelper.Success, Color.FromArgb(236, 253, 245), Color.FromArgb(209, 250, 229), "◈"), 1, 0);
        kpi.Controls.Add(UiHelper.CreateKpiCard("DOANH THU", _lblDoanhThu, UiHelper.Purple, Color.FromArgb(245, 243, 255), Color.FromArgb(237, 233, 254), "₫"), 2, 0);
        var tonCard = UiHelper.CreateKpiCard("TỒN KHO HIỆN TẠI", _lblTonKho, UiHelper.Warning, Color.FromArgb(255, 251, 235), Color.FromArgb(254, 243, 199), "■");
        tonCard.Margin = Padding.Empty;
        kpi.Controls.Add(tonCard, 3, 0);
        layout.Controls.Add(kpi, 0, 1);

        SetupGrid(_dgvThang,
            ("Thang", "Tháng", 100, false), ("SoHoaDon", "Số hóa đơn", 80, true),
            ("SoXe", "Số xe bán", 80, true), ("DoanhThu", "Doanh thu", 140, true));
        SetupGrid(_dgvXe,
            ("MaXe", "Mã xe", 60, false), ("TenXe", "Tên xe", 220, false), ("HangSX", "Hãng", 80, false),
            ("SoLuongBan", "Đã bán", 60, true), ("DoanhThu", "Doanh thu", 120, true));
        SetupGrid(_dgvTon,
            ("MaXe", "Mã xe", 60, false), ("TenXe", "Tên xe", 220, false), ("HangSX", "Hãng", 80, false),
            ("SoLuongTon", "Tồn", 50, true), ("GiaBan", "Giá bán", 110, true),
            ("GiaTriTon", "Giá trị tồn", 130, true), ("TinhTrang", "Tình trạng", 80, false));

        _dgvTon.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || _dgvTon.Rows[e.RowIndex].DataBoundItem is not TonKhoXe xe) return;
            if (xe.SoLuongTon <= ThongKeService.NguongSapHet && e.CellStyle != null)
            {
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = UiHelper.Danger;
                e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
            }
        };

        // Thanh chuyển tab phẳng hiện đại (thay TabControl cũ)
        var tabCard = UiHelper.CreateCard(new Padding(0));
        tabCard.Dock = DockStyle.Fill;

        var pnlTabBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = Color.White,
            Padding = new Padding(12, 0, 12, 0)
        };
        pnlTabBar.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.BorderColor);
            e.Graphics.DrawLine(pen, 0, pnlTabBar.Height - 1, pnlTabBar.Width, pnlTabBar.Height - 1);
        };
        var flowTabs = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        _pnlTabHost.Dock = DockStyle.Fill;
        _pnlTabHost.Padding = new Padding(12);
        _pnlTabHost.BackColor = Color.White;

        RegisterTab(flowTabs, "thang", "Doanh thu theo tháng", _dgvThang);
        RegisterTab(flowTabs, "xe", "Doanh thu theo xe", _dgvXe);
        RegisterTab(flowTabs, "ton", "Tồn kho xe máy", _dgvTon);

        pnlTabBar.Controls.Add(flowTabs);
        tabCard.Controls.Add(_pnlTabHost);
        tabCard.Controls.Add(pnlTabBar);
        SelectTab("thang");

        layout.Controls.Add(tabCard, 0, 2);

        Controls.Add(layout);
    }

    private void RegisterTab(FlowLayoutPanel bar, string key, string title, DataGridView grid)
    {
        var btn = new Button
        {
            Text = title,
            Height = 46,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowOnly,
            MinimumSize = new Size(150, 46),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = UiHelper.TextMuted,
            Font = UiHelper.FontBold,
            Padding = new Padding(16, 0, 16, 0),
            Margin = new Padding(0, 0, 6, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btn.Paint += (s, e) =>
        {
            if (s is Button b && _activeTabKey == key)
            {
                using var brush = new SolidBrush(UiHelper.Purple);
                e.Graphics.FillRectangle(brush, 0, b.Height - 3, b.Width, 3);
            }
        };
        btn.Click += (_, _) => SelectTab(key);
        bar.Controls.Add(btn);

        grid.Dock = DockStyle.Fill;
        grid.Visible = false;
        _pnlTabHost.Controls.Add(grid);
        _tabs[key] = (btn, grid);
    }

    private void SelectTab(string key)
    {
        _activeTabKey = key;
        foreach (var kv in _tabs)
        {
            bool active = kv.Key == key;
            kv.Value.Btn.ForeColor = active ? UiHelper.Purple : UiHelper.TextMuted;
            kv.Value.Btn.BackColor = active ? Color.FromArgb(245, 243, 255) : Color.White;
            kv.Value.Btn.Invalidate();
            kv.Value.View.Visible = active;
            if (active) kv.Value.View.BringToFront();
        }
    }

    private void LoadReport()
    {
        DateTime? tu = _chkLoc.Checked ? _dtTu.Value.Date : null;
        DateTime? den = _chkLoc.Checked ? _dtDen.Value.Date : null;
        if (tu > den)
        {
            MessageBox.Show("Ngày bắt đầu phải trước hoặc trùng ngày kết thúc.", "Kiểm tra hợp lệ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _baoCao = _service.LapBaoCao(tu, den);
        }
        catch (Exception ex)
        {
            _baoCao = null;
            MessageBox.Show($"Không đọc được dữ liệu XML:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _lblHoaDon.Text = $"{_baoCao.TongHoaDon} hóa đơn";
        _lblXeBan.Text = $"{_baoCao.TongXeBan} chiếc";
        _lblDoanhThu.Text = UiHelper.FormatVnd(_baoCao.TongDoanhThu);
        _lblTonKho.Text = $"{_baoCao.TongTon} chiếc";

        _dgvThang.DataSource = _baoCao.TheoThang.ToList();
        _dgvXe.DataSource = _baoCao.TheoXe.ToList();
        _dgvTon.DataSource = _baoCao.TonKho.ToList();
    }

    private void ExportReport()
    {
        LoadReport();
        if (_baoCao == null || (_chkLoc.Checked && _dtTu.Value.Date > _dtDen.Value.Date)) return;

        try
        {
            XsltReportService.OpenInBrowser(_service.XuatHtml(_baoCao));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi xuất báo cáo:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static DateTimePicker CreatePicker() => new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy",
        Width = 130,
        Margin = new Padding(0, 4, 12, 0)
    };

    private static Label CreateBarLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Font = UiHelper.FontBold,
        Margin = new Padding(0, 8, 6, 0)
    };

    private static void SetupGrid(DataGridView grid, params (string Property, string Header, int Weight, bool Number)[] columns)
    {
        UiHelper.StyleGrid(grid);
        grid.AutoGenerateColumns = false;
        var vi = new System.Globalization.CultureInfo("vi-VN");

        foreach (var (property, header, weight, number) in columns)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = property,
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight
            };
            if (number)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.DefaultCellStyle.Format = "#,##0";
                column.DefaultCellStyle.FormatProvider = vi;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            grid.Columns.Add(column);
        }
    }
}
