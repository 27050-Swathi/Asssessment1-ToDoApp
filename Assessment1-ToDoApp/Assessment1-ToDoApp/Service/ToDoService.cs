using Assessment1_ToDoApp.Models;
using Assessment1_ToDoApp.Models.Enums;
using Assessment1_ToDoApp.Persistence.Interfaces;

namespace Assessment1_ToDoApp.Service
{
    public class ToDoService
    {
        private readonly IToDoRepository _todoRepo;
        
        public ToDoService(IToDoRepository todoRepo)
        {
            _todoRepo = todoRepo;
        }

        public string Message { get; private set; } = string.Empty;
        public IEnumerable<Todo> GetAllTodos(Guid id)
        {
            return _todoRepo.GetAllTodos(id).Select(this.CreateCopy).ToList();
        }

        public bool AddTodo(string title, string description, DateTime date, Recurrence recurrence, Guid userId)
        {
            if (!BusinessLogics.IsValidDate(date))
            {
                this.Message = "Enter present and future dates only.";
                return false;
            }
            Todo newTodo = new Todo() { ToDoId = Guid.NewGuid(), UserId = userId, Heading = title, Description = description, 
                Date = date, Status = TodoStatus.Pending, Recurrence = recurrence};
            _todoRepo.AddTodo(newTodo);
            return true;
        }

        public IEnumerable<Todo> GetCompletedTodos(Guid id)
        {
            return _todoRepo.GetToDoByStatus(t => t.Status == TodoStatus.Completed);
        }

        public bool DeleteTodo(Guid choice, Guid userId )
        {
            Todo? deleteTodo = _todoRepo.GetAllTodos(userId).FirstOrDefault(t => t.ToDoId == choice);
            if(deleteTodo == null)
            {
                this.Message = "To do not found";
                return false;
            }
            _todoRepo.DeleteTodo(deleteTodo);
            return true;
        }

        public bool UpdateTodo(string heading, string description, TodoStatus status, DateTime date, Guid choice, Guid userId)
        {
            Todo? updateTodo = _todoRepo.GetAllTodos(userId).FirstOrDefault(t => t.ToDoId == choice);
            if(updateTodo == null)
            {
                this.Message = "To do not found";
                return false;
            }
            if (!BusinessLogics.IsValidDate(date))
            {
                this.Message = "Enter present and future dates only.";
                return false;
            }
            
            Todo newTodo = new Todo() { Heading = heading, Description = description, Status = status, Date = date, UserId = userId };
            if (_todoRepo.UpdateTodo(newTodo))
            {
                return true;
            }
            this.Message = "To do not found";
            return false;
        }
        public IEnumerable<Todo> GetPendingTodos(Guid id)
        {
            return _todoRepo.GetToDoByStatus(t => t.Status == TodoStatus.Pending);
        }

        private Todo CreateCopy(Todo todo)
        {
            return new Todo()
            {
                UserId = todo.UserId,
                ToDoId = todo.ToDoId,
                Heading = todo.Heading,
                Description = todo.Description,
                Date = todo.Date,
                Status = todo.Status,
                Recurrence = todo.Recurrence
            };
        }
    }
}
