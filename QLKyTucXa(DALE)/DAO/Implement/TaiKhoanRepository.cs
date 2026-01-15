using Microsoft.EntityFrameworkCore;
using QLKyTucXa_DALE_.Context;
using QLKyTucXa_DALE_.DAO.Interface;
using QLKyTucXa_Entity_.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKyTucXa_DALE_.DAO.Implement
{
    public class TaiKhoanRepository : CRUD<TaiKhoan>, ITaiKhoan
    {
        public TaiKhoanRepository(QLKyTucXaDBContext context) : base(context)
        {
        }

        public TaiKhoan GetByUsername(string username)
        {
            return _context.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == username);
        }

        public bool CheckUsernameExists(string username)
        {
            return _context.TaiKhoans.Any(t => t.TenDangNhap == username);
        }
    }
}
