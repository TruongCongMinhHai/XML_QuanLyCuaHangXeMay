using System.Collections;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace QLCuaHangXeMay.Services;

public static class UiHelper
{
    public static readonly Color SidebarBg = Color.FromArgb(24, 34, 52);
    public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);
    public static readonly Color SidebarHover = Color.FromArgb(40, 56, 82);
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Secondary = Color.FromArgb(100, 116, 139);
    public static readonly Color PageBg = Color.FromArgb(241, 245, 249);
    public static readonly Color CardBg = Color.White;
    public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
    public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

    private static readonly Color GridHeaderBg = Color.FromArgb(30, 41, 59);
    private static readonly Color GridAltRowBg = Color.FromArgb(248, 250, 252);
    private static readonly Color GridHoverBg = Color.FromArgb(239, 246, 255);
    private static readonly Color GridSelectBg = Color.FromArgb(219, 234, 254);

    public static readonly Font FontRegular = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font FontBold = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font FontHeading = new("Segoe UI", 14f, FontStyle.Bold);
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

    public static Button CreateButton(string text, Color backColor, int minWidth = 100, int height = 34)
    {
        var btn = new Button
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
            Padding = new Padding(12, 0, 12, 0),
            Margin = new Padding(0, 0, 8, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    public static void StyleGrid(DataGridView dgv, bool allowSort = true, Action<string>? onSortChanged = null)
    {
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = BorderColor;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ShowCellToolTips = true;
        dgv.RowTemplate.Height = 34;
        dgv.ColumnHeadersHeight = 38;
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
            Padding = new Padding(8, 0, 8, 0)
        };
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = TextDark,
            SelectionBackColor = GridSelectBg,
            SelectionForeColor = TextDark,
            Font = FontRegular,
            Padding = new Padding(8, 2, 8, 2)
        };
        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridAltRowBg,
            ForeColor = TextDark,
            SelectionBackColor = GridSelectBg,
            SelectionForeColor = TextDark,
            Font = FontRegular,
            Padding = new Padding(8, 2, 8, 2)
        };

        var state = new GridSortState();

        // Tắt sort tự động mặc định gây nhảy sai kiểu số, thay bằng Programmatic Sort rõ ràng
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

        // Hiệu ứng hover dòng nhẹ nhàng, luôn giữ chữ đen đậm dễ đọc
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

            // Lưu lại tiêu đề tiếng Việt và FillWeight hiện tại trước khi rebind dữ liệu đã sắp xếp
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
        {
            row.DefaultCellStyle.BackColor = Color.Empty;
        }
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

            // Tạo đúng List<T> theo kiểu runtime để DataGridView giữ nguyên toàn bộ cột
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

        // Xử lý giá trị dạng "32.500.000 ₫", "160 cc", "Điện" (= 0 cc)
        if (text.Equals("Điện", StringComparison.OrdinalIgnoreCase))
        {
            number = 0m;
            return true;
        }

        string cleaned = Regex.Replace(text, @"[₫đ\s]|cc$", "", RegexOptions.IgnoreCase).Trim();
        // Nếu có dấu chấm ngăn cách hàng nghìn kiểu VN (vd 32.500.000)
        if (Regex.IsMatch(cleaned, @"^-?\d{1,3}(\.\d{3})+$"))
            cleaned = cleaned.Replace(".", "");

        return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out number);
    }

    public static Panel CreateCard(Padding? padding = null) => new()
    {
        BackColor = CardBg,
        Padding = padding ?? new Padding(14),
        BorderStyle = BorderStyle.FixedSingle
    };
}
