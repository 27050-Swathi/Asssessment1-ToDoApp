using Assessment1_ToDoApp.Models.Enums;
using Assessment1_ToDoApp.Validation;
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
