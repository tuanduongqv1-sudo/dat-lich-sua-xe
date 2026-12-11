using System.Collections.Generic;
using System.Linq;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.BUS
{
    public class KhachHangBUS
    {
        private KhachHangDAL khachHangDAL = new KhachHangDAL();

        public List<KhachHang> TimKhach(string tuKhoa)
        {
            return khachHangDAL.TimKhach(tuKhoa);
        }

        public List<XeMay> LayXe(string maKH)
        {
            if (string.IsNullOrEmpty(maKH)) return new List<XeMay>();
            return khachHangDAL.LayXeCuaKhach(maKH);
        }

        public KhachHang TimTheoSoDienThoai(string soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(soDienThoai)) return null;
            return khachHangDAL.TimTheoSoDienThoai(soDienThoai.Trim());
        }

        public KetQua CapNhatKhach(string maKH, string hoTen, string soDienThoai, string diaChi)
        {
            if (string.IsNullOrEmpty(maKH))
                return KetQua.Loi("Hãy chọn một khách hàng trên danh sách trước.");

            if (string.IsNullOrWhiteSpace(hoTen))
                return KetQua.Loi("Vui lòng nhập họ tên khách hàng.");

            string soDienThoaiSach = (soDienThoai ?? "").Trim();
            if (soDienThoaiSach.Length != 10 || !soDienThoaiSach.All(char.IsDigit))
                return KetQua.Loi("Số điện thoại phải gồm đúng 10 chữ số.");

            // Số điện thoại là khóa nhận diện khách nên không được trùng
            if (khachHangDAL.TrungSoDienThoai(soDienThoaiSach, maKH))
                return KetQua.Loi("Số điện thoại này đã thuộc về một khách hàng khác.");

            khachHangDAL.CapNhatKhach(maKH, hoTen.Trim(), soDienThoaiSach, LamSach(diaChi));
            return KetQua.Ok("Đã lưu thông tin khách hàng.");
        }

        public KetQua SuaXe(string maXe, string bienSo, string hangXe, string dongXe)
        {
            if (string.IsNullOrEmpty(maXe))
                return KetQua.Loi("Hãy chọn một xe trên danh sách trước.");

            if (string.IsNullOrWhiteSpace(bienSo))
                return KetQua.Loi("Vui lòng nhập biển số xe.");

            string bienSoSach = ChuanHoaBienSo(bienSo);

            // QĐ04: một biển số chỉ gắn với một xe
            if (khachHangDAL.TrungBienSo(bienSoSach, maXe))
                return KetQua.Loi("Biển số " + bienSoSach + " đã được đăng ký cho một xe khác.");

            khachHangDAL.SuaXe(maXe, bienSoSach, LamSach(hangXe), LamSach(dongXe));
            return KetQua.Ok("Đã lưu thông tin xe.");
        }

        // Biển số chuẩn hóa về chữ hoa, bỏ khoảng trắng thừa,
        // để "29h1 123.45" và "29H1-123.45" không thành hai xe khác nhau
        private string ChuanHoaBienSo(string bienSo)
        {
            return bienSo.Trim().ToUpper().Replace(" ", "");
        }

        private string LamSach(string chuoi)
        {
            return string.IsNullOrWhiteSpace(chuoi) ? null : chuoi.Trim();
        }
    }
}
