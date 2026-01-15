using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace QLKyTucXa_Entity_.Entity
{
    [Table("hop_dong")]
    public class HopDong
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("sinh_vien_id")]
        public int SinhVienId { get; set; } // FK

        [Column("phong_id")]
        public int PhongId { get; set; } // FK

        [Column("ngay_bat_dau")]
        public DateTime NgayBatDau { get; set; }

        [Column("ngay_ket_thuc")]
        public DateTime? NgayKetThuc { get; set; } // Cho phep NULL

        [Column("tien_coc")]
        public decimal TienCoc { get; set; }

        [Column("trang_thai")]
        public bool TrangThaiHD { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relationship
        [ForeignKey("SinhVienId")]
        public virtual SinhVien SinhVien { get; set; }

        [ForeignKey("PhongId")]
        public virtual Phong Phong { get; set; }
    }
}
