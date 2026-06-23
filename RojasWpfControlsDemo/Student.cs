// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasWpfControlsDemo
// File: Student.cs
// Purpose: Holds information for one student.
// =======================================================

using System.Collections.Generic;

namespace RojasWpfControlsDemo
{
    internal class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string StudentNumber { get; set; }
        public string Major { get; set; }
        public double Average { get; private set; }

        private List<Assignment> scores;

        public List<Assignment> Scores
        {
            get { return scores; }
            set
            {
                scores = value;
                CalcAverage();
            }
        }

        public Student()
            : this("Number Pending", "TBD", "TBD", "Undeclared")
        {
        }

        public Student(string sID)
            : this(sID, "TBD", "TBD", "Undeclared")
        {
        }

        public Student(string sID, string firstName, string lastName, string maj)
        {
            StudentNumber = sID;
            FirstName = firstName;
            LastName = lastName;
            Major = maj;
            scores = new List<Assignment>();
        }

        public Student(string sID, string firstName, string lastName,
            string maj, List<Assignment> scores)
            : this(sID, firstName, lastName, maj)
        {
            this.scores = scores;
            CalcAverage();
        }

        public void CalcAverage()
        {
            double sum = 0;

            foreach (Assignment assignment in scores)
            {
                sum += assignment.Score;
            }

            if (scores.Count > 0)
            {
                Average = sum / scores.Count;
            }
            else
            {
                Average = 0;
            }
        }

        public override string ToString()
        {
            return FirstName + " " + LastName
                + " Major: " + Major
                + " Average: " + Average.ToString("f2");
        }
    }
}