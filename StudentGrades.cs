using System;
using System.Collections.Generic;

public class StudentGrades
{
    // Dictionary to store student names and their grades
    static Dictionary<string, double> studentGrades = new Dictionary<string, double>();

    public static void Main(string[] args)
    {
        // Start the program by showing the menu
        Menu();
    }

    // Displays the main menu and lets the user choose a service
    static void Menu()
    {
        Console.WriteLine("Choose a service:");
        Console.WriteLine("1: Add New Student");
        Console.WriteLine("2: Edit Grades");
        Console.WriteLine("3: Display List");

        var answer = Console.ReadLine();

        // Perform an action based on the user's choice
        switch (answer)
        {
            case "1":
                AddStudent();
                break;

            case "2":
                EditGrades();
                break;

            case "3":
                Display();
                break;

            default:
                Console.WriteLine("Please enter correct number.");
                Menu();
                break;
        }
    }

    // Adds a new student and their grade to the dictionary
    static void AddStudent()
    {
        Console.WriteLine("Enter student name:");
        var name = Console.ReadLine();

        Console.WriteLine("Enter student grade:");
        double grade = Convert.ToDouble(Console.ReadLine());

        // Add student name and grade to the dictionary
        studentGrades.Add(name, grade);

        Console.WriteLine("Do you want to add another student? (yes/no)");
        var choice = Console.ReadLine();

        // If the user wants to add another student, repeat the process
        if (choice.ToLower() == "yes")
            AddStudent();
        else
            Menu();
    }

    // Allows the user to edit an existing student's grade
    static void EditGrades()
    {
        // Display current students and their grades
        foreach (var ele in studentGrades)
        {
            Console.WriteLine($"Name: {ele.Key}, Grade: {ele.Value}");
        }

        Console.WriteLine("Enter student name:");
        var name = Console.ReadLine();

        // Check if the student exists before editing
        if(studentGrades.ContainsKey(name))
        {
            Console.WriteLine("Enter new grade:");
            double grade = Convert.ToDouble(Console.ReadLine());

            // Update the student's grade
            studentGrades[name] = grade;
        }
        else
        {
            Console.WriteLine("Student not found.");
        }

        Console.WriteLine("Edit another grade? (yes/no)");
        var choice = Console.ReadLine();

        if (choice.ToLower() == "yes")
            EditGrades();
        else
            Menu();
    }

    // Displays all students with their grades and pass/fail result
    static void Display()
    {
        foreach (var ele in studentGrades)
        {
            // Check if the student passed or failed
            if(ele.Value < 60){
                Console.WriteLine($"Name: {ele.Key}, Grade: {ele.Value}, Result: Failed");
            }else{
                Console.WriteLine($"Name: {ele.Key}, Grade: {ele.Value}, Result: Passed ");
            }
        }

        // Return to the menu after displaying the list
        Menu();
    }
}
