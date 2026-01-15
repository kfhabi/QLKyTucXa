using System.Collections.Generic;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Interface
{
    public interface IHopDongService
    {
        IEnumerable<HopDong> GetAll();
        HopDong? GetById(int id);
        bool Add(HopDong hd);
        bool Update(HopDong hd);
        bool Delete(int id);
        IEnumerable<HopDong> GetBySinhVienId(int sinhVienId);
        IEnumerable<HopDong> GetByPhongId(int phongId);
        bool CheckSinhVienDangThue(int sinhVienId);
        IEnumerable<HopDong> GetActiveContracts();
        IEnumerable<HopDong> GetExpiringContracts(int daysWarning);
    }
}
