
using System.Text.RegularExpressions;

namespace Assessment1_ToDoApp.Service
{
    public static class BusinessLogics
    {
        private const string _emailRegexPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        private static DateTime PresentDate = DateTime.Now;
        public static bool IsValidEmail(string email) =>  Regex.IsMatch(email, _emailRegexPattern);

        public static bool IsValidDate(DateTime date) => date >= PresentDate;
    }
}
