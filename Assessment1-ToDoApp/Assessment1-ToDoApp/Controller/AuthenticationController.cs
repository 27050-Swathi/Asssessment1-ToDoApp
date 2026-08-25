using Assessment1_ToDoApp.Service;
using Assessment1_ToDoApp.View;
using Assessment1_ToDoApp.Models.Enums;
namespace Assessment1_ToDoApp.Controller
{
    public class AuthenticationController
    {
        private readonly AuthenticationService _authService;
        private readonly ConsoleView _consoleView;

        public AuthenticationController(AuthenticationService authService, ConsoleView consoleView)
        {
            _authService = authService;
            _consoleView = consoleView;
        }

        public void StartEntryOperation()
        {
            bool isRunning = true;
            while (isRunning)
            {
                AuthenticationOptions option = this._consoleView.DisplayLoginMenu();

                switch (option)
                {
                    case AuthenticationOptions.Register:
                        this.HandleRegistration();
                        break;
                    case AuthenticationOptions.Login:
                        this.HandleLogin();
                        break;
                }
                this._consoleView.CleanConsole();
            }
        }

        private void HandleRegistration()
        {
            string userName = _consoleView.GetStringInput("Enter user name: ");
            string email = _consoleView.GetStringInput("Enter email: ");
            string password = _consoleView.GetStringInput("Enter password: ");
            if(_authService.TryRegisterUser(userName, email, password))
            {
                _consoleView.ShowMessage("User registration successful. Please login.");
            }
            else
            {
                _consoleView.ShowMessage(_authService.Message);
            }
        }

        private void HandleLogin()
        {
            string email = _consoleView.GetStringInput("Enter email: ");
            string password = _consoleView.GetStringInput("Enter password: ");
            if(_authService.TryLoginUser(email, password))
            {
                _consoleView.ShowMessage("Login successful");
            }
            else
            {
                _consoleView.ShowMessage(_authService.Message);
            }
        }
    }
}
