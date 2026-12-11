namespace DatLichSuaXe.GUI
{
    partial class FrmKhachHangXe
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
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.tblBoCuc = new System.Windows.Forms.TableLayoutPanel();
            this.grpKhach = new System.Windows.Forms.GroupBox();
            this.dgvKhach = new System.Windows.Forms.DataGridView();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.btnLuuKhach = new System.Windows.Forms.Button();
            this.grpXe = new System.Windows.Forms.GroupBox();
            this.dgvXe = new System.Windows.Forms.DataGridView();
            this.lblXeBienSo = new System.Windows.Forms.Label();
            this.txtXeBienSo = new System.Windows.Forms.TextBox();
            this.lblXeHangXe = new System.Windows.Forms.Label();
            this.txtXeHangXe = new System.Windows.Forms.TextBox();
            this.lblXeDongXe = new System.Windows.Forms.Label();
            this.txtXeDongXe = new System.Windows.Forms.TextBox();
            this.btnLuuXe = new System.Windows.Forms.Button();
            this.tblBoCuc.SuspendLayout();
            this.grpKhach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhach)).BeginInit();
            this.grpXe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXe)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(12, 17);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(255, 20);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm theo tên, điện thoại hoặc biển số:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(290, 14);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(250, 22);
            this.txtTimKiem.TabIndex = 1;
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(552, 11);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(90, 28);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // tblBoCuc
            // 
            this.tblBoCuc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tblBoCuc.ColumnCount = 2;
            this.tblBoCuc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBoCuc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBoCuc.Controls.Add(this.grpKhach, 0, 0);
            this.tblBoCuc.Controls.Add(this.grpXe, 1, 0);
            this.tblBoCuc.Location = new System.Drawing.Point(12, 50);
            this.tblBoCuc.Name = "tblBoCuc";
            this.tblBoCuc.RowCount = 1;
            this.tblBoCuc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblBoCuc.Size = new System.Drawing.Size(926, 578);
            this.tblBoCuc.TabIndex = 3;
            // 
            // grpKhach
            // 
            this.grpKhach.Controls.Add(this.btnLuuKhach);
            this.grpKhach.Controls.Add(this.txtDiaChi);
            this.grpKhach.Controls.Add(this.lblDiaChi);
            this.grpKhach.Controls.Add(this.txtSoDienThoai);
            this.grpKhach.Controls.Add(this.lblSoDienThoai);
            this.grpKhach.Controls.Add(this.txtHoTen);
            this.grpKhach.Controls.Add(this.lblHoTen);
            this.grpKhach.Controls.Add(this.dgvKhach);
            this.grpKhach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKhach.Location = new System.Drawing.Point(3, 3);
            this.grpKhach.Name = "grpKhach";
            this.grpKhach.Size = new System.Drawing.Size(457, 572);
            this.grpKhach.TabIndex = 0;
            this.grpKhach.TabStop = false;
            this.grpKhach.Text = "Khách hàng";
            // 
            // dgvKhach
            // 
            this.dgvKhach.AllowUserToAddRows = false;
            this.dgvKhach.AllowUserToDeleteRows = false;
            this.dgvKhach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKhach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKhach.Location = new System.Drawing.Point(12, 25);
            this.dgvKhach.MultiSelect = false;
            this.dgvKhach.Name = "dgvKhach";
            this.dgvKhach.ReadOnly = true;
            this.dgvKhach.RowHeadersVisible = false;
            this.dgvKhach.RowHeadersWidth = 51;
            this.dgvKhach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKhach.Size = new System.Drawing.Size(433, 357);
            this.dgvKhach.TabIndex = 0;
            this.dgvKhach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKhach_CellClick);
            // 
            // lblHoTen
            // 
            this.lblHoTen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(12, 395);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(58, 20);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHoTen.Location = new System.Drawing.Point(120, 392);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(325, 22);
            this.txtHoTen.TabIndex = 2;
            // 
            // lblSoDienThoai
            // 
            this.lblSoDienThoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Location = new System.Drawing.Point(12, 435);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(82, 20);
            this.lblSoDienThoai.TabIndex = 3;
            this.lblSoDienThoai.Text = "Điện thoại:";
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoDienThoai.Location = new System.Drawing.Point(120, 432);
            this.txtSoDienThoai.MaxLength = 15;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(325, 22);
            this.txtSoDienThoai.TabIndex = 4;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new System.Drawing.Point(12, 475);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(60, 20);
            this.lblDiaChi.TabIndex = 5;
            this.lblDiaChi.Text = "Địa chỉ:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiaChi.Location = new System.Drawing.Point(120, 472);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(325, 22);
            this.txtDiaChi.TabIndex = 6;
            // 
            // btnLuuKhach
            // 
            this.btnLuuKhach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuKhach.Location = new System.Drawing.Point(315, 512);
            this.btnLuuKhach.Name = "btnLuuKhach";
            this.btnLuuKhach.Size = new System.Drawing.Size(130, 30);
            this.btnLuuKhach.TabIndex = 7;
            this.btnLuuKhach.Text = "Lưu khách hàng";
            this.btnLuuKhach.UseVisualStyleBackColor = true;
            this.btnLuuKhach.Click += new System.EventHandler(this.btnLuuKhach_Click);
            // 
            // grpXe
            // 
            this.grpXe.Controls.Add(this.btnLuuXe);
            this.grpXe.Controls.Add(this.txtXeDongXe);
            this.grpXe.Controls.Add(this.lblXeDongXe);
            this.grpXe.Controls.Add(this.txtXeHangXe);
            this.grpXe.Controls.Add(this.lblXeHangXe);
            this.grpXe.Controls.Add(this.txtXeBienSo);
            this.grpXe.Controls.Add(this.lblXeBienSo);
            this.grpXe.Controls.Add(this.dgvXe);
            this.grpXe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpXe.Location = new System.Drawing.Point(466, 3);
            this.grpXe.Name = "grpXe";
            this.grpXe.Size = new System.Drawing.Size(457, 572);
            this.grpXe.TabIndex = 1;
            this.grpXe.TabStop = false;
            this.grpXe.Text = "Xe của khách hàng";
            // 
            // dgvXe
            // 
            this.dgvXe.AllowUserToAddRows = false;
            this.dgvXe.AllowUserToDeleteRows = false;
            this.dgvXe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvXe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvXe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvXe.Location = new System.Drawing.Point(12, 25);
            this.dgvXe.MultiSelect = false;
            this.dgvXe.Name = "dgvXe";
            this.dgvXe.ReadOnly = true;
            this.dgvXe.RowHeadersVisible = false;
            this.dgvXe.RowHeadersWidth = 51;
            this.dgvXe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvXe.Size = new System.Drawing.Size(433, 357);
            this.dgvXe.TabIndex = 0;
            this.dgvXe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvXe_CellClick);
            // 
            // lblXeBienSo
            // 
            this.lblXeBienSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblXeBienSo.AutoSize = true;
            this.lblXeBienSo.Location = new System.Drawing.Point(12, 395);
            this.lblXeBienSo.Name = "lblXeBienSo";
            this.lblXeBienSo.Size = new System.Drawing.Size(62, 20);
            this.lblXeBienSo.TabIndex = 1;
            this.lblXeBienSo.Text = "Biển số:";
            // 
            // txtXeBienSo
            // 
            this.txtXeBienSo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXeBienSo.Location = new System.Drawing.Point(120, 392);
            this.txtXeBienSo.MaxLength = 15;
            this.txtXeBienSo.Name = "txtXeBienSo";
            this.txtXeBienSo.Size = new System.Drawing.Size(325, 22);
            this.txtXeBienSo.TabIndex = 2;
            // 
            // lblXeHangXe
            // 
            this.lblXeHangXe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblXeHangXe.AutoSize = true;
            this.lblXeHangXe.Location = new System.Drawing.Point(12, 435);
            this.lblXeHangXe.Name = "lblXeHangXe";
            this.lblXeHangXe.Size = new System.Drawing.Size(65, 20);
            this.lblXeHangXe.TabIndex = 3;
            this.lblXeHangXe.Text = "Hãng xe:";
            // 
            // txtXeHangXe
            // 
            this.txtXeHangXe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXeHangXe.Location = new System.Drawing.Point(120, 432);
            this.txtXeHangXe.MaxLength = 50;
            this.txtXeHangXe.Name = "txtXeHangXe";
            this.txtXeHangXe.Size = new System.Drawing.Size(325, 22);
            this.txtXeHangXe.TabIndex = 4;
            // 
            // lblXeDongXe
            // 
            this.lblXeDongXe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblXeDongXe.AutoSize = true;
            this.lblXeDongXe.Location = new System.Drawing.Point(12, 475);
            this.lblXeDongXe.Name = "lblXeDongXe";
            this.lblXeDongXe.Size = new System.Drawing.Size(64, 20);
            this.lblXeDongXe.TabIndex = 5;
            this.lblXeDongXe.Text = "Dòng xe:";
            // 
            // txtXeDongXe
            // 
            this.txtXeDongXe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXeDongXe.Location = new System.Drawing.Point(120, 472);
            this.txtXeDongXe.MaxLength = 50;
            this.txtXeDongXe.Name = "txtXeDongXe";
            this.txtXeDongXe.Size = new System.Drawing.Size(325, 22);
            this.txtXeDongXe.TabIndex = 6;
            // 
            // btnLuuXe
            // 
            this.btnLuuXe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuuXe.Location = new System.Drawing.Point(315, 512);
            this.btnLuuXe.Name = "btnLuuXe";
            this.btnLuuXe.Size = new System.Drawing.Size(130, 30);
            this.btnLuuXe.TabIndex = 7;
            this.btnLuuXe.Text = "Lưu xe";
            this.btnLuuXe.UseVisualStyleBackColor = true;
            this.btnLuuXe.Click += new System.EventHandler(this.btnLuuXe_Click);
            // 
            // FrmKhachHangXe
            // 
            this.AcceptButton = this.btnTim;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 640);
            this.Controls.Add(this.tblBoCuc);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.lblTimKiem);
            this.Name = "FrmKhachHangXe";
            this.Text = "Khách hàng và xe máy";
            this.Load += new System.EventHandler(this.FrmKhachHangXe_Load);
            this.tblBoCuc.ResumeLayout(false);
            this.grpKhach.ResumeLayout(false);
            this.grpKhach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhach)).EndInit();
            this.grpXe.ResumeLayout(false);
            this.grpXe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TableLayoutPanel tblBoCuc;
        private System.Windows.Forms.GroupBox grpKhach;
        private System.Windows.Forms.DataGridView dgvKhach;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Button btnLuuKhach;
        private System.Windows.Forms.GroupBox grpXe;
        private System.Windows.Forms.DataGridView dgvXe;
        private System.Windows.Forms.Label lblXeBienSo;
        private System.Windows.Forms.TextBox txtXeBienSo;
        private System.Windows.Forms.Label lblXeHangXe;
        private System.Windows.Forms.TextBox txtXeHangXe;
        private System.Windows.Forms.Label lblXeDongXe;
        private System.Windows.Forms.TextBox txtXeDongXe;
        private System.Windows.Forms.Button btnLuuXe;
    }
}
