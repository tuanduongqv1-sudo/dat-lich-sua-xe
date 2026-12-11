namespace DatLichSuaXe.DAL
{
    public static class SinhMa
    {
        // maLonNhat là mã lớn nhất hiện có trong bảng, lấy bằng OrderByDescending.
        // Chưa có dòng nào thì trả về số 1.
        public static string Tao(string tienTo, string maLonNhat)
        {
            if (string.IsNullOrEmpty(maLonNhat))
                return tienTo + "0001";

            int so = int.Parse(maLonNhat.Substring(tienTo.Length));
            return tienTo + (so + 1).ToString("D4");
        }
    }
}