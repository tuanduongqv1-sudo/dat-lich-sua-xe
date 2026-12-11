namespace DatLichSuaXe.GUI
{
    partial class FrmLapHoaDon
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
            this.grpPhieu = new System.Windows.Forms.GroupBox();
            this.dgvPhieuHoanThanh = new System.Windows.Forms.DataGridView();
            this.grpHangMuc = new System.Windows.Forms.GroupBox();
            this.dgvHangMucTinhTien = new System.Windows.Forms.DataGridView();
            this.lblGhiChuTuChoi = new System.Windows.Forms.Label();
            this.grpThanhToan = new System.Windows.Forms.GroupBox();
            this.lblNhanTongTien = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblNhanPhuongThuc = new System.Windows.Forms.Label();
            this.cboPhuongThuc = new System.Windows.Forms.ComboBox();
            this.btnThuTien = new System.Windows.Forms.Button();
            this.grpPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuHoanThanh)).BeginInit();
            this.grpHangMuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangMucTinhTien)).BeginInit();
            this.grpThanhToan.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPhieu
            // 
            this.grpPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPhieu.Controls.Add(this.dgvPhieuHoanThanh);
            this.grpPhieu.Location = new System.Drawing.Point(12, 12);
            this.grpPhieu.Name = "grpPhieu";
            this.grpPhieu.Size = new System.Drawing.Size(926, 200);
            this.grpPhieu.TabIndex = 0;
            this.grpPhieu.TabStop = false;
            this.grpPhieu.Text = "Phiếu đã hoàn thành";
            // 
            // dgvPhieuHoanThanh
            // 
            this.dgvPhieuHoanThanh.AllowUserToAddRows = false;
            this.dgvPhieuHoanThanh.AllowUserToDeleteRows = false;
            this.dgvPhieuHoanThanh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPhieuHoanThanh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieuHoanThanh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuHoanThanh.Location = new System.Drawing.Point(12, 25);
            this.dgvPhieuHoanThanh.MultiSelect = false;
            this.dgvPhieuHoanThanh.Name = "dgvPhieuHoanThanh";
            this.dgvPhieuHoanThanh.ReadOnly = true;
            this.dgvPhieuHoanThanh.RowHeadersVisible = false;
            this.dgvPhieuHoanThanh.RowHeadersWidth = 51;
            this.dgvPhieuHoanThanh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuHoanThanh.Size = new System.Drawing.Size(902, 165);
            this.dgvPhieuHoanThanh.TabIndex = 0;
            this.dgvPhieuHoanThanh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuHoanThanh_CellClick);
            // 
            // grpHangMuc
            // 
            this.grpHangMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpHangMuc.Controls.Add(this.lblGhiChuTuChoi);
            this.grpHangMuc.Controls.Add(this.dgvHangMucTinhTien);
            this.grpHangMuc.Location = new System.Drawing.Point(12, 220);
            this.grpHangMuc.Name = "grpHangMuc";
            this.grpHangMuc.Size = new System.Drawing.Size(926, 240);
            this.grpHangMuc.TabIndex = 1;
            this.grpHangMuc.TabStop = false;
            this.grpHangMuc.Text = "Hạng mục tính tiền";
            // 
            // dgvHangMucTinhTien
            // 
            this.dgvHangMucTinhTien.AllowUserToAddRows = false;
            this.dgvHangMucTinhTien.AllowUserToDeleteRows = false;
            this.dgvHangMucTinhTien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHangMucTinhTien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHangMucTinhTien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHangMucTinhTien.Location = new System.Drawing.Point(12, 25);
            this.dgvHangMucTinhTien.MultiSelect = false;
            this.dgvHangMucTinhTien.Name = "dgvHangMucTinhTien";
            this.dgvHangMucTinhTien.ReadOnly = true;
            this.dgvHangMucTinhTien.RowHeadersVisible = false;
            this.dgvHangMucTinhTien.RowHeadersWidth = 51;
            this.dgvHangMucTinhTien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHangMucTinhTien.Size = new System.Drawing.Size(902, 175);
            this.dgvHangMucTinhTien.TabIndex = 0;
            // 
            // lblGhiChuTuChoi
            // 
            this.lblGhiChuTuChoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGhiChuTuChoi.AutoSize = true;
            this.lblGhiChuTuChoi.ForeColor = System.Drawing.Color.Gray;
            this.lblGhiChuTuChoi.Location = new System.Drawing.Point(12, 210);
            this.lblGhiChuTuChoi.Name = "lblGhiChuTuChoi";
            this.lblGhiChuTuChoi.Size = new System.Drawing.Size(300, 20);
            this.lblGhiChuTuChoi.TabIndex = 1;
            this.lblGhiChuTuChoi.Text = "Hạng mục khách từ chối không hiện ở đây";
            // 
            // grpThanhToan
            // 
            this.grpThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThanhToan.Controls.Add(this.btnThuTien);
            this.grpThanhToan.Controls.Add(this.cboPhuongThuc);
            this.grpThanhToan.Controls.Add(this.lblNhanPhuongThuc);
            this.grpThanhToan.Controls.Add(this.lblTongTien);
            this.grpThanhToan.Controls.Add(this.lblNhanTongTien);
            this.grpThanhToan.Location = new System.Drawing.Point(12, 470);
            this.grpThanhToan.Name = "grpThanhToan";
            this.grpThanhToan.Size = new System.Drawing.Size(926, 130);
            this.grpThanhToan.TabIndex = 2;
            this.grpThanhToan.TabStop = false;
            this.grpThanhToan.Text = "Thanh toán";
            // 
            // lblNhanTongTien
            // 
            this.lblNhanTongTien.AutoSize = true;
            this.lblNhanTongTien.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblNhanTongTien.Location = new System.Drawing.Point(20, 32);
            this.lblNhanTongTien.Name = "lblNhanTongTien";
            this.lblNhanTongTien.Size = new System.Drawing.Size(155, 30);
            this.lblNhanTongTien.TabIndex = 0;
            this.lblNhanTongTien.Text = "TỔNG TIỀN:";
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTongTien.Location = new System.Drawing.Point(220, 32);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(60, 30);
            this.lblTongTien.TabIndex = 1;
            this.lblTongTien.Text = "0 đ";
            // 
            // lblNhanPhuongThuc
            // 
            this.lblNhanPhuongThuc.AutoSize = true;
            this.lblNhanPhuongThuc.Location = new System.Drawing.Point(22, 80);
            this.lblNhanPhuongThuc.Name = "lblNhanPhuongThuc";
            this.lblNhanPhuongThuc.Size = new System.Drawing.Size(101, 20);
            this.lblNhanPhuongThuc.TabIndex = 2;
            this.lblNhanPhuongThuc.Text = "Phương thức:";
            // 
            // cboPhuongThuc
            // 
            this.cboPhuongThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhuongThuc.Location = new System.Drawing.Point(220, 77);
            this.cboPhuongThuc.Name = "cboPhuongThuc";
            this.cboPhuongThuc.Size = new System.Drawing.Size(160, 24);
            this.cboPhuongThuc.TabIndex = 3;
            // 
            // btnThuTien
            // 
            this.btnThuTien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThuTien.Location = new System.Drawing.Point(694, 60);
            this.btnThuTien.Name = "btnThuTien";
            this.btnThuTien.Size = new System.Drawing.Size(220, 40);
            this.btnThuTien.TabIndex = 4;
            this.btnThuTien.Text = "Thu tiền và bàn giao xe";
            this.btnThuTien.UseVisualStyleBackColor = true;
            this.btnThuTien.Click += new System.EventHandler(this.btnThuTien_Click);
            // 
            // FrmLapHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.grpThanhToan);
            this.Controls.Add(this.grpHangMuc);
            this.Controls.Add(this.grpPhieu);
            this.Name = "FrmLapHoaDon";
            this.Text = "Lập hóa đơn";
            this.Load += new System.EventHandler(this.FrmLapHoaDon_Load);
            this.grpPhieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuHoanThanh)).EndInit();
            this.grpHangMuc.ResumeLayout(false);
            this.grpHangMuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangMucTinhTien)).EndInit();
            this.grpThanhToan.ResumeLayout(false);
            this.grpThanhToan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPhieu;
        private System.Windows.Forms.DataGridView dgvPhieuHoanThanh;
        private System.Windows.Forms.GroupBox grpHangMuc;
        private System.Windows.Forms.DataGridView dgvHangMucTinhTien;
        private System.Windows.Forms.Label lblGhiChuTuChoi;
        private System.Windows.Forms.GroupBox grpThanhToan;
        private System.Windows.Forms.Label lblNhanTongTien;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblNhanPhuongThuc;
        private System.Windows.Forms.ComboBox cboPhuongThuc;
        private System.Windows.Forms.Button btnThuTien;
    }
}
