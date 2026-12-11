namespace DatLichSuaXe.GUI
{
    partial class FrmPhieuSuaChua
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
            this.dgvPhieu = new System.Windows.Forms.DataGridView();
            this.grpTienDo = new System.Windows.Forms.GroupBox();
            this.lblNhanTrangThai = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblNhanSoKm = new System.Windows.Forms.Label();
            this.lblSoKmTiepNhan = new System.Windows.Forms.Label();
            this.btnChuyenBuoc = new System.Windows.Forms.Button();
            this.grpHangMuc = new System.Windows.Forms.GroupBox();
            this.dgvHangMuc = new System.Windows.Forms.DataGridView();
            this.lblDangChon = new System.Windows.Forms.Label();
            this.btnDongY = new System.Windows.Forms.Button();
            this.btnTuChoi = new System.Windows.Forms.Button();
            this.lblThemHangMuc = new System.Windows.Forms.Label();
            this.cboHangMucMoi = new System.Windows.Forms.ComboBox();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.btnThemPhatSinh = new System.Windows.Forms.Button();
            this.grpPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).BeginInit();
            this.grpTienDo.SuspendLayout();
            this.grpHangMuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangMuc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPhieu
            // 
            this.grpPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPhieu.Controls.Add(this.dgvPhieu);
            this.grpPhieu.Location = new System.Drawing.Point(12, 12);
            this.grpPhieu.Name = "grpPhieu";
            this.grpPhieu.Size = new System.Drawing.Size(1076, 200);
            this.grpPhieu.TabIndex = 0;
            this.grpPhieu.TabStop = false;
            this.grpPhieu.Text = "Phiếu đang xử lý";
            // 
            // dgvPhieu
            // 
            this.dgvPhieu.AllowUserToAddRows = false;
            this.dgvPhieu.AllowUserToDeleteRows = false;
            this.dgvPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPhieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieu.Location = new System.Drawing.Point(12, 25);
            this.dgvPhieu.MultiSelect = false;
            this.dgvPhieu.Name = "dgvPhieu";
            this.dgvPhieu.ReadOnly = true;
            this.dgvPhieu.RowHeadersVisible = false;
            this.dgvPhieu.RowHeadersWidth = 51;
            this.dgvPhieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieu.Size = new System.Drawing.Size(1052, 165);
            this.dgvPhieu.TabIndex = 0;
            this.dgvPhieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieu_CellClick);
            // 
            // grpTienDo
            // 
            this.grpTienDo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTienDo.Controls.Add(this.btnChuyenBuoc);
            this.grpTienDo.Controls.Add(this.lblSoKmTiepNhan);
            this.grpTienDo.Controls.Add(this.lblNhanSoKm);
            this.grpTienDo.Controls.Add(this.lblTrangThai);
            this.grpTienDo.Controls.Add(this.lblNhanTrangThai);
            this.grpTienDo.Location = new System.Drawing.Point(12, 220);
            this.grpTienDo.Name = "grpTienDo";
            this.grpTienDo.Size = new System.Drawing.Size(1076, 100);
            this.grpTienDo.TabIndex = 1;
            this.grpTienDo.TabStop = false;
            this.grpTienDo.Text = "Tiến độ";
            // 
            // lblNhanTrangThai
            // 
            this.lblNhanTrangThai.AutoSize = true;
            this.lblNhanTrangThai.Location = new System.Drawing.Point(20, 32);
            this.lblNhanTrangThai.Name = "lblNhanTrangThai";
            this.lblNhanTrangThai.Size = new System.Drawing.Size(138, 20);
            this.lblNhanTrangThai.TabIndex = 0;
            this.lblNhanTrangThai.Text = "Trạng thái hiện tại:";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.Location = new System.Drawing.Point(200, 32);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(20, 20);
            this.lblTrangThai.TabIndex = 1;
            this.lblTrangThai.Text = "—";
            // 
            // lblNhanSoKm
            // 
            this.lblNhanSoKm.AutoSize = true;
            this.lblNhanSoKm.Location = new System.Drawing.Point(20, 62);
            this.lblNhanSoKm.Name = "lblNhanSoKm";
            this.lblNhanSoKm.Size = new System.Drawing.Size(160, 20);
            this.lblNhanSoKm.TabIndex = 2;
            this.lblNhanSoKm.Text = "Số km khi tiếp nhận:";
            // 
            // lblSoKmTiepNhan
            // 
            this.lblSoKmTiepNhan.AutoSize = true;
            this.lblSoKmTiepNhan.Location = new System.Drawing.Point(200, 62);
            this.lblSoKmTiepNhan.Name = "lblSoKmTiepNhan";
            this.lblSoKmTiepNhan.Size = new System.Drawing.Size(20, 20);
            this.lblSoKmTiepNhan.TabIndex = 3;
            this.lblSoKmTiepNhan.Text = "—";
            // 
            // btnChuyenBuoc
            // 
            this.btnChuyenBuoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChuyenBuoc.Enabled = false;
            this.btnChuyenBuoc.Location = new System.Drawing.Point(884, 42);
            this.btnChuyenBuoc.Name = "btnChuyenBuoc";
            this.btnChuyenBuoc.Size = new System.Drawing.Size(180, 32);
            this.btnChuyenBuoc.TabIndex = 4;
            this.btnChuyenBuoc.Text = "Chuyển bước tiếp theo";
            this.btnChuyenBuoc.UseVisualStyleBackColor = true;
            this.btnChuyenBuoc.Click += new System.EventHandler(this.btnChuyenBuoc_Click);
            // 
            // grpHangMuc
            // 
            this.grpHangMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpHangMuc.Controls.Add(this.btnThemPhatSinh);
            this.grpHangMuc.Controls.Add(this.txtLyDo);
            this.grpHangMuc.Controls.Add(this.lblLyDo);
            this.grpHangMuc.Controls.Add(this.numSoLuong);
            this.grpHangMuc.Controls.Add(this.lblSoLuong);
            this.grpHangMuc.Controls.Add(this.cboHangMucMoi);
            this.grpHangMuc.Controls.Add(this.lblThemHangMuc);
            this.grpHangMuc.Controls.Add(this.btnTuChoi);
            this.grpHangMuc.Controls.Add(this.btnDongY);
            this.grpHangMuc.Controls.Add(this.lblDangChon);
            this.grpHangMuc.Controls.Add(this.dgvHangMuc);
            this.grpHangMuc.Location = new System.Drawing.Point(12, 330);
            this.grpHangMuc.Name = "grpHangMuc";
            this.grpHangMuc.Size = new System.Drawing.Size(1076, 330);
            this.grpHangMuc.TabIndex = 2;
            this.grpHangMuc.TabStop = false;
            this.grpHangMuc.Text = "Hạng mục của phiếu";
            // 
            // dgvHangMuc
            // 
            this.dgvHangMuc.AllowUserToAddRows = false;
            this.dgvHangMuc.AllowUserToDeleteRows = false;
            this.dgvHangMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHangMuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHangMuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHangMuc.Location = new System.Drawing.Point(12, 25);
            this.dgvHangMuc.MultiSelect = false;
            this.dgvHangMuc.Name = "dgvHangMuc";
            this.dgvHangMuc.ReadOnly = true;
            this.dgvHangMuc.RowHeadersVisible = false;
            this.dgvHangMuc.RowHeadersWidth = 51;
            this.dgvHangMuc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHangMuc.Size = new System.Drawing.Size(1052, 170);
            this.dgvHangMuc.TabIndex = 0;
            this.dgvHangMuc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHangMuc_CellClick);
            // 
            // lblDangChon
            // 
            this.lblDangChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDangChon.AutoSize = true;
            this.lblDangChon.Location = new System.Drawing.Point(12, 212);
            this.lblDangChon.Name = "lblDangChon";
            this.lblDangChon.Size = new System.Drawing.Size(155, 20);
            this.lblDangChon.TabIndex = 1;
            this.lblDangChon.Text = "Hạng mục đang chọn:";
            // 
            // btnDongY
            // 
            this.btnDongY.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDongY.Location = new System.Drawing.Point(180, 207);
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.Size = new System.Drawing.Size(130, 30);
            this.btnDongY.TabIndex = 2;
            this.btnDongY.Text = "Khách đồng ý";
            this.btnDongY.UseVisualStyleBackColor = true;
            this.btnDongY.Click += new System.EventHandler(this.btnDongY_Click);
            // 
            // btnTuChoi
            // 
            this.btnTuChoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTuChoi.Location = new System.Drawing.Point(320, 207);
            this.btnTuChoi.Name = "btnTuChoi";
            this.btnTuChoi.Size = new System.Drawing.Size(130, 30);
            this.btnTuChoi.TabIndex = 3;
            this.btnTuChoi.Text = "Khách từ chối";
            this.btnTuChoi.UseVisualStyleBackColor = true;
            this.btnTuChoi.Click += new System.EventHandler(this.btnTuChoi_Click);
            // 
            // lblThemHangMuc
            // 
            this.lblThemHangMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblThemHangMuc.AutoSize = true;
            this.lblThemHangMuc.Location = new System.Drawing.Point(12, 265);
            this.lblThemHangMuc.Name = "lblThemHangMuc";
            this.lblThemHangMuc.Size = new System.Drawing.Size(120, 20);
            this.lblThemHangMuc.TabIndex = 4;
            this.lblThemHangMuc.Text = "Thêm hạng mục:";
            // 
            // cboHangMucMoi
            // 
            this.cboHangMucMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cboHangMucMoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHangMucMoi.Location = new System.Drawing.Point(150, 262);
            this.cboHangMucMoi.Name = "cboHangMucMoi";
            this.cboHangMucMoi.Size = new System.Drawing.Size(240, 24);
            this.cboHangMucMoi.TabIndex = 5;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(410, 265);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(76, 20);
            this.lblSoLuong.TabIndex = 6;
            this.lblSoLuong.Text = "Số lượng:";
            // 
            // numSoLuong
            // 
            this.numSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numSoLuong.Location = new System.Drawing.Point(495, 262);
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(70, 22);
            this.numSoLuong.TabIndex = 7;
            // 
            // lblLyDo
            // 
            this.lblLyDo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLyDo.AutoSize = true;
            this.lblLyDo.Location = new System.Drawing.Point(585, 265);
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.Size = new System.Drawing.Size(53, 20);
            this.lblLyDo.TabIndex = 8;
            this.lblLyDo.Text = "Lý do:";
            // 
            // txtLyDo
            // 
            this.txtLyDo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLyDo.Location = new System.Drawing.Point(645, 262);
            this.txtLyDo.MaxLength = 255;
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Size = new System.Drawing.Size(250, 22);
            this.txtLyDo.TabIndex = 9;
            // 
            // btnThemPhatSinh
            // 
            this.btnThemPhatSinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemPhatSinh.Location = new System.Drawing.Point(914, 260);
            this.btnThemPhatSinh.Name = "btnThemPhatSinh";
            this.btnThemPhatSinh.Size = new System.Drawing.Size(150, 30);
            this.btnThemPhatSinh.TabIndex = 10;
            this.btnThemPhatSinh.Text = "Thêm phát sinh";
            this.btnThemPhatSinh.UseVisualStyleBackColor = true;
            this.btnThemPhatSinh.Click += new System.EventHandler(this.btnThemPhatSinh_Click);
            // 
            // FrmPhieuSuaChua
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.grpHangMuc);
            this.Controls.Add(this.grpTienDo);
            this.Controls.Add(this.grpPhieu);
            this.Name = "FrmPhieuSuaChua";
            this.Text = "Phiếu sửa chữa";
            this.Load += new System.EventHandler(this.FrmPhieuSuaChua_Load);
            this.grpPhieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).EndInit();
            this.grpTienDo.ResumeLayout(false);
            this.grpTienDo.PerformLayout();
            this.grpHangMuc.ResumeLayout(false);
            this.grpHangMuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangMuc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPhieu;
        private System.Windows.Forms.DataGridView dgvPhieu;
        private System.Windows.Forms.GroupBox grpTienDo;
        private System.Windows.Forms.Label lblNhanTrangThai;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblNhanSoKm;
        private System.Windows.Forms.Label lblSoKmTiepNhan;
        private System.Windows.Forms.Button btnChuyenBuoc;
        private System.Windows.Forms.GroupBox grpHangMuc;
        private System.Windows.Forms.DataGridView dgvHangMuc;
        private System.Windows.Forms.Label lblDangChon;
        private System.Windows.Forms.Button btnDongY;
        private System.Windows.Forms.Button btnTuChoi;
        private System.Windows.Forms.Label lblThemHangMuc;
        private System.Windows.Forms.ComboBox cboHangMucMoi;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Button btnThemPhatSinh;
    }
}
