using Assessment1_ToDoApp.Service;
using Assessment1_ToDoApp.Models;
using Assessment1_ToDoApp.Models.Enums;
using Assessment1_ToDoApp.View;

namespace Assessment1_ToDoApp.Controller
{
    public class ToDoController
    {
        private readonly ToDoService _toDoService;
        private readonly ConsoleView _consoleView;

        public ToDoController(ToDoService toDoService, ConsoleView consoleView)
        {
            _toDoService = toDoService;
            _consoleView = consoleView;
        }

        public void InitiateProcess(User user)
        {
            _consoleView.ShowMessage("-------- WELCOME ---------");
            DisplayAllTodos(user);

            bool isRunning = true;
            while (isRunning)
            {
                UserOperations option = _consoleView.DisplayUserOperations();
                try
                {
                    switch (option)
                    {
                        case UserOperations.AddTodo:
                            this.HandleAddTodo(user);
                            break;
                        case UserOperations.ViewTodo:
                            this.HandleViewTodo(user);
                            break;
                        case UserOperations.DeleteTodo:
                            this.HandleDeleteTodo(user);
                            break;
                        case UserOperations.UpdateTodo:
                            this.HandleUpdateTodo(user);
                            break;
                        case UserOperations.ViewCalender:
                            this.HandleViewCalendar(user);
                            break;
                        case UserOperations.LogOut:
                            isRunning = false;
                            break;
                    }
                    _consoleView.CleanConsole();
                }
                catch(ArgumentException ex)
                {
                    _consoleView.ShowMessage($"{ex.Message}");
                }
            }
        }

        private void HandleAddTodo(User user)
        {
            string title = _consoleView.GetStringInput("Enter title: ");
            string description = _consoleView.GetStringInput("Enter description: ");
            DateTime date = _consoleView.GetDate("Enter date to add: ");
            Recurrence recurrence = _consoleView.GetRecurrence("Choose a recurrence type to follow: ");

            if(_toDoService.AddTodo(title, description, date, recurrence, user.UserId))
            {
                _consoleView.ShowMessage("Todo added successfully.");
            }
            else
            {
                _consoleView.ShowMessage(_toDoService.Message);
            }
        }

        private void HandleViewTodo(User user)
        {
            IEnumerable<Todo> todos = _toDoService.GetAllTodos(user.UserId);
            if (!todos.Any())
            {
                _consoleView.ShowMessage("No todos to display");
                return;
            }
            bool isRunning = true;
            while (isRunning)
            {
                ViewOptions option = _consoleView.DisplayViewOperations();
                switch (option)
                {
                    case ViewOptions.ViewAll:
                        _consoleView.DisplayUserTodos(todos);
                        break;
                    case ViewOptions.ViewCompleted:
                        IEnumerable<Todo> completedTodo = _toDoService.GetCompletedTodos(user.UserId);
                        if (!completedTodo.Any())
                        {
                            _consoleView.ShowMessage("No completed todos");
                            return;
                        }
                        _consoleView.DisplayUserTodos(_toDoService.GetCompletedTodos(user.UserId));
                        break;
                    case ViewOptions.ViewPending:
                        IEnumerable<Todo> pendingTodo = _toDoService.GetCompletedTodos(user.UserId);
                        if (!pendingTodo.Any())
                        {
                            _consoleView.ShowMessage("No pending todos");
                            return;
                        }
                        _consoleView.DisplayUserTodos(_toDoService.GetPendingTodos(user.UserId));
                        break;
                    case ViewOptions.Exit:
                        isRunning = false;
                        return;
                }
                _consoleView.CleanConsole();
            }
        }

        private void HandleDeleteTodo(User user)
        {
            IEnumerable<Todo> todoLists = _toDoService.GetAllTodos(user.UserId);
            if (!todoLists.Any())
            {
                _consoleView.ShowMessage("No todos found to display");
            }
            else
            {
                _consoleView.DisplayUserTodos(todoLists);
            }
            int choice = _consoleView.GetId();
            if (choice < 1 || choice > todoLists.Count())
            {
                _consoleView.ShowMessage("Invalid selection.");
                return;
            }
            Todo selectedTodo = todoLists.ElementAt(choice - 1);
            if (_toDoService.DeleteTodo(selectedTodo.ToDoId, user.UserId))
            {
                _consoleView.ShowMessage("To Do deleted successfully.");
            }
            else
            {
                _consoleView.ShowMessage(_toDoService.Message);
            }
            
        }

        private void HandleUpdateTodo(User user)
        {
            IEnumerable<Todo> todoLists = _toDoService.GetAllTodos(user.UserId);
            if (!todoLists.Any())
            {
                _consoleView.ShowMessage("No todos found to display");
            }
            else
            {
                _consoleView.DisplayUserTodos(todoLists);
            }
            int choice = _consoleView.GetId();
            if (choice < 1 || choice > todoLists.Count())
            {
                _consoleView.ShowMessage("Invalid selection.");
                return;
            }
            Todo selectedTodo = todoLists.ElementAt(choice - 1);
            string heading = selectedTodo.Heading;
            string description = selectedTodo.Description;
            TodoStatus status = selectedTodo.Status;
            DateTime date = selectedTodo.Date;
            Recurrence recurrence = selectedTodo.Recurrence;

            if(_consoleView.EditParameter("Do you want to edit heading(Y/N)?"))
            {
               heading = _consoleView.GetStringInput("Enter heading: ");
            }
            if (_consoleView.EditParameter("Do you want to edit description(Y/N)?"))
            {
                description = _consoleView.GetStringInput("Enter description: ");
            }
            if (_consoleView.EditParameter("Do you want to change status(Y/N)?"))
            {
                status = TodoStatus.Completed;
            }
            if (_consoleView.EditParameter("Do you want to change date(Y/N)?"))
            {
                date = _consoleView.GetDate("Enter a date: ");
            }

            if(_toDoService.UpdateTodo(heading, description, status, date, selectedTodo.ToDoId, user.UserId))
            {
                _consoleView.ShowMessage("Todo updated successfuly.");
            }
            else
            {
                _consoleView.ShowMessage(_toDoService.Message);
            }
        }

        private void DisplayAllTodos(User user)
        {
            IEnumerable<Todo> todoLists = _toDoService.GetAllTodos(user.UserId);
            if (!todoLists.Any())
            {
                _consoleView.ShowMessage("No todos found to display");
            }
            else
            {
                _consoleView.DisplayUserTodos(todoLists);
            }
        }

        private void HandleViewCalendar(User user)
        {
            _consoleView.ShowMessage("Choose period type: day / month / year");
            string periodType = _consoleView.GetStringInput("Choose a type: ");

            _consoleView.ShowMessage("Enter reference date: ");
            DateTime referenceDate;
            if (!DateTime.TryParse(_consoleView.GetStringInput("Enter a date: "), out referenceDate))
            {
                _consoleView.ShowMessage("Invalid date format.");
                return;
            }

            var todos = _toDoService.GetTodosForPeriod(user.UserId, periodType, referenceDate);

            if (!todos.Any())
            {
                _consoleView.ShowMessage("No tasks found for the selected period.");
            }
            else
            {
                _consoleView.DisplayUserTodos(todos);
            }
        }

    }
}
