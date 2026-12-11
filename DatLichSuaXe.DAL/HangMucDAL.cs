using System.Collections.Generic;
using System.Linq;

namespace DatLichSuaXe.DAL
{
    public class HangMucDAL
    {
        // loai nhận "Tất cả", "Dịch vụ" hoặc "Phụ tùng"
        public List<HangMuc> LayTheoLoai(string loai)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                var truyVan = db.HangMuc.AsQueryable();

                if (loai != "Tất cả")
                    truyVan = truyVan.Where(h => h.Loai == loai);

                return truyVan.OrderBy(h => h.Loai).ThenBy(h => h.TenHM).ToList();
            }
        }

        // Dùng cho ComboBox dịch vụ ở màn đặt lịch, giai đoạn sau
        public List<HangMuc> LayDangApDung(string loai)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.HangMuc
                         .Where(h => h.Loai == loai && h.TrangThai == "Đang áp dụng")
                         .OrderBy(h => h.TenHM)
                         .ToList();
            }
        }

        // maBoQua: khi sửa thì bỏ qua chính dòng đang sửa, để không tự báo trùng với mình
        public bool TrungTen(string tenHM, string loai, string maBoQua)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                if (string.IsNullOrEmpty(maBoQua))
                    return db.HangMuc.Any(h => h.TenHM == tenHM && h.Loai == loai);

                return db.HangMuc.Any(h => h.TenHM == tenHM && h.Loai == loai && h.MaHM != maBoQua);
            }
        }

        public string Them(string tenHM, string loai, string donViTinh, decimal donGia)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                string maLonNhat = db.HangMuc
                                     .OrderByDescending(h => h.MaHM)
                                     .Select(h => h.MaHM)
                                     .FirstOrDefault();
                string maMoi = SinhMa.Tao("HM", maLonNhat);

                db.HangMuc.Add(new HangMuc
                {
                    MaHM = maMoi,
                    TenHM = tenHM,
                    Loai = loai,
                    DonViTinh = donViTinh,
                    DonGia = donGia,
                    TrangThai = "Đang áp dụng"
                });
                db.SaveChanges();
                return maMoi;
            }
        }

        public void Sua(string maHM, string tenHM, string loai, string donViTinh, decimal donGia)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                HangMuc hm = db.HangMuc.FirstOrDefault(h => h.MaHM == maHM);
                if (hm == null) return;

                hm.TenHM = tenHM;
                hm.Loai = loai;
                hm.DonViTinh = donViTinh;
                hm.DonGia = donGia;
                db.SaveChanges();
            }
        }

        public string DoiTrangThai(string maHM)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                HangMuc hm = db.HangMuc.FirstOrDefault(h => h.MaHM == maHM);
                if (hm == null) return null;

                hm.TrangThai = (hm.TrangThai == "Đang áp dụng") ? "Ngừng áp dụng" : "Đang áp dụng";
                db.SaveChanges();
                return hm.TrangThai;
            }
        }

        // QĐ03: hạng mục đã nằm trong lịch hẹn hoặc phiếu sửa chữa thì coi như đã dùng
        public bool DaDuocSuDung(string maHM)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                bool trongLichHen = db.LichHen.Any(l => l.MaHM == maHM);
                bool trongChiTiet = db.ChiTietPhieu.Any(c => c.MaHM == maHM);
                return trongLichHen || trongChiTiet;
            }
        }

        public void Xoa(string maHM)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                HangMuc hm = db.HangMuc.FirstOrDefault(h => h.MaHM == maHM);
                if (hm == null) return;

                db.HangMuc.Remove(hm);
                db.SaveChanges();
            }
        }
    }
}
