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