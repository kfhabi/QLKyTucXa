using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace QLKyTucXa_Entity_.Entity
{
    [Table("sinh_vien")]
    public class SinhVien
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("ma_sinh_vien")]
        [Required]
        [StringLength(20)]
        public string MaSinhVien { get; set; }

        [Column("ho_ten")]
        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        [Column("ngay_sinh")]
        public DateTime NgaySinh { get; set; }

        [Column("gioi_tinh")]
        public string GioiTinh { get; set; }

        [Column("so_dien_thoai")]
        [StringLength(15)]
        public string SoDienThoai { get; set; }

        [Column("que_quan")]
        public string QueQuan { get; set; }

        [Column("lop")]
        public string Lop { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relationship
        public virtual ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();
        public virtual ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();
    }
}
