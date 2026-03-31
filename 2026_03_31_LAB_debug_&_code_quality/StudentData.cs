using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    public class StudentData
    {
        public string Name;
        public List<int> Score;

        public StudentData(string name, List<int> scores)
        {
            Name = name;
            Score = scores;
        }

        public double AverageScore()
        {
            double total = 0; 

            for (int i = 0; i < Score.Count; i++) // BUG: Only adds two scores but divides by 3
            {
                total += Score[i];
            }

            return total / Score.Count; // BUG: Returns double, but int division is performed
        }

        public static class Shared
        {
            public static void DisplayData(List<StudentData> students)
            {
                Console.WriteLine($"Average Score: {CalculateOverallAverage(students):N2}");
                Console.WriteLine($"Top Score: {GetTopScore(students).Name}");
                Console.WriteLine($"Students Passed: {PassCount(students)}");

                Console.WriteLine("\nInfo:");
                foreach (StudentData student in students)
                {
                    Console.WriteLine($"{student.Name} -> {student.AverageScore():N2} ({ScoreToLetterGrade(student.AverageScore())})");
                }
            }

            public static double CalculateOverallAverage(List<StudentData> students)
            {
                double total = 0;

                foreach (StudentData student in students)
                {
                    total += student.AverageScore(); // BUG: Double information is lost by casting to int
                }

                return total / students.Count; // BUG: Returns double, but int division is performed
            }

            public static StudentData GetTopScore(List<StudentData> students)
            {
                StudentData topScorer = students[0];

                foreach (StudentData student in students)
                {
                    if (student.AverageScore() > topScorer.AverageScore()) // BUG: If statement does nothing; below code block runs every time
                    {
                        topScorer = student;
                    }
                }

                return topScorer;
            }

            public static int PassCount(List<StudentData> students)
            {
                int count = 0;

                foreach (StudentData student in students)
                {
                    if (IsPassingScore(student.AverageScore()))
                    {
                        count++;
                    }
                }

                return count;
            }

            public static bool IsPassingScore(double score)
            {
                return score >= 60 ? true : false;
            }

            public static string ScoreToLetterGrade(double score)
            {
                if (score >= 90) return "A";
                if (score >= 80) return "B";
                if (score >= 70) return "C";
                if (score >= 60) return "D";
                return "F";
            }
        }
    }
}