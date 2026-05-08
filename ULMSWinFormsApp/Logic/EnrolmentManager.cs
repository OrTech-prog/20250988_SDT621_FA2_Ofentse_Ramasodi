using System;
using System.Collections.Generic;

namespace ULMSWinFormsApp.Logic
{
    public class Enrolment
    {
        public int StudentId { get; set; }
        public string CourseCode { get; set; }
    }

    public class EnrolmentManager
    {
        private List<Enrolment> _enrolments = new List<Enrolment>();

        // Returns true if the student is already enrolled in the course
        public bool IsAlreadyEnrolled(int studentId, string courseCode)
        {
            foreach (var e in _enrolments)
            {
                if (e.StudentId == studentId &&
                    e.CourseCode.Equals(courseCode, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Adds an enrolment. Returns false if it is a duplicate.
        public bool Enrol(int studentId, string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode)) return false;
            if (IsAlreadyEnrolled(studentId, courseCode)) return false;
            _enrolments.Add(new Enrolment { StudentId = studentId, CourseCode = courseCode });
            return true;
        }

        // Returns the number of enrolments
        public int GetEnrolmentCount()
        {
            return _enrolments.Count;
        }
    }
}
