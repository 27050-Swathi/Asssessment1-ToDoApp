
using System.Text.RegularExpressions;

namespace Assessment1_ToDoApp.Service
{
    public static class BusinessLogics
    {
        private const string _emailRegexPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public static bool IsValidEmail(string email) =>  Regex.IsMatch(email, _emailRegexPattern);
    }
}
