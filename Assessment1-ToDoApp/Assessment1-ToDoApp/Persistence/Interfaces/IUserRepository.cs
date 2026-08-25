using Assessment1_ToDoApp.Models;

namespace Assessment1_ToDoApp.Persistence.Interfaces
{
    public interface IUserRepository
    {
        void AddUser(User user);
        User? GetUserByEmail(string email);
    }
}
