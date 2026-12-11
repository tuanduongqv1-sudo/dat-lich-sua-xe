using System.Collections.Generic;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.BUS
{
    public class DanhMucBUS
    {
        private HangMucDAL hangMucDAL = new HangMucDAL();

        public List<HangMuc> Lay(string loai)
        {
            return hangMucDAL.LayTheoLoai(loai);
        }

        public KetQua Them(string tenHM, string loai, string donViTinh, decimal donGia)
        {
            KetQua loi = KiemTra(tenHM, loai, donViTinh, donGia, null);
            if (loi != null) return loi;

            string ma = hangMucDAL.Them(tenHM.Trim(), loai, LamSach(donViTinh), donGia);
            return KetQua.Ok("Đã thêm hạng mục " + ma + ".");
        }

        public KetQua Sua(string maHM, string tenHM, string loai, string donViTinh, decimal donGia)
        {
            if (string.IsNullOrEmpty(maHM))
                return KetQua.Loi("Hãy chọn một hạng mục trên danh sách trước.");

            KetQua loi = KiemTra(tenHM, loai, donViTinh, donGia, maHM);
            if (loi != null) return loi;

            hangMucDAL.Sua(maHM, tenHM.Trim(), loai, LamSach(donViTinh), donGia);
            return KetQua.Ok("Đã lưu thay đổi.");
        }

        public KetQua DoiTrangThai(string maHM)
        {
            if (string.IsNullOrEmpty(maHM))
                return KetQua.Loi("Hãy chọn một hạng mục trên danh sách trước.");

            string trangThaiMoi = hangMucDAL.DoiTrangThai(maHM);
            return KetQua.Ok("Hạng mục đã chuyển sang: " + trangThaiMoi + ".");
        }

        public KetQua Xoa(string maHM)
        {
            if (string.IsNullOrEmpty(maHM))
                return KetQua.Loi("Hãy chọn một hạng mục trên danh sách trước.");

            // QĐ03: đã được sử dụng thì không xóa, chỉ cho ngừng áp dụng
            if (hangMucDAL.DaDuocSuDung(maHM))
                return KetQua.Loi("Hạng mục này đã được dùng trong lịch hẹn hoặc phiếu sửa chữa "
                                + "nên không xóa được.\n\nHãy dùng nút Đổi trạng thái để chuyển "
                                + "sang Ngừng áp dụng.");

            hangMucDAL.Xoa(maHM);
            return KetQua.Ok("Đã xóa hạng mục.");
        }

        // Dùng chung cho Thêm và Sửa. Trả về null nghĩa là hợp lệ.
        private KetQua KiemTra(string tenHM, string loai, string donViTinh, decimal donGia, string maBoQua)
        {
            if (string.IsNullOrWhiteSpace(tenHM))
                return KetQua.Loi("Vui lòng nhập tên hạng mục.");

            if (donGia <= 0)
                return KetQua.Loi("Đơn giá phải lớn hơn 0.");

            if (loai == "Phụ tùng" && string.IsNullOrWhiteSpace(donViTinh))
                return KetQua.Loi("Phụ tùng bắt buộc phải có đơn vị tính.");

            if (hangMucDAL.TrungTen(tenHM.Trim(), loai, maBoQua))
                return KetQua.Loi("Đã có hạng mục cùng tên trong loại " + loai + ".");

            return null;
        }

        private string LamSach(string chuoi)
        {
            return string.IsNullOrWhiteSpace(chuoi) ? null : chuoi.Trim();
        }
    }
}
