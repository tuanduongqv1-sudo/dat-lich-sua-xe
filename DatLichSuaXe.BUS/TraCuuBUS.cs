using System.Collections.Generic;
using System.Linq;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.BUS
{
    public class TraCuuBUS
    {
        private TraCuuDAL traCuuDAL = new TraCuuDAL();

        public KetQua TraCuu(string soDienThoai)
        {
            string soDienThoaiSach = (soDienThoai ?? "").Trim();

            if (soDienThoaiSach.Length != 10 || !soDienThoaiSach.All(char.IsDigit))
                return KetQua.Loi("Số điện thoại phải gồm đúng 10 chữ số.");

            List<DongTraCuu> danhSach = traCuuDAL.TraCuuTheoSoDienThoai(soDienThoaiSach);

            if (danhSach.Count == 0)
                return KetQua.Loi("Không tìm thấy lịch hẹn nào với số điện thoại này.");

            return KetQua.Ok("Tìm thấy " + danhSach.Count + " lịch hẹn.", danhSach);
        }

        public List<DongHangMuc> LayHangMuc(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu)) return new List<DongHangMuc>();
            return traCuuDAL.LayHangMucCuaPhieu(maPhieu);
        }

        public KetQua KhachHuyLich(string maLH, string soDienThoai)
        {
            if (string.IsNullOrEmpty(maLH))
                return KetQua.Loi("Hãy chọn một lịch hẹn trên danh sách trước.");

            TinhTrangHuy tinhTrang = traCuuDAL.HuyLich(maLH, soDienThoai);

            if (tinhTrang == TinhTrangHuy.KhongTimThay)
                return KetQua.Loi("Không tìm thấy lịch hẹn này.");

            if (tinhTrang == TinhTrangHuy.KhongPhaiCuaBan)
                return KetQua.Loi("Lịch hẹn này không thuộc về số điện thoại vừa tra cứu.");

            // Xe đã tiếp nhận, đã hủy trước đó hoặc khách không đến thì không hủy được nữa
            if (tinhTrang == TinhTrangHuy.KhongConHuyDuoc)
                return KetQua.Loi("Chỉ hủy được lịch hẹn đang ở trạng thái Đã xác nhận.\n\n"
                                + "Xe đã được tiếp nhận thì vui lòng liên hệ trực tiếp cửa hàng.");

            return KetQua.Ok("Đã hủy lịch hẹn.");
        }
    }
}
