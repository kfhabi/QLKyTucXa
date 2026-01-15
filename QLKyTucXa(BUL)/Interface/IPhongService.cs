using System.Collections.Generic;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Interface
{
    public interface IPhongService
    {
        IEnumerable<Phong> GetAll();
        Phong? GetById(int id);
        bool Add(Phong phong);
        bool Update(Phong phong);
        bool Delete(int id);
        IEnumerable<Phong> GetPhongConTrong();
        IEnumerable<Phong> SearchByName(string keyword);
        bool CheckTenPhongExists(string tenPhong);
    }
}
