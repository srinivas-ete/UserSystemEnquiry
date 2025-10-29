using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Model
{
    public class UserDetailDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocaldb;database=UserEnquiry;Trusted_Connection=true;TrustServerCertificate=true;");
        }
        public DbSet<UserDetail> Users { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
    }
}
