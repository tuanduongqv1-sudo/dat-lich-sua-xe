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
            this.mnuTiepNhanXe.Text = "Tiếp nhận xe ";

            // 
            // mnuPhieuSuaChua
            // 
            this.mnuPhieuSuaChua.Name = "mnuPhieuSuaChua";
            this.mnuPhieuSuaChua.ShowShortcutKeys = false;
            this.mnuPhieuSuaChua.Size = new System.Drawing.Size(126, 26);
            this.mnuPhieuSuaChua.Text = "Phiếu sửa chữa ";
           
            // 
            // mnuLapHoaDon
            // 
            this.mnuLapHoaDon.Name = "mnuLapHoaDon";
            this.mnuLapHoaDon.Size = new System.Drawing.Size(110, 26);
            this.mnuLapHoaDon.Text = "Lập hóa đơn ";
           
            // 
            // mnuKhachHangXe
            // 
            this.mnuKhachHangXe.Name = "mnuKhachHangXe";
            this.mnuKhachHangXe.Size = new System.Drawing.Size(140, 26);
            this.mnuKhachHangXe.Text = "Khách hàng và Xe";
           
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(158, 26);
            this.mnuDanhMuc.Text = "Dịch vu và phụ tùng ";
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(95, 26);
            this.mnuDangXuat.Text = "Đăng xuất ";
            // 
            // sttChinh
            // 
            this.sttChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sttChinh.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.sttChinh.Location = new System.Drawing.Point(0, 30);
            this.sttChinh.Name = "sttChinh";
            this.sttChinh.Size = new System.Drawing.Size(901, 472);
            this.sttChinh.TabIndex = 1;
            this.sttChinh.Text = "statusStrip1";
            
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(0, 16);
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
            this.Text = "Hệ thống đặt lịch sửa chữa xe máy ";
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