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
            return _todos.Where(i => i.UserId == id);
        }
    }
}
