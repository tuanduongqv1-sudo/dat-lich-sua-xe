namespace DatLichSuaXe.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PhieuSuaChua")]
    public partial class PhieuSuaChua
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PhieuSuaChua()
        {
            ChiTietPhieu = new HashSet<ChiTietPhieu>();
            HoaDon = new HashSet<HoaDon>();
        }

        [Key]
        [StringLength(10)]
        public string MaPhieu { get; set; }

        [Required]
        [StringLength(10)]
        public string MaLH { get; set; }

        [Required]
        [StringLength(10)]
        public string MaNVPhuTrach { get; set; }

        public DateTime ThoiGianTiepNhan { get; set; }

        public int? SoKmHienTai { get; set; }

        [StringLength(500)]
        public string TinhTrangBanDau { get; set; }

        [StringLength(500)]
        public string GhiChuKyThuat { get; set; }

        [Required]
        [StringLength(20)]
        public string TrangThai { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietPhieu> ChiTietPhieu { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<HoaDon> HoaDon { get; set; }

        public virtual LichHen LichHen { get; set; }

        public virtual NhanVien NhanVien { get; set; }
    }
}
