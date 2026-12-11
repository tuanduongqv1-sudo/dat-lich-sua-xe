using System;
using System.Linq;

namespace DatLichSuaXe.DAL
{
    // Kết quả của một lần đặt lịch, để BUS biết dựng câu thông báo nào
    public enum TinhTrangDatLich
    {
        ThanhCong,
        BienSoCuaKhachKhac
    }

    // Một dòng trên lưới lịch hẹn chờ tiếp nhận
    public class DongChoTiepNhan
    {
        public string MaLH { get; set; }
        public System.DateTime ThoiGianHen { get; set; }
        public string BienSo { get; set; }
        public string KhachHang { get; set; }
        public string DienThoai { get; set; }
        public string DichVu { get; set; }
        public string GhiChu { get; set; }
    }

    public class LichHenDAL
    {
        // Cả bốn bước tạo khách, tạo xe, cập nhật và tạo lịch hẹn nằm trong MỘT context
        // và MỘT lần SaveChanges, để không bao giờ sinh ra khách mới mà không có lịch hẹn.
        public string DatLich(string hoTen, string soDienThoai, string bienSo,
                              string hangXe, string dongXe, string maHM,
                              DateTime thoiGianHen, string ghiChu,
                              out TinhTrangDatLich tinhTrang)
        {
            tinhTrang = TinhTrangDatLich.ThanhCong;

            using (var db = new DatLichSuaXeEntities())
            {
                // 1. Khách cũ thì dùng lại và cập nhật họ tên, khách mới thì tạo
                KhachHang khach = db.KhachHang.FirstOrDefault(k => k.SoDienThoai == soDienThoai);

                if (khach == null)
                {
                    string maKHLonNhat = db.KhachHang
                                           .OrderByDescending(k => k.MaKH)
                                           .Select(k => k.MaKH)
                                           .FirstOrDefault();

                    khach = new KhachHang
                    {
                        MaKH = SinhMa.Tao("KH", maKHLonNhat),
                        HoTen = hoTen,
                        SoDienThoai = soDienThoai
                    };
                    db.KhachHang.Add(khach);
                }
                else
                {
                    // Ô họ tên đã được điền sẵn, khách sửa nó nghĩa là muốn đổi tên
                    khach.HoTen = hoTen;
                }

                // 2. Ba nhánh của biển số
                XeMay xe = db.XeMay.FirstOrDefault(x => x.BienSo == bienSo);

                if (xe == null)
                {
                    string maXeLonNhat = db.XeMay
                                           .OrderByDescending(x => x.MaXe)
                                           .Select(x => x.MaXe)
                                           .FirstOrDefault();

                    xe = new XeMay
                    {
                        MaXe = SinhMa.Tao("XE", maXeLonNhat),
                        BienSo = bienSo,
                        HangXe = hangXe,
                        DongXe = dongXe,
                        SoKm = 0,
                        MaKH = khach.MaKH
                    };
                    db.XeMay.Add(xe);
                }
                else if (xe.MaKH == khach.MaKH)
                {
                    xe.HangXe = hangXe;
                    xe.DongXe = dongXe;
                }
                else
                {
                    // QĐ04: biển số đã thuộc về khách khác thì dừng, không ghi gì cả
                    tinhTrang = TinhTrangDatLich.BienSoCuaKhachKhac;
                    return null;
                }

                // 3. Lịch hẹn
                string maLHLonNhat = db.LichHen
                                       .OrderByDescending(l => l.MaLH)
                                       .Select(l => l.MaLH)
                                       .FirstOrDefault();
                string maMoi = SinhMa.Tao("LH", maLHLonNhat);

                db.LichHen.Add(new LichHen
                {
                    MaLH = maMoi,
                    MaXe = xe.MaXe,
                    MaHM = maHM,
                    ThoiGianHen = thoiGianHen,
                    GhiChu = ghiChu,
                    TrangThai = "Đã xác nhận"
                });

                db.SaveChanges();
                return maMoi;
            }
        }

        // Lịch còn Đã xác nhận, sắp theo giờ hẹn tăng dần.
        // Hiện cả lịch đã quá giờ, để nhân viên còn đánh dấu Không đến.
        public System.Collections.Generic.List<DongChoTiepNhan> LayChoTiepNhan()
        {
            using (var db = new DatLichSuaXeEntities())
            {
                return db.LichHen
                         .Where(l => l.TrangThai == "Đã xác nhận")
                         .OrderBy(l => l.ThoiGianHen)
                         .Select(l => new DongChoTiepNhan
                         {
                             MaLH = l.MaLH,
                             ThoiGianHen = l.ThoiGianHen,
                             BienSo = l.XeMay.BienSo,
                             KhachHang = l.XeMay.KhachHang.HoTen,
                             DienThoai = l.XeMay.KhachHang.SoDienThoai,
                             DichVu = l.HangMuc.TenHM,
                             GhiChu = l.GhiChu
                         })
                         .ToList();
            }
        }

        // Chỉ đổi được khi lịch đang ở Đã xác nhận. Trả về false nếu không còn hợp lệ.
        public bool DoiTrangThaiLich(string maLH, string trangThaiMoi)
        {
            using (var db = new DatLichSuaXeEntities())
            {
                LichHen lich = db.LichHen.FirstOrDefault(l => l.MaLH == maLH);
                if (lich == null || lich.TrangThai != "Đã xác nhận") return false;

                lich.TrangThai = trangThaiMoi;
                db.SaveChanges();
                return true;
            }
        }
    }
}