using System;
using System.Windows.Forms;

namespace DatLichSuaXe.GUI
{
    public partial class FrmChinh : Form
    {
        private FrmDangNhap frmDangNhap;

        // Nhận tham chiếu màn đăng nhập để lúc đăng xuất còn gọi nó hiện lại
        public FrmChinh(FrmDangNhap formDangNhap)
        {
            InitializeComponent();
            frmDangNhap = formDangNhap;
        }

        private void FrmChinh_Load(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Đang đăng nhập: " + PhienDangNhap.HoTen + "   |   "
                + (PhienDangNhap.LaQuanLy ? "Quản lý cửa hàng" : "Nhân viên");

            // QĐ phân quyền: chỉ quản lý mới thấy menu danh mục
            mnuDanhMuc.Visible = PhienDangNhap.LaQuanLy;
        }

        private void mnuLapHoaDon_Click(object sender, EventArgs e)
        {
            MoManHinhCon(new FrmLapHoaDon());
        }

        private void mnuPhieuSuaChua_Click(object sender, EventArgs e)
        {
            MoManHinhCon(new FrmPhieuSuaChua());
        }

        private void mnuTiepNhanXe_Click(object sender, EventArgs e)
        {
            MoManHinhCon(new FrmTiepNhanXe());
        }

        private void mnuKhachHangXe_Click(object sender, EventArgs e)
        {
            MoManHinhCon(new FrmKhachHangXe());
        }

        private void mnuDanhMuc_Click(object sender, EventArgs e)
        {
            MoManHinhCon(new FrmDanhMuc());
        }

        // Mở màn hình kế tiếp của luồng nghiệp vụ. Đóng bản đang mở rồi mở bản mới,
        // vì bản cũ giữ dữ liệu từ trước khi thao tác vừa rồi xảy ra.
        public void MoManHinhConMoi(Form frm)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == frm.GetType())
                {
                    f.Close();
                    break;
                }
            }

            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        // Dùng chung cho mọi màn hình con mở từ menu
        public void MoManHinhCon(Form frm)
        {
            // Màn hình đó đang mở rồi thì đưa lên trước, không mở thêm bản thứ hai
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == frm.GetType())
                {
                    f.Activate();
                    frm.Dispose();
                    return;
                }
            }

            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();   // FormClosed bên dưới lo phần còn lại
        }

        private void FrmChinh_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Đóng bằng menu Đăng xuất hay bằng dấu X đều phải quay về màn đăng nhập
            PhienDangNhap.Xoa();
            frmDangNhap.Show();
        }
    }
}