using System.Linq;

namespace DatLichSuaXe.DAL
{
    public class NhanVienDAL
    {
        // Tìm nhân viên theo số điện thoại. Không có thì trả về null.
        public NhanVien TimTheoSoDienThoai(string soDienThoai)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.NhanVien.FirstOrDefault(nv => nv.SoDienThoai == soDienThoai);
            }
        }

        // Danh sách nhân viên, dùng cho ComboBox thợ phụ trách ở giai đoạn sau.
        public System.Collections.Generic.List<NhanVien> LayTatCa()
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.NhanVien.OrderBy(nv => nv.HoTen).ToList();
            }
        }
    }
}