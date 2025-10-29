using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Model
{
    public class Repository : IRepository
    {
        private readonly UserDetailDbContext _db;
        public Repository(UserDetailDbContext db)
        {
            this._db = db;
        }
        //1. AddUser
        public bool AddUserDetail(UserDetail user)
        {
            
                _db.Users.Add(user);
                return _db.SaveChanges() > 0;
            
            
        }
        //2. Edit user
        public bool EditUserDetail(UserDetail user)
        {
            try
            {
                var exist = _db.Users.Find(user.Id);
                if (exist == null) return false;

                exist.FirstName = user.FirstName;
                exist.LastName = user.LastName;
                exist.EmailId = user.EmailId;
                exist.Phone = user.Phone;
                exist.Max_Budget = user.Max_Budget;
                exist.Location = user.Location;
                exist.Property_type = user.Property_type;

                return _db.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating the user", ex);
            }
        }
        //3.Get user by id
        public UserDetail GetUser(int id)
        {
                var user = _db.Users.Find(id);
                if (user == null) return null;
                return user;
        }
        //4. Get Userlist
        public List<UserDetail> GetUserList()
        {
            return _db.Users.ToList();
        }
        //5. Admin user validate
        public AdminUser ValidateAdminUser(string email,string password)
        {
            var admin = _db.AdminUsers.FirstOrDefault(a => a.EmailId == email && a.Password == password);
            if (admin != null) return admin;
            return null;
        }
    }
}
