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
            // Màn hình của khách, đứng riêng ngoài khung MDI
            using (FrmDatLich frm = new FrmDatLich())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            // Màn hình của khách, đứng riêng ngoài khung MDI
            using (FrmTraCuu frm = new FrmTraCuu())
            {
                frm.ShowDialog(this);
            }
        }
    }
}