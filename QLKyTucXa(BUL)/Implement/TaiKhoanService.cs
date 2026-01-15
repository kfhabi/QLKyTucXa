using QLKyTucXa_BUL_.Interface;
using QLKyTucXa_DALE_.DAO.Interface;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Implement
{
    public class TaiKhoanService : ITaiKhoanService
    {
        private readonly ITaiKhoan _repo;

        public TaiKhoanService(ITaiKhoan repo)
        {
            _repo = repo;
        }

        public IEnumerable<TaiKhoan> GetAll() => _repo.GetAll();
        public TaiKhoan? GetById(int id) => _repo.GetById(id);
        public bool Add(TaiKhoan tk)
        {
            try { _repo.Add(tk); return true; } catch { return false; }
        }
        public bool Update(TaiKhoan tk)
        {
            try { _repo.Update(tk); return true; } catch { return false; }
        }
        public bool Delete(int id)
        {
            try { _repo.Delete(id); return true; } catch { return false; }
        }
        public TaiKhoan? GetByUsername(string username) => _repo.GetByUsername(username);
        public bool CheckUsernameExists(string username) => _repo.CheckUsernameExists(username);
    }
}
