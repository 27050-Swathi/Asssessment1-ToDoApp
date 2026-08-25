using Assessment1_ToDoApp.Models;

namespace Assessment1_ToDoApp.Persistence.Interfaces
{
    public interface IToDoRepository
    {
        IEnumerable<Todo> GetAllTodos(Guid id);
        void AddTodo(Todo todo);
    }
}
