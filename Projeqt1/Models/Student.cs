using System;

namespace Projeqt.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int Grade { get; set; }
        public string Email { get; set; } = string.Empty;

        public StudentType Type { get; set; }

        public Student(int id, string fullName, int age,
            int grade, string email,
            StudentType type = StudentType.Regular)
        {
            Id = id;
            FullName = fullName;
            Age = age;
            Grade = grade;
            Email = email;
            Type = type;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Name: " + FullName);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Grade: " + Grade);
            Console.WriteLine("Email: " + Email);
            Console.WriteLine("Type: " + Type);
        }
    }
}