using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_DALE_.DAO.Interface
{
    public interface IHoaDon : ICRUD<HoaDon>
    {
        IEnumerable<HoaDon> GetHoaDonChuaThanhToan();
        IEnumerable<HoaDon> GetByThangNam(string thangNam);
        IEnumerable<HoaDon> GetByPhongId(int phongId);
    }
}
