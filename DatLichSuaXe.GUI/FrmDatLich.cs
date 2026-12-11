using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DatLichSuaXe.BUS;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.GUI
{
    public partial class FrmDatLich : Form
    {
        private LichHenBUS lichHenBUS = new LichHenBUS();
        private KhachHangBUS khachHangBUS = new KhachHangBUS();

        public FrmDatLich()
        {
            InitializeComponent();
        }

        private void FrmDatLich_Load(object sender, EventArgs e)
        {
            List<HangMuc> dichVu = lichHenBUS.LayDichVu();

            // Nạp bằng Items chứ không bằng DataSource: ComboBox gắn DataSource
            // sẽ tự nhảy về dòng đầu, không giữ được trạng thái "chưa chọn gì"
            cboDichVu.Items.Clear();
            foreach (HangMuc hm in dichVu)
                cboDichVu.Items.Add(hm);

            cboDichVu.DisplayMember = "TenHM";
            cboDichVu.SelectedIndex = -1;   // bắt khách phải tự chọn

            // Mặc định hẹn ngày mai, để khách không vô tình đặt vào quá khứ
            dtpThoiGianHen.Value = DateTime.Today.AddDays(1).AddHours(9);
        }

        // Khách cũ: gõ số điện thoại rồi rời ô thì tự điền phần còn lại
        private void txtSoDienThoai_Leave(object sender, EventArgs e)
        {
            KhachHang khach = khachHangBUS.TimTheoSoDienThoai(txtSoDienThoai.Text);
            if (khach == null) return;   // khách mới, không làm gì và không báo lỗi

            txtHoTen.Text = khach.HoTen;

            // Lấy xe đầu tiên của khách. Khách nhiều xe thì chỉ cần sửa lại biển số.
            List<XeMay> xe = khachHangBUS.LayXe(khach.MaKH);
            if (xe.Count == 0) return;

            txtBienSo.Text = xe[0].BienSo;
            txtHangXe.Text = xe[0].HangXe ?? "";
            txtDongXe.Text = xe[0].DongXe ?? "";
        }

        private void btnDatLich_Click(object sender, EventArgs e)
        {
            // SelectedItem là null khi khách chưa chọn dịch vụ nào
            HangMuc dichVuChon = cboDichVu.SelectedItem as HangMuc;
            string maHM = dichVuChon == null ? null : dichVuChon.MaHM;

            KetQua kq = lichHenBUS.DatLich(txtSoDienThoai.Text, txtHoTen.Text, txtBienSo.Text,
                                           txtHangXe.Text, txtDongXe.Text, maHM,
                                           dtpThoiGianHen.Value, txtGhiChu.Text);

            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) XoaTrangForm();
        }

        private void XoaTrangForm()
        {
            txtSoDienThoai.Clear();
            txtHoTen.Clear();
            txtBienSo.Clear();
            txtHangXe.Clear();
            txtDongXe.Clear();
            txtGhiChu.Clear();
            cboDichVu.SelectedIndex = -1;
            dtpThoiGianHen.Value = DateTime.Today.AddDays(1).AddHours(9);
            txtSoDienThoai.Focus();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
