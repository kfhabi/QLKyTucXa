using System.Collections.Generic;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_BUL_.Interface
{
    public interface ISinhVienService
    {
        IEnumerable<SinhVien> GetAll();
        SinhVien? GetById(int id);
        bool Add(SinhVien sv);
        bool Update(SinhVien sv);
        bool Delete(int id);
        bool DeleteByMSSV(string mssv);
        SinhVien? GetByMaSV(string maSinhVien);
        IEnumerable<SinhVien> Search(string keyword);
        bool CheckMaSVExists(string maSinhVien);
    }
}
