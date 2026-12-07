using System;

namespace Projeqt.Models
{
    public class StudentException : Exception
    {
        public StudentException(string message)
            : base(message)
        {
        }
    }

    public class DuplicateStudentException : StudentException
    {
        public DuplicateStudentException(string message)
            : base(message)
        {
        }
    }

    public class StudentNotFoundException : StudentException
    {
        public StudentNotFoundException(string message)
            : base(message)
        {
        }
    }
}