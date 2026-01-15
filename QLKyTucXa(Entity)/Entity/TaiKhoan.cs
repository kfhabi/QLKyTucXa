using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKyTucXa_Entity_.Entity
{
    [Table("tai_khoan")]
    public class TaiKhoan
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("ten_dang_nhap")]
        [Required]
        [StringLength(50)]
        public string TenDangNhap { get; set; }

        [Column("mat_khau")]
        [Required]
        public string MatKhau { get; set; }

        [Column("phan_quyen")]
        public string PhanQuyen { get; set; } 

        [Column("sinh_vien_id")]
        public int? SinhVienId { get; set; } // Cho phep NULL

        [Column("trang_thai")]
        public string TrangThai { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relationship
        [ForeignKey("SinhVienId")]
        public virtual SinhVien SinhVien { get; set; }
    }
}
