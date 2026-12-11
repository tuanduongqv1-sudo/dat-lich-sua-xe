using System;
using System.Linq;

namespace DatLichSuaXe.DAL
{
    // Một dòng trên lưới phiếu đang xử lý
    public class DongPhieu
    {
        public string MaPhieu { get; set; }
        public string BienSo { get; set; }
        public string KhachHang { get; set; }
        public DateTime ThoiGianTiepNhan { get; set; }
        public string ThoPhuTrach { get; set; }
        public string TrangThai { get; set; }
        public int? SoKmHienTai { get; set; }
    }

    // Một dòng hạng mục của phiếu
    public class DongChiTiet
    {
        public string MaCT { get; set; }
        public string TenHangMuc { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public string LyDoDeXuat { get; set; }
        public string TrangThaiDuyet { get; set; }
    }

    public class SuaChuaDAL
    {
        // Cả năm bước của việc tiếp nhận nằm trong một context và một SaveChanges:
        // tạo phiếu, copy dịch vụ thành hạng mục, cập nhật số km, đổi trạng thái lịch.
        // Trả về mã phiếu, hoặc null nếu lịch hẹn không còn ở trạng thái Đã xác nhận.
        public string LapPhieu(string maLH, string maNVPhuTrach, int soKm, string tinhTrangBanDau)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                LichHen lich = db.LichHen.FirstOrDefault(l => l.MaLH == maLH);
                if (lich == null || lich.TrangThai != "Đã xác nhận") return null;

                // 1. Phiếu sửa chữa
                string maPhieuLonNhat = db.PhieuSuaChua
                                          .OrderByDescending(p => p.MaPhieu)
                                          .Select(p => p.MaPhieu)
                                          .FirstOrDefault();
                string maPhieuMoi = SinhMa.Tao("PSC", maPhieuLonNhat);

                db.PhieuSuaChua.Add(new PhieuSuaChua
                {
                    MaPhieu = maPhieuMoi,
                    MaLH = lich.MaLH,
                    MaNVPhuTrach = maNVPhuTrach,
                    ThoiGianTiepNhan = DateTime.Now,
                    SoKmHienTai = soKm,
                    TinhTrangBanDau = tinhTrangBanDau,
                    TrangThai = "Mới tiếp nhận"
                });

                // 2. Dịch vụ của lịch hẹn thành hạng mục đầu tiên của phiếu.
                //    QĐ02: ghi đơn giá hiện hành xuống bảng, sau này danh mục đổi giá
                //    thì phiếu cũ vẫn giữ giá lúc tiếp nhận.
                HangMuc dichVu = db.HangMuc.FirstOrDefault(h => h.MaHM == lich.MaHM);

                string maCTLonNhat = db.ChiTietPhieu
                                       .OrderByDescending(c => c.MaCT)
                                       .Select(c => c.MaCT)
                                       .FirstOrDefault();

                db.ChiTietPhieu.Add(new ChiTietPhieu
                {
                    MaCT = SinhMa.Tao("CT", maCTLonNhat),
                    MaPhieu = maPhieuMoi,
                    MaHM = lich.MaHM,
                    SoLuong = 1,
                    DonGia = dichVu.DonGia,
                    TrangThaiDuyet = "Không cần duyệt"
                });

                // 3. Số km hiện tại của xe
                XeMay xe = db.XeMay.FirstOrDefault(x => x.MaXe == lich.MaXe);
                if (xe != null) xe.SoKm = soKm;

                // 4. Lịch hẹn đã được tiêu thụ
                lich.TrangThai = "Đã tiếp nhận";

