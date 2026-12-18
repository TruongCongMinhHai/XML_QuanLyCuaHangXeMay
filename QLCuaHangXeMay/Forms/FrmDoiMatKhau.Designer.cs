namespace QLCuaHangXeMay.Forms
{
    partial class FrmDoiMatKhau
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
            this._pnlHeader = new System.Windows.Forms.Panel();
            this._lblHeaderTitle = new System.Windows.Forms.Label();
            this._lblHeaderSub = new System.Windows.Forms.Label();
            this._grid = new System.Windows.Forms.TableLayoutPanel();
            this._lblOld = new System.Windows.Forms.Label();
            this._txtOld = new System.Windows.Forms.TextBox();
            this._lblNew = new System.Windows.Forms.Label();
            this._txtNew = new System.Windows.Forms.TextBox();
            this._lblConfirm = new System.Windows.Forms.Label();
            this._txtConfirm = new System.Windows.Forms.TextBox();
            this._chkShow = new System.Windows.Forms.CheckBox();
            this._flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            this._pnlHeader.SuspendLayout();
            this._grid.SuspendLayout();
            this._flowButtons.SuspendLayout();
            this.SuspendLayout();

            // _pnlHeader
            this._pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._pnlHeader.Controls.Add(this._lblHeaderTitle);
            this._pnlHeader.Controls.Add(this._lblHeaderSub);
            this._pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlHeader.Height = 58;
            this._pnlHeader.Name = "_pnlHeader";
            this._pnlHeader.Padding = new System.Windows.Forms.Padding(18, 10, 18, 8);

            // _lblHeaderTitle
            this._lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this._lblHeaderTitle.Height = 24;
            this._lblHeaderTitle.Name = "_lblHeaderTitle";
            this._lblHeaderTitle.Text = "ĐỔI MẬT KHẨU TÀI KHOẢN";

            // _lblHeaderSub
            this._lblHeaderSub.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this._lblHeaderSub.Height = 18;
            this._lblHeaderSub.Name = "_lblHeaderSub";
            this._lblHeaderSub.Text = "Tài khoản đang đăng nhập";

            // _grid
            this._grid.ColumnCount = 2;
            this._grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this._grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._grid.Controls.Add(this._lblOld, 0, 0);
            this._grid.Controls.Add(this._txtOld, 1, 0);
            this._grid.Controls.Add(this._lblNew, 0, 1);
            this._grid.Controls.Add(this._txtNew, 1, 1);
            this._grid.Controls.Add(this._lblConfirm, 0, 2);
            this._grid.Controls.Add(this._txtConfirm, 1, 2);
            this._grid.Controls.Add(this._chkShow, 1, 3);
            this._grid.Controls.Add(this._flowButtons, 0, 4);
            this._grid.SetColumnSpan(this._flowButtons, 2);
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Name = "_grid";
            this._grid.Padding = new System.Windows.Forms.Padding(18);
            this._grid.RowCount = 5;
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // _lblOld
            this._lblOld.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblOld.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblOld.Name = "_lblOld";
            this._lblOld.Text = "Mật khẩu cũ:";
            this._lblOld.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // _txtOld
            this._txtOld.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtOld.MaxLength = 100;
            this._txtOld.Name = "_txtOld";
            this._txtOld.UseSystemPasswordChar = true;

            // _lblNew
            this._lblNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblNew.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblNew.Name = "_lblNew";
            this._lblNew.Text = "Mật khẩu mới:";
            this._lblNew.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // _txtNew
            this._txtNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtNew.MaxLength = 100;
            this._txtNew.Name = "_txtNew";
            this._txtNew.UseSystemPasswordChar = true;

            // _lblConfirm
            this._lblConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblConfirm.Name = "_lblConfirm";
            this._lblConfirm.Text = "Xác nhận mật khẩu:";
            this._lblConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // _txtConfirm
            this._txtConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtConfirm.MaxLength = 100;
            this._txtConfirm.Name = "_txtConfirm";
            this._txtConfirm.UseSystemPasswordChar = true;

            // _chkShow
            this._chkShow.AutoSize = true;
            this._chkShow.Name = "_chkShow";
            this._chkShow.Text = "Hiện mật khẩu";

            // _flowButtons
            this._flowButtons.Controls.Add(this._btnCancel);
            this._flowButtons.Controls.Add(this._btnSave);
            this._flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._flowButtons.Name = "_flowButtons";

            // _btnCancel
            this._btnCancel.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.FlatAppearance.BorderSize = 0;
            this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancel.ForeColor = System.Drawing.Color.White;
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(90, 34);
            this._btnCancel.Text = "Hủy";

            // _btnSave
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSave.FlatAppearance.BorderSize = 0;
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSave.ForeColor = System.Drawing.Color.White;
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(125, 34);
            this._btnSave.Text = "Lưu mật khẩu";

            // FrmDoiMatKhau
            this.AcceptButton = this._btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(460, 290);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDoiMatKhau";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đổi mật khẩu";

            this._pnlHeader.ResumeLayout(false);
            this._grid.ResumeLayout(false);
            this._grid.PerformLayout();
            this._flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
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
