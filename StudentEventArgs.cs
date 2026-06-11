using System;
namespace Praktychna1
{
    // Клас для передачі даних про студента в подіях
    public class StudentEventArgs : EventArgs
    {
        public Student Student { get; }
        public string Message { get; }
        public StudentEventArgs(Student student, string message)
        {
            Student = student;
            Message = message;
        }
    }
}
