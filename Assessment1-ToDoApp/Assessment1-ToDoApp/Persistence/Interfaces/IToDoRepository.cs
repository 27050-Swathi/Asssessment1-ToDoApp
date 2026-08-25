using Assessment1_ToDoApp.Models;

namespace Assessment1_ToDoApp.Persistence.Interfaces
{
    public interface IToDoRepository
    {
        IEnumerable<Todo> GetAllTodos(Guid id);
        void AddTodo(Todo todo);
        IEnumerable<Todo> GetToDoByStatus(Func<Todo, bool> predicate);

        void DeleteTodo(Todo todo);
        bool UpdateTodo(Todo todo);

        IEnumerable<Todo> GetTodosByDateRange(Guid userId, DateTime startDate, DateTime endDate);
    }
}
