using System;
using System.Collections.Generic;

namespace ULMSWinFormsApp.Logic
{
    public class MarksCalculator
    {
        // Returns the average of a list of marks as a double
        public double CalculateAverage(List<int> marks)
        {
            if (marks == null || marks.Count == 0)
                throw new ArgumentException("Marks list cannot be empty.");

            int total = 0;
            foreach (int mark in marks)
                total += mark;

            return (double)total / marks.Count;
        }

        // Returns true if the mark is within the valid range 0-100
        public bool IsValidMark(int mark)
        {
            return mark >= 0 && mark <= 100;
        }

        // Returns true if the input string is a valid numeric mark
        public bool IsValidMarkInput(string input)
        {
            if (!int.TryParse(input, out int mark)) return false;
            return IsValidMark(mark);
        }

        // Returns a grade letter based on the mark
        public string GetGrade(int mark)
        {
            if (!IsValidMark(mark))
                throw new ArgumentOutOfRangeException("Mark must be between 0 and 100.");
            if (mark >= 80) return "Distinction";
            if (mark >= 70) return "Merit";
            if (mark >= 50) return "Pass";
            return "Fail";
        }
    }
}
