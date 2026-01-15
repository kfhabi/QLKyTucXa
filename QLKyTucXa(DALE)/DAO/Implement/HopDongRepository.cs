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
    public class HopDongRepository : CRUD<HopDong>, IHopDong
    {
        public HopDongRepository(QLKyTucXaDBContext context) : base(context)
        {
        }

        // Lấy các hợp đồng đang còn hiệu lực (Ngày kết thúc chưa đến hoặc chưa bị hủy)
        public IEnumerable<HopDong> GetActiveContracts()
        {
            DateTime homNay = DateTime.Now;
            return _context.HopDongs
                           .Where(h => (h.NgayKetThuc == null || h.NgayKetThuc >= homNay) && h.TrangThaiHD == true)
                           .ToList();
        }

        // Xem lịch sử thuê của 1 sinh viên
        public IEnumerable<HopDong> GetBySinhVienId(int sinhVienId)
        {
            return _context.HopDongs
                           .Where(h => h.SinhVienId == sinhVienId)
                           .OrderByDescending(h => h.NgayBatDau) // Hợp đồng mới nhất lên đầu
                           .ToList();
        }

        // Xem danh sách hợp đồng của 1 phòng (để biết ai đang ở)
        public IEnumerable<HopDong> GetByPhongId(int phongId)
        {
            return _context.HopDongs
                          .Where(h => h.PhongId == phongId && (h.NgayKetThuc == null || h.NgayKetThuc >= DateTime.Now))
                          .ToList();
        }

        // Kiểm tra SV này có đang thuê phòng nào không (để chặn đăng ký trùng)
        public bool CheckSinhVienDangThue(int sinhVienId)
        {
            DateTime homNay = DateTime.Now;
            return _context.HopDongs
                           .Any(h => h.SinhVienId == sinhVienId && (h.NgayKetThuc == null || h.NgayKetThuc >= homNay));
        }

        // Tìm các hợp đồng sắp hết hạn trong X ngày tới
        public IEnumerable<HopDong> GetExpiringContracts(int daysWarning)
        {
            DateTime homNay = DateTime.Now;
            DateTime ngayCanhBao = homNay.AddDays(daysWarning);

            return _context.HopDongs
                           .Where(h => h.NgayKetThuc != null && h.NgayKetThuc > homNay && h.NgayKetThuc <= ngayCanhBao)
                           .ToList();
        }
    }
}
