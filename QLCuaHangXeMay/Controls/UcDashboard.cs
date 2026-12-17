using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Controls;

public class UcDashboard : UserControl
{
    private readonly XmlDataService _xmlService = new();
    private readonly XmlValidatorService _validator = new();
    private readonly Action<string> _navigate;

    private readonly Label _lblSoDongXe = new();
    private readonly Label _lblTongTonKho = new();
    private readonly Label _lblSoHoaDon = new();
    private readonly Label _lblTongDoanhThu = new();
    private readonly Label _lblXsdStatus = new();
    private readonly DataGridView _dgvRecent = new();

    public UcDashboard(Action<string> navigate)
    {
        _navigate = navigate;
        InitializeUi();
        LoadSummary();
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
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Hàng 1: 4 thẻ KPI
        var kpiRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 12)
        };
        for (int i = 0; i < 4; i++)
            kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kpiRow.Controls.Add(BuildKpiCard("MẪU XE ĐANG KINH DOANH", _lblSoDongXe, Color.FromArgb(37, 99, 235)), 0, 0);
        kpiRow.Controls.Add(BuildKpiCard("TỔNG XE TỒN KHO", _lblTongTonKho, Color.FromArgb(22, 163, 74)), 1, 0);
        kpiRow.Controls.Add(BuildKpiCard("TỔNG HÓA ĐƠN BÁN", _lblSoHoaDon, Color.FromArgb(217, 119, 6)), 2, 0);
        kpiRow.Controls.Add(BuildKpiCard("TỔNG DOANH THU", _lblTongDoanhThu, Color.FromArgb(147, 51, 234)), 3, 0);
        layout.Controls.Add(kpiRow, 0, 0);

        // Hàng 2: Thanh trạng thái XSD + nút thao tác nhanh (TableLayoutPanel không đè chữ)
        var pnlQuick = UiHelper.CreateCard(new Padding(14, 10, 14, 10));
        pnlQuick.Dock = DockStyle.Fill;
        pnlQuick.Margin = new Padding(0, 0, 0, 12);

        var quickGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        quickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        quickGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _lblXsdStatus.Font = UiHelper.FontBold;
        _lblXsdStatus.Dock = DockStyle.Fill;
        _lblXsdStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblXsdStatus.AutoEllipsis = true;
        quickGrid.Controls.Add(_lblXsdStatus, 0, 0);

        var flowBtn = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Padding = new Padding(8, 5, 0, 0)
        };
        var btnManageBikes = UiHelper.CreateButton("Quản lý Xe", Color.FromArgb(14, 116, 144), 105, 34);
        btnManageBikes.Click += (_, _) => _navigate("xemay");
        var btnNewInvoice = UiHelper.CreateButton("Lập hóa đơn", UiHelper.Success, 110, 34);
        btnNewInvoice.Click += (_, _) => _navigate("hoadon");
        var btnTools = UiHelper.CreateButton("XSLT / XSD / DB", UiHelper.Primary, 130, 34);
        btnTools.Click += (_, _) => _navigate("xmltools");
        var btnRefresh = UiHelper.CreateButton("Làm mới", UiHelper.Secondary, 90, 34);
        btnRefresh.Margin = Padding.Empty;
        btnRefresh.Click += (_, _) => LoadSummary();

        flowBtn.Controls.AddRange(new Control[] { btnManageBikes, btnNewInvoice, btnTools, btnRefresh });
        quickGrid.Controls.Add(flowBtn, 1, 0);
        pnlQuick.Controls.Add(quickGrid);
        layout.Controls.Add(pnlQuick, 0, 1);

        // Hàng 3: Danh sách hóa đơn gần đây
        var pnlTable = UiHelper.CreateCard(new Padding(14));
        pnlTable.Dock = DockStyle.Fill;
        pnlTable.Controls.Add(new Label
        {
            Text = "Hóa đơn bán xe gần đây (đọc trực tiếp từ HoaDon.xml)",
            Font = UiHelper.FontSubHeading,
            ForeColor = UiHelper.TextDark,
            Dock = DockStyle.Top,
            Height = 32
        });

        _dgvRecent.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvRecent);
        pnlTable.Controls.Add(_dgvRecent);
        _dgvRecent.BringToFront();
        layout.Controls.Add(pnlTable, 0, 2);

        Controls.Add(layout);
    }

    private static Panel BuildKpiCard(string title, Label valueLabel, Color accentColor)
    {
        var card = UiHelper.CreateCard(new Padding(0));
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0, 0, 10, 0);

        var bar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accentColor
        };

        var inner = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(14, 12, 12, 10)
        };
        inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        inner.Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = UiHelper.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoEllipsis = true
        }, 0, 0);

        valueLabel.Font = new Font("Segoe UI", 14.5f, FontStyle.Bold);
        valueLabel.ForeColor = UiHelper.TextDark;
        valueLabel.Dock = DockStyle.Fill;
        valueLabel.TextAlign = ContentAlignment.MiddleLeft;
        valueLabel.AutoEllipsis = true;
        inner.Controls.Add(valueLabel, 0, 1);

        card.Controls.Add(inner);
        card.Controls.Add(bar);

        return card;
    }

    private void LoadSummary()
    {
        var bikes = _xmlService.GetAllXeMay();
        var invoices = _xmlService.GetAllHoaDon();
        var customers = _xmlService.GetAllKhachHang().ToDictionary(k => k.MaKH, k => k.HoTen);
        var employees = _xmlService.GetAllNhanVien().ToDictionary(n => n.MaNV, n => n.HoTen);

        _lblSoDongXe.Text = $"{bikes.Count} dòng xe";
        _lblTongTonKho.Text = $"{bikes.Sum(x => x.SoLuongTon)} chiếc";
        _lblSoHoaDon.Text = $"{invoices.Count} hóa đơn";
        _lblTongDoanhThu.Text = UiHelper.FormatVnd(invoices.Sum(h => h.TongTien));

        var xsdResults = _validator.ValidateAllTables();
        int validCount = xsdResults.Count(r => r.IsValid);
        bool allOk = validCount == xsdResults.Count;
        _lblXsdStatus.Text = allOk
            ? $"Trạng thái XML/XSD: Hợp lệ {validCount}/{xsdResults.Count} bảng dữ liệu"
            : $"Cảnh báo XSD: Chỉ {validCount}/{xsdResults.Count} bảng hợp lệ — vào mục XSLT/XSD để kiểm tra!";
        _lblXsdStatus.ForeColor = allOk ? UiHelper.Success : UiHelper.Danger;

        _dgvRecent.DataSource = invoices
            .OrderByDescending(h => h.NgayLap)
            .Select(h => new
            {
                MaHD = h.MaHD,
                NgayLap = h.NgayLap,
                KhachHang = customers.GetValueOrDefault(h.MaKH, h.MaKH),
                NhanVien = employees.GetValueOrDefault(h.MaNV, h.MaNV),
                TongTien = UiHelper.FormatVnd(h.TongTien),
                GhiChu = h.GhiChu
            })
            .ToList();

        UiHelper.ConfigureColumns(_dgvRecent, new()
        {
            ["MaHD"] = ("Mã HĐ", 75, DataGridViewContentAlignment.MiddleLeft),
            ["NgayLap"] = ("Ngày lập", 95, DataGridViewContentAlignment.MiddleCenter),
            ["KhachHang"] = ("Khách hàng", 150, DataGridViewContentAlignment.MiddleLeft),
            ["NhanVien"] = ("Nhân viên lập", 145, DataGridViewContentAlignment.MiddleLeft),
            ["TongTien"] = ("Tổng tiền", 125, DataGridViewContentAlignment.MiddleRight),
            ["GhiChu"] = ("Ghi chú", 210, DataGridViewContentAlignment.MiddleLeft)
        });
    }
}
