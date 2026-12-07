
using System;
using System.Collections.Generic;

namespace Projeqt.Models
{
    internal class StudentManager
    {
        private readonly List<Student> students;

        public StudentManager(List<Student> loadedStudents)
        {
            students = loadedStudents ?? new List<Student>();
        }

        // Add Student
        public bool AddStudent(Student student)
        {
            foreach (Student item in students)
            {
                if (item.Id == student.Id)
                {
                    throw new DuplicateStudentException("That ID already exists!");
                }
            }

            students.Add(student);

            Console.WriteLine("Student added!");

            return true;
        }


        public void ShowStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("List is empty!");
                return;
            }

            foreach (Student student in students)
            {
                student.ShowInfo();
                Console.WriteLine("-------------------");
            }
        }


        public Student? SearchStudent(int id)
        {
            foreach (Student student in students)
            {
                if (student.Id == id)
                {
                    return student;
                }
            }

            return null;
        }


        public bool UpdateGrade(int id, int newGrade)
        {
            Student student = SearchStudent(id);

            if (student == null)
            {
                throw new StudentNotFoundException("Student not found!");
            }

            student.Grade = newGrade;

            Console.WriteLine("Grade updated!");

            return true;
        }

        public List<Student> GetStudents()
        {
            return students;
        }
    }

}
