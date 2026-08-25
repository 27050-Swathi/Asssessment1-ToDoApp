namespace Assessment1_ToDoApp.Validation
{
    public static class InputValidator
    {
        public static bool HasValue(string input) => !string.IsNullOrEmpty(input);
    }
}
