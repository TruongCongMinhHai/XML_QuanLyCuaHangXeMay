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
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Hàng 1: bộ lọc và nút xuất báo cáo
        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            BackColor = UiHelper.CardBg,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 0, 12)
        };
        var today = DateTime.Today;
        _dtTu.Value = new DateTime(today.Year, today.Month, 1);
        _dtDen.Value = today;
        _dtTu.Enabled = _dtDen.Enabled = false;
        _chkLoc.Margin = new Padding(0, 7, 12, 0);
        _chkLoc.CheckedChanged += (_, _) =>
        {
            _dtTu.Enabled = _dtDen.Enabled = _chkLoc.Checked;
            LoadReport();
        };

        var btnView = UiHelper.CreateButton("Xem thống kê", UiHelper.Primary, 120, 32);
        btnView.Click += (_, _) => LoadReport();
        var btnExport = UiHelper.CreateButton("Xuất HTML5 (XSLT)", UiHelper.Success, 160, 32);
        btnExport.Click += (_, _) => ExportReport();

        bar.Controls.AddRange(new Control[]
        {
            _chkLoc, CreateBarLabel("Từ"), _dtTu, CreateBarLabel("Đến"), _dtDen, btnView, btnExport
        });
        layout.Controls.Add(bar, 0, 0);

        var kpi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 0, 0, 12) };
        kpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // thẻ không cao quá hàng, không mất viền dưới
        for (int i = 0; i < 4; i++) kpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        kpi.Controls.Add(BuildCard("SỐ HÓA ĐƠN", _lblHoaDon), 0, 0);
        kpi.Controls.Add(BuildCard("SỐ XE ĐÃ BÁN", _lblXeBan), 1, 0);
        kpi.Controls.Add(BuildCard("DOANH THU", _lblDoanhThu), 2, 0);
        kpi.Controls.Add(BuildCard("TỒN KHO HIỆN TẠI", _lblTonKho), 3, 0);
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
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = UiHelper.Danger;
        };

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(16, 6) };
        tabs.TabPages.Add(CreateTab("Doanh thu theo tháng", _dgvThang));
        tabs.TabPages.Add(CreateTab("Doanh thu theo xe", _dgvXe));
        tabs.TabPages.Add(CreateTab("Tồn kho", _dgvTon));
        layout.Controls.Add(tabs, 0, 2);

        Controls.Add(layout);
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
        Margin = new Padding(0, 8, 6, 0)
    };

    private static Panel BuildCard(string title, Label value)
    {
        var card = UiHelper.CreateCard(new Padding(12, 8, 12, 8));
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(0, 0, 10, 0);

        value.Dock = DockStyle.Fill;
        value.Font = new Font("Segoe UI", 14.5f, FontStyle.Bold);
        value.ForeColor = UiHelper.TextDark;
        value.TextAlign = ContentAlignment.MiddleLeft;
        value.AutoEllipsis = true;

        card.Controls.Add(value);
        card.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 22,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = UiHelper.TextMuted
        });
        return card;
    }

    private static TabPage CreateTab(string title, DataGridView grid)
    {
        var page = new TabPage(title) { BackColor = UiHelper.CardBg, Padding = new Padding(8) };
        grid.Dock = DockStyle.Fill;
        page.Controls.Add(grid);
        return page;
    }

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
