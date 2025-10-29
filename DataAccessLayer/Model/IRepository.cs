using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Model
{
    public interface IRepository
    {
        bool AddUserDetail (UserDetail userDetail);
        bool EditUserDetail (UserDetail userDetail);
        UserDetail GetUser(int id);
        List<UserDetail> GetUserList();
        AdminUser ValidateAdminUser(string email,string password);
    }
}
