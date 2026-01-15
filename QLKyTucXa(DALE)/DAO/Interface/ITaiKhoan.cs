using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLKyTucXa_Entity_.Entity;

namespace QLKyTucXa_DALE_.DAO.Interface
{
    public interface ITaiKhoan : ICRUD<TaiKhoan>
    {
        TaiKhoan GetByUsername(string username);
        bool CheckUsernameExists(string username);
        
    }
}
