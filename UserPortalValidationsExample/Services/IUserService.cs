using UserPortalValidationsExample.Models;

namespace UserPortalValidationsExample.Services
{
    public interface IUserService
    {
        User Login(string usernameOrEmail, string password);
        List<User> GetAllUsers();
        User GetUserById(int id);
        bool UpdateUser(User user);
        bool DeleteUser(int id);
        bool CreateUser(User user);
    }
}
