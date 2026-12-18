namespace QLCuaHangXeMay.Forms
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer? components = null;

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
            this._root = new System.Windows.Forms.TableLayoutPanel();
            this._pnlHero = new System.Windows.Forms.Panel();
            this._pnlRight = new System.Windows.Forms.Panel();
            this._formStack = new System.Windows.Forms.TableLayoutPanel();
            this._lblHeading = new System.Windows.Forms.Label();
            this._lblSubheading = new System.Windows.Forms.Label();
            this._lblUser = new System.Windows.Forms.Label();
            this._pnlUserWrap = new System.Windows.Forms.Panel();
            this._txtUsername = new System.Windows.Forms.TextBox();
            this._lblPass = new System.Windows.Forms.Label();
            this._pnlPassWrap = new System.Windows.Forms.Panel();
            this._txtPassword = new System.Windows.Forms.TextBox();
            this._chkShowPassword = new System.Windows.Forms.CheckBox();
            this._lblError = new System.Windows.Forms.Label();
            this._btnGrid = new System.Windows.Forms.TableLayoutPanel();
            this._btnLogin = new System.Windows.Forms.Button();
            this._btnExit = new System.Windows.Forms.Button();
            this._root.SuspendLayout();
            this._pnlRight.SuspendLayout();
            this._formStack.SuspendLayout();
            this._pnlUserWrap.SuspendLayout();
            this._pnlPassWrap.SuspendLayout();
            this._btnGrid.SuspendLayout();
            this.SuspendLayout();

            // _root
            this._root.ColumnCount = 2;
            this._root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this._root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this._root.Controls.Add(this._pnlHero, 0, 0);
            this._root.Controls.Add(this._pnlRight, 1, 0);
            this._root.Dock = System.Windows.Forms.DockStyle.Fill;
            this._root.Margin = new System.Windows.Forms.Padding(0);
            this._root.Name = "_root";
            this._root.RowCount = 1;
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // _pnlHero
            this._pnlHero.BackColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this._pnlHero.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlHero.Margin = new System.Windows.Forms.Padding(0);
            this._pnlHero.Name = "_pnlHero";

            // _pnlRight
            this._pnlRight.AutoScroll = true;
            this._pnlRight.BackColor = System.Drawing.Color.White;
            this._pnlRight.Controls.Add(this._formStack);
            this._pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlRight.Margin = new System.Windows.Forms.Padding(0);
            this._pnlRight.Name = "_pnlRight";
            this._pnlRight.Padding = new System.Windows.Forms.Padding(44, 34, 44, 26);

            // _formStack
            this._formStack.ColumnCount = 1;
            this._formStack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._formStack.Controls.Add(this._lblHeading, 0, 1);
            this._formStack.Controls.Add(this._lblSubheading, 0, 2);
            this._formStack.Controls.Add(this._lblUser, 0, 3);
            this._formStack.Controls.Add(this._pnlUserWrap, 0, 4);
            this._formStack.Controls.Add(this._lblPass, 0, 5);
            this._formStack.Controls.Add(this._pnlPassWrap, 0, 6);
            this._formStack.Controls.Add(this._chkShowPassword, 0, 7);
            this._formStack.Controls.Add(this._lblError, 0, 8);
            this._formStack.Controls.Add(this._btnGrid, 0, 9);
            this._formStack.Dock = System.Windows.Forms.DockStyle.Fill;
            this._formStack.Name = "_formStack";
            this._formStack.RowCount = 11;
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this._formStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));

            // _lblHeading
            this._lblHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this._lblHeading.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblHeading.Name = "_lblHeading";
            this._lblHeading.Text = "Đăng nhập hệ thống";
            this._lblHeading.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // _lblSubheading
            this._lblSubheading.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblSubheading.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblSubheading.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblSubheading.Name = "_lblSubheading";
            this._lblSubheading.Text = "Vui lòng nhập tài khoản được cấp để truy cập phần mềm";
            this._lblSubheading.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            // _lblUser
            this._lblUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblUser.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblUser.Name = "_lblUser";
            this._lblUser.Text = "Tên đăng nhập";
            this._lblUser.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // _pnlUserWrap
            this._pnlUserWrap.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this._pnlUserWrap.Controls.Add(this._txtUsername);
            this._pnlUserWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlUserWrap.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this._pnlUserWrap.Name = "_pnlUserWrap";
            this._pnlUserWrap.Padding = new System.Windows.Forms.Padding(12, 8, 12, 6);

            // _txtUsername
            this._txtUsername.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this._txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtUsername.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._txtUsername.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._txtUsername.Name = "_txtUsername";
            this._txtUsername.PlaceholderText = "Nhập tên đăng nhập...";

            // _lblPass
            this._lblPass.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblPass.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblPass.Name = "_lblPass";
            this._lblPass.Text = "Mật khẩu";
            this._lblPass.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            // _pnlPassWrap
            this._pnlPassWrap.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this._pnlPassWrap.Controls.Add(this._txtPassword);
            this._pnlPassWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlPassWrap.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this._pnlPassWrap.Name = "_pnlPassWrap";
            this._pnlPassWrap.Padding = new System.Windows.Forms.Padding(12, 8, 12, 6);

            // _txtPassword
            this._txtPassword.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this._txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._txtPassword.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._txtPassword.Name = "_txtPassword";
            this._txtPassword.PlaceholderText = "Nhập mật khẩu...";
            this._txtPassword.UseSystemPasswordChar = true;

            // _chkShowPassword
            this._chkShowPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this._chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._chkShowPassword.Name = "_chkShowPassword";
            this._chkShowPassword.Text = "Hiện mật khẩu";

            // _lblError
            this._lblError.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblError.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this._lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this._lblError.Name = "_lblError";
            this._lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // _btnGrid
            this._btnGrid.ColumnCount = 2;
            this._btnGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this._btnGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this._btnGrid.Controls.Add(this._btnLogin, 0, 0);
            this._btnGrid.Controls.Add(this._btnExit, 1, 0);
            this._btnGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnGrid.Name = "_btnGrid";
            this._btnGrid.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this._btnGrid.RowCount = 1;
            this._btnGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // _btnLogin
            this._btnLogin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnLogin.FlatAppearance.BorderSize = 0;
            this._btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this._btnLogin.ForeColor = System.Drawing.Color.White;
            this._btnLogin.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._btnLogin.Name = "_btnLogin";
            this._btnLogin.Text = "ĐĂNG NHẬP";

            // _btnExit
            this._btnExit.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnExit.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnExit.FlatAppearance.BorderSize = 0;
            this._btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnExit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnExit.ForeColor = System.Drawing.Color.White;
            this._btnExit.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this._btnExit.Name = "_btnExit";
            this._btnExit.Text = "Thoát";

            // FrmDangNhap
            this.AcceptButton = this._btnLogin;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._btnExit;
            this.ClientSize = new System.Drawing.Size(1040, 650);
            this.Controls.Add(this._root);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập — Quản Lý Cửa Hàng Xe Máy (Công Nghệ XML)";

            this._root.ResumeLayout(false);
            this._pnlRight.ResumeLayout(false);
            this._formStack.ResumeLayout(false);
            this._pnlUserWrap.ResumeLayout(false);
            this._pnlUserWrap.PerformLayout();
            this._pnlPassWrap.ResumeLayout(false);
            this._pnlPassWrap.PerformLayout();
            this._btnGrid.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel _root = null!;
        private System.Windows.Forms.Panel _pnlHero = null!;
        private System.Windows.Forms.Panel _pnlRight = null!;
        private System.Windows.Forms.TableLayoutPanel _formStack = null!;
        private System.Windows.Forms.Label _lblHeading = null!;
        private System.Windows.Forms.Label _lblSubheading = null!;
        private System.Windows.Forms.Label _lblUser = null!;
        private System.Windows.Forms.Panel _pnlUserWrap = null!;
        private System.Windows.Forms.TextBox _txtUsername = null!;
        private System.Windows.Forms.Label _lblPass = null!;
        private System.Windows.Forms.Panel _pnlPassWrap = null!;
        private System.Windows.Forms.TextBox _txtPassword = null!;
        private System.Windows.Forms.CheckBox _chkShowPassword = null!;
        private System.Windows.Forms.Label _lblError = null!;
        private System.Windows.Forms.TableLayoutPanel _btnGrid = null!;
        private System.Windows.Forms.Button _btnLogin = null!;
        private System.Windows.Forms.Button _btnExit = null!;
    }
}
