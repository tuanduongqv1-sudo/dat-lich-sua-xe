namespace DatLichSuaXe.GUI
{
    partial class FrmTiepNhanXe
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
            this.grpLichHen = new System.Windows.Forms.GroupBox();
            this.dgvLichHen = new System.Windows.Forms.DataGridView();
            this.grpTiepNhan = new System.Windows.Forms.GroupBox();
            this.lblSoKm = new System.Windows.Forms.Label();
            this.txtSoKm = new System.Windows.Forms.TextBox();
            this.lblTinhTrang = new System.Windows.Forms.Label();
            this.txtTinhTrang = new System.Windows.Forms.TextBox();
            this.lblTho = new System.Windows.Forms.Label();
            this.cboThoPhuTrach = new System.Windows.Forms.ComboBox();
            this.btnTiepNhan = new System.Windows.Forms.Button();
            this.btnKhongDen = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.grpLichHen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichHen)).BeginInit();
            this.grpTiepNhan.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpLichHen
            // 
            this.grpLichHen.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLichHen.Controls.Add(this.dgvLichHen);
            this.grpLichHen.Location = new System.Drawing.Point(12, 12);
            this.grpLichHen.Name = "grpLichHen";
            this.grpLichHen.Size = new System.Drawing.Size(976, 270);
            this.grpLichHen.TabIndex = 0;
            this.grpLichHen.TabStop = false;
            this.grpLichHen.Text = "Lịch hẹn đang chờ";
            // 
            // dgvLichHen
            // 
            this.dgvLichHen.AllowUserToAddRows = false;
            this.dgvLichHen.AllowUserToDeleteRows = false;
            this.dgvLichHen.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLichHen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichHen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichHen.Location = new System.Drawing.Point(12, 25);
            this.dgvLichHen.MultiSelect = false;
            this.dgvLichHen.Name = "dgvLichHen";
            this.dgvLichHen.ReadOnly = true;
            this.dgvLichHen.RowHeadersVisible = false;
            this.dgvLichHen.RowHeadersWidth = 51;
            this.dgvLichHen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichHen.Size = new System.Drawing.Size(952, 235);
            this.dgvLichHen.TabIndex = 0;
            this.dgvLichHen.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLichHen_CellClick);
            // 
            // grpTiepNhan
            // 
            this.grpTiepNhan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTiepNhan.Controls.Add(this.cboThoPhuTrach);
            this.grpTiepNhan.Controls.Add(this.lblTho);
            this.grpTiepNhan.Controls.Add(this.txtTinhTrang);
            this.grpTiepNhan.Controls.Add(this.lblTinhTrang);
            this.grpTiepNhan.Controls.Add(this.txtSoKm);
            this.grpTiepNhan.Controls.Add(this.lblSoKm);
            this.grpTiepNhan.Location = new System.Drawing.Point(12, 292);
            this.grpTiepNhan.Name = "grpTiepNhan";
            this.grpTiepNhan.Size = new System.Drawing.Size(976, 240);
            this.grpTiepNhan.TabIndex = 1;
            this.grpTiepNhan.TabStop = false;
            this.grpTiepNhan.Text = "Thông tin tiếp nhận";
            // 
            // lblSoKm
            // 
            this.lblSoKm.AutoSize = true;
            this.lblSoKm.Location = new System.Drawing.Point(20, 35);
            this.lblSoKm.Name = "lblSoKm";
            this.lblSoKm.Size = new System.Drawing.Size(113, 20);
            this.lblSoKm.TabIndex = 0;
            this.lblSoKm.Text = "Số km hiện tại:";
            // 
            // txtSoKm
            // 
            this.txtSoKm.Location = new System.Drawing.Point(180, 32);
            this.txtSoKm.MaxLength = 9;
            this.txtSoKm.Name = "txtSoKm";
            this.txtSoKm.Size = new System.Drawing.Size(120, 22);
            this.txtSoKm.TabIndex = 1;
            // 
            // lblTinhTrang
            // 
            this.lblTinhTrang.AutoSize = true;
            this.lblTinhTrang.Location = new System.Drawing.Point(20, 75);
            this.lblTinhTrang.Name = "lblTinhTrang";
            this.lblTinhTrang.Size = new System.Drawing.Size(145, 20);
            this.lblTinhTrang.TabIndex = 2;
            this.lblTinhTrang.Text = "Tình trạng ban đầu:";
            // 
            // txtTinhTrang
            // 
            this.txtTinhTrang.Location = new System.Drawing.Point(180, 72);
            this.txtTinhTrang.MaxLength = 255;
            this.txtTinhTrang.Multiline = true;
            this.txtTinhTrang.Name = "txtTinhTrang";
            this.txtTinhTrang.Size = new System.Drawing.Size(450, 80);
            this.txtTinhTrang.TabIndex = 3;
            // 
            // lblTho
            // 
            this.lblTho.AutoSize = true;
            this.lblTho.Location = new System.Drawing.Point(20, 170);
            this.lblTho.Name = "lblTho";
            this.lblTho.Size = new System.Drawing.Size(110, 20);
            this.lblTho.TabIndex = 4;
            this.lblTho.Text = "Thợ phụ trách:";
            // 
            // cboThoPhuTrach
            // 
            this.cboThoPhuTrach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThoPhuTrach.Location = new System.Drawing.Point(180, 167);
            this.cboThoPhuTrach.Name = "cboThoPhuTrach";
            this.cboThoPhuTrach.Size = new System.Drawing.Size(220, 24);
            this.cboThoPhuTrach.TabIndex = 5;
            // 
            // btnTiepNhan
            // 
            this.btnTiepNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTiepNhan.Location = new System.Drawing.Point(568, 575);
            this.btnTiepNhan.Name = "btnTiepNhan";
            this.btnTiepNhan.Size = new System.Drawing.Size(130, 32);
            this.btnTiepNhan.TabIndex = 2;
            this.btnTiepNhan.Text = "Tiếp nhận xe";
            this.btnTiepNhan.UseVisualStyleBackColor = true;
            this.btnTiepNhan.Click += new System.EventHandler(this.btnTiepNhan_Click);
            // 
            // btnKhongDen
            // 
            this.btnKhongDen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKhongDen.Location = new System.Drawing.Point(708, 575);
            this.btnKhongDen.Name = "btnKhongDen";
            this.btnKhongDen.Size = new System.Drawing.Size(170, 32);
            this.btnKhongDen.TabIndex = 3;
            this.btnKhongDen.Text = "Đánh dấu không đến";
            this.btnKhongDen.UseVisualStyleBackColor = true;
            this.btnKhongDen.Click += new System.EventHandler(this.btnKhongDen_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.Location = new System.Drawing.Point(888, 575);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 32);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy lịch";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // FrmTiepNhanXe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 660);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnKhongDen);
            this.Controls.Add(this.btnTiepNhan);
            this.Controls.Add(this.grpTiepNhan);
            this.Controls.Add(this.grpLichHen);
            this.Name = "FrmTiepNhanXe";
            this.Text = "Tiếp nhận xe";
            this.Load += new System.EventHandler(this.FrmTiepNhanXe_Load);
            this.grpLichHen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichHen)).EndInit();
            this.grpTiepNhan.ResumeLayout(false);
            this.grpTiepNhan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpLichHen;
        private System.Windows.Forms.DataGridView dgvLichHen;
        private System.Windows.Forms.GroupBox grpTiepNhan;
        private System.Windows.Forms.Label lblSoKm;
        private System.Windows.Forms.TextBox txtSoKm;
        private System.Windows.Forms.Label lblTinhTrang;
        private System.Windows.Forms.TextBox txtTinhTrang;
        private System.Windows.Forms.Label lblTho;
        private System.Windows.Forms.ComboBox cboThoPhuTrach;
        private System.Windows.Forms.Button btnTiepNhan;
        private System.Windows.Forms.Button btnKhongDen;
        private System.Windows.Forms.Button btnHuy;
    }
}
