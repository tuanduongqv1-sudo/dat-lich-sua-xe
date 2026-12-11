namespace DatLichSuaXe.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ChiTietPhieu")]
    public partial class ChiTietPhieu
    {
        [Key]
        [StringLength(10)]
        public string MaCT { get; set; }

        [Required]
        [StringLength(10)]
        public string MaPhieu { get; set; }

        [Required]
        [StringLength(10)]
        public string MaHM { get; set; }

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }

        [StringLength(255)]
        public string LyDoDeXuat { get; set; }

        [Required]
        [StringLength(20)]
        public string TrangThaiDuyet { get; set; }

        public virtual HangMuc HangMuc { get; set; }

        public virtual PhieuSuaChua PhieuSuaChua { get; set; }
    }
}
