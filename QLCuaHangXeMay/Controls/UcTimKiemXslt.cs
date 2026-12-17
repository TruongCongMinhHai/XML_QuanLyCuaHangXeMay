using System.Text;
using QLCuaHangXeMay.Models;
using QLCuaHangXeMay.Services;

namespace QLCuaHangXeMay.Controls;

public class UcTimKiemXslt : UserControl
{
    private readonly XmlDataService _xmlService = new();
    private readonly XmlValidatorService _validator = new();
    private readonly XsltReportService _xsltService = new();
    private readonly DatabaseSyncService _dbService = new();
    private readonly RssFeedService _rssService = new();

    // Modern Tab Bar
    private readonly Panel _pnlTabHost = new();
    private readonly Dictionary<string, (Button Btn, Control View)> _tabs = new();
    private string _activeTabKey = "xpath";

    // Tab 1: XPath + XSLT
    private readonly ComboBox _cboTable = new();
    private readonly TextBox _txtKeyword = new();
    private readonly Label _lblXPathUsed = new();
    private readonly Label _lblSortStatus = new();
    private readonly DataGridView _dgvSearchResult = new();
    private readonly TextBox _txtRawXml = new();

    // Tab 2: XSD Validation
    private readonly ComboBox _cboXsdSchema = new();
    private readonly DataGridView _dgvXsd = new();
    private readonly TextBox _txtXsdDetail = new();

    // Tab 3: SQL Server <-> XML
    private readonly TextBox _txtServer = new();
    private readonly TextBox _txtDatabase = new();
    private readonly CheckBox _chkIntegrated = new();
    private readonly TextBox _txtSqlUser = new();
    private readonly TextBox _txtSqlPass = new();
    private readonly TextBox _txtSyncLog = new();

    // Tab 4: RSS 2.0
    private readonly ComboBox _cboRssBrand = new();
    private readonly TextBox _txtRssSearch = new();
    private readonly Label _lblRssCount = new();
    private readonly Label _lblRssChannelInfo = new();
    private readonly Label _lblRssStatus = new();
    private readonly DataGridView _dgvRss = new();
    private readonly Label _lblRssItemTitle = new();
    private readonly Label _lblRssItemMeta = new();
    private readonly TextBox _txtRssItemDesc = new();
    private readonly TextBox _txtRssRaw = new();
    private List<RssItemModel> _rssItems = new();
    private string _currentRssPath = string.Empty;

    public UcTimKiemXslt()
    {
        InitializeUi();
        LoadDbConfigToUi();
        RunXPathSearch();
        RunValidateAllXsd();
        LoadRssTab();
    }

