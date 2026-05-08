using System;

namespace ULMSWinFormsApp.Logic
{
    public class LoginValidator
    {
        // Returns true if credentials are valid, false if not
        public bool IsValidLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            if (string.IsNullOrWhiteSpace(password)) return false;
            return username == "admin" && password == "admin123";
        }

        // Returns true if the input is empty or whitespace
        public bool IsEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        // Returns true if the username contains SQL injection patterns
        public bool ContainsSqlInjection(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            string lower = input.ToLower();
            return lower.Contains("'") || lower.Contains("--") ||
                   lower.Contains("or 1=1") || lower.Contains("drop table");
        }
    }
}
