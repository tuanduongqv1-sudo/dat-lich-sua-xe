using System;
using System.Windows.Forms;
using DatLichSuaXe.BUS;

namespace DatLichSuaXe.GUI
{
    public partial class FrmPhieuSuaChua : Form
    {
        private SuaChuaBUS suaChuaBUS = new SuaChuaBUS();

        private string maPhieuDangChon = null;

        public FrmPhieuSuaChua()
        {
            InitializeComponent();
        }

        private void FrmPhieuSuaChua_Load(object sender, EventArgs e)
        {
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

            // Có dữ liệu thì chọn sẵn dòng đầu. Lưới luôn tô sáng một dòng sau khi
            // nạp, nên nếu không chọn sẵn thì người dùng thấy dòng sáng mà bấm nút
            // lại bị báo "hãy chọn một dòng".
            if (dgvPhieu.Rows.Count > 0)
            {
                dgvPhieu.Rows[0].Selected = true;
                ApDungPhieu(0);
            }
        }

        // Nạp lại lưới rồi chọn lại đúng phiếu vừa thao tác, để thợ không bị
        // văng về phiếu khác sau khi bấm nút
        private void NapLaiVaChonLai(string maPhieu)
        {
            LoadLuoiPhieu();

            foreach (DataGridViewRow dong in dgvPhieu.Rows)
            {
                if (dong.Cells["MaPhieu"].Value.ToString() != maPhieu) continue;

                dong.Selected = true;
                ApDungPhieu(dong.Index);
                return;
            }
        }

        private void XoaTrangPhieu()
        {
            maPhieuDangChon = null;
            lblTrangThai.Text = "—";
            lblSoKmTiepNhan.Text = "—";
            btnChuyenBuoc.Enabled = false;
        }

        private void dgvPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            ApDungPhieu(e.RowIndex);
        }

        private void ApDungPhieu(int chiSoDong)
        {
            DataGridViewRow dong = dgvPhieu.Rows[chiSoDong];

            maPhieuDangChon = dong.Cells["MaPhieu"].Value.ToString();
            string trangThai = dong.Cells["TrangThai"].Value.ToString();

            lblTrangThai.Text = trangThai;

            object soKm = dong.Cells["SoKmHienTai"].Value;
            lblSoKmTiepNhan.Text = soKm == null ? "—" : string.Format("{0:N0}", soKm);

            // Phiếu đã Hoàn thành thì không còn bước nào để chuyển
            btnChuyenBuoc.Enabled = SuaChuaBUS.BuocKeTiep(trangThai) != null;
        }

        private void btnChuyenBuoc_Click(object sender, EventArgs e)
        {
            string maPhieu = maPhieuDangChon;

            KetQua kq = suaChuaBUS.ChuyenBuoc(maPhieuDangChon);

            if (!kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao);
                return;
            }

            NapLaiVaChonLai(maPhieu);

            // Phiếu hoàn thành rồi thì bước kế tiếp của luồng là thu tiền
            DialogResult chon = MessageBox.Show(kq.ThongBao + "\n\nMở màn hình Lập hóa đơn ngay?",
                                                "Phiếu sửa chữa", MessageBoxButtons.YesNo);
            if (chon != DialogResult.Yes) return;

            FrmChinh cha = this.MdiParent as FrmChinh;
            if (cha != null) cha.MoManHinhConMoi(new FrmLapHoaDon());
        }
    }
}
