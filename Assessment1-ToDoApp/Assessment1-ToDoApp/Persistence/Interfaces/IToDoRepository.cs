using Assessment1_ToDoApp.Models;

namespace Assessment1_ToDoApp.Persistence.Interfaces
{
    public interface IToDoRepository
    {
        /// <summary>
        /// Get all todos.
        /// </summary>
        /// <param name="id">Unique identifier</param>
        /// <returns>Todo list.</returns>
        IEnumerable<Todo> GetAllTodos(Guid id);

        /// <summary>
        /// Add a todo to the list.
        /// </summary>
        /// <param name="todo"></param>
        void AddTodo(Todo todo);

        /// <summary>
        /// Get the todo list by using status.
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        IEnumerable<Todo> GetToDoByStatus(Func<Todo, bool> predicate);

        /// <summary>
        /// Delete a todo.
        /// </summary>
        /// <param name="todo">Todo instance</param>
        void DeleteTodo(Todo todo);

        /// <summary>
        /// Update an exisiting todo.
        /// </summary>
        /// <param name="todo">Instance of todo.</param>
        /// <returns><c>true</c>If updation is successful.</returns>
        bool UpdateTodo(Todo todo);

        /// <summary>
        /// Gets a range of todos.
        /// </summary>
        /// <param name="userId">Id of user.</param>
        /// <param name="startDate">Start date</param>
        /// <param name="endDate">End date.</param>
        /// <returns></returns>
        IEnumerable<Todo> GetTodosByDateRange(Guid userId, DateTime startDate, DateTime endDate);
    }
}
