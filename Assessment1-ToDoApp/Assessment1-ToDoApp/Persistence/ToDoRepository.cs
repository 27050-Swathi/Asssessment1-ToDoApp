using Assessment1_ToDoApp.Models;
using Assessment1_ToDoApp.Persistence.FileManager;
using Assessment1_ToDoApp.Persistence.Interfaces;

namespace Assessment1_ToDoApp.Persistence
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly List<Todo> _todos;
        private readonly JSONFileManager<Todo> _todoManager;

        public ToDoRepository(JSONFileManager<Todo> todoManager)
        {
            _todoManager = todoManager;
            _todos = _todoManager.LoadData().ToList();
        }
        
        public void AddTodo(Todo todo)
        {
            _todos.Add(todo);
            _todoManager.SaveData(_todos);
        }

        public IEnumerable<Todo> GetAllTodos(Guid id)
        {
            return _todoManager.LoadData().Where(i => i.UserId == id);
        }

        public IEnumerable<Todo> GetToDoByStatus(Func<Todo, bool> predicate)
        {
            return _todoManager.LoadData().Where(predicate);
        }

        public void DeleteTodo(Todo todo)
        {
            var todos = _todoManager.LoadData().ToList();
            _todos.RemoveAll(t => t.ToDoId == todo.ToDoId);
            _todoManager.SaveData(_todos);
        }

        public bool UpdateTodo(Todo todo)
        {
            var todos = _todoManager.LoadData().ToList();
            int index = todos.FindIndex(t => t.ToDoId == todo.ToDoId);
            if(index == -1)
            {
                return false;
            }
            todos[index] = todo;

            _todoManager.SaveData(todos);
            return true;
        }

        public IEnumerable<Todo> GetTodosByDateRange(Guid userId, DateTime startDate, DateTime endDate)
        {
            return _todoManager.LoadData().Where(t => t.UserId == userId && t.Date.Date >= startDate.Date && t.Date.Date <= endDate.Date);
        }
    }
}
