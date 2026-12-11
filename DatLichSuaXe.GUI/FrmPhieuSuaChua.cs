using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DatLichSuaXe.BUS;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.GUI
{
    public partial class FrmPhieuSuaChua : Form
    {
        private SuaChuaBUS suaChuaBUS = new SuaChuaBUS();

        private string maPhieuDangChon = null;
        private string maCTDangChon = null;

        public FrmPhieuSuaChua()
        {
            InitializeComponent();
        }

        private void FrmPhieuSuaChua_Load(object sender, EventArgs e)
        {
            numSoLuong.Minimum = 1;
            numSoLuong.Maximum = 100;
            numSoLuong.Value = 1;

            List<HangMuc> hangMuc = suaChuaBUS.LayHangMucDangApDung();
            cboHangMucMoi.Items.Clear();
            foreach (HangMuc hm in hangMuc)
                cboHangMucMoi.Items.Add(hm);

            cboHangMucMoi.DisplayMember = "TenHM";
            cboHangMucMoi.SelectedIndex = -1;

            LoadLuoiPhieu();
        }

        private void LoadLuoiPhieu()
        {
            dgvPhieu.DataSource = suaChuaBUS.LayPhieuDangXuLy();

            dgvPhieu.Columns["SoKmHienTai"].Visible = false;
            dgvPhieu.Columns["MaPhieu"].HeaderText = "Mã phiếu";
            dgvPhieu.Columns["BienSo"].HeaderText = "Biển số";
            dgvPhieu.Columns["KhachHang"].HeaderText = "Khách hàng";
            dgvPhieu.Columns["ThoiGianTiepNhan"].HeaderText = "Thời gian tiếp nhận";
            dgvPhieu.Columns["ThoiGianTiepNhan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvPhieu.Columns["ThoPhuTrach"].HeaderText = "Thợ phụ trách";
            dgvPhieu.Columns["TrangThai"].HeaderText = "Trạng thái";

            XoaTrangPhieu();
        }

        private void XoaTrangPhieu()
        {
            maPhieuDangChon = null;
            maCTDangChon = null;
            lblTrangThai.Text = "—";
            lblSoKmTiepNhan.Text = "—";
            btnChuyenBuoc.Enabled = false;
            dgvPhieu.ClearSelection();
            dgvHangMuc.DataSource = null;
        }

        private void dgvPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            DataGridViewRow dong = dgvPhieu.Rows[e.RowIndex];

            maPhieuDangChon = dong.Cells["MaPhieu"].Value.ToString();
            string trangThai = dong.Cells["TrangThai"].Value.ToString();

            lblTrangThai.Text = trangThai;

            object soKm = dong.Cells["SoKmHienTai"].Value;
            lblSoKmTiepNhan.Text = soKm == null ? "—" : string.Format("{0:N0}", soKm);

            // Phiếu đã Hoàn thành thì không còn bước nào để chuyển
            btnChuyenBuoc.Enabled = SuaChuaBUS.BuocKeTiep(trangThai) != null;

            LoadLuoiHangMuc();
        }

        private void LoadLuoiHangMuc()
        {
            dgvHangMuc.DataSource = suaChuaBUS.LayHangMuc(maPhieuDangChon);

            dgvHangMuc.Columns["MaCT"].HeaderText = "Mã CT";
            dgvHangMuc.Columns["TenHangMuc"].HeaderText = "Tên hạng mục";
            dgvHangMuc.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvHangMuc.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvHangMuc.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvHangMuc.Columns["LyDoDeXuat"].HeaderText = "Lý do đề xuất";
            dgvHangMuc.Columns["TrangThaiDuyet"].HeaderText = "Trạng thái duyệt";

            dgvHangMuc.ClearSelection();
            maCTDangChon = null;
        }

        private void dgvHangMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            maCTDangChon = dgvHangMuc.Rows[e.RowIndex].Cells["MaCT"].Value.ToString();
        }

        private void btnChuyenBuoc_Click(object sender, EventArgs e)
        {
            // Nhớ bước sắp tới trước khi gọi, vì sau khi nạp lại lưới thì mất lựa chọn
            string buocSapToi = SuaChuaBUS.BuocKeTiep(lblTrangThai.Text);

            KetQua kq = suaChuaBUS.ChuyenBuoc(maPhieuDangChon);

            if (!kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao);
                return;
            }

            LoadLuoiPhieu();

            // Phiếu Hoàn thành thì bước kế tiếp của luồng là thu tiền
            if (buocSapToi != "Hoàn thành")
            {
                MessageBox.Show(kq.ThongBao);
                return;
            }

            DialogResult chon = MessageBox.Show(kq.ThongBao + "\n\nMở màn hình Lập hóa đơn ngay?",
                                                "Phiếu sửa chữa", MessageBoxButtons.YesNo);
            if (chon != DialogResult.Yes) return;

            FrmChinh cha = this.MdiParent as FrmChinh;
            if (cha != null) cha.MoManHinhConMoi(new FrmLapHoaDon());
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            GhiNhanDuyet(true);
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            GhiNhanDuyet(false);
        }

        private void GhiNhanDuyet(bool dongY)
        {
            KetQua kq = suaChuaBUS.GhiNhanDuyet(maCTDangChon, dongY);
            MessageBox.Show(kq.ThongBao);
            if (kq.ThanhCong) LoadLuoiHangMuc();
        }

        private void btnThemPhatSinh_Click(object sender, EventArgs e)
        {
            HangMuc hangMuc = cboHangMucMoi.SelectedItem as HangMuc;
            string maHM = hangMuc == null ? null : hangMuc.MaHM;

            KetQua kq = suaChuaBUS.ThemPhatSinh(maPhieuDangChon, maHM,
                                                (int)numSoLuong.Value, txtLyDo.Text);
            MessageBox.Show(kq.ThongBao);

            if (kq.ThanhCong)
            {
                cboHangMucMoi.SelectedIndex = -1;
                numSoLuong.Value = 1;
                txtLyDo.Clear();
                LoadLuoiHangMuc();
            }
        }
    }
}
