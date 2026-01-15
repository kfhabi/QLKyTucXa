using QLKyTucXa_BUL_.Interface;
using QLKyTucXa_DALE_.DAO.Interface;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Implement
{
    public class HoaDonService : IHoaDonService
    {
        private readonly IHoaDon _repo;

        public HoaDonService(IHoaDon repo)
        {
            _repo = repo;
        }

        public IEnumerable<HoaDon> GetAll() => _repo.GetAll();
        public HoaDon? GetById(int id) => _repo.GetById(id);
        public bool Add(HoaDon hd) { try { _repo.Add(hd); return true; } catch { return false; } }
        public bool Update(HoaDon hd) { try { _repo.Update(hd); return true; } catch { return false; } }
        public bool Delete(int id) { try { _repo.Delete(id); return true; } catch { return false; } }
        public IEnumerable<HoaDon> GetHoaDonChuaThanhToan() => _repo.GetHoaDonChuaThanhToan();
        public IEnumerable<HoaDon> GetByThangNam(string thangNam) => _repo.GetByThangNam(thangNam);
        public IEnumerable<HoaDon> GetByPhongId(int phongId) => _repo.GetByPhongId(phongId);
    }
}
