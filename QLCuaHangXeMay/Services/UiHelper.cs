using System.Globalization;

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

    public static readonly Font FontRegular = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font FontBold = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font FontHeading = new("Segoe UI", 14f, FontStyle.Bold);
    public static readonly Font FontSubHeading = new("Segoe UI", 11f, FontStyle.Bold);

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

    public static void StyleGrid(DataGridView dgv)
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
        dgv.RowTemplate.Height = 32;
        dgv.ColumnHeadersHeight = 36;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.White,
            Font = FontBold,
            Padding = new Padding(6, 0, 6, 0)
        };
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = FontRegular,
            ForeColor = TextDark,
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = TextDark,
            Padding = new Padding(6, 2, 6, 2)
        };
        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252)
        };
    }

    public static Panel CreateCard(Padding? padding = null) => new()
    {
        BackColor = CardBg,
        Padding = padding ?? new Padding(14),
        BorderStyle = BorderStyle.FixedSingle
    };
}
