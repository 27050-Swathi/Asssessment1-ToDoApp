using Assessment1_ToDoApp.Controller;
using Assessment1_ToDoApp.Persistence.FileManager;
using Assessment1_ToDoApp.View;
using Assessment1_ToDoApp.Models;
using Assessment1_ToDoApp.Persistence.Interfaces;
using Assessment1_ToDoApp.Persistence;
using Assessment1_ToDoApp.Service;
namespace Assessment1_ToDoApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string userFile = Path.Combine("Data","userInfo.json");
            JSONFileManager<User> userManager = new JSONFileManager<User>(userFile);

            ConsoleView consoleView = new ConsoleView();
            IUserRepository userRepo = new UserRepository(userManager);
            AuthenticationService authService = new AuthenticationService(userRepo);
            AuthenticationController authController = new AuthenticationController(authService, consoleView);
            authController.StartEntryOperation();
        }
    }
}
