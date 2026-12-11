using System.Collections.Generic;
using DatLichSuaXe.DAL;

namespace DatLichSuaXe.BUS
{
    public class SuaChuaBUS
    {
        private SuaChuaDAL suaChuaDAL = new SuaChuaDAL();
        private NhanVienDAL nhanVienDAL = new NhanVienDAL();

        // Danh sách thợ cho ComboBox
        public List<NhanVien> LayNhanVien()
        {
            return nhanVienDAL.LayTatCa();
        }

        public KetQua LapPhieu(string maLH, string maNVPhuTrach, int soKm, string tinhTrangBanDau)
        {
            if (string.IsNullOrEmpty(maLH))
                return KetQua.Loi("Hãy chọn một lịch hẹn trên danh sách trước.");

            if (string.IsNullOrEmpty(maNVPhuTrach))
                return KetQua.Loi("Vui lòng chọn thợ phụ trách.");

            if (soKm < 0)
                return KetQua.Loi("Số km không được là số âm.");

            string maPhieu = suaChuaDAL.LapPhieu(maLH, maNVPhuTrach, soKm, LamSach(tinhTrangBanDau));

            if (maPhieu == null)
                return KetQua.Loi("Lịch hẹn này không còn ở trạng thái Đã xác nhận.");

            return KetQua.Ok("Đã tiếp nhận xe. Mã phiếu sửa chữa: " + maPhieu + ".", maPhieu);
        }

        public System.Collections.Generic.List<DongPhieu> LayPhieuDangXuLy()
        {
            return suaChuaDAL.LayPhieuDangXuLy();
        }

        public System.Collections.Generic.List<DongChiTiet> LayHangMuc(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
                return new System.Collections.Generic.List<DongChiTiet>();

            return suaChuaDAL.LayHangMuc(maPhieu);
        }

        public List<HangMuc> LayHangMucDangApDung()
        {
            return suaChuaDAL.LayHangMucDangApDung();
        }

        // Máy trạng thái của phiếu đi thẳng một đường, chỉ cần biết bước kế tiếp
        public static string BuocKeTiep(string hienTai)
        {
            switch (hienTai)
            {
                case "Mới tiếp nhận": return "Đang sửa chữa";
                case "Đang sửa chữa": return "Hoàn thành";
                default: return null;   // Hoàn thành thì chờ lập hóa đơn
            }
        }

        public KetQua ChuyenBuoc(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
                return KetQua.Loi("Hãy chọn một phiếu trên danh sách trước.");

            string hienTai = suaChuaDAL.LayTrangThaiPhieu(maPhieu);
            if (hienTai == null)
                return KetQua.Loi("Không tìm thấy phiếu này.");

            string buocMoi = BuocKeTiep(hienTai);
            if (buocMoi == null)
                return KetQua.Loi("Phiếu đã Hoàn thành, bước tiếp theo là lập hóa đơn.");

            // QĐ01: còn hạng mục Chờ duyệt thì chưa được hoàn thành phiếu,
            // nếu không dòng đó sẽ bị tính tiền dù khách chưa đồng ý
            if (buocMoi == "Hoàn thành" && suaChuaDAL.ConHangMucChoDuyet(maPhieu))
                return KetQua.Loi("Phiếu còn hạng mục đang Chờ duyệt.\n\n"
                                + "Hãy gọi khách rồi bấm Khách đồng ý hoặc Khách từ chối "
                                + "cho từng dòng trước khi hoàn thành phiếu.");

            suaChuaDAL.CapNhatTrangThaiPhieu(maPhieu, buocMoi);
            return KetQua.Ok("Phiếu đã chuyển sang: " + buocMoi + ".");
        }

        public KetQua ThemPhatSinh(string maPhieu, string maHM, int soLuong, string lyDo)
        {
            if (string.IsNullOrEmpty(maPhieu))
                return KetQua.Loi("Hãy chọn một phiếu trên danh sách trước.");

            if (string.IsNullOrEmpty(maHM))
                return KetQua.Loi("Vui lòng chọn hạng mục cần thêm.");

            if (soLuong <= 0)
                return KetQua.Loi("Số lượng phải lớn hơn 0.");

            string hienTai = suaChuaDAL.LayTrangThaiPhieu(maPhieu);
            if (hienTai == null)
                return KetQua.Loi("Không tìm thấy phiếu này.");

            // Phiếu đã Hoàn thành mà thêm được thì sinh ra một dòng Chờ duyệt
            // nằm trên phiếu Hoàn thành, và nó sẽ bị tính tiền — đúng cái QĐ01 cấm
            if (hienTai != "Mới tiếp nhận" && hienTai != "Đang sửa chữa")
                return KetQua.Loi("Chỉ thêm được hạng mục khi phiếu đang ở "
                                + "Mới tiếp nhận hoặc Đang sửa chữa.");

            suaChuaDAL.ThemChiTiet(maPhieu, maHM, soLuong, LamSach(lyDo));
            return KetQua.Ok("Đã thêm hạng mục phát sinh, đang chờ khách duyệt.");
        }

        public KetQua GhiNhanDuyet(string maCT, bool dongY)
        {
            if (string.IsNullOrEmpty(maCT))
                return KetQua.Loi("Hãy chọn một hạng mục trên danh sách trước.");

            string hienTai = suaChuaDAL.LayTrangThaiDuyet(maCT);
            if (hienTai == null)
                return KetQua.Loi("Không tìm thấy hạng mục này.");

            if (hienTai != "Chờ duyệt")
                return KetQua.Loi("Chỉ ghi nhận duyệt cho hạng mục đang Chờ duyệt.");

            string trangThaiMoi = dongY ? "Đồng ý" : "Từ chối";
            suaChuaDAL.CapNhatDuyet(maCT, trangThaiMoi);

            return KetQua.Ok("Đã ghi nhận: khách " + (dongY ? "đồng ý" : "từ chối") + ".");
        }

        private string LamSach(string chuoi)
        {
            return string.IsNullOrWhiteSpace(chuoi) ? null : chuoi.Trim();
        }
    }
}
