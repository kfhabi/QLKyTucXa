using QLKyTucXa_BUL_.Interface;
using QLKyTucXa_DALE_.DAO.Interface;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Implement
{
    public class HopDongService : IHopDongService
    {
        private readonly IHopDong _repo;

        public HopDongService(IHopDong repo)
        {
            _repo = repo;
        }

        public IEnumerable<HopDong> GetAll() => _repo.GetAll();
        public HopDong? GetById(int id) => _repo.GetById(id);
        public bool Add(HopDong hd)
        {
            try
            {
                _repo.Add(hd);
                return true;
            }
            catch { return false; }
        }
        public bool Update(HopDong hd)
        {
            try
            {
                _repo.Update(hd);
                return true;
            }
            catch { return false; }
        }
        public bool Delete(int id)
        {
            try { _repo.Delete(id); return true; } catch { return false; }
        }

        public IEnumerable<HopDong> GetBySinhVienId(int sinhVienId) => _repo.GetBySinhVienId(sinhVienId);
        public IEnumerable<HopDong> GetByPhongId(int phongId) => _repo.GetByPhongId(phongId);
        public bool CheckSinhVienDangThue(int sinhVienId) => _repo.CheckSinhVienDangThue(sinhVienId);
        public IEnumerable<HopDong> GetActiveContracts() => _repo.GetActiveContracts();
        public IEnumerable<HopDong> GetExpiringContracts(int daysWarning) => _repo.GetExpiringContracts(daysWarning);
    }
}
