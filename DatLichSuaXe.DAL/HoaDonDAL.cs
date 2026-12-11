using System;
using System.Collections.Generic;
using System.Linq;

namespace DatLichSuaXe.DAL
{
    // Một dòng trên lưới phiếu chờ thu tiền
    public class DongPhieuHoanThanh
    {
        public string MaPhieu { get; set; }
        public string BienSo { get; set; }
        public string KhachHang { get; set; }
        public string DienThoai { get; set; }
        public DateTime ThoiGianTiepNhan { get; set; }
    }

    // Một dòng hạng mục được tính tiền
    public class DongTinhTien
    {
        public string TenHangMuc { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        public decimal ThanhTien
        {
            get { return SoLuong * DonGia; }
        }
    }

    public class HoaDonDAL
    {
        // QĐ05: chỉ phiếu Hoàn thành mới được thu tiền
        public List<DongPhieuHoanThanh> LayPhieuHoanThanh()
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.PhieuSuaChua
                         .Where(p => p.TrangThai == "Hoàn thành")
                         .OrderByDescending(p => p.ThoiGianTiepNhan)
                         .Select(p => new DongPhieuHoanThanh
                         {
                             MaPhieu = p.MaPhieu,
                             BienSo = p.LichHen.XeMay.BienSo,
                             KhachHang = p.LichHen.XeMay.KhachHang.HoTen,
                             DienThoai = p.LichHen.XeMay.KhachHang.SoDienThoai,
                             ThoiGianTiepNhan = p.ThoiGianTiepNhan
                         })
                         .ToList();
            }
        }

        // QĐ01: hạng mục khách từ chối không được tính tiền
        public List<DongTinhTien> LayHangMucTinhTien(string maPhieu)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.ChiTietPhieu
                         .Where(c => c.MaPhieu == maPhieu && c.TrangThaiDuyet != "Từ chối")
                         .OrderBy(c => c.MaCT)
                         .Select(c => new DongTinhTien
                         {
                             TenHangMuc = c.HangMuc.TenHM,
                             SoLuong = c.SoLuong,
                             DonGia = c.DonGia
                         })
                         .ToList();
            }
        }

        public string LayTrangThaiPhieu(string maPhieu)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.PhieuSuaChua
                         .Where(p => p.MaPhieu == maPhieu)
                         .Select(p => p.TrangThai)
                         .FirstOrDefault();
            }
        }

        public bool DaCoHoaDon(string maPhieu)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.HoaDon.Any(h => h.MaPhieu == maPhieu);
            }
        }

        // Tạo hóa đơn và chuyển phiếu sang Đã bàn giao trong cùng một SaveChanges.
        // Tổng tiền tính lại ở đây chứ không nhận từ Form, để con số trên màn hình
        // không bao giờ khác con số ghi xuống database.
        public string LapHoaDon(string maPhieu, string maNVLap, string phuongThuc)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                PhieuSuaChua phieu = db.PhieuSuaChua.FirstOrDefault(p => p.MaPhieu == maPhieu);
                if (phieu == null) return null;

                decimal tongTien = db.ChiTietPhieu
                                     .Where(c => c.MaPhieu == maPhieu && c.TrangThaiDuyet != "Từ chối")
                                     .Sum(c => (decimal?)(c.SoLuong * c.DonGia)) ?? 0;

                string maHDLonNhat = db.HoaDon
                                       .OrderByDescending(h => h.MaHD)
                                       .Select(h => h.MaHD)
                                       .FirstOrDefault();
                string maMoi = SinhMa.Tao("HD", maHDLonNhat);

                db.HoaDon.Add(new HoaDon
                {
                    MaHD = maMoi,
                    MaPhieu = maPhieu,
                    MaNVLap = maNVLap,
                    NgayLap = DateTime.Now,
                    TongTien = tongTien,
                    PhuongThucTT = phuongThuc
                });

                phieu.TrangThai = "Đã bàn giao";

                db.SaveChanges();
                return maMoi;
            }
        }
    }
}
