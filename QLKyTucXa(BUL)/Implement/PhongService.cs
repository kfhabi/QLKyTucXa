using QLKyTucXa_BUL_.Interface;
using QLKyTucXa_DALE_.DAO.Interface;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Implement
{
    public class PhongService : IPhongService
    {
        private readonly IPhong _repo;

        public PhongService(IPhong repo)
        {
            _repo = repo;
        }

        public IEnumerable<Phong> GetAll() => _repo.GetAll();
        public Phong? GetById(int id) => _repo.GetById(id);
        public bool Add(Phong phong)
        {
            try
            {
                _repo.Add(phong);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Update(Phong phong)
        {
            try
            {
                _repo.Update(phong);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Delete(int id)
        {
            try
            {
                _repo.Delete(id);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public IEnumerable<Phong> GetPhongConTrong() => _repo.GetPhongConTrong();
        public IEnumerable<Phong> SearchByName(string keyword) => _repo.SearchByName(keyword);
        public bool CheckTenPhongExists(string tenPhong) => _repo.CheckTenPhongExists(tenPhong);
    }
}
