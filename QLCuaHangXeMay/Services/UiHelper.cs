using System.Collections;
using System.Data;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text.RegularExpressions;

namespace QLCuaHangXeMay.Services;

public static class UiHelper
{
    // Bảng màu hiện đại (Showroom Navy + Electric Blue + Emerald + Amber + Violet)
    public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);
    public static readonly Color SidebarBgEnd = Color.FromArgb(23, 37, 84);
    public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);
    public static readonly Color SidebarHover = Color.FromArgb(30, 58, 138);

    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryDark = Color.FromArgb(29, 78, 216);
    public static readonly Color Success = Color.FromArgb(16, 185, 129);
    public static readonly Color Warning = Color.FromArgb(245, 158, 11);
    public static readonly Color Danger = Color.FromArgb(239, 68, 68);
    public static readonly Color Accent = Color.FromArgb(8, 145, 178);
    public static readonly Color Purple = Color.FromArgb(124, 58, 237);
    public static readonly Color Secondary = Color.FromArgb(71, 85, 105);

    public static readonly Color PageBg = Color.FromArgb(238, 242, 249);
    public static readonly Color CardBg = Color.White;
    public static readonly Color BorderColor = Color.FromArgb(203, 213, 225);
    public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

    private static readonly Color GridHeaderBg = Color.FromArgb(30, 58, 138);
    private static readonly Color GridAltRowBg = Color.FromArgb(248, 250, 252);
    private static readonly Color GridHoverBg = Color.FromArgb(224, 242, 254);
    private static readonly Color GridSelectBg = Color.FromArgb(186, 230, 253);

    public static readonly Font FontRegular = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font FontBold = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font FontHeading = new("Segoe UI", 14.5f, FontStyle.Bold);
    public static readonly Font FontSubHeading = new("Segoe UI", 11f, FontStyle.Bold);

    private sealed class GridSortState
    {
        public string? ColumnName { get; set; }
        public bool Ascending { get; set; } = true;
        public bool IsApplyingSort { get; set; }
        public int HoveredRowIndex { get; set; } = -1;
        public Dictionary<string, string> BaseHeaders { get; } = new();
        public Dictionary<string, float> FillWeights { get; } = new();
        public Dictionary<string, DataGridViewContentAlignment> Alignments { get; } = new();
    }

    public static string FormatVnd(decimal amount) =>
        string.Format(new CultureInfo("vi-VN"), "{0:#,##0} ₫", amount);

    public static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int r = Math.Max(1, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
        int d = r * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Color DarkenColor(Color color, float factor = 0.86f) =>
        Color.FromArgb(
            color.A,
            Math.Max(0, (int)(color.R * factor)),
            Math.Max(0, (int)(color.G * factor)),
            Math.Max(0, (int)(color.B * factor)));

    public static Button CreateButton(string text, Color backColor, int minWidth = 100, int height = 36)
    {
        var hoverColor = DarkenColor(backColor, 0.85f);
        var btn = new RoundedButton(8)
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = FontBold,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowOnly,
            MinimumSize = new Size(minWidth, height),
            Height = height,
            Padding = new Padding(14, 0, 14, 0),
            Margin = new Padding(0, 0, 8, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = hoverColor;
        btn.FlatAppearance.MouseDownBackColor = DarkenColor(backColor, 0.75f);
        return btn;
    }

    public static Panel CreateCard(Padding? padding = null, Color? topAccentColor = null)
    {
        var pad = padding ?? new Padding(14);
        if (topAccentColor.HasValue)
            pad = new Padding(pad.Left, pad.Top + 4, pad.Right, pad.Bottom);

        return new RoundedCardPanel(12, topAccentColor)
        {
            BackColor = CardBg,
            Padding = pad
        };
    }

    /// <summary>
    /// Tạo thẻ KPI rực rỡ có nền gradient pastel dịu mắt, dải màu nhấn trên đỉnh và huy hiệu biểu tượng.
    /// </summary>
    public static Panel CreateKpiCard(
        string title,
        Label valueLabel,
        Color accentColor,
        Color tintStart,
        Color tintEnd,
        string badgeSymbol)
    {
        var card = new GradientKpiCard(accentColor, tintStart, tintEnd, badgeSymbol)
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16, 14, 62, 12)
        };

        var inner = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        inner.Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = DarkenColor(accentColor, 0.78f),
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoEllipsis = true
        }, 0, 0);

        valueLabel.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        valueLabel.ForeColor = TextDark;
        valueLabel.BackColor = Color.Transparent;
        valueLabel.Dock = DockStyle.Fill;
        valueLabel.TextAlign = ContentAlignment.MiddleLeft;
        valueLabel.AutoEllipsis = true;
        inner.Controls.Add(valueLabel, 0, 1);

        card.Controls.Add(inner);
        return card;
    }

    public static void StyleGrid(DataGridView dgv, bool allowSort = true, Action<string>? onSortChanged = null)
    {
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = Color.FromArgb(226, 232, 240);
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ShowCellToolTips = true;
        dgv.RowTemplate.Height = 35;
        dgv.ColumnHeadersHeight = 40;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridHeaderBg,
            ForeColor = Color.White,
            SelectionBackColor = GridHeaderBg,
            SelectionForeColor = Color.White,
            Font = FontBold,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 10, 0)
        };
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = TextDark,
            SelectionBackColor = GridSelectBg,
            SelectionForeColor = TextDark,
            Font = FontRegular,
            Padding = new Padding(10, 2, 10, 2)
        };
        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridAltRowBg,
            ForeColor = TextDark,
            SelectionBackColor = GridSelectBg,
            SelectionForeColor = TextDark,
            Font = FontRegular,
            Padding = new Padding(10, 2, 10, 2)
        };

        var state = new GridSortState();

        dgv.DataBindingComplete += (_, _) =>
        {
            if (!state.IsApplyingSort)
            {
                state.ColumnName = null;
                state.Ascending = true;
                state.BaseHeaders.Clear();
                onSortChanged?.Invoke("Mặc định");
            }

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!state.BaseHeaders.ContainsKey(col.Name))
                    state.BaseHeaders[col.Name] = col.HeaderText.Replace(" ▲", "").Replace(" ▼", "");

                col.SortMode = allowSort ? DataGridViewColumnSortMode.Programmatic : DataGridViewColumnSortMode.NotSortable;
                col.ToolTipText = allowSort ? "Bấm tiêu đề cột để sắp xếp Tăng dần (▲) / Giảm dần (▼)" : string.Empty;

                string baseText = state.BaseHeaders[col.Name];
                if (allowSort && state.ColumnName == col.Name)
                    col.HeaderText = $"{baseText} {(state.Ascending ? "▲" : "▼")}";
                else
                    col.HeaderText = baseText;

                if (state.IsApplyingSort && state.FillWeights.TryGetValue(col.Name, out float fw) && fw > 0)
                    col.FillWeight = fw;
                if (state.IsApplyingSort && state.Alignments.TryGetValue(col.Name, out var align))
                {
                    col.DefaultCellStyle.Alignment = align;
                    col.HeaderCell.Style.Alignment = align;
                }
            }
        };

        dgv.CellMouseEnter += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv.Rows.Count) return;
            if (state.HoveredRowIndex == e.RowIndex) return;

            RestoreRowHover(dgv, state.HoveredRowIndex);
            state.HoveredRowIndex = e.RowIndex;

            var row = dgv.Rows[e.RowIndex];
            if (row.DefaultCellStyle.BackColor == Color.Empty ||
                row.DefaultCellStyle.BackColor == Color.White ||
                row.DefaultCellStyle.BackColor == GridAltRowBg)
            {
                row.DefaultCellStyle.BackColor = GridHoverBg;
                row.DefaultCellStyle.ForeColor = TextDark;
            }
        };

        dgv.CellMouseLeave += (_, e) =>
        {
            if (e.RowIndex >= 0)
                RestoreRowHover(dgv, e.RowIndex);
        };

        dgv.MouseLeave += (_, _) =>
        {
            RestoreRowHover(dgv, state.HoveredRowIndex);
            state.HoveredRowIndex = -1;
        };

        if (!allowSort)
            return;

        dgv.ColumnHeaderMouseClick += (_, e) =>
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= dgv.Columns.Count || dgv.Rows.Count <= 1)
                return;

            foreach (DataGridViewColumn c in dgv.Columns)
            {
                state.BaseHeaders[c.Name] = c.HeaderText.Replace(" ▲", "").Replace(" ▼", "");
                state.FillWeights[c.Name] = c.FillWeight;
                state.Alignments[c.Name] = c.DefaultCellStyle.Alignment;
            }

            var col = dgv.Columns[e.ColumnIndex];
            string colName = col.Name;
            string propName = string.IsNullOrEmpty(col.DataPropertyName) ? colName : col.DataPropertyName;

            if (state.ColumnName == colName)
                state.Ascending = !state.Ascending;
            else
            {
                state.ColumnName = colName;
                state.Ascending = true;
            }

            state.IsApplyingSort = true;
            try
            {
                ApplySmartSort(dgv, propName, state.Ascending);
                string baseTitle = state.BaseHeaders.GetValueOrDefault(colName, colName);
                string dirLabel = state.Ascending ? "Tăng dần ▲" : "Giảm dần ▼";
                onSortChanged?.Invoke($"Đang sắp xếp theo [{baseTitle}] ({dirLabel})");
            }
            finally
            {
                state.IsApplyingSort = false;
            }
        };
    }

    private static void RestoreRowHover(DataGridView dgv, int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= dgv.Rows.Count) return;
        var row = dgv.Rows[rowIndex];
        if (row.DefaultCellStyle.BackColor == GridHoverBg)
            row.DefaultCellStyle.BackColor = Color.Empty;
    }

    private static void ApplySmartSort(DataGridView dgv, string propName, bool ascending)
    {
        int dir = ascending ? 1 : -1;

        if (dgv.DataSource is DataTable dt && dt.Columns.Contains(propName))
        {
            var sortedRows = dt.Rows.Cast<DataRow>().ToList();
            sortedRows.Sort((a, b) => dir * CompareSmart(a[propName], b[propName]));

            var cloned = dt.Clone();
            foreach (DataRow r in sortedRows)
                cloned.ImportRow(r);
            dgv.DataSource = cloned;
            return;
        }

        if (dgv.DataSource is IList list && list.Count > 1)
        {
            var firstItem = list[0];
            if (firstItem == null) return;
            Type itemType = firstItem.GetType();
            var prop = itemType.GetProperty(propName);
            if (prop == null) return;

            var items = list.Cast<object>().ToList();
            items.Sort((a, b) => dir * CompareSmart(prop.GetValue(a), prop.GetValue(b)));

            var typedList = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(itemType))!;
            foreach (object item in items)
                typedList.Add(item);

            dgv.DataSource = typedList;
        }
    }

    public static void ConfigureColumns(
        DataGridView dgv,
        Dictionary<string, (string Header, float Weight, DataGridViewContentAlignment Align)> specs)
    {
        foreach (var kv in specs)
        {
            if (!dgv.Columns.Contains(kv.Key)) continue;
            var col = dgv.Columns[kv.Key]!;
            col.HeaderText = kv.Value.Header;
            if (kv.Value.Weight > 0) col.FillWeight = kv.Value.Weight;
            col.DefaultCellStyle.Alignment = kv.Value.Align;
            if (kv.Value.Align == DataGridViewContentAlignment.MiddleRight)
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            else if (kv.Value.Align == DataGridViewContentAlignment.MiddleCenter)
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
    }

    private static int CompareSmart(object? a, object? b)
    {
        string sa = Convert.ToString(a, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
        string sb = Convert.ToString(b, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;

        if (TryParseSmartNumber(sa, out decimal na) && TryParseSmartNumber(sb, out decimal nb))
            return na.CompareTo(nb);

        if (DateTime.TryParse(sa, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime da) &&
            DateTime.TryParse(sb, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime db))
            return da.CompareTo(db);

        return StringComparer.Create(new CultureInfo("vi-VN"), ignoreCase: true).Compare(sa, sb);
    }

    private static bool TryParseSmartNumber(string text, out decimal number)
    {
        number = 0m;
        if (string.IsNullOrWhiteSpace(text)) return false;

        if (text.Equals("Điện", StringComparison.OrdinalIgnoreCase))
        {
            number = 0m;
            return true;
        }

        string cleaned = Regex.Replace(text, @"[₫đ\s]|cc$", "", RegexOptions.IgnoreCase).Trim();
        if (Regex.IsMatch(cleaned, @"^-?\d{1,3}(\.\d{3})+$"))
            cleaned = cleaned.Replace(".", "");

        return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out number);
    }

    // ==================== CUSTOM MODERN CONTROLS ====================

    private sealed class RoundedButton : Button
    {
        private readonly int _radius;

        public RoundedButton(int radius)
        {
            _radius = radius;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (Width > 4 && Height > 4)
            {
                using var path = CreateRoundedRectPath(new Rectangle(0, 0, Width, Height), _radius);
                Region = new Region(path);
            }
        }
    }

    private sealed class RoundedCardPanel : Panel
    {
        private readonly int _radius;
        private readonly Color? _topAccent;

        public RoundedCardPanel(int radius, Color? topAccent)
        {
            _radius = radius;
            _topAccent = topAccent;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width < 4 || rect.Height < 4) return;

            // Xóa góc ngoài theo màu nền cha để bo góc mượt không răng cưa
            using (var parentBrush = new SolidBrush(Parent?.BackColor ?? PageBg))
                e.Graphics.FillRectangle(parentBrush, ClientRectangle);

            using var path = CreateRoundedRectPath(rect, _radius);
            using (var bgBrush = new SolidBrush(BackColor))
                e.Graphics.FillPath(bgBrush, path);

            if (_topAccent.HasValue)
            {
                var oldClip = e.Graphics.Clip;
                e.Graphics.SetClip(path);
                using var accentBrush = new SolidBrush(_topAccent.Value);
                e.Graphics.FillRectangle(accentBrush, 0, 0, Width, 4);
                e.Graphics.Clip = oldClip;
            }

            using var borderPen = new Pen(BorderColor, 1f);
            e.Graphics.DrawPath(borderPen, path);
        }
    }

    private sealed class GradientKpiCard : Panel
    {
        private readonly Color _accent;
        private readonly Color _start;
        private readonly Color _end;
        private readonly string _symbol;

        public GradientKpiCard(Color accent, Color start, Color end, string symbol)
        {
            _accent = accent;
            _start = start;
            _end = end;
            _symbol = symbol;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width < 8 || rect.Height < 8) return;

            using (var parentBrush = new SolidBrush(Parent?.BackColor ?? PageBg))
                e.Graphics.FillRectangle(parentBrush, ClientRectangle);

            using var path = CreateRoundedRectPath(rect, 12);
            using (var grad = new LinearGradientBrush(rect, _start, _end, 25f))
                e.Graphics.FillPath(grad, path);

            // Thanh màu nhấn phía trên
            var oldClip = e.Graphics.Clip;
            e.Graphics.SetClip(path);
            using (var topBrush = new SolidBrush(_accent))
                e.Graphics.FillRectangle(topBrush, 0, 0, Width, 4);

            // Vòng tròn trang trí mờ góc phải
            using (var decoBrush = new SolidBrush(Color.FromArgb(24, _accent)))
                e.Graphics.FillEllipse(decoBrush, Width - 74, -14, 92, 92);

            // Huy hiệu tròn màu nhấn chứa biểu tượng
            var badgeRect = new Rectangle(Width - 52, (Height - 36) / 2 + 2, 36, 36);
            using (var badgeBrush = new SolidBrush(_accent))
                e.Graphics.FillEllipse(badgeBrush, badgeRect);

            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var symFont = new Font("Segoe UI Symbol", 13f, FontStyle.Bold))
            using (var whiteBrush = new SolidBrush(Color.White))
                e.Graphics.DrawString(_symbol, symFont, whiteBrush, badgeRect, sf);

            e.Graphics.Clip = oldClip;

            using var borderPen = new Pen(Color.FromArgb(90, _accent), 1f);
            e.Graphics.DrawPath(borderPen, path);
        }
    }
}
