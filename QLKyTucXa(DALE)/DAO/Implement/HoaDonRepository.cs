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
    public class HoaDonRepository : CRUD<HoaDon>, IHoaDon
    {
        public HoaDonRepository(QLKyTucXaDBContext context) : base(context)
        {
        }

        public IEnumerable<HoaDon> GetHoaDonChuaThanhToan()
        {
            // Giả sử trạng thái lưu là string, hoặc bạn có thể dùng Enum
            return _context.HoaDons.Where(h => h.TrangThai == "Chưa thanh toán").ToList();
        }

        public IEnumerable<HoaDon> GetByThangNam(string thangNam)
        {
            return _context.HoaDons.Where(h => h.ThangNam == thangNam).ToList();
        }

        public IEnumerable<HoaDon> GetByPhongId(int phongId)
        {
            return _context.HoaDons.Where(h => h.PhongId == phongId).ToList();
        }
    }
}
