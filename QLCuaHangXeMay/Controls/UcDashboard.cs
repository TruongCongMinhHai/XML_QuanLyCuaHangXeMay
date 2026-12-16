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
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 122));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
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

        // Hàng 2: Thanh trạng thái XSD + nút thao tác nhanh
        var pnlQuick = UiHelper.CreateCard(new Padding(14, 12, 14, 12));
        pnlQuick.Dock = DockStyle.Fill;
        pnlQuick.Margin = new Padding(0, 0, 0, 12);

        _lblXsdStatus.Font = UiHelper.FontBold;
        _lblXsdStatus.AutoSize = true;
        _lblXsdStatus.Location = new Point(14, 22);
        pnlQuick.Controls.Add(_lblXsdStatus);

        var flowBtn = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 540,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 6, 0, 0)
        };
        var btnRefresh = UiHelper.CreateButton("Làm mới", UiHelper.Secondary, 100, 34);
        btnRefresh.Click += (_, _) => LoadSummary();
        var btnTools = UiHelper.CreateButton("XSLT / XSD / DB", UiHelper.Primary, 145, 34);
        btnTools.Click += (_, _) => _navigate("xmltools");
        var btnNewInvoice = UiHelper.CreateButton("Lập hóa đơn", UiHelper.Success, 125, 34);
        btnNewInvoice.Click += (_, _) => _navigate("hoadon");
        var btnManageBikes = UiHelper.CreateButton("Quản lý Xe", Color.FromArgb(14, 116, 144), 120, 34);
        btnManageBikes.Click += (_, _) => _navigate("xemay");

        flowBtn.Controls.Add(btnRefresh);
        flowBtn.Controls.Add(btnTools);
        flowBtn.Controls.Add(btnNewInvoice);
        flowBtn.Controls.Add(btnManageBikes);
        pnlQuick.Controls.Add(flowBtn);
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
        var card = UiHelper.CreateCard(new Padding(14, 12, 14, 12));
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0, 0, 10, 0);

        var bar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accentColor
        };
        card.Controls.Add(bar);

        card.Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = UiHelper.TextMuted,
            Location = new Point(18, 16),
            AutoSize = true
        });

        valueLabel.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
        valueLabel.ForeColor = UiHelper.TextDark;
        valueLabel.Location = new Point(18, 44);
        valueLabel.AutoSize = true;
        card.Controls.Add(valueLabel);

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
    }
}
