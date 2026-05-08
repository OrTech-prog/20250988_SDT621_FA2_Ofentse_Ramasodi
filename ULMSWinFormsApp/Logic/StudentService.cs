using System;

namespace ULMSWinFormsApp.Logic
{
    public class StudentService
    {
        // Returns true if the student name is valid (not empty, no numbers)
        public bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            foreach (char c in name)
            {
                if (char.IsDigit(c)) return false;
            }
            return true;
        }

        // Returns true if the student number is valid (starts with 'S' + 4 digits)
        public bool IsValidStudentNumber(string studentNumber)
        {
            if (string.IsNullOrWhiteSpace(studentNumber)) return false;
            if (studentNumber.Length != 5) return false;
            if (studentNumber[0] != 'S') return false;
            for (int i = 1; i < studentNumber.Length; i++)
            {
                if (!char.IsDigit(studentNumber[i])) return false;
            }
            return true;
        }

        // Returns true if the email address has a basic valid format
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return email.Contains("@") && email.Contains(".");
        }
    }
}
