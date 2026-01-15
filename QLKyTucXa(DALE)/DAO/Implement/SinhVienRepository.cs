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
    public class SinhVienRepository : CRUD<SinhVien>, ISinhVien
    {
        public SinhVienRepository(QLKyTucXaDBContext context) : base(context)
        {
        }

        public SinhVien GetByMaSV(string maSinhVien)
        {
            return _context.SinhViens.FirstOrDefault(s => s.MaSinhVien == maSinhVien);
        }

        public IEnumerable<SinhVien> Search(string keyword)
        {
            // Tìm theo tên hoặc theo lớp hoặc theo quê
            return _context.SinhViens
                           .Where(s => s.HoTen.Contains(keyword) ||
                                       s.Lop.Contains(keyword) ||
                                       s.QueQuan.Contains(keyword))
                           .ToList();
        }

        public bool CheckMaSVExists(string maSinhVien)
        {
            return _context.SinhViens.Any(s => s.MaSinhVien == maSinhVien);
        }

        // --- Hàm bạn yêu cầu đây ---
        public bool DeleteByMSSV(string mssv)
        {
            try
            {
                var sv = _context.SinhViens.FirstOrDefault(s => s.MaSinhVien == mssv);
                if (sv != null)
                {
                    _context.SinhViens.Remove(sv);
                    _context.SaveChanges();
                    return true;
                }
                else
                {
                    return false; // Không tìm thấy
                }
            }
            catch (DbUpdateException)
            {
                // TODO: log
                throw;
            }
            catch (Exception)
            {
                // TODO: log
                throw;
            }
        }
    }
}
