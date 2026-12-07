
using Projeqt.Models;
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        JsonManeger jsonManager = new JsonManeger();
        StudentManager manager;

        try
        {
            manager = new StudentManager(jsonManager.LoadStudents());
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not load student.txt: {ex.Message}");
            manager = new StudentManager(new System.Collections.Generic.List<Student>());
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== STUDENT MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add student");
            Console.WriteLine("2. See all students");
            Console.WriteLine("3. Search student");
            Console.WriteLine("4. Update grade");
            Console.WriteLine("5. Exit");

            Console.Write("Choose an option: ");

            int choice;

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Write a valid number!");
                continue;
            }

            MenuOption option = (MenuOption)choice;

            switch (option)
            {
                case MenuOption.AddStudent:

                    Console.Write("ID: ");
                    int id;

                    if (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
                    {
                        Console.WriteLine("Incorrect ID!");
                        break;
                    }

                    Console.Write("Full name: ");
                    string fullName = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(fullName))
                    {
                        Console.WriteLine("Full name cannot be empty!");
                        break;
                    }

                    Console.Write("Age: ");
                    int age;

                    if (!int.TryParse(Console.ReadLine(), out age) ||
                        age <= 0 || age > 120)
                    {
                        Console.WriteLine("Incorrect age!");
                        break;
                    }

                    Console.Write("Grade (0-100): ");
                    int grade;

                    if (!int.TryParse(Console.ReadLine(), out grade) ||
                        grade < 0 || grade > 100)
                    {
                        Console.WriteLine("Incorrect grade!");
                        break;
                    }

                    Console.Write("Email: ");
                    string email = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(email) ||
                        !email.Contains("@") || !email.Contains("."))
                    {
                        Console.WriteLine("Incorrect email!");
                        break;
                    }

                    Student newStudent = new Student(
                        id, fullName, age, grade, email
                    );

                    try
                    {
                        bool added = manager.AddStudent(newStudent);

                        if (added)
                        {
                            jsonManager.SaveStudents(
                                manager.GetStudents()
                            );
                        }
                    }
                    catch (StudentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine($"Could not save student information: {ex.Message}");
                    }

                    break;


                case MenuOption.ShowStudents:

                    manager.ShowStudents();

                    break;


                case MenuOption.SearchStudent:

                    Console.Write("Write student's ID: ");
                    int searchId;

                    if (!int.TryParse(Console.ReadLine(), out searchId) ||
                        searchId <= 0)
                    {
                        Console.WriteLine("Incorrect ID!");
                        break;
                    }

                    Student? foundStudent = manager.SearchStudent(searchId);

                    if (foundStudent != null)
                    {
                        foundStudent.ShowInfo();
                    }
                    else
                    {
                        Console.WriteLine("Student not found!");
                    }

                    break;


                case MenuOption.UpdateGrade:

                    Console.Write("Write student's ID: ");
                    int updateId;

                    if (!int.TryParse(Console.ReadLine(), out updateId) ||
                        updateId <= 0)
                    {
                        Console.WriteLine("Incorrect ID!");
                        break;
                    }

                    Console.Write("New grade: ");
                    int newGrade;

                    if (!int.TryParse(Console.ReadLine(), out newGrade) ||
                        newGrade < 0 || newGrade > 100)
                    {
                        Console.WriteLine("Grade must be between 0 and 100!");
                        break;
                    }

                    try
                    {
                        bool updated = manager.UpdateGrade(
                            updateId, newGrade
                        );

                        if (updated)
                        {
                            jsonManager.SaveStudents(
                                manager.GetStudents()
                            );
                        }
                    }
                    catch (StudentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine($"Could not save student.txt: {ex.Message}");
                    }

                    break;


                case MenuOption.Exit:

                    try
                    {
                        jsonManager.SaveStudents(manager.GetStudents());
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine($"Could not save student.txt: {ex.Message}");
                    }

                    running = false;

                    Console.WriteLine("Program is finished!");

                    break;


                default:

                    Console.WriteLine("Invalid option!");

                    break;
            }
        }
    }
}

