using Assessment1_ToDoApp.Models;
using Assessment1_ToDoApp.Persistence.Interfaces;

namespace Assessment1_ToDoApp.Service
{
    public class AuthenticationService
    {
        private readonly IUserRepository _userRepo;
        public AuthenticationService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public string Message { get; private set; } = string.Empty;
        public bool TryRegisterUser(string name, string email, string password)
        {
            if (this.EmailExists(email))
            {
                this.Message = "User already exists";
                return false;
            }
            if(!BusinessLogics.IsValidEmail(email))
            {
                this.Message = "Enter a valid email";
                return false;
            }
            User user = new User() { UserId =  Guid.NewGuid(), EmployeeId = Guid.NewGuid(), UserName = name, Email = email, Password = password };
            _userRepo.AddUser(user);
            return true;
        }

        public bool TryLoginUser(string email, string password)
        {
            if (!this.EmailExists(email))
            {
                this.Message = "User not found.";
                return false;
            }

            User? user = _userRepo.GetUserByEmail(email);
            if (user == null || user.Password != password)
            {
                this.Message = "Invalid password";
                return false;
            }
            return true;
        }

        public User? GetUserByEmail(string email)
        {
            return this._userRepo.GetUserByEmail(email);
        }

        private bool EmailExists(string email) => _userRepo.GetUserByEmail(email) != null;
    }
}
