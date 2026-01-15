using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLKyTucXa_DALE_;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_DALE_.Context
{
    public class QLKyTucXaDBContext:DbContext
    {
        string strcon;
        public QLKyTucXaDBContext()
        {
            strcon = ConfigurationManager.ConnectionStrings["QLKTX"].ConnectionString;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseMySQL(strcon);
        
        public DbSet<Phong> Phongs { get; set; }
        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<HopDong> HopDongs { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
    }
}
