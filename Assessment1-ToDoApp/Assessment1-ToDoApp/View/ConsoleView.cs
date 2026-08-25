using Assessment1_ToDoApp.Models.Enums;
using Assessment1_ToDoApp.Validation;
using Assessment1_ToDoApp.Models;

namespace Assessment1_ToDoApp.View
{
    public class ConsoleView
    {
        public AuthenticationOptions DisplayLoginMenu()
        {
            this.ShowMessage("--------- WELCOME TO TO-DO ----------------");
            this.ShowMessage("1. Register\n2. Login");
            return this.TryParseEnum<AuthenticationOptions>("Choose an option: ");
        }

        public UserOperations DisplayUserOperations()
        {
            this.ShowMessage("1.Add Todo\n2.View ToDo\n3.Delete ToDo\n4.Update ToDo\n5.View Calender\n6.Logout");
            return this.TryParseEnum<UserOperations>("Choose an option: ");
        }

        public bool EditParameter(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string input = this.ReadInput().ToUpper();
                if (input == "Y")
                {
                    return true;
                }
                else if (input == "N")
                {
                    return false;
                }
                this.ShowMessage("Enter a valid choice");
            }
        }
        public int GetId()
        {
            while (true)
            {
                Console.Write("Enter index: ");
                string input = this.ReadInput();
                if(int.TryParse(input, out int value))
                {
                    return value;
                }
                this.ShowMessage("Enter a valid integer index");
            }
        } 

        public ViewOptions DisplayViewOperations()
        {
            this.ShowMessage($"1. View all todos\n2. View Completed todos\n3. View Pending todos\n4.Exit");
            return this.TryParseEnum<ViewOptions>("Choose an option: ");
        }

        public void DisplayUserTodos(IEnumerable<Todo> todos)
        {
            Console.WriteLine("---------------Your Todo List--------------");
            int index = 1;
            foreach (Todo todo in todos)
            {
                Console.WriteLine($"{index++}." + $"Todo Title: {todo.Heading}, " + $"Todo Description: {todo.Description}, " +
                    $"Todo Status: {todo.Status}, " +  $"Todo Recurrence: {todo.Recurrence}" );
            }
            this.ShowMessage("---------------------------------------------------");
        }
        public DateTime GetDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = this.ReadInput();
                if(DateTime.TryParse(input, out DateTime date) && InputValidator.HasValue(input))
                {
                    return date;
                }
                this.ShowMessage("Enter a valid input");
            }
        }

        public Recurrence GetRecurrence(string message)
        {
            this.ShowMessage($"{message}\n1. Daily\n2. Weekly\n3. Monthly\n4. Yearly");
            return this.TryParseEnum<Recurrence>(message);
        }

        private T TryParseEnum<T>(string prompt)
            where T : struct, Enum
        {
            while (true)
            {
                Console.Write(prompt);
                string input = this.ReadInput();
                if (Enum.TryParse<T>(input, out T result) && Enum.IsDefined(result))
                {
                    return result;
                }
                this.ShowMessage("Enter a valid option");
            }
        }

        public string GetStringInput(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = this.ReadInput();

                if (InputValidator.HasValue(input))
                {
                    return input;
                }
                this.ShowMessage("Input should not be empty");
            }
        }

        private string ReadInput()
        {
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void CleanConsole()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