    private void InitializeUi()
    {
        BackColor = UiHelper.PageBg;
        Font = UiHelper.FontRegular;

        // Thanh chuyển mục phẳng hiện đại (thay TabControl cũ của WinForms)
        var pnlTabBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.White,
            Padding = new Padding(12, 0, 12, 0)
        };
        pnlTabBar.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.BorderColor);
            e.Graphics.DrawLine(pen, 0, pnlTabBar.Height - 1, pnlTabBar.Width, pnlTabBar.Height - 1);
        };

        var flowTabs = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        _pnlTabHost.Dock = DockStyle.Fill;
        _pnlTabHost.BackColor = UiHelper.PageBg;
        _pnlTabHost.Padding = new Padding(0, 12, 0, 0);

        RegisterTab(flowTabs, "xpath", "1. Tra cứu XPath & Xuất Web (XSLT)", BuildXPathXsltTab());
        RegisterTab(flowTabs, "xsd", "2. Kiểm tra hợp lệ XSD", BuildXsdTab());
        RegisterTab(flowTabs, "sql", "3. Đồng bộ SQL Server ↔ XML", BuildSqlSyncTab());
        RegisterTab(flowTabs, "rss", "4. Ứng dụng RSS 2.0", BuildRssTab());

        pnlTabBar.Controls.Add(flowTabs);
        Controls.Add(_pnlTabHost);
        Controls.Add(pnlTabBar);

        SelectTab("xpath");
    }

    private void RegisterTab(FlowLayoutPanel bar, string key, string title, Control view)
    {
        var btn = new Button
        {
            Text = title,
            Height = 49,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowOnly,
            MinimumSize = new Size(140, 49),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = UiHelper.TextMuted,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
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
                using var brush = new SolidBrush(UiHelper.Primary);
                e.Graphics.FillRectangle(brush, 0, b.Height - 3, b.Width, 3);
            }
        };
        btn.Click += (_, _) => SelectTab(key);

        bar.Controls.Add(btn);

        view.Dock = DockStyle.Fill;
        view.Visible = false;
        _pnlTabHost.Controls.Add(view);

        _tabs[key] = (btn, view);
    }

    private void SelectTab(string key)
    {
        _activeTabKey = key;
        foreach (var kv in _tabs)
        {
            bool active = kv.Key == key;
            kv.Value.Btn.ForeColor = active ? UiHelper.Primary : UiHelper.TextMuted;
            kv.Value.Btn.BackColor = active ? Color.FromArgb(239, 246, 255) : Color.White;
            kv.Value.Btn.Invalidate();
            kv.Value.View.Visible = active;
            if (active) kv.Value.View.BringToFront();
        }
    }

    // ==================== TAB 1: XPATH & XSLT ====================
    private Panel BuildXPathXsltTab()
    {
        var page = new Panel { BackColor = UiHelper.PageBg, Font = UiHelper.FontRegular };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var pnlTop = UiHelper.CreateCard(new Padding(12, 10, 12, 10), UiHelper.Primary);
        pnlTop.Dock = DockStyle.Fill;
        pnlTop.Margin = new Padding(0, 0, 0, 10);

        var flow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, WrapContents = false };
        flow.Controls.Add(new Label { Text = "Chọn bảng XML:", AutoSize = true, Margin = new Padding(0, 8, 6, 0), Font = UiHelper.FontBold });

        _cboTable.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboTable.Width = 145;
        _cboTable.Margin = new Padding(0, 4, 10, 0);
        var allowedTables = AppSession.IsAdmin
            ? XmlPaths.AllTables
            : new[] { "XeMay", "KhachHang", "HoaDon", "CTHoaDon" };
        _cboTable.Items.AddRange(allowedTables.Cast<object>().ToArray());
        _cboTable.SelectedItem = "XeMay";
        _cboTable.SelectedIndexChanged += (_, _) => RunXPathSearch();
        flow.Controls.Add(_cboTable);

        flow.Controls.Add(new Label { Text = "Từ khóa:", AutoSize = true, Margin = new Padding(4, 8, 6, 0), Font = UiHelper.FontBold });
        _txtKeyword.Width = 210;
        _txtKeyword.Margin = new Padding(0, 4, 10, 0);
        _txtKeyword.PlaceholderText = "Để trống = hiện toàn bộ...";
        _txtKeyword.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RunXPathSearch();
            }
        };
        flow.Controls.Add(_txtKeyword);

        var btnXPath = UiHelper.CreateButton("Tìm bằng XPath", UiHelper.Primary, 125, 34);
        btnXPath.Margin = new Padding(0, 1, 8, 0);
        btnXPath.Click += (_, _) => RunXPathSearch();
        flow.Controls.Add(btnXPath);

        var btnXslt = UiHelper.CreateButton("Xuất trình duyệt (XSLT)", UiHelper.Success, 175, 34);
        btnXslt.Margin = new Padding(0, 1, 0, 0);
        btnXslt.Click += (_, _) => HandleExportXslt();
        flow.Controls.Add(btnXslt);

        pnlTop.Controls.Add(flow);

        _lblXPathUsed.Dock = DockStyle.Bottom;
        _lblXPathUsed.Height = 28;
        _lblXPathUsed.TextAlign = ContentAlignment.MiddleLeft;
        _lblXPathUsed.AutoEllipsis = true;
        _lblXPathUsed.ForeColor = Color.FromArgb(30, 64, 175);
        _lblXPathUsed.Font = new Font("Consolas", 9f, FontStyle.Bold);
        pnlTop.Controls.Add(_lblXPathUsed);
        layout.Controls.Add(pnlTop, 0, 0);

        var split = CreateTwoColumnLayout(56, 44);
        var cardGrid = UiHelper.CreateCard(new Padding(10));
        cardGrid.Dock = DockStyle.Fill;
        cardGrid.Margin = new Padding(0, 0, 6, 0);

        _lblSortStatus.Text = "Kết quả truy vấn — Bấm tiêu đề cột để sắp xếp Tăng dần (▲) / Giảm dần (▼)";
        _lblSortStatus.Font = new Font("Segoe UI", 9f, FontStyle.Italic);
        _lblSortStatus.ForeColor = UiHelper.TextMuted;
        _lblSortStatus.Dock = DockStyle.Top;
        _lblSortStatus.Height = 26;
        _lblSortStatus.TextAlign = ContentAlignment.MiddleLeft;
        cardGrid.Controls.Add(_lblSortStatus);

        _dgvSearchResult.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvSearchResult, allowSort: true, onSortChanged: status =>
        {
            _lblSortStatus.Text = status == "Mặc định"
                ? "Kết quả truy vấn — Bấm tiêu đề cột để sắp xếp Tăng dần (▲) / Giảm dần (▼)"
                : $"Kết quả truy vấn — {status}";
        });
        cardGrid.Controls.Add(_dgvSearchResult);
        _dgvSearchResult.BringToFront();
        split.Controls.Add(cardGrid, 0, 0);

        var cardRaw = UiHelper.CreateCard(new Padding(10));
        cardRaw.Dock = DockStyle.Fill;
        cardRaw.Margin = new Padding(6, 0, 0, 0);
        cardRaw.Controls.Add(new Label { Text = "Nội dung tệp XML gốc (UTF-8)", Font = UiHelper.FontBold, Dock = DockStyle.Top, Height = 26 });
        _txtRawXml.Dock = DockStyle.Fill;
        _txtRawXml.Multiline = true;
        _txtRawXml.ReadOnly = true;
        _txtRawXml.ScrollBars = ScrollBars.Both;
        _txtRawXml.WordWrap = false;
        _txtRawXml.Font = new Font("Consolas", 9.5f);
        cardRaw.Controls.Add(_txtRawXml);
        _txtRawXml.BringToFront();
        split.Controls.Add(cardRaw, 1, 0);

        layout.Controls.Add(split, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    // ==================== TAB 2: XSD VALIDATION ====================
    private Panel BuildXsdTab()
    {
        var page = new Panel { BackColor = UiHelper.PageBg, Font = UiHelper.FontRegular };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var pnlBar = UiHelper.CreateCard(new Padding(12, 10, 12, 8), UiHelper.Warning);
        pnlBar.Dock = DockStyle.Fill;
        pnlBar.Margin = new Padding(0, 0, 0, 10);
        var flowBar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var btnCheckAll = UiHelper.CreateButton("Kiểm tra 6 bảng XML với XSD", UiHelper.Primary, 215, 34);
        btnCheckAll.Margin = new Padding(0, 1, 10, 0);
        btnCheckAll.Click += (_, _) => RunValidateAllXsd();
        flowBar.Controls.Add(btnCheckAll);

        flowBar.Controls.Add(new Label { Text = "Lược đồ XSD:", AutoSize = true, Margin = new Padding(4, 9, 6, 0), Font = UiHelper.FontBold });
        _cboXsdSchema.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboXsdSchema.Width = 125;
        _cboXsdSchema.Margin = new Padding(0, 5, 10, 0);
        _cboXsdSchema.Items.AddRange(XmlPaths.SyncInsertOrder.Cast<object>().ToArray());
        _cboXsdSchema.SelectedItem = "XeMay";
        flowBar.Controls.Add(_cboXsdSchema);

        var btnTestCustom = UiHelper.CreateButton("Test tệp XML tùy chọn (Bắt lỗi XSD)...", UiHelper.Warning, 255, 34);
        btnTestCustom.Margin = new Padding(0, 1, 0, 0);
        btnTestCustom.Click += (_, _) => HandleValidateCustomXmlFile();
        flowBar.Controls.Add(btnTestCustom);

        pnlBar.Controls.Add(flowBar);
        layout.Controls.Add(pnlBar, 0, 0);

        var split = CreateTwoColumnLayout(50, 50);
        var cardLeft = UiHelper.CreateCard(new Padding(10));
        cardLeft.Dock = DockStyle.Fill;
        cardLeft.Margin = new Padding(0, 0, 6, 0);
        _dgvXsd.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvXsd, allowSort: false);
        _dgvXsd.CellClick += (_, e) => { if (e.RowIndex >= 0) ShowXsdSchemaAndErrors(e.RowIndex); };
        _dgvXsd.DataBindingComplete += (_, _) => HighlightXsdGridRows();
        cardLeft.Controls.Add(_dgvXsd);
        split.Controls.Add(cardLeft, 0, 0);

        var cardRight = UiHelper.CreateCard(new Padding(10));
        cardRight.Dock = DockStyle.Fill;
        cardRight.Margin = new Padding(6, 0, 0, 0);
        cardRight.Controls.Add(new Label { Text = "Chi tiết kiểm tra & Mã lược đồ XSD tương ứng", Font = UiHelper.FontBold, Dock = DockStyle.Top, Height = 26 });
        _txtXsdDetail.Dock = DockStyle.Fill;
        _txtXsdDetail.Multiline = true;
        _txtXsdDetail.ReadOnly = true;
        _txtXsdDetail.ScrollBars = ScrollBars.Both;
        _txtXsdDetail.WordWrap = false;
        _txtXsdDetail.Font = new Font("Consolas", 9.5f);
        cardRight.Controls.Add(_txtXsdDetail);
        _txtXsdDetail.BringToFront();
        split.Controls.Add(cardRight, 1, 0);

        layout.Controls.Add(split, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    // ==================== TAB 3: SQL SERVER <-> XML ====================
    private Panel BuildSqlSyncTab()
    {
        var page = new Panel { BackColor = UiHelper.PageBg, Font = UiHelper.FontRegular };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 266));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var cardCfg = UiHelper.CreateCard(new Padding(14), UiHelper.Success);
        cardCfg.Dock = DockStyle.Fill;
        cardCfg.Margin = new Padding(0, 0, 0, 10);

        var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 166, ColumnCount = 4, RowCount = 4 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        grid.Controls.Add(MakeBoldLabel("SQL Server:"), 0, 0);
        _txtServer.Dock = DockStyle.Fill;
        _txtServer.Margin = new Padding(0, 5, 14, 5);
        grid.Controls.Add(_txtServer, 1, 0);

        grid.Controls.Add(MakeBoldLabel("Database:"), 2, 0);
        _txtDatabase.Dock = DockStyle.Fill;
        _txtDatabase.Margin = new Padding(0, 5, 0, 5);
        grid.Controls.Add(_txtDatabase, 3, 0);

        _chkIntegrated.Text = "Windows Authentication (Integrated Security)";
        _chkIntegrated.AutoSize = true;
        _chkIntegrated.Margin = new Padding(0, 6, 0, 0);
        _chkIntegrated.CheckedChanged += (_, _) =>
        {
            _txtSqlUser.Enabled = !_chkIntegrated.Checked;
            _txtSqlPass.Enabled = !_chkIntegrated.Checked;
        };
        grid.Controls.Add(_chkIntegrated, 1, 1);
        grid.SetColumnSpan(_chkIntegrated, 3);

        grid.Controls.Add(MakeBoldLabel("SQL User:"), 0, 2);
        _txtSqlUser.Dock = DockStyle.Fill;
        _txtSqlUser.Margin = new Padding(0, 5, 14, 5);
        grid.Controls.Add(_txtSqlUser, 1, 2);

        grid.Controls.Add(MakeBoldLabel("SQL Password:"), 2, 2);
        _txtSqlPass.Dock = DockStyle.Fill;
        _txtSqlPass.Margin = new Padding(0, 5, 0, 5);
        _txtSqlPass.UseSystemPasswordChar = true;
        grid.Controls.Add(_txtSqlPass, 3, 2);

        var lblNote = new Label
        {
            Text = "Thứ tự khóa ngoại 3 tầng: Tầng 1 (NhanVien, KhachHang, XeMay) → Tầng 2 (TaiKhoan, HoaDon) → Tầng 3 (CTHoaDon). Tự động kiểm tra XSD & Rollback nếu có lỗi.",
            ForeColor = UiHelper.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        grid.Controls.Add(lblNote, 0, 3);
        grid.SetColumnSpan(lblNote, 4);
        cardCfg.Controls.Add(grid);

        var flowBtn = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, WrapContents = false, Padding = new Padding(0, 6, 0, 0) };
        var btnSaveCfg = UiHelper.CreateButton("Lưu cấu hình XML", UiHelper.Secondary, 140, 34);
        var btnTest = UiHelper.CreateButton("Kiểm tra kết nối", UiHelper.Primary, 135, 34);
        var btnSqlToXml = UiHelper.CreateButton("SQL Server → XML (6 bảng)", UiHelper.Success, 195, 34);
        var btnXmlToSql = UiHelper.CreateButton("XML → SQL Server (6 bảng)", UiHelper.Warning, 195, 34);

        btnSaveCfg.Click += (_, _) => { _dbService.SaveConfig(ReadDbConfigFromUi()); AppendSyncLog("Đã lưu cấu hình kết nối vào Data/Config/DbConfig.xml."); };
        btnTest.Click += (_, _) => HandleTestConnection();
        btnSqlToXml.Click += (_, _) => HandleSqlToXml();
        btnXmlToSql.Click += (_, _) => HandleXmlToSql();

        bool isAdmin = AppSession.IsAdmin;
        btnSqlToXml.Enabled = isAdmin;
        btnXmlToSql.Enabled = isAdmin;

        flowBtn.Controls.AddRange(new Control[] { btnSaveCfg, btnTest, btnSqlToXml, btnXmlToSql });
        cardCfg.Controls.Add(flowBtn);
        layout.Controls.Add(cardCfg, 0, 0);

        var cardLog = UiHelper.CreateCard(new Padding(12));
        cardLog.Dock = DockStyle.Fill;
        cardLog.Controls.Add(new Label { Text = "Nhật ký đồng bộ Database ↔ XML", Font = UiHelper.FontBold, Dock = DockStyle.Top, Height = 26 });
        _txtSyncLog.Dock = DockStyle.Fill;
        _txtSyncLog.Multiline = true;
        _txtSyncLog.ReadOnly = true;
        _txtSyncLog.ScrollBars = ScrollBars.Vertical;
        _txtSyncLog.Font = new Font("Consolas", 9.5f);
        cardLog.Controls.Add(_txtSyncLog);
        _txtSyncLog.BringToFront();
        layout.Controls.Add(cardLog, 0, 1);

        page.Controls.Add(layout);
        return page;
    }

    // ==================== TAB 4: RSS 2.0 XML ====================
    private Panel BuildRssTab()
    {
        var page = new Panel { BackColor = UiHelper.PageBg, Font = UiHelper.FontRegular };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // 1. Thanh công cụ (Hàng 1: 4 nút hành động | Hàng 2: Bộ lọc Hãng + tìm nhanh)
        var pnlTop = UiHelper.CreateCard(new Padding(12, 8, 12, 8), UiHelper.Accent);
        pnlTop.Dock = DockStyle.Fill;
        pnlTop.Margin = new Padding(0, 0, 0, 10);

        var topRows = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        topRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        topRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        var flowActions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var btnGenRss = UiHelper.CreateButton("Xuất / Cập nhật RSS 2.0", UiHelper.Success, 185, 34);
        var btnValidateRss = UiHelper.CreateButton("Kiểm chuẩn RSS 2.0", UiHelper.Primary, 155, 34);
        var btnLoadOther = UiHelper.CreateButton("Đọc tệp RSS khác...", UiHelper.Secondary, 145, 34);
        var btnOpenRss = UiHelper.CreateButton("Mở trình duyệt", Color.FromArgb(14, 116, 144), 130, 34);

        btnGenRss.Click += (_, _) =>
        {
            string p = _rssService.GenerateXeMayRssFeed();
            LoadRssTab(p);
            var report = _rssService.ValidateRss2Structure(p);
            MessageBox.Show($"Đã sinh bảng tin RSS 2.0 thành công tại:\n{p}\n\nKết quả kiểm chuẩn: {report.Summary}", "RSS 2.0 XML", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        btnValidateRss.Click += (_, _) => HandleValidateRss();
        btnLoadOther.Click += (_, _) => HandleOpenOtherRssFile();
        btnOpenRss.Click += (_, _) =>
        {
            string path = string.IsNullOrWhiteSpace(_currentRssPath) ? XmlPaths.RssPath : _currentRssPath;
            if (!File.Exists(path)) path = _rssService.GenerateXeMayRssFeed();
            XsltReportService.OpenInBrowser(path);
        };
        flowActions.Controls.AddRange(new Control[] { btnGenRss, btnValidateRss, btnLoadOther, btnOpenRss });
        topRows.Controls.Add(flowActions, 0, 0);

        var flowFilter = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 3, 0, 0) };
        flowFilter.Controls.Add(new Label { Text = "Lọc theo hãng:", AutoSize = true, Margin = new Padding(0, 7, 6, 0), Font = UiHelper.FontBold });
        _cboRssBrand.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboRssBrand.Width = 140;
        _cboRssBrand.Margin = new Padding(0, 3, 12, 0);
        _cboRssBrand.SelectedIndexChanged += (_, _) => ApplyRssFilter();
        flowFilter.Controls.Add(_cboRssBrand);

        flowFilter.Controls.Add(new Label { Text = "Tìm nhanh:", AutoSize = true, Margin = new Padding(0, 7, 6, 0), Font = UiHelper.FontBold });
        _txtRssSearch.Width = 240;
        _txtRssSearch.Margin = new Padding(0, 3, 10, 0);
        _txtRssSearch.PlaceholderText = "Nhập tên xe, hãng, mô tả...";
        _txtRssSearch.TextChanged += (_, _) => ApplyRssFilter();
        flowFilter.Controls.Add(_txtRssSearch);

        var btnClearRssFilter = UiHelper.CreateButton("Hiện tất cả", UiHelper.Secondary, 96, 28);
        btnClearRssFilter.Margin = new Padding(0, 1, 12, 0);
        btnClearRssFilter.Click += (_, _) =>
        {
            _txtRssSearch.Text = string.Empty;
            if (_cboRssBrand.Items.Count > 0) _cboRssBrand.SelectedIndex = 0;
        };
        flowFilter.Controls.Add(btnClearRssFilter);

        _lblRssCount.AutoSize = true;
        _lblRssCount.Font = UiHelper.FontBold;
        _lblRssCount.ForeColor = UiHelper.Primary;
        _lblRssCount.Margin = new Padding(4, 7, 0, 0);
        flowFilter.Controls.Add(_lblRssCount);

        topRows.Controls.Add(flowFilter, 0, 1);
        pnlTop.Controls.Add(topRows);
        layout.Controls.Add(pnlTop, 0, 0);

        // 2. Banner thông tin kênh RSS 2.0
        var pnlChannel = UiHelper.CreateCard(new Padding(14, 6, 14, 6));
        pnlChannel.Dock = DockStyle.Fill;
        pnlChannel.Margin = new Padding(0, 0, 0, 10);

        var chGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        chGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        chGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _lblRssChannelInfo.Font = UiHelper.FontBold;
        _lblRssChannelInfo.ForeColor = UiHelper.TextDark;
        _lblRssChannelInfo.Dock = DockStyle.Fill;
        _lblRssChannelInfo.TextAlign = ContentAlignment.MiddleLeft;
        _lblRssChannelInfo.AutoEllipsis = true;
        chGrid.Controls.Add(_lblRssChannelInfo, 0, 0);

        _lblRssStatus.Font = UiHelper.FontBold;
        _lblRssStatus.AutoSize = true;
        _lblRssStatus.Dock = DockStyle.Fill;
        _lblRssStatus.TextAlign = ContentAlignment.MiddleRight;
        _lblRssStatus.Padding = new Padding(12, 0, 0, 0);
        chGrid.Controls.Add(_lblRssStatus, 1, 0);

        pnlChannel.Controls.Add(chGrid);
        layout.Controls.Add(pnlChannel, 0, 1);

        // 3. Nội dung 2 cột tỷ lệ cố định 58% / 42%: Trái (Danh sách + Chi tiết) | Phải (Mã nguồn RSS XML)
        var split = CreateTwoColumnLayout(58, 42);

        var leftStack = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Margin = new Padding(0, 0, 6, 0) };
        leftStack.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        leftStack.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

        var cardList = UiHelper.CreateCard(new Padding(10));
        cardList.Dock = DockStyle.Fill;
        cardList.Margin = new Padding(0, 0, 0, 10);
        cardList.Controls.Add(new Label { Text = "Danh sách bản tin xe máy (RSS 2.0 Feed — bấm vào dòng để đọc chi tiết)", Font = UiHelper.FontBold, Dock = DockStyle.Top, Height = 26 });
        _dgvRss.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvRss);
        _dgvRss.CellClick += (_, e) => { if (e.RowIndex >= 0) ShowSelectedRssDetail(e.RowIndex); };
        _dgvRss.SelectionChanged += (_, _) =>
        {
            if (_dgvRss.CurrentRow != null && _dgvRss.CurrentRow.Index >= 0)
                ShowSelectedRssDetail(_dgvRss.CurrentRow.Index);
        };
        cardList.Controls.Add(_dgvRss);
        _dgvRss.BringToFront();
        leftStack.Controls.Add(cardList, 0, 0);

        var cardDetail = UiHelper.CreateCard(new Padding(14, 10, 14, 10));
        cardDetail.Dock = DockStyle.Fill;
        var detailLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _lblRssItemTitle.Font = UiHelper.FontSubHeading;
        _lblRssItemTitle.ForeColor = UiHelper.Primary;
        _lblRssItemTitle.Dock = DockStyle.Fill;
        _lblRssItemTitle.TextAlign = ContentAlignment.MiddleLeft;
        _lblRssItemTitle.AutoEllipsis = true;
        detailLayout.Controls.Add(_lblRssItemTitle, 0, 0);

        _lblRssItemMeta.Font = new Font("Segoe UI", 8.8f, FontStyle.Italic);
        _lblRssItemMeta.ForeColor = UiHelper.TextMuted;
        _lblRssItemMeta.Dock = DockStyle.Fill;
        _lblRssItemMeta.TextAlign = ContentAlignment.MiddleLeft;
        _lblRssItemMeta.AutoEllipsis = true;
        detailLayout.Controls.Add(_lblRssItemMeta, 0, 1);

        _txtRssItemDesc.Dock = DockStyle.Fill;
        _txtRssItemDesc.Multiline = true;
        _txtRssItemDesc.ReadOnly = true;
        _txtRssItemDesc.BackColor = Color.FromArgb(248, 250, 252);
        _txtRssItemDesc.BorderStyle = BorderStyle.FixedSingle;
        _txtRssItemDesc.ScrollBars = ScrollBars.Vertical;
        _txtRssItemDesc.Font = new Font("Segoe UI", 9.5f);
        detailLayout.Controls.Add(_txtRssItemDesc, 0, 2);

        cardDetail.Controls.Add(detailLayout);
        leftStack.Controls.Add(cardDetail, 0, 1);
        split.Controls.Add(leftStack, 0, 0);

        var cardRight = UiHelper.CreateCard(new Padding(10));
        cardRight.Dock = DockStyle.Fill;
        cardRight.Margin = new Padding(6, 0, 0, 0);
        cardRight.Controls.Add(new Label { Text = "Mã nguồn RSS 2.0 XML (UTF-8, chuẩn RFC 822)", Font = UiHelper.FontBold, Dock = DockStyle.Top, Height = 26 });
        _txtRssRaw.Dock = DockStyle.Fill;
        _txtRssRaw.Multiline = true;
        _txtRssRaw.ReadOnly = true;
        _txtRssRaw.ScrollBars = ScrollBars.Both;
        _txtRssRaw.WordWrap = false;
        _txtRssRaw.Font = new Font("Consolas", 9.5f);
        cardRight.Controls.Add(_txtRssRaw);
        _txtRssRaw.BringToFront();
        split.Controls.Add(cardRight, 1, 0);

        layout.Controls.Add(split, 0, 2);
        page.Controls.Add(layout);
        return page;
    }

    private static TableLayoutPanel CreateTwoColumnLayout(float leftPercent, float rightPercent)
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiHelper.PageBg
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, leftPercent));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, rightPercent));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return grid;
    }

    private static Label MakeBoldLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = UiHelper.FontBold
    };

    // ==================== HANDLERS ====================

    private const string ViUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ";
    private const string ViLower = "abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ";

    private void RunXPathSearch()
    {
        string table = _cboTable.SelectedItem?.ToString() ?? "XeMay";
        string kw = _txtKeyword.Text.Trim();

        string predicate = string.Empty;
        if (!string.IsNullOrEmpty(kw))
        {
            string lit = XmlDataService.EscapeXPathLiteral(kw.ToLower(new System.Globalization.CultureInfo("vi-VN")));
            string trans = $"translate(., '{ViUpper}', '{ViLower}')";
            predicate = $"contains({trans}, {lit})";
        }

        string fullXPath = string.IsNullOrEmpty(predicate)
            ? $"/NewDataSet/{table}"
            : $"/NewDataSet/{table}[{predicate}]";
        _lblXPathUsed.Text = $"XPath đang thực thi: {fullXPath}";

        var resultDt = _xmlService.SearchByXPath(table, predicate);
        _dgvSearchResult.DataSource = resultDt;
        _lblSortStatus.Text = resultDt.Rows.Count == 0
            ? $"Tìm thấy 0 bản ghi phù hợp trong {table}.xml"
            : $"Tìm thấy {resultDt.Rows.Count} bản ghi — Bấm tiêu đề cột để sắp xếp Tăng dần (▲) / Giảm dần (▼)";

        string xmlPath = XmlPaths.GetXmlPath(table);
        _txtRawXml.Text = File.Exists(xmlPath) ? File.ReadAllText(xmlPath, Encoding.UTF8) : "(Không tìm thấy file XML)";
    }

    private void HandleExportXslt()
    {
        string table = _cboTable.SelectedItem?.ToString() ?? "XeMay";
        string kw = _txtKeyword.Text.Trim();
        try
        {
            string htmlPath = _xsltService.TransformAndOpenBrowser(table, kw);
            MessageBox.Show($"Đã biến đổi {table}.xml + {table}.xslt thành HTML và mở trình duyệt!\nTệp xuất: {htmlPath}", "XSLT Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi biến đổi XSLT:\n{ex.Message}", "Lỗi XSLT", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private List<ValidationResultItem> _lastValidation = new();

    private void RunValidateAllXsd()
    {
        _lastValidation = _validator.ValidateAllTables();
        _dgvXsd.DataSource = _lastValidation.Select(v => new
        {
            Bang = v.TableName,
            FileXML = v.XmlFileName,
            FileXSD = v.XsdFileName,
            KetQua = v.Summary
        }).ToList();

        UiHelper.ConfigureColumns(_dgvXsd, new()
        {
            ["Bang"] = ("Bảng dữ liệu", 95, DataGridViewContentAlignment.MiddleLeft),
            ["FileXML"] = ("Tệp XML", 115, DataGridViewContentAlignment.MiddleLeft),
            ["FileXSD"] = ("Lược đồ XSD", 115, DataGridViewContentAlignment.MiddleLeft),
            ["KetQua"] = ("Kết quả kiểm tra", 145, DataGridViewContentAlignment.MiddleLeft)
        });

        if (_lastValidation.Count > 0)
            ShowXsdSchemaAndErrors(0);
    }

    private void HighlightXsdGridRows()
    {
        for (int i = 0; i < _dgvXsd.Rows.Count && i < _lastValidation.Count; i++)
        {
            bool ok = _lastValidation[i].IsValid;
            var row = _dgvXsd.Rows[i];
            row.Cells["KetQua"].Style.ForeColor = ok ? UiHelper.Success : UiHelper.Danger;
            row.Cells["KetQua"].Style.Font = UiHelper.FontBold;
            if (!ok)
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
        }
    }

    private void HandleValidateCustomXmlFile()
    {
        string table = _cboXsdSchema.SelectedItem?.ToString() ?? "XeMay";
        using var ofd = new OpenFileDialog
        {
            Title = $"Chọn tệp XML cần kiểm tra đối chiếu với {table}.xsd",
            Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*",
            InitialDirectory = Directory.Exists(XmlPaths.TestSampleDir) ? XmlPaths.TestSampleDir : XmlPaths.XmlDir
        };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        string xsdPath = XmlPaths.GetXsdPath(table);
        var result = _validator.ValidateFileAgainstSchema(table, ofd.FileName, xsdPath);
        _lastValidation = new List<ValidationResultItem> { result };
        _dgvXsd.DataSource = new[]
        {
            new
            {
                Bang = result.TableName,
                FileXML = result.XmlFileName,
                FileXSD = result.XsdFileName,
                KetQua = result.Summary
            }
        }.ToList();
        UiHelper.ConfigureColumns(_dgvXsd, new()
        {
            ["Bang"] = ("Bảng dữ liệu", 95, DataGridViewContentAlignment.MiddleLeft),
            ["FileXML"] = ("Tệp XML", 115, DataGridViewContentAlignment.MiddleLeft),
            ["FileXSD"] = ("Lược đồ XSD", 115, DataGridViewContentAlignment.MiddleLeft),
            ["KetQua"] = ("Kết quả kiểm tra", 145, DataGridViewContentAlignment.MiddleLeft)
        });
        ShowXsdSchemaAndErrors(0);

        MessageBox.Show(
            result.IsValid
                ? $"Tệp '{result.XmlFileName}' HỢP LỆ 100% theo lược đồ {result.XsdFileName}!"
                : $"Tệp '{result.XmlFileName}' KHÔNG HỢP LỆ ({result.Errors.Count} lỗi):\n\n" + string.Join("\n", result.Errors),
            result.IsValid ? "Kiểm tra XSD: PASS" : "Kiểm tra XSD: PHÁT HIỆN LỖI",
            MessageBoxButtons.OK,
            result.IsValid ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private void ShowXsdSchemaAndErrors(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _lastValidation.Count) return;
        var item = _lastValidation[rowIndex];
        var sb = new StringBuilder();
        sb.AppendLine($"=== KẾT QUẢ KIỂM TRA XSD: {item.XmlFileName} ↔ {item.XsdFileName} ===");
        sb.AppendLine($"Trạng thái: {item.Summary}");
        if (item.Errors.Count > 0)
        {
            sb.AppendLine("Danh sách lỗi chi tiết (Tên file / Dòng / Cột):");
            foreach (string err in item.Errors) sb.AppendLine("  - " + err);
        }
        sb.AppendLine();
        sb.AppendLine($"=== NỘI DUNG LƯỢC ĐỒ {item.XsdFileName} ===");
        string xsdPath = XmlPaths.GetXsdPath(item.TableName);
        sb.AppendLine(File.Exists(xsdPath) ? File.ReadAllText(xsdPath, Encoding.UTF8) : "(Không tìm thấy file XSD)");
        _txtXsdDetail.Text = sb.ToString();
    }

    private void LoadDbConfigToUi()
    {
        var cfg = _dbService.LoadConfig();
        _txtServer.Text = cfg.Server;
        _txtDatabase.Text = cfg.Database;
        _chkIntegrated.Checked = cfg.IntegratedSecurity;
        _txtSqlUser.Text = cfg.UserId;
        _txtSqlPass.Text = cfg.Password;
        _txtSqlUser.Enabled = !cfg.IntegratedSecurity;
        _txtSqlPass.Enabled = !cfg.IntegratedSecurity;
    }

    private DbConfig ReadDbConfigFromUi() => new()
    {
        Server = _txtServer.Text.Trim(),
        Database = _txtDatabase.Text.Trim(),
        IntegratedSecurity = _chkIntegrated.Checked,
        UserId = _txtSqlUser.Text.Trim(),
        Password = _txtSqlPass.Text,
        TrustServerCertificate = true
    };

    private void HandleTestConnection()
    {
        var cfg = ReadDbConfigFromUi();
        _dbService.SaveConfig(cfg);
        var (ok, msg) = _dbService.TestConnection(cfg);
        AppendSyncLog(msg);
        MessageBox.Show(msg, ok ? "Kết nối thành công" : "Kết nối thất bại", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private void HandleSqlToXml()
    {
        var cfg = ReadDbConfigFromUi();
        _dbService.SaveConfig(cfg);
        try
        {
            var syncRes = _dbService.ExportAllFromSqlToXmlWithVerify(cfg);
            AppendSyncLog("Xuất dữ liệu SQL Server → XML thành công (định dạng UTF-8):");
            foreach (var kv in syncRes.TableCounts)
                AppendSyncLog($"  - {kv.Key}.xml: {kv.Value} bản ghi");

            int validCount = syncRes.ValidationResults.Count(v => v.IsValid);
            AppendSyncLog($"Kiểm chứng XSD sau khi xuất: {validCount}/{syncRes.ValidationResults.Count} bảng hợp lệ.");
            RunValidateAllXsd();
            RunXPathSearch();

            MessageBox.Show(
                $"Đã xuất toàn bộ 6 bảng từ SQL Server sang XML thành công!\nKiểm tra XSD: {validCount}/{syncRes.ValidationResults.Count} bảng hợp lệ.",
                "SQL → XML",
                MessageBoxButtons.OK,
                syncRes.AllXsdValid ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            AppendSyncLog("LỖI SQL → XML: " + ex.Message);
            MessageBox.Show($"Lỗi xuất SQL → XML:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HandleXmlToSql()
    {
        var cfg = ReadDbConfigFromUi();
        _dbService.SaveConfig(cfg);
        if (MessageBox.Show(
            "Hệ thống sẽ kiểm tra hợp lệ XSD 6 bảng trước, sau đó đồng bộ theo thứ tự khóa ngoại 3 tầng trong 1 SqlTransaction (tự Rollback nếu lỗi).\nTiếp tục?",
            "Xác nhận đồng bộ XML → SQL Server",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            var syncRes = _dbService.SyncAllXmlToSqlStrict(cfg);
            AppendSyncLog("Kiểm tra XSD 6/6 bảng PASS. Đồng bộ XML → SQL Server thành công (Commit Transaction):");
            foreach (var kv in syncRes.TableCounts)
                AppendSyncLog($"  - dbo.{kv.Key}: {kv.Value} bản ghi");
            MessageBox.Show("Đã đồng bộ toàn bộ 6 bảng từ XML lên SQL Server thành công (qua kiểm tra XSD & FK 3 tầng)!", "XML → SQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            AppendSyncLog("ĐỒNG BỘ XML → SQL BỊ CHẶN / ROLLBACK:");
            AppendSyncLog(ex.Message);
            RunValidateAllXsd();
            MessageBox.Show(ex.Message, "Chặn đồng bộ / Rollback an toàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void AppendSyncLog(string text)
    {
        _txtSyncLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
    }

    private void LoadRssTab(string? filePath = null)
    {
        try
        {
            var feed = _rssService.ReadRssDocument(filePath);
            _currentRssPath = feed.FilePath;
            _rssItems = feed.Items;

            var report = _rssService.ValidateRss2Structure(_currentRssPath);
            _lblRssChannelInfo.Text = $"{feed.ChannelTitle}  |  Ngôn ngữ: {feed.Language}  |  Cập nhật: {feed.LastBuildDate}";
            _lblRssStatus.Text = report.Summary;
            _lblRssStatus.ForeColor = report.IsValid ? UiHelper.Success : UiHelper.Danger;

            string currentBrand = _cboRssBrand.SelectedItem?.ToString() ?? "Tất cả";
            _cboRssBrand.Items.Clear();
            _cboRssBrand.Items.Add("Tất cả");
            foreach (string brand in _rssItems.Select(x => x.Brand).Where(x => !string.IsNullOrEmpty(x)).Distinct().OrderBy(x => x))
                _cboRssBrand.Items.Add(brand);
            _cboRssBrand.SelectedItem = _cboRssBrand.Items.Contains(currentBrand) ? currentBrand : "Tất cả";

            ApplyRssFilter();
            _txtRssRaw.Text = File.Exists(_currentRssPath) ? File.ReadAllText(_currentRssPath, Encoding.UTF8) : string.Empty;
        }
        catch (Exception ex)
        {
            _lblRssStatus.Text = "Lỗi đọc RSS XML";
            _lblRssStatus.ForeColor = UiHelper.Danger;
            MessageBox.Show($"Không thể đọc tệp RSS XML:\n{ex.Message}", "Lỗi RSS", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyRssFilter()
    {
        string brand = _cboRssBrand.SelectedItem?.ToString() ?? "Tất cả";
        string kw = _txtRssSearch.Text.Trim();

        var filtered = _rssItems.Where(i =>
            (brand == "Tất cả" || i.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrEmpty(kw) ||
             i.Title.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
             i.Category.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
             i.Description.Contains(kw, StringComparison.OrdinalIgnoreCase))
        ).ToList();

        _dgvRss.DataSource = filtered.Select(i => new
        {
            GUID = i.Guid,
            TieuDe = i.Title,
            DanhMuc = i.Category,
            NgayDang = i.PubDate
        }).ToList();

        if (_dgvRss.Columns.Contains("GUID"))
        {
            _dgvRss.Columns["GUID"]!.HeaderText = "Mã tin (GUID)";
            _dgvRss.Columns["GUID"]!.FillWeight = 75;
        }
        if (_dgvRss.Columns.Contains("TieuDe"))
        {
            _dgvRss.Columns["TieuDe"]!.HeaderText = "Tiêu đề bản tin";
            _dgvRss.Columns["TieuDe"]!.FillWeight = 230;
        }
        if (_dgvRss.Columns.Contains("DanhMuc"))
        {
            _dgvRss.Columns["DanhMuc"]!.HeaderText = "Danh mục";
            _dgvRss.Columns["DanhMuc"]!.FillWeight = 110;
        }
        if (_dgvRss.Columns.Contains("NgayDang"))
        {
            _dgvRss.Columns["NgayDang"]!.HeaderText = "Ngày đăng (RFC 822)";
            _dgvRss.Columns["NgayDang"]!.FillWeight = 135;
        }

        _lblRssCount.Text = $"Hiển thị: {filtered.Count}/{_rssItems.Count} bản tin";

        if (filtered.Count > 0)
            ShowSelectedRssDetail(0);
        else
        {
            _lblRssItemTitle.Text = "Không có bản tin phù hợp";
            _lblRssItemMeta.Text = string.Empty;
            _txtRssItemDesc.Text = string.Empty;
        }
    }

    private void ShowSelectedRssDetail(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _dgvRss.Rows.Count) return;
        string? guid = _dgvRss.Rows[rowIndex].Cells["GUID"].Value?.ToString();
        string? title = _dgvRss.Rows[rowIndex].Cells["TieuDe"].Value?.ToString();

        var item = !string.IsNullOrEmpty(guid)
            ? _rssItems.FirstOrDefault(i => i.Guid == guid)
            : _rssItems.FirstOrDefault(i => i.Title == title);
        item ??= _rssItems.FirstOrDefault(i => i.Title == title);
        if (item == null) return;

        _lblRssItemTitle.Text = item.Title;
        _lblRssItemMeta.Text = $"Danh mục: {item.Category}  |  GUID: {item.Guid}  |  Ngày đăng (RFC 822): {item.PubDate}";
        _txtRssItemDesc.Text = $"{item.Description}{Environment.NewLine}{Environment.NewLine}Liên kết sản phẩm: {item.Link}";
    }

    private void HandleValidateRss()
    {
        string path = string.IsNullOrWhiteSpace(_currentRssPath) ? XmlPaths.RssPath : _currentRssPath;
        if (!File.Exists(path)) path = _rssService.GenerateXeMayRssFeed();

        var report = _rssService.ValidateRss2Structure(path);
        _lblRssStatus.Text = report.Summary;
        _lblRssStatus.ForeColor = report.IsValid ? UiHelper.Success : UiHelper.Danger;

        string detail = report.IsValid
            ? $"Tệp '{Path.GetFileName(path)}' ĐẠT CHUẨN RSS 2.0!\n\n- Thẻ gốc: <rss version=\"2.0\">\n- Kênh <channel>: đủ title, link, description, lastBuildDate (RFC 822)\n- Số bản tin <item> hợp lệ: {report.ItemCount} (đủ title, link, description, guid, pubDate RFC 822)."
            : $"Tệp '{Path.GetFileName(path)}' CHƯA ĐẠT CHUẨN RSS 2.0:\n\n- " + string.Join("\n- ", report.Issues);

        MessageBox.Show(detail, report.IsValid ? "Kiểm chuẩn RSS 2.0: PASS" : "Kiểm chuẩn RSS 2.0: CÓ LỖI",
            MessageBoxButtons.OK, report.IsValid ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private void HandleOpenOtherRssFile()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn tệp RSS 2.0 XML để đọc và kiểm chuẩn",
            Filter = "RSS / XML Files (*.xml;*.rss)|*.xml;*.rss|All Files (*.*)|*.*",
            InitialDirectory = XmlPaths.XmlDir
        };
        if (ofd.ShowDialog() == DialogResult.OK)
            LoadRssTab(ofd.FileName);
    }
}
