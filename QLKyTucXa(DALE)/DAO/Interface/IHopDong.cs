using QLKyTucXa_Entity_.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKyTucXa_DALE_.DAO.Interface
{
    public interface IHopDong : ICRUD<HopDong>
    {
        IEnumerable<HopDong> GetBySinhVienId(int sinhVienId);
        IEnumerable<HopDong> GetByPhongId(int phongId);
        bool CheckSinhVienDangThue(int sinhVienId);
        IEnumerable<HopDong> GetActiveContracts();
        IEnumerable<HopDong> GetExpiringContracts(int daysWarning);
    }
}
