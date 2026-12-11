namespace DatLichSuaXe.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HangMuc")]
    public partial class HangMuc
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HangMuc()
        {
            ChiTietPhieu = new HashSet<ChiTietPhieu>();
            LichHen = new HashSet<LichHen>();
        }

        [Key]
        [StringLength(10)]
        public string MaHM { get; set; }

        [Required]
        [StringLength(100)]
        public string TenHM { get; set; }

        [Required]
        [StringLength(20)]
        public string Loai { get; set; }

        [StringLength(20)]
        public string DonViTinh { get; set; }

        public decimal DonGia { get; set; }

        [Required]
        [StringLength(20)]
        public string TrangThai { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietPhieu> ChiTietPhieu { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<LichHen> LichHen { get; set; }
    }
}
