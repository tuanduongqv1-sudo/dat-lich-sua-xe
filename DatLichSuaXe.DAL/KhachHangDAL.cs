using System.Collections.Generic;
using System.Linq;

namespace DatLichSuaXe.DAL
{
    public class KhachHangDAL
    {
        // Tìm theo họ tên, số điện thoại hoặc biển số xe. Từ khóa rỗng thì lấy tất cả.
        public List<KhachHang> TimKhach(string tuKhoa)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                var truyVan = db.KhachHang.AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    string tu = tuKhoa.Trim();
                    truyVan = truyVan.Where(k => k.HoTen.Contains(tu)
                                              || k.SoDienThoai.Contains(tu)
                                              || k.XeMay.Any(x => x.BienSo.Contains(tu)));
                }

                return truyVan.OrderBy(k => k.HoTen).ToList();
            }
        }

        // Dùng cho ô tự điền ở màn đặt lịch, giai đoạn sau
        public KhachHang TimTheoSoDienThoai(string soDienThoai)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.KhachHang.FirstOrDefault(k => k.SoDienThoai == soDienThoai);
            }
        }

        public List<XeMay> LayXeCuaKhach(string maKH)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.XeMay.Where(x => x.MaKH == maKH).OrderBy(x => x.BienSo).ToList();
            }
        }

        // maBoQua: bỏ qua chính khách đang sửa, để không tự báo trùng với mình
        public bool TrungSoDienThoai(string soDienThoai, string maBoQua)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.KhachHang.Any(k => k.SoDienThoai == soDienThoai && k.MaKH != maBoQua);
            }
        }

        public void CapNhatKhach(string maKH, string hoTen, string soDienThoai, string diaChi)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                KhachHang kh = db.KhachHang.FirstOrDefault(k => k.MaKH == maKH);
                if (kh == null) return;

                kh.HoTen = hoTen;
                kh.SoDienThoai = soDienThoai;
                kh.DiaChi = diaChi;
                db.SaveChanges();
            }
        }

        // QĐ04: biển số là duy nhất trong toàn hệ thống
        public bool TrungBienSo(string bienSo, string maXeBoQua)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.XeMay.Any(x => x.BienSo == bienSo && x.MaXe != maXeBoQua);
            }
        }

        public void SuaXe(string maXe, string bienSo, string hangXe, string dongXe)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                XeMay xe = db.XeMay.FirstOrDefault(x => x.MaXe == maXe);
                if (xe == null) return;

                xe.BienSo = bienSo;
                xe.HangXe = hangXe;
                xe.DongXe = dongXe;
                db.SaveChanges();
            }
        }
    }
}
