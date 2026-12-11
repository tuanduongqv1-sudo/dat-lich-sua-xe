using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DatLichSuaXe.BUS;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.GUI
{
    public partial class FrmTiepNhanXe : Form
    {
        private LichHenBUS lichHenBUS = new LichHenBUS();
        private SuaChuaBUS suaChuaBUS = new SuaChuaBUS();

        private string maLHDangChon = null;

        public FrmTiepNhanXe()
        {
            InitializeComponent();
        }

        private void FrmTiepNhanXe_Load(object sender, EventArgs e)
        {
            // Nạp bằng Items chứ không bằng DataSource, để chọn mặc định cho chắc
            List<NhanVien> thoList = suaChuaBUS.LayNhanVien();
            cboThoPhuTrach.Items.Clear();
            foreach (NhanVien nv in thoList)
                cboThoPhuTrach.Items.Add(nv);

            cboThoPhuTrach.DisplayMember = "HoTen";

            // Mặc định là người đang đăng nhập
            for (int i = 0; i < thoList.Count; i++)
            {
                if (thoList[i].MaNV == PhienDangNhap.MaNV)
                {
                    cboThoPhuTrach.SelectedIndex = i;
                    break;
                }
            }

            LoadLuoi();
        }

        private void LoadLuoi()
        {
            dgvLichHen.DataSource = lichHenBUS.LayChoTiepNhan();

            dgvLichHen.Columns["MaLH"].Visible = false;
            dgvLichHen.Columns["ThoiGianHen"].HeaderText = "Thời gian hẹn";
            dgvLichHen.Columns["ThoiGianHen"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvLichHen.Columns["BienSo"].HeaderText = "Biển số";
            dgvLichHen.Columns["KhachHang"].HeaderText = "Khách hàng";
            dgvLichHen.Columns["DienThoai"].HeaderText = "Điện thoại";
            dgvLichHen.Columns["DichVu"].HeaderText = "Dịch vụ";
            dgvLichHen.Columns["GhiChu"].HeaderText = "Ghi chú";

            XoaTrangForm();

            // Có dữ liệu thì chọn sẵn dòng đầu. Lưới luôn tô sáng một dòng sau khi
            // nạp, nên nếu không chọn sẵn thì người dùng thấy dòng sáng mà bấm nút
            // lại bị báo "hãy chọn một dòng".
            if (dgvLichHen.Rows.Count > 0)
            {
                dgvLichHen.Rows[0].Selected = true;
                ApDungDong(0);
            }
        }

        private void XoaTrangForm()
        {
            maLHDangChon = null;
            txtSoKm.Clear();
            txtTinhTrang.Clear();
        }

        private void ApDungDong(int chiSoDong)
        {
            maLHDangChon = dgvLichHen.Rows[chiSoDong].Cells["MaLH"].Value.ToString();
        }

        private void dgvLichHen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            ApDungDong(e.RowIndex);
        }

        private void btnTiepNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maLHDangChon))
            {
                MessageBox.Show("Hãy chọn một lịch hẹn trên danh sách trước.");
                return;
            }

            int soKm;
            if (!int.TryParse(txtSoKm.Text.Trim(), out soKm))
            {
                MessageBox.Show("Số km phải là một số nguyên.");
                txtSoKm.Focus();
                return;
            }

            NhanVien tho = cboThoPhuTrach.SelectedItem as NhanVien;
            string maNV = tho == null ? null : tho.MaNV;

            KetQua kq = suaChuaBUS.LapPhieu(maLHDangChon, maNV, soKm, txtTinhTrang.Text);

            if (!kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao);
                return;
            }

            LoadLuoi();

            // Bước kế tiếp của luồng là cập nhật tiến độ phiếu vừa tạo
            DialogResult chon = MessageBox.Show(kq.ThongBao + "\n\nMở màn hình Phiếu sửa chữa ngay?",
                                                "Tiếp nhận xe", MessageBoxButtons.YesNo);
            if (chon != DialogResult.Yes) return;

            FrmChinh cha = this.MdiParent as FrmChinh;
            if (cha != null) cha.MoManHinhConMoi(new FrmPhieuSuaChua());
        }

        private void btnKhongDen_Click(object sender, EventArgs e)
        {
            if (!XacNhan("Đánh dấu khách không đến?")) return;

            KetQua kq = lichHenBUS.DanhDauKhongDen(maLHDangChon);
            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) LoadLuoi();
        }

        // Thao tác này không hoàn tác được nên phải hỏi lại
        private bool XacNhan(string cauHoi)
        {
            if (string.IsNullOrEmpty(maLHDangChon))
            {
                MessageBox.Show("Hãy chọn một lịch hẹn trên danh sách trước.");
                return false;
            }

            return MessageBox.Show(cauHoi, "Xác nhận",
                       MessageBoxButtons.YesNo) == DialogResult.Yes;
        }
    }
}
