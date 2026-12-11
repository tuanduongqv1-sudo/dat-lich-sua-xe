namespace DatLichSuaXe.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LichHen")]
    public partial class LichHen
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public LichHen()
        {
            PhieuSuaChua = new HashSet<PhieuSuaChua>();
        }

        [Key]
        [StringLength(10)]
        public string MaLH { get; set; }

        [Required]
        [StringLength(10)]
        public string MaXe { get; set; }

        [Required]
        [StringLength(10)]
        public string MaHM { get; set; }

        public DateTime ThoiGianHen { get; set; }

        [StringLength(255)]
        public string GhiChu { get; set; }

        [Required]
        [StringLength(20)]
        public string TrangThai { get; set; }

        public virtual HangMuc HangMuc { get; set; }

        public virtual XeMay XeMay { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PhieuSuaChua> PhieuSuaChua { get; set; }
    }
}
