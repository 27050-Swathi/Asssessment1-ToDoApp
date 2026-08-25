using Assessment1_ToDoApp.Models.Enums;

namespace Assessment1_ToDoApp.Models
{
    public class Todo
    {
        public Guid ToDoId {  get; init; }
        public Guid UserId { get; init; }
        public string Heading { get; init; } = string.Empty;
        public string Description {  get; init; } = string.Empty;
        public Guid date { get; init; }
        TodoStatus status { get; init; } = TodoStatus.Pending;
        Recurrence recurrence { get; init; }
    }
}
