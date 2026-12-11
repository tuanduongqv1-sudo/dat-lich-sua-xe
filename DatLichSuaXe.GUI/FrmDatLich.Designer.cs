namespace DatLichSuaXe.GUI
{
    partial class FrmDatLich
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpKhach = new System.Windows.Forms.GroupBox();
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.grpXe = new System.Windows.Forms.GroupBox();
            this.lblBienSo = new System.Windows.Forms.Label();
            this.txtBienSo = new System.Windows.Forms.TextBox();
            this.lblHangXe = new System.Windows.Forms.Label();
            this.txtHangXe = new System.Windows.Forms.TextBox();
            this.lblDongXe = new System.Windows.Forms.Label();
            this.txtDongXe = new System.Windows.Forms.TextBox();
            this.grpHen = new System.Windows.Forms.GroupBox();
            this.lblDichVu = new System.Windows.Forms.Label();
            this.cboDichVu = new System.Windows.Forms.ComboBox();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.dtpThoiGianHen = new System.Windows.Forms.DateTimePicker();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblBatBuoc = new System.Windows.Forms.Label();
            this.btnDatLich = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpKhach.SuspendLayout();
            this.grpXe.SuspendLayout();
            this.grpHen.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Location = new System.Drawing.Point(12, 15);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(596, 30);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "ĐẶT LỊCH SỬA CHỮA XE MÁY";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpKhach
            // 
            this.grpKhach.Controls.Add(this.txtHoTen);
            this.grpKhach.Controls.Add(this.lblHoTen);
            this.grpKhach.Controls.Add(this.lblGoiY);
            this.grpKhach.Controls.Add(this.txtSoDienThoai);
            this.grpKhach.Controls.Add(this.lblSoDienThoai);
            this.grpKhach.Location = new System.Drawing.Point(12, 55);
            this.grpKhach.Name = "grpKhach";
            this.grpKhach.Size = new System.Drawing.Size(596, 115);
            this.grpKhach.TabIndex = 1;
            this.grpKhach.TabStop = false;
            this.grpKhach.Text = "Thông tin khách hàng";
            // 
            // lblSoDienThoai
            // 
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Location = new System.Drawing.Point(20, 30);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(107, 20);
            this.lblSoDienThoai.TabIndex = 0;
            this.lblSoDienThoai.Text = "Số điện thoại: *";
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Location = new System.Drawing.Point(160, 27);
            this.txtSoDienThoai.MaxLength = 15;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(200, 22);
            this.txtSoDienThoai.TabIndex = 1;
            this.txtSoDienThoai.Leave += new System.EventHandler(this.txtSoDienThoai_Leave);
            // 
            // lblGoiY
            // 
            this.lblGoiY.AutoSize = true;
            this.lblGoiY.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblGoiY.ForeColor = System.Drawing.Color.Gray;
            this.lblGoiY.Location = new System.Drawing.Point(161, 53);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Size = new System.Drawing.Size(248, 19);
            this.lblGoiY.TabIndex = 2;
            this.lblGoiY.Text = "Khách cũ: nhập số rồi nhấn Tab để tự điền";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(20, 78);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(91, 20);
            this.lblHoTen.TabIndex = 3;
            this.lblHoTen.Text = "Họ và tên: *";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(160, 75);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(420, 22);
            this.txtHoTen.TabIndex = 4;
            // 
            // grpXe
            // 
            this.grpXe.Controls.Add(this.txtDongXe);
            this.grpXe.Controls.Add(this.lblDongXe);
            this.grpXe.Controls.Add(this.txtHangXe);
            this.grpXe.Controls.Add(this.lblHangXe);
            this.grpXe.Controls.Add(this.txtBienSo);
            this.grpXe.Controls.Add(this.lblBienSo);
            this.grpXe.Location = new System.Drawing.Point(12, 180);
            this.grpXe.Name = "grpXe";
            this.grpXe.Size = new System.Drawing.Size(596, 115);
            this.grpXe.TabIndex = 2;
            this.grpXe.TabStop = false;
            this.grpXe.Text = "Thông tin xe";
            // 
            // lblBienSo
            // 
            this.lblBienSo.AutoSize = true;
            this.lblBienSo.Location = new System.Drawing.Point(20, 32);
            this.lblBienSo.Name = "lblBienSo";
            this.lblBienSo.Size = new System.Drawing.Size(71, 20);
            this.lblBienSo.TabIndex = 0;
            this.lblBienSo.Text = "Biển số: *";
            // 
            // txtBienSo
            // 
            this.txtBienSo.Location = new System.Drawing.Point(160, 29);
            this.txtBienSo.MaxLength = 15;
            this.txtBienSo.Name = "txtBienSo";
            this.txtBienSo.Size = new System.Drawing.Size(200, 22);
            this.txtBienSo.TabIndex = 1;
            // 
            // lblHangXe
            // 
            this.lblHangXe.AutoSize = true;
            this.lblHangXe.Location = new System.Drawing.Point(20, 68);
            this.lblHangXe.Name = "lblHangXe";
            this.lblHangXe.Size = new System.Drawing.Size(65, 20);
            this.lblHangXe.TabIndex = 2;
            this.lblHangXe.Text = "Hãng xe:";
            // 
            // txtHangXe
            // 
            this.txtHangXe.Location = new System.Drawing.Point(160, 65);
            this.txtHangXe.MaxLength = 50;
            this.txtHangXe.Name = "txtHangXe";
            this.txtHangXe.Size = new System.Drawing.Size(200, 22);
            this.txtHangXe.TabIndex = 3;
            // 
            // lblDongXe
            // 
            this.lblDongXe.AutoSize = true;
            this.lblDongXe.Location = new System.Drawing.Point(380, 68);
            this.lblDongXe.Name = "lblDongXe";
            this.lblDongXe.Size = new System.Drawing.Size(64, 20);
            this.lblDongXe.TabIndex = 4;
            this.lblDongXe.Text = "Dòng xe:";
            // 
            // txtDongXe
            // 
            this.txtDongXe.Location = new System.Drawing.Point(450, 65);
            this.txtDongXe.MaxLength = 50;
            this.txtDongXe.Name = "txtDongXe";
            this.txtDongXe.Size = new System.Drawing.Size(130, 22);
            this.txtDongXe.TabIndex = 5;
            // 
            // grpHen
            // 
            this.grpHen.Controls.Add(this.txtGhiChu);
            this.grpHen.Controls.Add(this.lblGhiChu);
            this.grpHen.Controls.Add(this.dtpThoiGianHen);
            this.grpHen.Controls.Add(this.lblThoiGian);
            this.grpHen.Controls.Add(this.cboDichVu);
            this.grpHen.Controls.Add(this.lblDichVu);
            this.grpHen.Location = new System.Drawing.Point(12, 305);
            this.grpHen.Name = "grpHen";
            this.grpHen.Size = new System.Drawing.Size(596, 180);
            this.grpHen.TabIndex = 3;
            this.grpHen.TabStop = false;
            this.grpHen.Text = "Nội dung hẹn";
            // 
            // lblDichVu
            // 
            this.lblDichVu.AutoSize = true;
            this.lblDichVu.Location = new System.Drawing.Point(20, 32);
            this.lblDichVu.Name = "lblDichVu";
            this.lblDichVu.Size = new System.Drawing.Size(74, 20);
            this.lblDichVu.TabIndex = 0;
            this.lblDichVu.Text = "Dịch vụ: *";
            // 
            // cboDichVu
            // 
            this.cboDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDichVu.Location = new System.Drawing.Point(160, 29);
            this.cboDichVu.Name = "cboDichVu";
            this.cboDichVu.Size = new System.Drawing.Size(300, 24);
            this.cboDichVu.TabIndex = 1;
            // 
            // lblThoiGian
            // 
            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Location = new System.Drawing.Point(20, 68);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(110, 20);
            this.lblThoiGian.TabIndex = 2;
            this.lblThoiGian.Text = "Thời gian hẹn:";
            // 
            // dtpThoiGianHen
            // 
            this.dtpThoiGianHen.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpThoiGianHen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpThoiGianHen.Location = new System.Drawing.Point(160, 65);
            this.dtpThoiGianHen.Name = "dtpThoiGianHen";
            this.dtpThoiGianHen.ShowUpDown = true;
            this.dtpThoiGianHen.Size = new System.Drawing.Size(200, 22);
            this.dtpThoiGianHen.TabIndex = 3;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(20, 104);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(66, 20);
            this.lblGhiChu.TabIndex = 4;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(160, 101);
            this.txtGhiChu.MaxLength = 255;
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(420, 60);
            this.txtGhiChu.TabIndex = 5;
            // 
            // lblBatBuoc
            // 
            this.lblBatBuoc.AutoSize = true;
            this.lblBatBuoc.ForeColor = System.Drawing.Color.Gray;
            this.lblBatBuoc.Location = new System.Drawing.Point(12, 498);
            this.lblBatBuoc.Name = "lblBatBuoc";
            this.lblBatBuoc.Size = new System.Drawing.Size(165, 20);
            this.lblBatBuoc.TabIndex = 4;
            this.lblBatBuoc.Text = "* là thông tin bắt buộc";
            // 
            // btnDatLich
            // 
            this.btnDatLich.Location = new System.Drawing.Point(384, 515);
            this.btnDatLich.Name = "btnDatLich";
            this.btnDatLich.Size = new System.Drawing.Size(110, 32);
            this.btnDatLich.TabIndex = 5;
            this.btnDatLich.Text = "Đặt lịch";
            this.btnDatLich.UseVisualStyleBackColor = true;
            this.btnDatLich.Click += new System.EventHandler(this.btnDatLich_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(504, 515);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(104, 32);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // FrmDatLich
            // 
            this.AcceptButton = this.btnDatLich;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(620, 580);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnDatLich);
            this.Controls.Add(this.lblBatBuoc);
            this.Controls.Add(this.grpHen);
            this.Controls.Add(this.grpXe);
            this.Controls.Add(this.grpKhach);
            this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmDatLich";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đặt lịch hẹn";
            this.Load += new System.EventHandler(this.FrmDatLich_Load);
            this.grpKhach.ResumeLayout(false);
            this.grpKhach.PerformLayout();
            this.grpXe.ResumeLayout(false);
            this.grpXe.PerformLayout();
            this.grpHen.ResumeLayout(false);
            this.grpHen.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpKhach;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblGoiY;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.GroupBox grpXe;
        private System.Windows.Forms.Label lblBienSo;
        private System.Windows.Forms.TextBox txtBienSo;
        private System.Windows.Forms.Label lblHangXe;
        private System.Windows.Forms.TextBox txtHangXe;
        private System.Windows.Forms.Label lblDongXe;
        private System.Windows.Forms.TextBox txtDongXe;
        private System.Windows.Forms.GroupBox grpHen;
        private System.Windows.Forms.Label lblDichVu;
        private System.Windows.Forms.ComboBox cboDichVu;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.DateTimePicker dtpThoiGianHen;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblBatBuoc;
        private System.Windows.Forms.Button btnDatLich;
        private System.Windows.Forms.Button btnDong;
    }
}
