using System.Collections.Generic;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Interface
{
    public interface ITaiKhoanService
    {
        IEnumerable<TaiKhoan> GetAll();
        TaiKhoan? GetById(int id);
        bool Add(TaiKhoan tk);
        bool Update(TaiKhoan tk);
        bool Delete(int id);
        TaiKhoan? GetByUsername(string username);
        bool CheckUsernameExists(string username);
    }
}
