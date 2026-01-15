using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_DALE_.DAO.Interface
{
    public interface ISinhVien : ICRUD<SinhVien>
    {
        SinhVien GetByMaSV(string MaSV);
        IEnumerable<SinhVien> Search(string keyword);
        bool CheckMaSVExists(string maSinhVien);
        bool DeleteByMSSV(string mssv);

    }
}
