using System.Linq;
using UserPortalValdiationsDBContext.Data;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Models;

namespace UserPortalValdiationsDBContext.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _db;

        public AccountService(ApplicationDbContext db)
        {
            _db = db;
        }

        public bool IsEmailExists(string email)
        {
            return _db.Users.Any(u => u.Email == email);
        }

        public bool IsUsernameExists(string username)
        {
            return _db.Users.Any(u => u.Username == username);
        }

        public void RegisterUser(User user)
        {
            _db.Users.Add(user);
            _db.SaveChanges();
        }

        public User Login(string username, string password)
        {
            return _db.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
        }
    }
}
