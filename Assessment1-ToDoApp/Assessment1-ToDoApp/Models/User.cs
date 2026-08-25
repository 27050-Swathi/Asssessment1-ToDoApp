namespace Assessment1_ToDoApp.Models
{
    public class User
    {
        public Guid UserId { get; init; }
        public Guid EmployeeId { get; init; }
        public string UserName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;

    }
}
