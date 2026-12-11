using System;
using System.Windows.Forms;
using DatLichSuaXe.BUS;

namespace DatLichSuaXe.GUI
{
    public partial class FrmLapHoaDon : Form
    {
        private HoaDonBUS hoaDonBUS = new HoaDonBUS();

        private string maPhieuDangChon = null;

        public FrmLapHoaDon()
        {
            InitializeComponent();
        }

        private void FrmLapHoaDon_Load(object sender, EventArgs e)
        {
            cboPhuongThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            cboPhuongThuc.SelectedIndex = 0;

            LoadLuoiPhieu();
        }

        private void LoadLuoiPhieu()
        {
            dgvPhieuHoanThanh.DataSource = hoaDonBUS.LayPhieuHoanThanh();

            dgvPhieuHoanThanh.Columns["MaPhieu"].HeaderText = "Mã phiếu";
            dgvPhieuHoanThanh.Columns["BienSo"].HeaderText = "Biển số";
            dgvPhieuHoanThanh.Columns["KhachHang"].HeaderText = "Khách hàng";
            dgvPhieuHoanThanh.Columns["DienThoai"].HeaderText = "Điện thoại";
            dgvPhieuHoanThanh.Columns["ThoiGianTiepNhan"].HeaderText = "Thời gian tiếp nhận";
            dgvPhieuHoanThanh.Columns["ThoiGianTiepNhan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            XoaTrangForm();

            // Có dữ liệu thì chọn sẵn dòng đầu
            if (dgvPhieuHoanThanh.Rows.Count > 0)
            {
                dgvPhieuHoanThanh.Rows[0].Selected = true;
                ApDungDong(0);
            }
        }

        private void XoaTrangForm()
        {
            maPhieuDangChon = null;
            dgvHangMucTinhTien.DataSource = null;
            lblTongTien.Text = "0 đ";
        }

        private void dgvPhieuHoanThanh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            ApDungDong(e.RowIndex);
        }

        private void ApDungDong(int chiSoDong)
        {
            maPhieuDangChon = dgvPhieuHoanThanh.Rows[chiSoDong].Cells["MaPhieu"].Value.ToString();

            dgvHangMucTinhTien.DataSource = hoaDonBUS.LayHangMucTinhTien(maPhieuDangChon);

            dgvHangMucTinhTien.Columns["TenHangMuc"].HeaderText = "Tên hạng mục";
            dgvHangMucTinhTien.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvHangMucTinhTien.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvHangMucTinhTien.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvHangMucTinhTien.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvHangMucTinhTien.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            lblTongTien.Text = string.Format("{0:N0} đ", hoaDonBUS.TinhTongTien(maPhieuDangChon));
        }

        private void btnThuTien_Click(object sender, EventArgs e)
        {
            string phuongThuc = cboPhuongThuc.SelectedItem == null
                              ? null : cboPhuongThuc.SelectedItem.ToString();

            // Người lập hóa đơn là nhân viên đang đăng nhập
            KetQua kq = hoaDonBUS.LapHoaDon(maPhieuDangChon, PhienDangNhap.MaNV, phuongThuc);
            MessageBox.Show(kq.ThongBao);

            if (kq.ThanhCong) LoadLuoiPhieu();
        }
    }
}
