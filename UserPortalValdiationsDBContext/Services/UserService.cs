//handles user crud operations
using System.Collections.Generic;
using System.Linq;
using UserPortalValdiationsDBContext.Data;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Models;

namespace UserPortalValdiationsDBContext.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _db;

        public UserService(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<User> GetAllUsers() => _db.Users.ToList();

        public User GetUserById(int id) => _db.Users.Find(id);

        public void UpdateUser(User user)
        {
            var existing = _db.Users.Find(user.Id);
            if (existing != null)
            {
                existing.Username = user.Username;
                existing.Email = user.Email;
                existing.Age = user.Age;
                existing.Phone = user.Phone;
                existing.Password = user.Password;
                _db.Users.Update(existing);
                _db.SaveChanges();
            }
        }

        public void DeleteUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user != null)
            {
                _db.Users.Remove(user);
                _db.SaveChanges();
            }
        }
    }
}