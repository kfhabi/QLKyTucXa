using QLKyTucXa_BUL_.Interface;
using QLKyTucXa_DALE_.DAO.Interface;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Implement
{
    public class SinhVienService : ISinhVienService
    {
        private readonly ISinhVien _repo;

        public SinhVienService(ISinhVien repo)
        {
            _repo = repo;
        }

        public IEnumerable<SinhVien> GetAll() => _repo.GetAll();
        public SinhVien? GetById(int id) => _repo.GetById(id);
        public bool Add(SinhVien sv)
        {
            try
            {
                _repo.Add(sv);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Update(SinhVien sv)
        {
            try
            {
                _repo.Update(sv);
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
        public bool DeleteByMSSV(string mssv)
        {
            try
            {
                return _repo.DeleteByMSSV(mssv);
            }
            catch
            {
                return false;
            }
        }
        public SinhVien? GetByMaSV(string maSinhVien) => _repo.GetByMaSV(maSinhVien);
        public IEnumerable<SinhVien> Search(string keyword) => _repo.Search(keyword);
        public bool CheckMaSVExists(string maSinhVien) => _repo.CheckMaSVExists(maSinhVien);
    }
}
