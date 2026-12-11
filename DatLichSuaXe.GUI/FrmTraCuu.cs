using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DatLichSuaXe.BUS;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.GUI
{
    public partial class FrmTraCuu : Form
    {
        private TraCuuBUS traCuuBUS = new TraCuuBUS();

        // Số điện thoại của lần tra cứu gần nhất. Hủy lịch phải đối chiếu với nó.
        private string soDienThoaiDaTra = null;

        private string maLHDangChon = null;

        public FrmTraCuu()
        {
            InitializeComponent();
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            KetQua kq = traCuuBUS.TraCuu(txtSoDienThoai.Text);

            if (!kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao);
                XoaTrangLuoi();
                return;
            }

            soDienThoaiDaTra = txtSoDienThoai.Text.Trim();
            NapLuoiLichHen((List<DongTraCuu>)kq.DuLieu);
        }

        private void NapLuoiLichHen(List<DongTraCuu> danhSach)
        {
            dgvLichHen.DataSource = danhSach;

            dgvLichHen.Columns["MaLH"].Visible = false;
            dgvLichHen.Columns["MaPhieu"].Visible = false;
            dgvLichHen.Columns["ThoiGianHen"].HeaderText = "Thời gian hẹn";
            dgvLichHen.Columns["ThoiGianHen"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvLichHen.Columns["BienSo"].HeaderText = "Biển số";
            dgvLichHen.Columns["DichVu"].HeaderText = "Dịch vụ";
            dgvLichHen.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvLichHen.Columns["ChiPhi"].HeaderText = "Chi phí";
            dgvLichHen.Columns["ChiPhi"].DefaultCellStyle.Format = "N0";

            dgvLichHen.ClearSelection();
            maLHDangChon = null;

            // Chưa chọn dòng nào thì lưới hạng mục phải rỗng
            dgvHangMuc.DataSource = null;
        }

        private void XoaTrangLuoi()
        {
            dgvLichHen.DataSource = null;
            dgvHangMuc.DataSource = null;
            maLHDangChon = null;
            soDienThoaiDaTra = null;
        }

        private void dgvLichHen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            DataGridViewRow dong = dgvLichHen.Rows[e.RowIndex];

            maLHDangChon = dong.Cells["MaLH"].Value.ToString();

            // Lịch chưa được tiếp nhận thì chưa có phiếu, nên chưa có hạng mục nào
            object maPhieu = dong.Cells["MaPhieu"].Value;
            if (maPhieu == null)
            {
                dgvHangMuc.DataSource = null;
                return;
            }

            NapLuoiHangMuc(traCuuBUS.LayHangMuc(maPhieu.ToString()));
        }

        private void NapLuoiHangMuc(List<DongHangMuc> danhSach)
        {
            dgvHangMuc.DataSource = danhSach;

            dgvHangMuc.Columns["TenHangMuc"].HeaderText = "Tên hạng mục";
            dgvHangMuc.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvHangMuc.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvHangMuc.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvHangMuc.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvHangMuc.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvHangMuc.Columns["TrangThaiDuyet"].HeaderText = "Trạng thái duyệt";

            dgvHangMuc.ClearSelection();
        }

        private void btnHuyLich_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maLHDangChon))
            {
                MessageBox.Show("Hãy chọn một lịch hẹn trên danh sách trước.");
                return;
            }

            if (MessageBox.Show("Hủy lịch hẹn " + maLHDangChon + "?", "Xác nhận",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            KetQua kq = traCuuBUS.KhachHuyLich(maLHDangChon, soDienThoaiDaTra);
            MessageBox.Show(kq.ThongBao);

            // Hủy xong phải tra lại để cột Trạng thái hiện đúng
            if (kq.ThanhCong) btnTraCuu_Click(sender, e);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
