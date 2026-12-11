namespace DatLichSuaXe.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HoaDon")]
    public partial class HoaDon
    {
        [Key]
        [StringLength(10)]
        public string MaHD { get; set; }

        [Required]
        [StringLength(10)]
        public string MaPhieu { get; set; }

        [Required]
        [StringLength(10)]
        public string MaNVLap { get; set; }

        public DateTime NgayLap { get; set; }

        public decimal TongTien { get; set; }

        [Required]
        [StringLength(20)]
        public string PhuongThucTT { get; set; }

        public virtual NhanVien NhanVien { get; set; }

        public virtual PhieuSuaChua PhieuSuaChua { get; set; }
    }
}
