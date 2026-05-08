using System;
using System.Collections.Generic;
using System.Globalization;

namespace ULMSWinFormsApp.Logic
{
    public class ReportService
    {
        // Returns a formatted summary line for a student
        public string GenerateSummary(string studentName, double average)
        {
            if (string.IsNullOrWhiteSpace(studentName))
                throw new ArgumentException("Student name cannot be empty.");
            return $"Student: {studentName} | Average: {average.ToString("F2", CultureInfo.InvariantCulture)}";
        }

        // Returns true if the report data list has at least one entry
        public bool HasReportData(List<string> data)
        {
            return data != null && data.Count > 0;
        }

        // Returns the student with the highest average from a dictionary
        // Key = student name, Value = average mark
        public string GetTopStudent(Dictionary<string, double> results)
        {
            if (results == null || results.Count == 0)
                throw new ArgumentException("Results cannot be empty.");

            string top = "";
            double highest = -1;
            foreach (var entry in results)
            {
                if (entry.Value > highest)
                {
                    highest = entry.Value;
                    top = entry.Key;
                }
            }
            return top;
        }
    }
}
