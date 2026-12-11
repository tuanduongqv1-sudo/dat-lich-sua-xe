namespace DatLichSuaXe.BUS
{
    public class KetQua
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; }
        public object DuLieu { get; set; }   // dữ liệu trả kèm, ví dụ mã lịch hẹn vừa tạo

        public static KetQua Loi(string thongBao)
        {
            return new KetQua { ThanhCong = false, ThongBao = thongBao };
        }

        public static KetQua Ok(string thongBao, object duLieu = null)
        {
            return new KetQua { ThanhCong = true, ThongBao = thongBao, DuLieu = duLieu };
        }
    }
}