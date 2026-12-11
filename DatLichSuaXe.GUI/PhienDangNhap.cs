namespace DatLichSuaXe.GUI
{
    public static class PhienDangNhap
    {
        public static string MaNV { get; set; }
        public static string HoTen { get; set; }
        public static bool LaQuanLy { get; set; }

        public static void Xoa()
        {
            MaNV = null;
            HoTen = null;
            LaQuanLy = false;
        }
    }
}