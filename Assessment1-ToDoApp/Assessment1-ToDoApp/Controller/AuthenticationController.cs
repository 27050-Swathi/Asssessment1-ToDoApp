using Assessment1_ToDoApp.Service;
using Assessment1_ToDoApp.View;
using Assessment1_ToDoApp.Models;
using Assessment1_ToDoApp.Models.Enums;

namespace Assessment1_ToDoApp.Controller
{
    public class AuthenticationController
    {
        private readonly AuthenticationService _authService;
        private readonly ConsoleView _consoleView;
        private readonly ToDoController _toDoController;

        public AuthenticationController(AuthenticationService authService, ConsoleView consoleView, ToDoController toDoController)
        {
            _authService = authService;
            _consoleView = consoleView;
            _toDoController = toDoController;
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
            User? user = _authService.GetUserByEmail(email);
            if (_authService.TryLoginUser(email, password))
            {
                _consoleView.ShowMessage("Login successful");
                _toDoController.InitiateProcess(user!);
            }
            else
            {
                _consoleView.ShowMessage(_authService.Message);
            }
        }
    }
}
