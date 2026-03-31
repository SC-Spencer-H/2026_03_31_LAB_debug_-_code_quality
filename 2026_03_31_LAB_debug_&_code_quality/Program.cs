using System;
using System.Collections.Generic;
using App.Classes;

internal class Program
{
    static void Main(string[] args)
    {
        List<StudentData> students = new List<StudentData>()
        {
            new StudentData("Alice", new List<int> { 90, 80, 70 }),
            new StudentData("Bob", new List<int> { 60, 75, 85 }),
            new StudentData("Charlie", new List<int> { 100, 90, 95 }),
            new StudentData("Daisy", new List<int> { 50, 40, 30 })
        };

        StudentData.Shared.DisplayData(students);
    }
}