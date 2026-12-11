namespace DatLichSuaXe.GUI
{
    partial class FrmChinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mnuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuTiepNhanXe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhieuSuaChua = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLapHoaDon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKhachHangXe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.sttChinh = new System.Windows.Forms.StatusStrip();
            this.lblTrangThai = new System.Windows.Forms.ToolStripStatusLabel();
            this.mnuChinh.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuChinh
            // 
            this.mnuChinh.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTiepNhanXe,
            this.mnuPhieuSuaChua,
            this.mnuLapHoaDon,
            this.mnuKhachHangXe,
            this.mnuDanhMuc,
            this.mnuDangXuat});
            this.mnuChinh.Location = new System.Drawing.Point(0, 0);
            this.mnuChinh.Name = "mnuChinh";
            this.mnuChinh.Size = new System.Drawing.Size(901, 30);
            this.mnuChinh.TabIndex = 0;

            // 
            // mnuTiepNhanXe
            // 
            this.mnuTiepNhanXe.Name = "mnuTiepNhanXe";
            this.mnuTiepNhanXe.Size = new System.Drawing.Size(111, 26);
            this.mnuTiepNhanXe.Text = "Tiếp nhận xe";
            this.mnuTiepNhanXe.Click += new System.EventHandler(this.mnuTiepNhanXe_Click);

            // 
            // mnuPhieuSuaChua
            // 
            this.mnuPhieuSuaChua.Name = "mnuPhieuSuaChua";
            this.mnuPhieuSuaChua.Size = new System.Drawing.Size(126, 26);
            this.mnuPhieuSuaChua.Text = "Phiếu sửa chữa";
            this.mnuPhieuSuaChua.Click += new System.EventHandler(this.mnuPhieuSuaChua_Click);

            // 
            // mnuLapHoaDon
            // 
            this.mnuLapHoaDon.Name = "mnuLapHoaDon";
            this.mnuLapHoaDon.Size = new System.Drawing.Size(110, 26);
            this.mnuLapHoaDon.Text = "Lập hóa đơn";
            this.mnuLapHoaDon.Click += new System.EventHandler(this.mnuLapHoaDon_Click);

            // 
            // mnuKhachHangXe
            // 
            this.mnuKhachHangXe.Name = "mnuKhachHangXe";
            this.mnuKhachHangXe.Size = new System.Drawing.Size(140, 26);
            this.mnuKhachHangXe.Text = "Khách hàng và xe";
            this.mnuKhachHangXe.Click += new System.EventHandler(this.mnuKhachHangXe_Click);

            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(158, 26);
            this.mnuDanhMuc.Text = "Dịch vụ và phụ tùng";
            this.mnuDanhMuc.Click += new System.EventHandler(this.mnuDanhMuc_Click);
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(95, 26);
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // 
            // sttChinh
            // 
            this.sttChinh.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.sttChinh.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.sttChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblTrangThai});
            this.sttChinh.Location = new System.Drawing.Point(0, 480);
            this.sttChinh.Name = "sttChinh";
            this.sttChinh.Size = new System.Drawing.Size(901, 22);
            this.sttChinh.TabIndex = 1;

            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Name = "lblTrangThai";
            // 
            // FrmChinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 502);
            this.Controls.Add(this.sttChinh);
            this.Controls.Add(this.mnuChinh);
            this.MainMenuStrip = this.mnuChinh;
            this.Name = "FrmChinh";
            this.Text = "Hệ thống đặt lịch sửa chữa xe máy";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmChinh_FormClosed);
            this.IsMdiContainer = true;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmChinh_Load);
            this.mnuChinh.ResumeLayout(false);
            this.mnuChinh.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuTiepNhanXe;
        private System.Windows.Forms.ToolStripMenuItem mnuPhieuSuaChua;
        private System.Windows.Forms.ToolStripMenuItem mnuLapHoaDon;
        private System.Windows.Forms.ToolStripMenuItem mnuKhachHangXe;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.StatusStrip sttChinh;
        private System.Windows.Forms.ToolStripStatusLabel lblTrangThai;
    }
}
