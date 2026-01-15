using System.Collections.Generic;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Interface
{
    public interface IHoaDonService
    {
        IEnumerable<HoaDon> GetAll();
        HoaDon? GetById(int id);
        bool Add(HoaDon hd);
        bool Update(HoaDon hd);
        bool Delete(int id);
        IEnumerable<HoaDon> GetHoaDonChuaThanhToan();
        IEnumerable<HoaDon> GetByThangNam(string thangNam);
        IEnumerable<HoaDon> GetByPhongId(int phongId);
    }
}
