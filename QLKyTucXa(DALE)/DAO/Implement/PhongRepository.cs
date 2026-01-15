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
    public class PhongRepository : CRUD<Phong>, IPhong
    {
        
            public PhongRepository(QLKyTucXaDBContext context) : base(context)
            {
            }

            public IEnumerable<Phong> GetPhongConTrong()
            {
                // Logic: Số người đang ở < Sức chứa
                return _context.Phongs.Where(p => p.SoLuongO < p.SucChua).ToList();
            }

            public IEnumerable<Phong> SearchByName(string keyword)
            {
                return _context.Phongs
                               .Where(p => p.TenPhong.Contains(keyword))
                               .ToList();
            }

            public bool CheckTenPhongExists(string tenPhong)
            {
                return _context.Phongs.Any(p => p.TenPhong == tenPhong);
            }
    }
}

