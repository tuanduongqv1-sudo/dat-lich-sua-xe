using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DatLichSuaXe.BUS;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.GUI
{
    public partial class FrmKhachHangXe : Form
    {
        private KhachHangBUS khachHangBUS = new KhachHangBUS();

        // Mã của khách và xe đang chọn trên hai lưới. Rỗng nghĩa là chưa chọn gì.
        private string maKHDangChon = null;
        private string maXeDangChon = null;

        public FrmKhachHangXe()
        {
            InitializeComponent();
        }

        private void FrmKhachHangXe_Load(object sender, EventArgs e)
        {
            LoadKhach("");
        }

        private void LoadKhach(string tuKhoa)
        {
            List<KhachHang> danhSach = khachHangBUS.TimKhach(tuKhoa);

            // Chỉ lấy đúng các cột cần hiển thị, bỏ thuộc tính điều hướng của EF
            dgvKhach.DataSource = danhSach.Select(k => new
            {
                k.MaKH,
                k.HoTen,
                k.SoDienThoai,
                k.DiaChi
            }).ToList();

            dgvKhach.Columns["MaKH"].Visible = false;
            dgvKhach.Columns["HoTen"].HeaderText = "Họ tên";
            dgvKhach.Columns["SoDienThoai"].HeaderText = "Điện thoại";
            dgvKhach.Columns["DiaChi"].HeaderText = "Địa chỉ";

            XoaTrangKhach();

            // Có dữ liệu thì chọn sẵn dòng đầu
            if (dgvKhach.Rows.Count > 0)
            {
                dgvKhach.Rows[0].Selected = true;
                ApDungKhach(0);
            }
        }

        private void LoadXe(string maKH)
        {
            List<XeMay> danhSach = khachHangBUS.LayXe(maKH);

            dgvXe.DataSource = danhSach.Select(x => new
            {
                x.MaXe,
                x.BienSo,
                x.HangXe,
                x.DongXe,
                x.SoKm
            }).ToList();

            dgvXe.Columns["MaXe"].Visible = false;
            dgvXe.Columns["BienSo"].HeaderText = "Biển số";
            dgvXe.Columns["HangXe"].HeaderText = "Hãng xe";
            dgvXe.Columns["DongXe"].HeaderText = "Dòng xe";
            dgvXe.Columns["SoKm"].HeaderText = "Số km";
            dgvXe.Columns["SoKm"].DefaultCellStyle.Format = "N0";

            XoaTrangXe();

            if (dgvXe.Rows.Count > 0)
            {
                dgvXe.Rows[0].Selected = true;
                ApDungXe(0);
            }
        }

        private void XoaTrangKhach()
        {
            maKHDangChon = null;
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();

            // Chưa chọn khách thì lưới xe phải rỗng, không để sót xe của khách trước
            dgvXe.DataSource = null;
            XoaTrangXe();
        }

        private void XoaTrangXe()
        {
            maXeDangChon = null;
            txtXeBienSo.Clear();
            txtXeHangXe.Clear();
            txtXeDongXe.Clear();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadKhach(txtTimKiem.Text);
        }

        private void dgvKhach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            ApDungKhach(e.RowIndex);
        }

        private void ApDungKhach(int chiSoDong)
        {
            DataGridViewRow dong = dgvKhach.Rows[chiSoDong];

            maKHDangChon = dong.Cells["MaKH"].Value.ToString();
            txtHoTen.Text = dong.Cells["HoTen"].Value.ToString();
            txtSoDienThoai.Text = dong.Cells["SoDienThoai"].Value.ToString();
            txtDiaChi.Text = LayChuoi(dong.Cells["DiaChi"].Value);

            LoadXe(maKHDangChon);
        }

        private void dgvXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            ApDungXe(e.RowIndex);
        }

        private void ApDungXe(int chiSoDong)
        {
            DataGridViewRow dong = dgvXe.Rows[chiSoDong];

            maXeDangChon = dong.Cells["MaXe"].Value.ToString();
            txtXeBienSo.Text = dong.Cells["BienSo"].Value.ToString();
            txtXeHangXe.Text = LayChuoi(dong.Cells["HangXe"].Value);
            txtXeDongXe.Text = LayChuoi(dong.Cells["DongXe"].Value);
        }

        private void btnLuuKhach_Click(object sender, EventArgs e)
        {
            KetQua kq = khachHangBUS.CapNhatKhach(maKHDangChon, txtHoTen.Text,
                                                  txtSoDienThoai.Text, txtDiaChi.Text);
            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) LoadKhach(txtTimKiem.Text);
        }

        private void btnLuuXe_Click(object sender, EventArgs e)
        {
            // Nhớ lại mã khách vì LoadXe sẽ xóa trắng phần xe
            string maKH = maKHDangChon;

            KetQua kq = khachHangBUS.SuaXe(maXeDangChon, txtXeBienSo.Text,
                                           txtXeHangXe.Text, txtXeDongXe.Text);
            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) LoadXe(maKH);
        }

        // Ô địa chỉ, hãng xe, dòng xe có thể null trong database
        private string LayChuoi(object giaTri)
        {
            return giaTri == null ? "" : giaTri.ToString();
        }
    }
}
