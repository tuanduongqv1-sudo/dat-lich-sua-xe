using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DatLichSuaXe.BUS;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.GUI
{
    public partial class FrmDanhMuc : Form
    {
        private DanhMucBUS danhMucBUS = new DanhMucBUS();

        // Mã của hạng mục đang chọn trên lưới. Rỗng nghĩa là đang nhập mới.
        private string maDangChon = null;

        public FrmDanhMuc()
        {
            InitializeComponent();
        }

        private void FrmDanhMuc_Load(object sender, EventArgs e)
        {
            numDonGia.Maximum = 100000000;
            numDonGia.ThousandsSeparator = true;

            cboLoai.Items.AddRange(new object[] { "Dịch vụ", "Phụ tùng" });
            cboLoai.SelectedIndex = 0;

            cboLocLoai.Items.AddRange(new object[] { "Tất cả", "Dịch vụ", "Phụ tùng" });
            cboLocLoai.SelectedIndex = 0;   // dòng này tự gọi LoadLuoi()
        }

        private void LoadLuoi()
        {
            List<HangMuc> danhSach = danhMucBUS.Lay(cboLocLoai.SelectedItem.ToString());

            // Chỉ lấy đúng sáu cột cần hiển thị, bỏ các thuộc tính điều hướng của EF
            dgvHangMuc.DataSource = danhSach.Select(h => new
            {
                h.MaHM,
                TenHangMuc = h.TenHM,
                h.Loai,
                h.DonViTinh,
                h.DonGia,
                h.TrangThai
            }).ToList();

            dgvHangMuc.Columns["MaHM"].Visible = false;
            dgvHangMuc.Columns["TenHangMuc"].HeaderText = "Tên hạng mục";
            dgvHangMuc.Columns["Loai"].HeaderText = "Loại";
            dgvHangMuc.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
            dgvHangMuc.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvHangMuc.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvHangMuc.Columns["TrangThai"].HeaderText = "Trạng thái";

            XoaTrangForm();
        }

        private void XoaTrangForm()
        {
            maDangChon = null;
            txtTen.Clear();
            cboLoai.SelectedIndex = 0;
            txtDonViTinh.Clear();
            numDonGia.Value = 0;
            dgvHangMuc.ClearSelection();
            txtTen.Focus();
        }

        private void cboLocLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLuoi();
        }

        private void dgvHangMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            DataGridViewRow dong = dgvHangMuc.Rows[e.RowIndex];

            maDangChon = dong.Cells["MaHM"].Value.ToString();
            txtTen.Text = dong.Cells["TenHangMuc"].Value.ToString();
            cboLoai.SelectedItem = dong.Cells["Loai"].Value.ToString();
            txtDonViTinh.Text = dong.Cells["DonViTinh"].Value == null
                              ? "" : dong.Cells["DonViTinh"].Value.ToString();
            numDonGia.Value = Convert.ToDecimal(dong.Cells["DonGia"].Value);
        }

        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool laPhuTung = cboLoai.SelectedItem.ToString() == "Phụ tùng";

            txtDonViTinh.Enabled = laPhuTung;

            // Phải xóa luôn nội dung, không chỉ tắt ô.
            // Chỉ tắt thôi thì chữ cũ vẫn được lưu xuống database.
            if (!laPhuTung) txtDonViTinh.Clear();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaTrangForm();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            KetQua kq = danhMucBUS.Them(txtTen.Text, cboLoai.SelectedItem.ToString(),
                                        txtDonViTinh.Text, numDonGia.Value);
            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) LoadLuoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            KetQua kq = danhMucBUS.Sua(maDangChon, txtTen.Text, cboLoai.SelectedItem.ToString(),
                                       txtDonViTinh.Text, numDonGia.Value);
            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) LoadLuoi();
        }

        private void btnDoiTrangThai_Click(object sender, EventArgs e)
        {
            KetQua kq = danhMucBUS.DoiTrangThai(maDangChon);
            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) LoadLuoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maDangChon))
            {
                MessageBox.Show("Hãy chọn một hạng mục trên danh sách trước.");
                return;
            }

            if (MessageBox.Show("Xóa hạng mục \"" + txtTen.Text + "\"?", "Xác nhận",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            KetQua kq = danhMucBUS.Xoa(maDangChon);
            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) LoadLuoi();
        }
    }
}
