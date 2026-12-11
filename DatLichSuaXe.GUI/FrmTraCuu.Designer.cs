namespace DatLichSuaXe.GUI
{
    partial class FrmTraCuu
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
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.btnTraCuu = new System.Windows.Forms.Button();
            this.grpLichHen = new System.Windows.Forms.GroupBox();
            this.dgvLichHen = new System.Windows.Forms.DataGridView();
            this.grpHangMuc = new System.Windows.Forms.GroupBox();
            this.dgvHangMuc = new System.Windows.Forms.DataGridView();
            this.btnHuyLich = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpLichHen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichHen)).BeginInit();
            this.grpHangMuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangMuc)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSoDienThoai
            // 
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Location = new System.Drawing.Point(12, 17);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(203, 20);
            this.lblSoDienThoai.TabIndex = 0;
            this.lblSoDienThoai.Text = "Nhập số điện thoại của bạn:";
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Location = new System.Drawing.Point(230, 14);
            this.txtSoDienThoai.MaxLength = 15;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(200, 22);
            this.txtSoDienThoai.TabIndex = 1;
            // 
            // btnTraCuu
            // 
            this.btnTraCuu.Location = new System.Drawing.Point(445, 11);
            this.btnTraCuu.Name = "btnTraCuu";
            this.btnTraCuu.Size = new System.Drawing.Size(100, 28);
            this.btnTraCuu.TabIndex = 2;
            this.btnTraCuu.Text = "Tra cứu";
            this.btnTraCuu.UseVisualStyleBackColor = true;
            this.btnTraCuu.Click += new System.EventHandler(this.btnTraCuu_Click);
            // 
            // grpLichHen
            // 
            this.grpLichHen.Controls.Add(this.dgvLichHen);
            this.grpLichHen.Location = new System.Drawing.Point(12, 50);
            this.grpLichHen.Name = "grpLichHen";
            this.grpLichHen.Size = new System.Drawing.Size(876, 290);
            this.grpLichHen.TabIndex = 3;
            this.grpLichHen.TabStop = false;
            this.grpLichHen.Text = "Lịch hẹn của bạn";
            // 
            // dgvLichHen
            // 
            this.dgvLichHen.AllowUserToAddRows = false;
            this.dgvLichHen.AllowUserToDeleteRows = false;
            this.dgvLichHen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichHen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichHen.Location = new System.Drawing.Point(12, 25);
            this.dgvLichHen.MultiSelect = false;
            this.dgvLichHen.Name = "dgvLichHen";
            this.dgvLichHen.ReadOnly = true;
            this.dgvLichHen.RowHeadersVisible = false;
            this.dgvLichHen.RowHeadersWidth = 51;
            this.dgvLichHen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichHen.Size = new System.Drawing.Size(852, 255);
            this.dgvLichHen.TabIndex = 0;
            this.dgvLichHen.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLichHen_CellClick);
            // 
            // grpHangMuc
            // 
            this.grpHangMuc.Controls.Add(this.dgvHangMuc);
            this.grpHangMuc.Location = new System.Drawing.Point(12, 350);
            this.grpHangMuc.Name = "grpHangMuc";
            this.grpHangMuc.Size = new System.Drawing.Size(876, 190);
            this.grpHangMuc.TabIndex = 4;
            this.grpHangMuc.TabStop = false;
            this.grpHangMuc.Text = "Chi tiết hạng mục";
            // 
            // dgvHangMuc
            // 
            this.dgvHangMuc.AllowUserToAddRows = false;
            this.dgvHangMuc.AllowUserToDeleteRows = false;
            this.dgvHangMuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHangMuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHangMuc.Location = new System.Drawing.Point(12, 25);
            this.dgvHangMuc.MultiSelect = false;
            this.dgvHangMuc.Name = "dgvHangMuc";
            this.dgvHangMuc.ReadOnly = true;
            this.dgvHangMuc.RowHeadersVisible = false;
            this.dgvHangMuc.RowHeadersWidth = 51;
            this.dgvHangMuc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHangMuc.Size = new System.Drawing.Size(852, 155);
            this.dgvHangMuc.TabIndex = 0;
            // 
            // btnHuyLich
            // 
            this.btnHuyLich.Location = new System.Drawing.Point(668, 555);
            this.btnHuyLich.Name = "btnHuyLich";
            this.btnHuyLich.Size = new System.Drawing.Size(120, 32);
            this.btnHuyLich.TabIndex = 5;
            this.btnHuyLich.Text = "Hủy lịch hẹn";
            this.btnHuyLich.UseVisualStyleBackColor = true;
            this.btnHuyLich.Click += new System.EventHandler(this.btnHuyLich_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(798, 555);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(90, 32);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // FrmTraCuu
            // 
            this.AcceptButton = this.btnTraCuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnHuyLich);
            this.Controls.Add(this.grpHangMuc);
            this.Controls.Add(this.grpLichHen);
            this.Controls.Add(this.btnTraCuu);
            this.Controls.Add(this.txtSoDienThoai);
            this.Controls.Add(this.lblSoDienThoai);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmTraCuu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tra cứu lịch hẹn";
            this.grpLichHen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichHen)).EndInit();
            this.grpHangMuc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangMuc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Button btnTraCuu;
        private System.Windows.Forms.GroupBox grpLichHen;
        private System.Windows.Forms.DataGridView dgvLichHen;
        private System.Windows.Forms.GroupBox grpHangMuc;
        private System.Windows.Forms.DataGridView dgvHangMuc;
        private System.Windows.Forms.Button btnHuyLich;
        private System.Windows.Forms.Button btnDong;
    }
}
