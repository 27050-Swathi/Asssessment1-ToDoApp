using Assessment1_ToDoApp.Models;
using Assessment1_ToDoApp.Persistence.FileManager;
using Assessment1_ToDoApp.Persistence.Interfaces;

namespace Assessment1_ToDoApp.Persistence
{
    public class UserRepository :IUserRepository
    {
        private readonly List<User> _userInfos;
        public JSONFileManager<User> _userManager;

        public UserRepository(JSONFileManager<User> userManager)
        {
            _userManager = userManager;
            _userInfos = this._userManager.LoadData().ToList();
        }

        public void AddUser(User user)
        {
            _userInfos.Add(user);
            _userManager.SaveData(_userInfos);
        }

        public User? GetUserByEmail(string email)
        {
            return _userManager.LoadData().FirstOrDefault(e => e.Email == email);
        }

    }
}
