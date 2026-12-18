namespace QLCuaHangXeMay.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._pnlSidebar = new System.Windows.Forms.Panel();
            this._pnlMenu = new System.Windows.Forms.FlowLayoutPanel();
            this._btnNavDashboard = new System.Windows.Forms.Button();
            this._btnNavXeMay = new System.Windows.Forms.Button();
            this._btnNavHoaDon = new System.Windows.Forms.Button();
            this._btnNavKhachHang = new System.Windows.Forms.Button();
            this._btnNavThongKe = new System.Windows.Forms.Button();
            this._btnNavNhanVien = new System.Windows.Forms.Button();
            this._btnNavTaiKhoan = new System.Windows.Forms.Button();
            this._btnNavXmlTools = new System.Windows.Forms.Button();
            this._pnlBrand = new System.Windows.Forms.Panel();
            this._pnlBottom = new System.Windows.Forms.Panel();
            this._btnChangePassword = new System.Windows.Forms.Button();
            this._btnLogout = new System.Windows.Forms.Button();
            this._pnlHeader = new System.Windows.Forms.Panel();
            this._headerGrid = new System.Windows.Forms.TableLayoutPanel();
            this._lblPageTitle = new System.Windows.Forms.Label();
            this._pnlUserBadge = new System.Windows.Forms.Panel();
            this._lblUser = new System.Windows.Forms.Label();
            this._pnlContent = new System.Windows.Forms.Panel();
            this._pnlSidebar.SuspendLayout();
            this._pnlMenu.SuspendLayout();
            this._pnlBottom.SuspendLayout();
            this._pnlHeader.SuspendLayout();
            this._headerGrid.SuspendLayout();
            this._pnlUserBadge.SuspendLayout();
            this.SuspendLayout();

            // _pnlSidebar
            this._pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._pnlSidebar.Controls.Add(this._pnlMenu);
            this._pnlSidebar.Controls.Add(this._pnlBrand);
            this._pnlSidebar.Controls.Add(this._pnlBottom);
            this._pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this._pnlSidebar.Name = "_pnlSidebar";
            this._pnlSidebar.Width = 272;

            // _pnlBrand
            this._pnlBrand.BackColor = System.Drawing.Color.FromArgb(11, 18, 34);
            this._pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlBrand.Height = 84;
            this._pnlBrand.Name = "_pnlBrand";
            this._pnlBrand.Padding = new System.Windows.Forms.Padding(16, 14, 12, 10);

            // _pnlMenu
            this._pnlMenu.AutoScroll = true;
            this._pnlMenu.BackColor = System.Drawing.Color.Transparent;
            this._pnlMenu.Controls.Add(this._btnNavDashboard);
            this._pnlMenu.Controls.Add(this._btnNavXeMay);
            this._pnlMenu.Controls.Add(this._btnNavHoaDon);
            this._pnlMenu.Controls.Add(this._btnNavKhachHang);
            this._pnlMenu.Controls.Add(this._btnNavThongKe);
            this._pnlMenu.Controls.Add(this._btnNavNhanVien);
            this._pnlMenu.Controls.Add(this._btnNavTaiKhoan);
            this._pnlMenu.Controls.Add(this._btnNavXmlTools);
            this._pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._pnlMenu.Name = "_pnlMenu";
            this._pnlMenu.Padding = new System.Windows.Forms.Padding(12, 16, 12, 10);
            this._pnlMenu.WrapContents = false;

            ConfigureNavButton(this._btnNavDashboard, "_btnNavDashboard", "■  Tổng quan");
            ConfigureNavButton(this._btnNavXeMay, "_btnNavXeMay", "◈  Quản lý Xe máy");
            ConfigureNavButton(this._btnNavHoaDon, "_btnNavHoaDon", "▤  Quản lý Hóa đơn");
            ConfigureNavButton(this._btnNavKhachHang, "_btnNavKhachHang", "◉  Quản lý Khách hàng");
            ConfigureNavButton(this._btnNavThongKe, "_btnNavThongKe", "▥  Thống kê Doanh thu");
            ConfigureNavButton(this._btnNavNhanVien, "_btnNavNhanVien", "◎  Quản lý Nhân viên");
            ConfigureNavButton(this._btnNavTaiKhoan, "_btnNavTaiKhoan", "◐  Quản lý Tài khoản");
            ConfigureNavButton(this._btnNavXmlTools, "_btnNavXmlTools", "✦  Tra cứu XSLT / XSD");

            // _pnlBottom
            this._pnlBottom.BackColor = System.Drawing.Color.FromArgb(11, 18, 34);
            this._pnlBottom.Controls.Add(this._btnChangePassword);
            this._pnlBottom.Controls.Add(this._btnLogout);
            this._pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pnlBottom.Height = 112;
            this._pnlBottom.Name = "_pnlBottom";
            this._pnlBottom.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);

            // _btnChangePassword
            this._btnChangePassword.BackColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this._btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnChangePassword.Dock = System.Windows.Forms.DockStyle.Top;
            this._btnChangePassword.FlatAppearance.BorderSize = 0;
            this._btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnChangePassword.ForeColor = System.Drawing.Color.White;
            this._btnChangePassword.Height = 38;
            this._btnChangePassword.Name = "_btnChangePassword";
            this._btnChangePassword.Text = "Đổi mật khẩu";

            // _btnLogout
            this._btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this._btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._btnLogout.FlatAppearance.BorderSize = 0;
            this._btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnLogout.ForeColor = System.Drawing.Color.White;
            this._btnLogout.Height = 38;
            this._btnLogout.Name = "_btnLogout";
            this._btnLogout.Text = "Đăng xuất";

            // _pnlHeader
            this._pnlHeader.BackColor = System.Drawing.Color.White;
            this._pnlHeader.Controls.Add(this._headerGrid);
            this._pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlHeader.Height = 66;
            this._pnlHeader.Name = "_pnlHeader";
            this._pnlHeader.Padding = new System.Windows.Forms.Padding(22, 6, 22, 4);

            // _headerGrid
            this._headerGrid.BackColor = System.Drawing.Color.Transparent;
            this._headerGrid.ColumnCount = 2;
            this._headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._headerGrid.Controls.Add(this._lblPageTitle, 0, 0);
            this._headerGrid.Controls.Add(this._pnlUserBadge, 1, 0);
            this._headerGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._headerGrid.Name = "_headerGrid";
            this._headerGrid.RowCount = 1;
            this._headerGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // _lblPageTitle
            this._lblPageTitle.AutoEllipsis = true;
            this._lblPageTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this._lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblPageTitle.Name = "_lblPageTitle";
            this._lblPageTitle.Text = "Tổng quan hệ thống";
            this._lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblPageTitle.UseMnemonic = false;

            // _pnlUserBadge
            this._pnlUserBadge.AutoSize = true;
            this._pnlUserBadge.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._pnlUserBadge.BackColor = System.Drawing.Color.White;
            this._pnlUserBadge.Controls.Add(this._lblUser);
            this._pnlUserBadge.Margin = new System.Windows.Forms.Padding(12, 9, 0, 9);
            this._pnlUserBadge.Name = "_pnlUserBadge";
            this._pnlUserBadge.Padding = new System.Windows.Forms.Padding(14, 7, 14, 7);

            // _lblUser
            this._lblUser.AutoSize = true;
            this._lblUser.BackColor = System.Drawing.Color.Transparent;
            this._lblUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblUser.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this._lblUser.Name = "_lblUser";
            this._lblUser.Text = "●  Quản trị viên";

            // _pnlContent
            this._pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this._pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlContent.Name = "_pnlContent";
            this._pnlContent.Padding = new System.Windows.Forms.Padding(18);

            // FrmMain
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Controls.Add(this._pnlContent);
            this.Controls.Add(this._pnlHeader);
            this.Controls.Add(this._pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1060, 660);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Cửa Hàng Xe Máy — Công Nghệ XML";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            this._pnlSidebar.ResumeLayout(false);
            this._pnlMenu.ResumeLayout(false);
            this._pnlBottom.ResumeLayout(false);
            this._pnlHeader.ResumeLayout(false);
            this._headerGrid.ResumeLayout(false);
            this._headerGrid.PerformLayout();
            this._pnlUserBadge.ResumeLayout(false);
            this._pnlUserBadge.PerformLayout();
            this.ResumeLayout(false);
        }

        private static void ConfigureNavButton(System.Windows.Forms.Button btn, string name, string text)
        {
            btn.BackColor = System.Drawing.Color.Transparent;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9.6F);
            btn.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btn.Height = 44;
            btn.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            btn.Name = name;
            btn.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            btn.Text = text;
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Width = 244;
        }

        private System.Windows.Forms.Panel _pnlSidebar = null!;
        private System.Windows.Forms.FlowLayoutPanel _pnlMenu = null!;
        private System.Windows.Forms.Button _btnNavDashboard = null!;
        private System.Windows.Forms.Button _btnNavXeMay = null!;
        private System.Windows.Forms.Button _btnNavHoaDon = null!;
        private System.Windows.Forms.Button _btnNavKhachHang = null!;
        private System.Windows.Forms.Button _btnNavThongKe = null!;
        private System.Windows.Forms.Button _btnNavNhanVien = null!;
        private System.Windows.Forms.Button _btnNavTaiKhoan = null!;
        private System.Windows.Forms.Button _btnNavXmlTools = null!;
        private System.Windows.Forms.Panel _pnlBrand = null!;
        private System.Windows.Forms.Panel _pnlBottom = null!;
        private System.Windows.Forms.Button _btnChangePassword = null!;
        private System.Windows.Forms.Button _btnLogout = null!;
        private System.Windows.Forms.Panel _pnlHeader = null!;
        private System.Windows.Forms.TableLayoutPanel _headerGrid = null!;
        private System.Windows.Forms.Label _lblPageTitle = null!;
        private System.Windows.Forms.Panel _pnlUserBadge = null!;
        private System.Windows.Forms.Label _lblUser = null!;
        private System.Windows.Forms.Panel _pnlContent = null!;
    }
}

