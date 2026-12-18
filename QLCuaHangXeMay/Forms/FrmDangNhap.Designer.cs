namespace QLCuaHangXeMay.Forms
{
    partial class FrmDangNhap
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
            _root = new TableLayoutPanel();
            _pnlHero = new Panel();
            _pnlRight = new Panel();
            _formStack = new TableLayoutPanel();
            _lblHeading = new Label();
            _lblSubheading = new Label();
            _lblUser = new Label();
            _pnlUserWrap = new Panel();
            _txtUsername = new TextBox();
            _lblPass = new Label();
            _pnlPassWrap = new Panel();
            _txtPassword = new TextBox();
            _chkShowPassword = new CheckBox();
            _lblError = new Label();
            _btnGrid = new TableLayoutPanel();
            _btnLogin = new Button();
            _btnExit = new Button();
            _root.SuspendLayout();
            _pnlRight.SuspendLayout();
            _formStack.SuspendLayout();
            _pnlUserWrap.SuspendLayout();
            _pnlPassWrap.SuspendLayout();
            _btnGrid.SuspendLayout();
            SuspendLayout();
            // 
            // _root
            // 
            _root.ColumnCount = 2;
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            _root.Controls.Add(_pnlHero, 0, 0);
            _root.Controls.Add(_pnlRight, 1, 0);
            _root.Dock = DockStyle.Fill;
            _root.Location = new Point(0, 0);
            _root.Margin = new Padding(0);
            _root.Name = "_root";
            _root.RowCount = 1;
            _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _root.Size = new Size(1040, 650);
            _root.TabIndex = 0;
            // 
            // _pnlHero
            // 
            _pnlHero.BackColor = Color.FromArgb(30, 58, 138);
            _pnlHero.Dock = DockStyle.Fill;
            _pnlHero.Location = new Point(0, 0);
            _pnlHero.Margin = new Padding(0);
            _pnlHero.Name = "_pnlHero";
            _pnlHero.Size = new Size(468, 650);
            _pnlHero.TabIndex = 0;
            // 
            // _pnlRight
            // 
            _pnlRight.AutoScroll = true;
            _pnlRight.BackColor = Color.White;
            _pnlRight.Controls.Add(_formStack);
            _pnlRight.Dock = DockStyle.Fill;
            _pnlRight.Location = new Point(468, 0);
            _pnlRight.Margin = new Padding(0);
            _pnlRight.Name = "_pnlRight";
            _pnlRight.Padding = new Padding(44, 34, 44, 26);
            _pnlRight.Size = new Size(572, 650);
            _pnlRight.TabIndex = 1;
            // 
            // _formStack
            // 
            _formStack.ColumnCount = 1;
            _formStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _formStack.Controls.Add(_lblHeading, 0, 1);
            _formStack.Controls.Add(_lblSubheading, 0, 2);
            _formStack.Controls.Add(_lblUser, 0, 3);
            _formStack.Controls.Add(_pnlUserWrap, 0, 4);
            _formStack.Controls.Add(_lblPass, 0, 5);
            _formStack.Controls.Add(_pnlPassWrap, 0, 6);
            _formStack.Controls.Add(_chkShowPassword, 0, 7);
            _formStack.Controls.Add(_lblError, 0, 8);
            _formStack.Controls.Add(_btnGrid, 0, 9);
            _formStack.Dock = DockStyle.Fill;
            _formStack.Location = new Point(44, 34);
            _formStack.Name = "_formStack";
            _formStack.RowCount = 11;
            _formStack.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            _formStack.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            _formStack.Size = new Size(484, 590);
            _formStack.TabIndex = 0;
            // 
            // _lblHeading
            // 
            _lblHeading.Dock = DockStyle.Fill;
            _lblHeading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _lblHeading.ForeColor = Color.FromArgb(15, 23, 42);
            _lblHeading.Location = new Point(3, 95);
            _lblHeading.Name = "_lblHeading";
            _lblHeading.Size = new Size(478, 48);
            _lblHeading.TabIndex = 0;
            _lblHeading.Text = "Đăng nhập hệ thống";
            _lblHeading.TextAlign = ContentAlignment.BottomLeft;
            // 
            // _lblSubheading
            // 
            _lblSubheading.Dock = DockStyle.Fill;
            _lblSubheading.Font = new Font("Segoe UI", 9.5F);
            _lblSubheading.ForeColor = Color.FromArgb(100, 116, 139);
            _lblSubheading.Location = new Point(3, 143);
            _lblSubheading.Name = "_lblSubheading";
            _lblSubheading.Size = new Size(478, 40);
            _lblSubheading.TabIndex = 1;
            _lblSubheading.Text = "Vui lòng nhập tài khoản được cấp để truy cập phần mềm";
            // 
            // _lblUser
            // 
            _lblUser.Dock = DockStyle.Fill;
            _lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblUser.ForeColor = Color.FromArgb(15, 23, 42);
            _lblUser.Location = new Point(3, 183);
            _lblUser.Name = "_lblUser";
            _lblUser.Size = new Size(478, 28);
            _lblUser.TabIndex = 2;
            _lblUser.Text = "Tên đăng nhập";
            _lblUser.TextAlign = ContentAlignment.BottomLeft;
            // 
            // _pnlUserWrap
            // 
            _pnlUserWrap.BackColor = Color.FromArgb(248, 250, 252);
            _pnlUserWrap.Controls.Add(_txtUsername);
            _pnlUserWrap.Dock = DockStyle.Fill;
            _pnlUserWrap.Location = new Point(0, 215);
            _pnlUserWrap.Margin = new Padding(0, 4, 0, 4);
            _pnlUserWrap.Name = "_pnlUserWrap";
            _pnlUserWrap.Padding = new Padding(12, 8, 12, 6);
            _pnlUserWrap.Size = new Size(484, 44);
            _pnlUserWrap.TabIndex = 3;
            // 
            // _txtUsername
            // 
            _txtUsername.BackColor = Color.FromArgb(248, 250, 252);
            _txtUsername.BorderStyle = BorderStyle.None;
            _txtUsername.Dock = DockStyle.Fill;
            _txtUsername.Font = new Font("Segoe UI", 10.5F);
            _txtUsername.ForeColor = Color.FromArgb(15, 23, 42);
            _txtUsername.Location = new Point(12, 8);
            _txtUsername.Name = "_txtUsername";
            _txtUsername.PlaceholderText = "Nhập tên đăng nhập...";
            _txtUsername.Size = new Size(460, 24);
            _txtUsername.TabIndex = 0;
            // 
            // _lblPass
            // 
            _lblPass.Dock = DockStyle.Fill;
            _lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblPass.ForeColor = Color.FromArgb(15, 23, 42);
            _lblPass.Location = new Point(3, 263);
            _lblPass.Name = "_lblPass";
            _lblPass.Size = new Size(478, 32);
            _lblPass.TabIndex = 4;
            _lblPass.Text = "Mật khẩu";
            _lblPass.TextAlign = ContentAlignment.BottomLeft;
            // 
            // _pnlPassWrap
            // 
            _pnlPassWrap.BackColor = Color.FromArgb(248, 250, 252);
            _pnlPassWrap.Controls.Add(_txtPassword);
            _pnlPassWrap.Dock = DockStyle.Fill;
            _pnlPassWrap.Location = new Point(0, 299);
            _pnlPassWrap.Margin = new Padding(0, 4, 0, 4);
            _pnlPassWrap.Name = "_pnlPassWrap";
            _pnlPassWrap.Padding = new Padding(12, 8, 12, 6);
            _pnlPassWrap.Size = new Size(484, 44);
            _pnlPassWrap.TabIndex = 5;
            // 
            // _txtPassword
            // 
            _txtPassword.BackColor = Color.FromArgb(248, 250, 252);
            _txtPassword.BorderStyle = BorderStyle.None;
            _txtPassword.Dock = DockStyle.Fill;
            _txtPassword.Font = new Font("Segoe UI", 10.5F);
            _txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            _txtPassword.Location = new Point(12, 8);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.PlaceholderText = "Nhập mật khẩu...";
            _txtPassword.Size = new Size(460, 24);
            _txtPassword.TabIndex = 0;
            _txtPassword.UseSystemPasswordChar = true;
            // 
            // _chkShowPassword
            // 
            _chkShowPassword.Dock = DockStyle.Fill;
            _chkShowPassword.Font = new Font("Segoe UI", 9.5F);
            _chkShowPassword.ForeColor = Color.FromArgb(100, 116, 139);
            _chkShowPassword.Location = new Point(3, 350);
            _chkShowPassword.Name = "_chkShowPassword";
            _chkShowPassword.Size = new Size(478, 28);
            _chkShowPassword.TabIndex = 6;
            _chkShowPassword.Text = "Hiện mật khẩu";
            // 
            // _lblError
            // 
            _lblError.Dock = DockStyle.Fill;
            _lblError.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            _lblError.ForeColor = Color.FromArgb(220, 38, 38);
            _lblError.Location = new Point(3, 381);
            _lblError.Name = "_lblError";
            _lblError.Size = new Size(478, 36);
            _lblError.TabIndex = 7;
            _lblError.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _btnGrid
            // 
            _btnGrid.ColumnCount = 2;
            _btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            _btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            _btnGrid.Controls.Add(_btnLogin, 0, 0);
            _btnGrid.Controls.Add(_btnExit, 1, 0);
            _btnGrid.Dock = DockStyle.Fill;
            _btnGrid.Location = new Point(3, 420);
            _btnGrid.Name = "_btnGrid";
            _btnGrid.Padding = new Padding(0, 4, 0, 4);
            _btnGrid.RowCount = 1;
            _btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _btnGrid.Size = new Size(478, 50);
            _btnGrid.TabIndex = 8;
            // 
            // _btnLogin
            // 
            _btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            _btnLogin.Cursor = Cursors.Hand;
            _btnLogin.Dock = DockStyle.Fill;
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.FlatStyle = FlatStyle.Flat;
            _btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            _btnLogin.ForeColor = Color.White;
            _btnLogin.Location = new Point(0, 4);
            _btnLogin.Margin = new Padding(0, 0, 8, 0);
            _btnLogin.Name = "_btnLogin";
            _btnLogin.Size = new Size(302, 42);
            _btnLogin.TabIndex = 0;
            _btnLogin.Text = "ĐĂNG NHẬP";
            _btnLogin.UseVisualStyleBackColor = false;
            // 
            // _btnExit
            // 
            _btnExit.BackColor = Color.FromArgb(71, 85, 105);
            _btnExit.Cursor = Cursors.Hand;
            _btnExit.Dock = DockStyle.Fill;
            _btnExit.FlatAppearance.BorderSize = 0;
            _btnExit.FlatStyle = FlatStyle.Flat;
            _btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnExit.ForeColor = Color.White;
            _btnExit.Location = new Point(316, 4);
            _btnExit.Margin = new Padding(6, 0, 0, 0);
            _btnExit.Name = "_btnExit";
            _btnExit.Size = new Size(162, 42);
            _btnExit.TabIndex = 1;
            _btnExit.Text = "Thoát";
            _btnExit.UseVisualStyleBackColor = false;
            // 
            // FrmDangNhap
            // 
            AcceptButton = _btnLogin;
            BackColor = Color.White;
            CancelButton = _btnExit;
            ClientSize = new Size(1040, 650);
            Controls.Add(_root);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập — Quản Lý Cửa Hàng Xe Máy (Công Nghệ XML)";
            _root.ResumeLayout(false);
            _pnlRight.ResumeLayout(false);
            _formStack.ResumeLayout(false);
            _pnlUserWrap.ResumeLayout(false);
            _pnlUserWrap.PerformLayout();
            _pnlPassWrap.ResumeLayout(false);
            _pnlPassWrap.PerformLayout();
            _btnGrid.ResumeLayout(false);
            ResumeLayout(false);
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