                db.SaveChanges();
                return maPhieuMoi;
            }
        }
        // Phiếu chưa bàn giao. Bàn giao rồi thì rời khỏi màn hình làm việc của thợ.
        public System.Collections.Generic.List<DongPhieu> LayPhieuDangXuLy()
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.PhieuSuaChua
                         .Where(p => p.TrangThai != "Đã bàn giao")
                         .OrderByDescending(p => p.ThoiGianTiepNhan)
                         .Select(p => new DongPhieu
                         {
                             MaPhieu = p.MaPhieu,
                             BienSo = p.LichHen.XeMay.BienSo,
                             KhachHang = p.LichHen.XeMay.KhachHang.HoTen,
                             ThoiGianTiepNhan = p.ThoiGianTiepNhan,
                             ThoPhuTrach = p.NhanVien.HoTen,
                             TrangThai = p.TrangThai,
                             SoKmHienTai = p.SoKmHienTai
                         })
                         .ToList();
            }
        }

        public System.Collections.Generic.List<DongChiTiet> LayHangMuc(string maPhieu)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.ChiTietPhieu
                         .Where(c => c.MaPhieu == maPhieu)
                         .OrderBy(c => c.MaCT)
                         .Select(c => new DongChiTiet
                         {
                             MaCT = c.MaCT,
                             TenHangMuc = c.HangMuc.TenHM,
                             SoLuong = c.SoLuong,
                             DonGia = c.DonGia,
                             LyDoDeXuat = c.LyDoDeXuat,
                             TrangThaiDuyet = c.TrangThaiDuyet
                         })
                         .ToList();
            }
        }

        // Cả dịch vụ lẫn phụ tùng, cho ComboBox thêm phát sinh
        public System.Collections.Generic.List<HangMuc> LayHangMucDangApDung()
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.HangMuc
                         .Where(h => h.TrangThai == "Đang áp dụng")
                         .OrderBy(h => h.Loai).ThenBy(h => h.TenHM)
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

        // QĐ01: còn dòng Chờ duyệt thì chưa được hoàn thành phiếu
        public bool ConHangMucChoDuyet(string maPhieu)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.ChiTietPhieu.Any(c => c.MaPhieu == maPhieu
                                             && c.TrangThaiDuyet == "Chờ duyệt");
            }
        }

        public void CapNhatTrangThaiPhieu(string maPhieu, string trangThaiMoi)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                PhieuSuaChua phieu = db.PhieuSuaChua.FirstOrDefault(p => p.MaPhieu == maPhieu);
                if (phieu == null) return;

                phieu.TrangThai = trangThaiMoi;
                db.SaveChanges();
            }
        }

        // QĐ02: đơn giá chốt tại thời điểm thêm, đọc từ danh mục rồi ghi xuống bảng
        public void ThemChiTiet(string maPhieu, string maHM, int soLuong, string lyDo)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                HangMuc hangMuc = db.HangMuc.FirstOrDefault(h => h.MaHM == maHM);
                if (hangMuc == null) return;

                string maCTLonNhat = db.ChiTietPhieu
                                       .OrderByDescending(c => c.MaCT)
                                       .Select(c => c.MaCT)
                                       .FirstOrDefault();

                db.ChiTietPhieu.Add(new ChiTietPhieu
                {
                    MaCT = SinhMa.Tao("CT", maCTLonNhat),
                    MaPhieu = maPhieu,
                    MaHM = maHM,
                    SoLuong = soLuong,
                    DonGia = hangMuc.DonGia,
                    LyDoDeXuat = lyDo,
                    TrangThaiDuyet = "Chờ duyệt"
                });
                db.SaveChanges();
            }
        }

        public string LayTrangThaiDuyet(string maCT)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.ChiTietPhieu
                         .Where(c => c.MaCT == maCT)
                         .Select(c => c.TrangThaiDuyet)
                         .FirstOrDefault();
            }
        }

        public void CapNhatDuyet(string maCT, string trangThaiMoi)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                ChiTietPhieu ct = db.ChiTietPhieu.FirstOrDefault(c => c.MaCT == maCT);
                if (ct == null) return;

                ct.TrangThaiDuyet = trangThaiMoi;
                db.SaveChanges();
            }
        }
    }
}