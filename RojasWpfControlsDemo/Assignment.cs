// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasWpfControlsDemo
// File: Assignment.cs
// Purpose: Holds one assignment title and score.
// =======================================================

using System;

namespace RojasWpfControlsDemo
{
    internal class Assignment
    {
        public string Title { get; set; }

        private int score;

        public int Score
        {
            get { return score; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    score = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Scores must be between 0 and 100.");
                }
            }
        }

        public override string ToString()
        {
            return Title + " " + Score;
        }
    }
}