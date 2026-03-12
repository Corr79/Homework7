// Chad Orr
// Homework 7
// Student Grade Manager
// March 12, 2026

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions; // this is required for using Averge()

namespace StudentGradeManager

{
    class Program

    {

        static void Main()

        {
            // initializing lists called studentnames, grades, and letterGrades
            List<string> studentNames = new List<string>();
            List<int> grades = new List<int>();
            List<string>letterGrades = new List<string>();

            // initialize variables
            string studentName = "";
            string inputGrade = "";
            int grade;

            while ( studentName != "done")
            {
                // user enters the student name
                Console.WriteLine("Please enter the student's name, type 'done' to quit: ");
                studentName = Console.ReadLine();

                // to exit if done is entered
                if (studentName == "done")
                {
                    break;
                }

                // verify that name is not left blank
                while (string.IsNullOrWhiteSpace(studentName))
                {
                    Console.WriteLine("Please enter a valid name for the Student: ");
                    studentName = Console.ReadLine();
                }

                studentNames.Add(studentName);

                // using try catch
                try
                {
                    // user inputs grade
                    Console.WriteLine("Please enter the student's grade: ");
                    inputGrade = Console.ReadLine();

                    // use TryParse to verify that grade is between 0 - 100, and an integer
                    while (!int.TryParse(inputGrade, out grade) || grade < 0 || grade > 100)
                    {
                        Console.WriteLine("Invalid grade. Please enter a number between 0 and 100: ");
                        inputGrade = Console.ReadLine();
                    }

                    grades.Add(grade);

                    // use a switch statement to make a letter grade
                    string letterGrade;
                    switch (grade / 10)
                    {
                        case 10:
                        case 9:
                            letterGrade = "A";
                            break;

                        case 8:
                            letterGrade = "B";
                            break;

                        case 7:
                            letterGrade = "C";
                            break;

                        case 6:
                            letterGrade = "D";
                            break;

                        default:
                            letterGrade = "F";
                            break;
                    }

                    // Add to letterGrades list
                    letterGrades.Add(letterGrade);
                }
                // catch the exceptions
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number.");
                }

                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                }

            }

            // print the resuls
            Console.WriteLine("Student Grades:\n");

            // do a for loop to show all students names and grades
            for (int i = 0; i < studentNames.Count; i++)
            {
                Console.WriteLine($"{studentNames[i]}: {grades[i]}");
            }

            // if statement to only do calculations if there are grades in the list to avoid crashing
            if (grades.Count > 0)
            {
                // get the average grade from the grades list and round to 2 decimal places
                double average = grades.Average();
                double roundedAverage = Math.Round(average, 2);
                Console.WriteLine($"\nAverage Grade: {roundedAverage}");

                // highest grade in grades list
                int highestGrade = grades.Max();
                Console.WriteLine($"Highest: {highestGrade}");

                // lowest grade in grades list
                int lowestGrade = grades.Min();
                Console.WriteLine($"Lowest: {lowestGrade}");

            }

            // ask user if they want the letter grades
            string letterChoice = "";
            Console.WriteLine("Would you like to see the students letter grades? y/n");
            letterChoice = Console.ReadLine();

            if (letterChoice == "y")
            {
                Console.WriteLine("Student Grades with Letter Grade:\n");

                // same loop from above but with letterGrades list added
                for (int i = 0; i < studentNames.Count; i++)
                {
                    Console.WriteLine($"{studentNames[i]}: {letterGrades[i]}");
                }
            }
            // if user doesnt input y end program
            else
            {
                return;
            }

        }

    }

}

