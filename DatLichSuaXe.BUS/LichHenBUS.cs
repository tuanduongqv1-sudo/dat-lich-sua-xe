using System;
using System.Collections.Generic;
using System.Linq;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.BUS
{
    public class LichHenBUS
    {
        private LichHenDAL lichHenDAL = new LichHenDAL();
        private HangMucDAL hangMucDAL = new HangMucDAL();

        // Chỉ dịch vụ đang áp dụng mới được chọn khi đặt lịch
        public List<HangMuc> LayDichVu()
        {
            return hangMucDAL.LayDangApDung("Dịch vụ");
        }

        public KetQua DatLich(string soDienThoai, string hoTen, string bienSo,
                              string hangXe, string dongXe, string maHM,
                              DateTime thoiGianHen, string ghiChu)
        {
            // 1. Các ô bắt buộc
            string soDienThoaiSach = (soDienThoai ?? "").Trim();
            if (soDienThoaiSach.Length != 10 || !soDienThoaiSach.All(char.IsDigit))
                return KetQua.Loi("Số điện thoại phải gồm đúng 10 chữ số.");

            if (string.IsNullOrWhiteSpace(hoTen))
                return KetQua.Loi("Vui lòng nhập họ và tên.");

            if (string.IsNullOrWhiteSpace(bienSo))
                return KetQua.Loi("Vui lòng nhập biển số xe.");

            if (string.IsNullOrEmpty(maHM))
                return KetQua.Loi("Vui lòng chọn dịch vụ.");

            // 2. Thời gian hẹn phải ở tương lai
            if (thoiGianHen <= DateTime.Now)
                return KetQua.Loi("Thời gian hẹn phải ở tương lai.");

            // 3. Chuẩn hóa biển số trước khi đem đi so, để "29h1 123.45"
            //    và "29H1-123.45" không thành hai xe khác nhau
            string bienSoSach = bienSo.Trim().ToUpper().Replace(" ", "");

            TinhTrangDatLich tinhTrang;
            string maLH = lichHenDAL.DatLich(hoTen.Trim(), soDienThoaiSach, bienSoSach,
                                             LamSach(hangXe), LamSach(dongXe), maHM,
                                             thoiGianHen, LamSach(ghiChu), out tinhTrang);

            if (tinhTrang == TinhTrangDatLich.BienSoCuaKhachKhac)
                return KetQua.Loi("Biển số này đã đăng ký với số điện thoại khác. "
                                + "Vui lòng kiểm tra lại hoặc liên hệ cửa hàng.");

            return KetQua.Ok("Đặt lịch thành công.\n\nMã lịch hẹn của bạn là " + maLH
                           + ".\nVui lòng ghi lại để tra cứu.", maLH);
        }

        public System.Collections.Generic.List<DongChoTiepNhan> LayChoTiepNhan()
        {
            return lichHenDAL.LayChoTiepNhan();
        }

        public KetQua DanhDauKhongDen(string maLH)
        {
            return DoiTrangThai(maLH, "Không đến", "Đã đánh dấu khách không đến.");
        }

        public KetQua NhanVienHuyLich(string maLH)
        {
            return DoiTrangThai(maLH, "Đã hủy", "Đã hủy lịch hẹn.");
        }

        private KetQua DoiTrangThai(string maLH, string trangThaiMoi, string thongBaoOk)
        {
            if (string.IsNullOrEmpty(maLH))
                return KetQua.Loi("Hãy chọn một lịch hẹn trên danh sách trước.");

            if (!lichHenDAL.DoiTrangThaiLich(maLH, trangThaiMoi))
                return KetQua.Loi("Lịch hẹn này không còn ở trạng thái Đã xác nhận.");

            return KetQua.Ok(thongBaoOk);
        }

        private string LamSach(string chuoi)
        {
            return string.IsNullOrWhiteSpace(chuoi) ? null : chuoi.Trim();
        }
    }
}
