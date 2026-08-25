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
            // File storages
            string userFile = Path.Combine("Data","userInfo.json");
            string todoFile = Path.Combine("Data", "todoList.json");

            // File managers
            JSONFileManager<User> userManager = new JSONFileManager<User>(userFile);
            JSONFileManager<Todo> todoManager = new JSONFileManager<Todo>(todoFile);

            ConsoleView consoleView = new ConsoleView();

            // File repositories
            IUserRepository userRepo = new UserRepository(userManager);
            IToDoRepository todoRepo = new ToDoRepository(todoManager);

            // Services
            AuthenticationService authService = new AuthenticationService(userRepo);
            ToDoService todoService = new ToDoService(todoRepo);

            // Controllers
            ToDoController todoController = new ToDoController(todoService, consoleView);
            AuthenticationController authController = new AuthenticationController(authService, consoleView, todoController);

            try
            {
                authController.StartEntryOperation();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
