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
    private readonly DataGridView _dgvRss = new();
    private readonly TextBox _txtRssRaw = new();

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

        var pnlTop = UiHelper.CreateCard(new Padding(12, 10, 12, 10));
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

        var split = CreateEqualSplit(0.55);
        var cardGrid = UiHelper.CreateCard(new Padding(10));
        cardGrid.Dock = DockStyle.Fill;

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
        split.Panel1.Controls.Add(cardGrid);

        var cardRaw = UiHelper.CreateCard(new Padding(10));
        cardRaw.Dock = DockStyle.Fill;
        cardRaw.Controls.Add(new Label { Text = "Nội dung tệp XML gốc (UTF-8)", Font = UiHelper.FontBold, Dock = DockStyle.Top, Height = 26 });
        _txtRawXml.Dock = DockStyle.Fill;
        _txtRawXml.Multiline = true;
        _txtRawXml.ReadOnly = true;
        _txtRawXml.ScrollBars = ScrollBars.Both;
        _txtRawXml.WordWrap = false;
        _txtRawXml.Font = new Font("Consolas", 9.5f);
        cardRaw.Controls.Add(_txtRawXml);
        _txtRawXml.BringToFront();
        split.Panel2.Controls.Add(cardRaw);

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

        var pnlBar = UiHelper.CreateCard(new Padding(12, 10, 12, 8));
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

        var split = CreateEqualSplit(0.50);
        var cardLeft = UiHelper.CreateCard(new Padding(10));
        cardLeft.Dock = DockStyle.Fill;
        _dgvXsd.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvXsd, allowSort: false);
        _dgvXsd.CellClick += (_, e) => { if (e.RowIndex >= 0) ShowXsdSchemaAndErrors(e.RowIndex); };
        _dgvXsd.DataBindingComplete += (_, _) => HighlightXsdGridRows();
        cardLeft.Controls.Add(_dgvXsd);
        split.Panel1.Controls.Add(cardLeft);

        var cardRight = UiHelper.CreateCard(new Padding(10));
        cardRight.Dock = DockStyle.Fill;
        cardRight.Controls.Add(new Label { Text = "Chi tiết kiểm tra & Mã lược đồ XSD tương ứng", Font = UiHelper.FontBold, Dock = DockStyle.Top, Height = 26 });
        _txtXsdDetail.Dock = DockStyle.Fill;
        _txtXsdDetail.Multiline = true;
        _txtXsdDetail.ReadOnly = true;
        _txtXsdDetail.ScrollBars = ScrollBars.Both;
        _txtXsdDetail.WordWrap = false;
        _txtXsdDetail.Font = new Font("Consolas", 9.5f);
        cardRight.Controls.Add(_txtXsdDetail);
        _txtXsdDetail.BringToFront();
        split.Panel2.Controls.Add(cardRight);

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

        var cardCfg = UiHelper.CreateCard(new Padding(14));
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

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var pnlTop = UiHelper.CreateCard(new Padding(12, 10, 12, 8));
        pnlTop.Dock = DockStyle.Fill;
        pnlTop.Margin = new Padding(0, 0, 0, 10);
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var btnGenRss = UiHelper.CreateButton("Xuất / Cập nhật RSS 2.0 từ XeMay.xml", UiHelper.Success, 250, 34);
        var btnOpenRss = UiHelper.CreateButton("Mở file XeMayRss.xml", UiHelper.Primary, 155, 34);
        btnGenRss.Click += (_, _) =>
        {
            string p = _rssService.GenerateXeMayRssFeed();
            LoadRssTab();
            MessageBox.Show($"Đã sinh bảng tin RSS 2.0 thành công tại:\n{p}", "RSS 2.0 XML", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        btnOpenRss.Click += (_, _) =>
        {
            if (!File.Exists(XmlPaths.RssPath)) _rssService.GenerateXeMayRssFeed();
            XsltReportService.OpenInBrowser(XmlPaths.RssPath);
        };
        flow.Controls.AddRange(new Control[] { btnGenRss, btnOpenRss });
        pnlTop.Controls.Add(flow);
        layout.Controls.Add(pnlTop, 0, 0);

        var split = CreateEqualSplit(0.55);
        var cardLeft = UiHelper.CreateCard(new Padding(10));
        cardLeft.Dock = DockStyle.Fill;
        _dgvRss.Dock = DockStyle.Fill;
        UiHelper.StyleGrid(_dgvRss);
        cardLeft.Controls.Add(_dgvRss);
        split.Panel1.Controls.Add(cardLeft);

        var cardRight = UiHelper.CreateCard(new Padding(10));
        cardRight.Dock = DockStyle.Fill;
        cardRight.Controls.Add(new Label { Text = "Mã nguồn RSS 2.0 XML (Data/Xml/XeMayRss.xml)", Font = UiHelper.FontBold, Dock = DockStyle.Top, Height = 26 });
        _txtRssRaw.Dock = DockStyle.Fill;
        _txtRssRaw.Multiline = true;
        _txtRssRaw.ReadOnly = true;
        _txtRssRaw.ScrollBars = ScrollBars.Both;
        _txtRssRaw.WordWrap = false;
        _txtRssRaw.Font = new Font("Consolas", 9.5f);
        cardRight.Controls.Add(_txtRssRaw);
        _txtRssRaw.BringToFront();
        split.Panel2.Controls.Add(cardRight);

        layout.Controls.Add(split, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private static SplitContainer CreateEqualSplit(double leftRatio)
    {
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterWidth = 8,
            BackColor = UiHelper.PageBg
        };
        bool initialized = false;
        split.SizeChanged += (_, _) =>
        {
            if (!initialized && split.Width > 200)
            {
                initialized = true;
                int dist = (int)(split.Width * leftRatio);
                split.SplitterDistance = Math.Clamp(dist, split.Panel1MinSize, split.Width - split.Panel2MinSize - split.SplitterWidth);
            }
        };
        return split;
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

        _dgvSearchResult.DataSource = _xmlService.SearchByXPath(table, predicate);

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

    private void LoadRssTab()
    {
        var items = _rssService.ReadRssFeed();
        _dgvRss.DataSource = items.Select(i => new
        {
            TieuDe = i.Title,
            DanhMuc = i.Category,
            MoTa = i.Description,
            NgayDang = i.PubDate
        }).ToList();

        _txtRssRaw.Text = File.Exists(XmlPaths.RssPath) ? File.ReadAllText(XmlPaths.RssPath, Encoding.UTF8) : string.Empty;
    }
}
