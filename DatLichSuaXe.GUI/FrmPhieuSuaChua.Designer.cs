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
            this.grpPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).BeginInit();
            this.grpTienDo.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPhieu
            // 
            this.grpPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPhieu.Controls.Add(this.dgvPhieu);
            this.grpPhieu.Location = new System.Drawing.Point(12, 12);
            this.grpPhieu.Name = "grpPhieu";
            this.grpPhieu.Size = new System.Drawing.Size(1076, 480);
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
            this.dgvPhieu.Size = new System.Drawing.Size(1052, 445);
            this.dgvPhieu.TabIndex = 0;
            this.dgvPhieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieu_CellClick);
            // 
            // grpTienDo
            // 
            this.grpTienDo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTienDo.Controls.Add(this.btnChuyenBuoc);
            this.grpTienDo.Controls.Add(this.lblSoKmTiepNhan);
            this.grpTienDo.Controls.Add(this.lblNhanSoKm);
            this.grpTienDo.Controls.Add(this.lblTrangThai);
            this.grpTienDo.Controls.Add(this.lblNhanTrangThai);
            this.grpTienDo.Location = new System.Drawing.Point(12, 500);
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
            this.btnChuyenBuoc.Text = "Hoàn thành sửa chữa";
            this.btnChuyenBuoc.UseVisualStyleBackColor = true;
            this.btnChuyenBuoc.Click += new System.EventHandler(this.btnChuyenBuoc_Click);
            // 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            // 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // FrmPhieuSuaChua
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.grpTienDo);
            this.Controls.Add(this.grpPhieu);
            this.Name = "FrmPhieuSuaChua";
            this.Text = "Phiếu sửa chữa";
            this.Load += new System.EventHandler(this.FrmPhieuSuaChua_Load);
            this.grpPhieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).EndInit();
            this.grpTienDo.ResumeLayout(false);
            this.grpTienDo.PerformLayout();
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
    }
}
