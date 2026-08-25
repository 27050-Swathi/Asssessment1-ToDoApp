using Assessment1_ToDoApp.Models.Enums;

namespace Assessment1_ToDoApp.Models
{
    public class Todo
    {
        public Guid ToDoId {  get; init; }
        public Guid UserId { get; init; }
        public string Heading { get; init; } = string.Empty;
        public string Description {  get; init; } = string.Empty;
        public DateTime Date { get; init; }
        public TodoStatus Status { get; init; } = TodoStatus.Pending;
        public Recurrence Recurrence { get; init; }
    }
}
