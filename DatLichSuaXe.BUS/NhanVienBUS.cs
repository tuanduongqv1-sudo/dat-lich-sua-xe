using DatLichSuaXe.DAL;

namespace DatLichSuaXe.BUS
{
    public class NhanVienBUS
    {
        private NhanVienDAL nhanVienDAL = new NhanVienDAL();

        public KetQua DangNhap(string soDienThoai, string matKhau)
        {
            // 1. Thiếu ô nào thì chặn ngay, chưa cần hỏi database
            if (string.IsNullOrWhiteSpace(soDienThoai) || string.IsNullOrWhiteSpace(matKhau))
                return KetQua.Loi("Vui lòng nhập đủ số điện thoại và mật khẩu.");

            // 2. Tìm nhân viên theo số điện thoại
            NhanVien nv = nhanVienDAL.TimTheoSoDienThoai(soDienThoai.Trim());
            if (nv == null)
                return KetQua.Loi("Sai tài khoản hoặc mật khẩu.");

            // 3. So mật khẩu vừa gõ với mã băm lưu trong database
            bool dungMatKhau = BCrypt.Net.BCrypt.Verify(matKhau, nv.MatKhauHash);
            if (!dungMatKhau)
                return KetQua.Loi("Sai tài khoản hoặc mật khẩu.");

            return KetQua.Ok("Đăng nhập thành công.", nv);
        }
    }
}