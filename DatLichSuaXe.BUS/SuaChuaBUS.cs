using System.Collections.Generic;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.BUS
{
    public class SuaChuaBUS
    {
        private SuaChuaDAL suaChuaDAL = new SuaChuaDAL();
        private NhanVienDAL nhanVienDAL = new NhanVienDAL();

        // Danh sách thợ cho ComboBox
        public List<NhanVien> LayNhanVien()
        {
            return nhanVienDAL.LayTatCa();
        }

        public KetQua LapPhieu(string maLH, string maNVPhuTrach, int soKm, string tinhTrangBanDau)
        {
            if (string.IsNullOrEmpty(maLH))
                return KetQua.Loi("Hãy chọn một lịch hẹn trên danh sách trước.");

            if (string.IsNullOrEmpty(maNVPhuTrach))
                return KetQua.Loi("Vui lòng chọn thợ phụ trách.");

            if (soKm < 0)
                return KetQua.Loi("Số km không được là số âm.");

            string maPhieu = suaChuaDAL.LapPhieu(maLH, maNVPhuTrach, soKm, LamSach(tinhTrangBanDau));

            if (maPhieu == null)
                return KetQua.Loi("Lịch hẹn này không còn ở trạng thái Đã xác nhận.");

            return KetQua.Ok("Đã tiếp nhận xe. Mã phiếu sửa chữa: " + maPhieu + ".", maPhieu);
        }

        public System.Collections.Generic.List<DongPhieu> LayPhieuDangXuLy()
        {
            return suaChuaDAL.LayPhieuDangXuLy();
        }

        // Phiếu tạo ra đã là Đang sửa chữa, nên chỉ còn đúng một bước phải chuyển
        public static string BuocKeTiep(string hienTai)
        {
            if (hienTai == "Đang sửa chữa") return "Hoàn thành";
            return null;   // Hoàn thành thì chờ lập hóa đơn
        }

        public KetQua ChuyenBuoc(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
                return KetQua.Loi("Hãy chọn một phiếu trên danh sách trước.");

            string hienTai = suaChuaDAL.LayTrangThaiPhieu(maPhieu);
            if (hienTai == null)
                return KetQua.Loi("Không tìm thấy phiếu này.");

            string buocMoi = BuocKeTiep(hienTai);
            if (buocMoi == null)
                return KetQua.Loi("Phiếu đã Hoàn thành, bước tiếp theo là lập hóa đơn.");

            suaChuaDAL.CapNhatTrangThaiPhieu(maPhieu, buocMoi);
            return KetQua.Ok("Phiếu đã chuyển sang: " + buocMoi + ".");
        }

        private string LamSach(string chuoi)
        {
            return string.IsNullOrWhiteSpace(chuoi) ? null : chuoi.Trim();
        }
    }
}
