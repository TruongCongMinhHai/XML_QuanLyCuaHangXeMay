namespace QLCuaHangXeMay.Forms
{
    partial class FrmDoiMatKhau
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
            _pnlHeader = new Panel();
            _lblHeaderTitle = new Label();
            _lblHeaderSub = new Label();
            _grid = new TableLayoutPanel();
            _lblOld = new Label();
            _txtOld = new TextBox();
            _lblNew = new Label();
            _txtNew = new TextBox();
            _lblConfirm = new Label();
            _txtConfirm = new TextBox();
            _chkShow = new CheckBox();
            _flowButtons = new FlowLayoutPanel();
            _btnCancel = new Button();
            _btnSave = new Button();
            _pnlHeader.SuspendLayout();
            _grid.SuspendLayout();
            _flowButtons.SuspendLayout();
            SuspendLayout();
            // 
            // _pnlHeader
            // 
            _pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            _pnlHeader.Controls.Add(_lblHeaderTitle);
            _pnlHeader.Controls.Add(_lblHeaderSub);
            _pnlHeader.Dock = DockStyle.Top;
            _pnlHeader.Location = new Point(0, 0);
            _pnlHeader.Name = "_pnlHeader";
            _pnlHeader.Padding = new Padding(18, 10, 18, 8);
            _pnlHeader.Size = new Size(460, 58);
            _pnlHeader.TabIndex = 1;
            // 
            // _lblHeaderTitle
            // 
            _lblHeaderTitle.Dock = DockStyle.Top;
            _lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblHeaderTitle.ForeColor = Color.White;
            _lblHeaderTitle.Location = new Point(18, 10);
            _lblHeaderTitle.Name = "_lblHeaderTitle";
            _lblHeaderTitle.Size = new Size(424, 24);
            _lblHeaderTitle.TabIndex = 0;
            _lblHeaderTitle.Text = "ĐỔI MẬT KHẨU TÀI KHOẢN";
            // 
            // _lblHeaderSub
            // 
            _lblHeaderSub.Dock = DockStyle.Bottom;
            _lblHeaderSub.Font = new Font("Segoe UI", 8.5F);
            _lblHeaderSub.ForeColor = Color.FromArgb(147, 197, 253);
            _lblHeaderSub.Location = new Point(18, 32);
            _lblHeaderSub.Name = "_lblHeaderSub";
            _lblHeaderSub.Size = new Size(424, 18);
            _lblHeaderSub.TabIndex = 1;
            _lblHeaderSub.Text = "Tài khoản đang đăng nhập";
            // 
            // _grid
            // 
            _grid.ColumnCount = 2;
            _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _grid.Controls.Add(_lblOld, 0, 0);
            _grid.Controls.Add(_txtOld, 1, 0);
            _grid.Controls.Add(_lblNew, 0, 1);
            _grid.Controls.Add(_txtNew, 1, 1);
            _grid.Controls.Add(_lblConfirm, 0, 2);
            _grid.Controls.Add(_txtConfirm, 1, 2);
            _grid.Controls.Add(_chkShow, 1, 3);
            _grid.Controls.Add(_flowButtons, 0, 4);
            _grid.Dock = DockStyle.Fill;
            _grid.Location = new Point(0, 58);
            _grid.Name = "_grid";
            _grid.Padding = new Padding(18);
            _grid.RowCount = 5;
            _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            _grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            _grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _grid.Size = new Size(460, 232);
            _grid.TabIndex = 0;
            // 
            // _lblOld
            // 
            _lblOld.Dock = DockStyle.Fill;
            _lblOld.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblOld.Location = new Point(21, 18);
            _lblOld.Name = "_lblOld";
            _lblOld.Size = new Size(159, 38);
            _lblOld.TabIndex = 0;
            _lblOld.Text = "Mật khẩu cũ:";
            _lblOld.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtOld
            // 
            _txtOld.Dock = DockStyle.Fill;
            _txtOld.Location = new Point(186, 21);
            _txtOld.MaxLength = 100;
            _txtOld.Name = "_txtOld";
            _txtOld.Size = new Size(253, 29);
            _txtOld.TabIndex = 1;
            _txtOld.UseSystemPasswordChar = true;
            // 
            // _lblNew
            // 
            _lblNew.Dock = DockStyle.Fill;
            _lblNew.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblNew.Location = new Point(21, 56);
            _lblNew.Name = "_lblNew";
            _lblNew.Size = new Size(159, 38);
            _lblNew.TabIndex = 2;
            _lblNew.Text = "Mật khẩu mới:";
            _lblNew.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtNew
            // 
            _txtNew.Dock = DockStyle.Fill;
            _txtNew.Location = new Point(186, 59);
            _txtNew.MaxLength = 100;
            _txtNew.Name = "_txtNew";
            _txtNew.Size = new Size(253, 29);
            _txtNew.TabIndex = 3;
            _txtNew.UseSystemPasswordChar = true;
            // 
            // _lblConfirm
            // 
            _lblConfirm.Dock = DockStyle.Fill;
            _lblConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblConfirm.Location = new Point(21, 94);
            _lblConfirm.Name = "_lblConfirm";
            _lblConfirm.Size = new Size(159, 38);
            _lblConfirm.TabIndex = 4;
            _lblConfirm.Text = "Xác nhận mật khẩu:";
            _lblConfirm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _txtConfirm
            // 
            _txtConfirm.Dock = DockStyle.Fill;
            _txtConfirm.Location = new Point(186, 97);
            _txtConfirm.MaxLength = 100;
            _txtConfirm.Name = "_txtConfirm";
            _txtConfirm.Size = new Size(253, 29);
            _txtConfirm.TabIndex = 5;
            _txtConfirm.UseSystemPasswordChar = true;
            // 
            // _chkShow
            // 
            _chkShow.AutoSize = true;
            _chkShow.Location = new Point(186, 135);
            _chkShow.Name = "_chkShow";
            _chkShow.Size = new Size(133, 25);
            _chkShow.TabIndex = 6;
            _chkShow.Text = "Hiện mật khẩu";
            // 
            // _flowButtons
            // 
            _grid.SetColumnSpan(_flowButtons, 2);
            _flowButtons.Controls.Add(_btnCancel);
            _flowButtons.Controls.Add(_btnSave);
            _flowButtons.Dock = DockStyle.Fill;
            _flowButtons.FlowDirection = FlowDirection.RightToLeft;
            _flowButtons.Location = new Point(21, 173);
            _flowButtons.Name = "_flowButtons";
            _flowButtons.Size = new Size(418, 38);
            _flowButtons.TabIndex = 7;
            // 
            // _btnCancel
            // 
            _btnCancel.BackColor = Color.FromArgb(71, 85, 105);
            _btnCancel.Cursor = Cursors.Hand;
            _btnCancel.DialogResult = DialogResult.Cancel;
            _btnCancel.FlatAppearance.BorderSize = 0;
            _btnCancel.FlatStyle = FlatStyle.Flat;
            _btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnCancel.ForeColor = Color.White;
            _btnCancel.Location = new Point(325, 3);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(90, 34);
            _btnCancel.TabIndex = 0;
            _btnCancel.Text = "Hủy";
            _btnCancel.UseVisualStyleBackColor = false;
            // 
            // _btnSave
            // 
            _btnSave.BackColor = Color.FromArgb(37, 99, 235);
            _btnSave.Cursor = Cursors.Hand;
            _btnSave.FlatAppearance.BorderSize = 0;
            _btnSave.FlatStyle = FlatStyle.Flat;
            _btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnSave.ForeColor = Color.White;
            _btnSave.Location = new Point(194, 3);
            _btnSave.Name = "_btnSave";
            _btnSave.Size = new Size(125, 34);
            _btnSave.TabIndex = 1;
            _btnSave.Text = "Lưu mật khẩu";
            _btnSave.UseVisualStyleBackColor = false;
            // 
            // FrmDoiMatKhau
            // 
            AcceptButton = _btnSave;
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = _btnCancel;
            ClientSize = new Size(460, 290);
            Controls.Add(_grid);
            Controls.Add(_pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDoiMatKhau";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đổi mật khẩu";
            _pnlHeader.ResumeLayout(false);
            _grid.ResumeLayout(false);
            _grid.PerformLayout();
            _flowButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel _pnlHeader = null!;
        private System.Windows.Forms.Label _lblHeaderTitle = null!;
        private System.Windows.Forms.Label _lblHeaderSub = null!;
        private System.Windows.Forms.TableLayoutPanel _grid = null!;
        private System.Windows.Forms.Label _lblOld = null!;
        private System.Windows.Forms.TextBox _txtOld = null!;
        private System.Windows.Forms.Label _lblNew = null!;
        private System.Windows.Forms.TextBox _txtNew = null!;
        private System.Windows.Forms.Label _lblConfirm = null!;
        private System.Windows.Forms.TextBox _txtConfirm = null!;
        private System.Windows.Forms.CheckBox _chkShow = null!;
        private System.Windows.Forms.FlowLayoutPanel _flowButtons = null!;
        private System.Windows.Forms.Button _btnCancel = null!;
        private System.Windows.Forms.Button _btnSave = null!;
    }
}

