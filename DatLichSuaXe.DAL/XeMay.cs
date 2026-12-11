namespace DatLichSuaXe.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("XeMay")]
    public partial class XeMay
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public XeMay()
        {
            LichHen = new HashSet<LichHen>();
        }

        [Key]
        [StringLength(10)]
        public string MaXe { get; set; }

        [Required]
        [StringLength(15)]
        public string BienSo { get; set; }

        [StringLength(50)]
        public string HangXe { get; set; }

        [StringLength(50)]
        public string DongXe { get; set; }

        public int SoKm { get; set; }

        [Required]
        [StringLength(10)]
        public string MaKH { get; set; }

        public virtual KhachHang KhachHang { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<LichHen> LichHen { get; set; }
    }
}
