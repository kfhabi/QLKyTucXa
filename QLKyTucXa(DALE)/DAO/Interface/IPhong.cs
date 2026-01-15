using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_DALE_.DAO.Interface
{
    public interface IPhong : ICRUD<Phong>
    {
        IEnumerable<Phong> GetPhongConTrong();
        IEnumerable<Phong> SearchByName(string keyword);
        bool CheckTenPhongExists(string tenPhong);
    }
}
