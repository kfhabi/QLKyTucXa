using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLKyTucXa_Entity_.Entity
{
    [Table("phong")]
    public class Phong
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("ten_phong")]
        [Required]
        [StringLength(50)]
        public string TenPhong { get; set; }

        [Column("loai_phong")]
        public string LoaiPhong { get; set; }

        [Column("gia_phong")]
        public decimal Gia { get; set; }

        [Column("suc_chua")]
        public int SucChua { get; set; }

        [Column("so_luong_dang_o")]
        public int SoLuongO { get; set; }

        [Column("trang_thai")]
        public string TrangThaiPhong { get; set; }

        // Mot phong co nhieu hop dong thue
        public virtual ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();
        
    }
}
