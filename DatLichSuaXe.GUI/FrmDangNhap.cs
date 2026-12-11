using System;
using System.Windows.Forms;
using DatLichSuaXe.BUS;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.GUI
{
    public partial class FrmDangNhap : Form
    {
        private NhanVienBUS nhanVienBUS = new NhanVienBUS();

        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            KetQua kq = nhanVienBUS.DangNhap(txtSoDienThoai.Text, txtMatKhau.Text);

            if (!kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
                return;
            }

            // Lưu nhân viên đang đăng nhập để mọi Form khác đọc chung
            NhanVien nv = (NhanVien)kq.DuLieu;
            PhienDangNhap.MaNV = nv.MaNV;
            PhienDangNhap.HoTen = nv.HoTen;
            PhienDangNhap.LaQuanLy = nv.LaQuanLy;

            txtMatKhau.Clear();

            FrmChinh frmChinh = new FrmChinh(this);
            frmChinh.Show();
            this.Hide();
        }

        private void btnDatLich_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Màn hình đặt lịch làm ở giai đoạn 4.");
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Màn hình tra cứu làm ở giai đoạn 4.");
        }

        // Hàm rỗng do lỡ double-click vào ô số điện thoại.
        // Giữ lại vì file Designer đang trỏ tới nó; xóa đi là lỗi biên dịch.
        private void txtSoDienThoai_TextChanged(object sender, EventArgs e)
        {
        }
    }
}