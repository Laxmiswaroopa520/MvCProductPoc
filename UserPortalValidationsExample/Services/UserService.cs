//Handles DB Crud(4)
using UserPortalValidationsExample.Data;
using UserPortalValidationsExample.Models;
namespace UserPortalValidationsExample.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _db;

        public UserService(ApplicationDbContext db)
        {
            _db = db;
        }

        public User Login(string usernameOrEmail, string password)
        {
            return _db.Users
                .FirstOrDefault(x =>
                    (x.Username == usernameOrEmail || x.Email == usernameOrEmail)
                    && x.Password == password);
        }

        public List<User> GetAllUsers()
        {
            return _db.Users.ToList();
        }

        public User GetUserById(int id)
        {
            return _db.Users.FirstOrDefault(x => x.Id == id);
        }

        public bool CreateUser(User user)
        {
            _db.Users.Add(user);
            return _db.SaveChanges() > 0;
        }

        public bool UpdateUser(User user)
        {
            _db.Users.Update(user);
            return _db.SaveChanges() > 0;
        }

        public bool DeleteUser(int id)
        {
            var user = _db.Users.FirstOrDefault(x => x.Id == id);
            if (user == null) return false;

            _db.Users.Remove(user);
            return _db.SaveChanges() > 0;
        }
    }
}