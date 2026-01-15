using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKyTucXa_Entity_.Entity
{
    [Table("hoa_don")]
    public class HoaDon
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("phong_id")]
        public int PhongId { get; set; } // FK

        [Column("thang_nam")]
        [Required]
        [StringLength(7)]
        public string ThangNam { get; set; } 

        [Column("tien_phong")]
        public decimal TienPhong { get; set; }

        [Column("chi_so_dien_cu")]
        public int ChiSoDienCu { get; set; }

        [Column("chi_so_dien_moi")]
        public int ChiSoDienMoi { get; set; }

        [Column("tien_dien")]
        public decimal TienDien { get; set; }

        [Column("tien_nuoc")]
        public decimal TienNuoc { get; set; }

        [Column("tong_tien")]
        public decimal TongTien { get; set; }

        [Column("trang_thai")]
        public string TrangThai { get; set; }

        [Column("ngay_thanh_toan")]
        public DateTime? NgayThanhToan { get; set; }

        // Relationship
        [ForeignKey("PhongId")]
        public virtual Phong Phong { get; set; }
    }
}
