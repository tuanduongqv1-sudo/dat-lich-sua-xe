using System.Collections.Generic;
using System.Linq;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.BUS
{
    public class HoaDonBUS
    {
        private HoaDonDAL hoaDonDAL = new HoaDonDAL();

        public List<DongPhieuHoanThanh> LayPhieuHoanThanh()
        {
            return hoaDonDAL.LayPhieuHoanThanh();
        }

        public List<DongTinhTien> LayHangMucTinhTien(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu)) return new List<DongTinhTien>();
            return hoaDonDAL.LayHangMucTinhTien(maPhieu);
        }

        // Dùng cho Label tổng tiền trên màn hình
        public decimal TinhTongTien(string maPhieu)
        {
            return LayHangMucTinhTien(maPhieu).Sum(d => d.ThanhTien);
        }

        public KetQua LapHoaDon(string maPhieu, string maNVLap, string phuongThuc)
        {
            if (string.IsNullOrEmpty(maPhieu))
                return KetQua.Loi("Hãy chọn một phiếu trên danh sách trước.");

            if (string.IsNullOrEmpty(phuongThuc))
                return KetQua.Loi("Vui lòng chọn phương thức thanh toán.");

            string trangThai = hoaDonDAL.LayTrangThaiPhieu(maPhieu);
            if (trangThai == null)
                return KetQua.Loi("Không tìm thấy phiếu này.");

            // QĐ05: hóa đơn chỉ lập khi phiếu đã Hoàn thành
            if (trangThai != "Hoàn thành")
                return KetQua.Loi("Chỉ lập hóa đơn cho phiếu đang ở trạng thái Hoàn thành.\n\n"
                                + "Phiếu này đang ở: " + trangThai + ".");

            // Mỗi phiếu một hóa đơn
            if (hoaDonDAL.DaCoHoaDon(maPhieu))
                return KetQua.Loi("Phiếu này đã có hóa đơn rồi.");

            decimal tongTien = hoaDonDAL.LayHangMucTinhTien(maPhieu).Sum(d => d.ThanhTien);

            string maHD = hoaDonDAL.LapHoaDon(maPhieu, maNVLap, phuongThuc);
            if (maHD == null)
                return KetQua.Loi("Không tìm thấy phiếu này.");

            return KetQua.Ok("Đã thu tiền và bàn giao xe.\n\nMã hóa đơn: " + maHD
                           + "\nTổng tiền: " + string.Format("{0:N0}", tongTien) + " đ", maHD);
        }
    }
}
