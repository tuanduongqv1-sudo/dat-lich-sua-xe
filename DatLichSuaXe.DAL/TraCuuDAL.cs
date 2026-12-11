using System;
using System.Collections.Generic;
using System.Linq;

namespace DatLichSuaXe.DAL
{
    // Một dòng trên lưới tra cứu. Không phải bảng trong database,
    // mà là dữ liệu ghép từ LichHen + PhieuSuaChua + HoaDon.
    public class DongTraCuu
    {
        public string MaLH { get; set; }
        public string MaPhieu { get; set; }
        public DateTime ThoiGianHen { get; set; }
        public string BienSo { get; set; }
        public string DichVu { get; set; }
        public string TrangThai { get; set; }
        public decimal? ChiPhi { get; set; }
    }

    // Một dòng hạng mục của phiếu đang chọn
    public class DongHangMuc
    {
        public string TenHangMuc { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public string TrangThaiDuyet { get; set; }

        public decimal ThanhTien
        {
            get { return SoLuong * DonGia; }
        }
    }

    public enum TinhTrangHuy
    {
        ThanhCong,
        KhongTimThay,
        KhongPhaiCuaBan,
        KhongConHuyDuoc
    }

    public class TraCuuDAL
    {
        // Đường đi: LichHen -> XeMay -> KhachHang. Khách chỉ thấy lịch của chính mình.
        public List<DongTraCuu> TraCuuTheoSoDienThoai(string soDienThoai)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                var thoLenh = db.LichHen
                    .Where(l => l.XeMay.KhachHang.SoDienThoai == soDienThoai)
                    .OrderByDescending(l => l.ThoiGianHen)
                    .Select(l => new
                    {
                        l.MaLH,
                        l.ThoiGianHen,
                        l.XeMay.BienSo,
                        DichVu = l.HangMuc.TenHM,
                        TrangThaiLich = l.TrangThai,
                        MaPhieu = l.PhieuSuaChua.Select(p => p.MaPhieu).FirstOrDefault(),
                        TrangThaiPhieu = l.PhieuSuaChua.Select(p => p.TrangThai).FirstOrDefault(),
                        ChiPhi = l.PhieuSuaChua
                                  .SelectMany(p => p.HoaDon)
                                  .Select(h => (decimal?)h.TongTien)
                                  .FirstOrDefault()
                    })
                    .ToList();

                // Lịch đã có phiếu thì trạng thái lấy từ phiếu, chưa có thì lấy từ lịch.
                // Nhờ vậy một lưới làm được cả ba việc: lịch sắp tới, xe đang sửa, lịch sử.
                return thoLenh.Select(x => new DongTraCuu
                {
                    MaLH = x.MaLH,
                    MaPhieu = x.MaPhieu,
                    ThoiGianHen = x.ThoiGianHen,
                    BienSo = x.BienSo,
                    DichVu = x.DichVu,
                    TrangThai = x.MaPhieu == null ? x.TrangThaiLich : x.TrangThaiPhieu,
                    ChiPhi = x.ChiPhi
                }).ToList();
            }
        }

        public List<DongHangMuc> LayHangMucCuaPhieu(string maPhieu)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.ChiTietPhieu
                         .Where(c => c.MaPhieu == maPhieu)
                         .OrderBy(c => c.MaCT)
                         .Select(c => new DongHangMuc
                         {
                             TenHangMuc = c.HangMuc.TenHM,
                             SoLuong = c.SoLuong,
                             DonGia = c.DonGia,
                             TrangThaiDuyet = c.TrangThaiDuyet
                         })
                         .ToList();
            }
        }

        // Lịch phải thuộc đúng số điện thoại vừa tra và đang ở trạng thái Đã xác nhận
        public TinhTrangHuy HuyLich(string maLH, string soDienThoai)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                LichHen lich = db.LichHen.FirstOrDefault(l => l.MaLH == maLH);
                if (lich == null) return TinhTrangHuy.KhongTimThay;

                if (lich.XeMay.KhachHang.SoDienThoai != soDienThoai)
                    return TinhTrangHuy.KhongPhaiCuaBan;

                if (lich.TrangThai != "Đã xác nhận")
                    return TinhTrangHuy.KhongConHuyDuoc;

                lich.TrangThai = "Đã hủy";
                db.SaveChanges();
                return TinhTrangHuy.ThanhCong;
            }
        }
    }
}
