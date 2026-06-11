using System;
using System.Collections.Generic;
using System.Linq;
namespace Praktychna1
{
    public class StudentGroup
    {
        public string GroupName { get; set; }
        public int Course { get; set; }
        public List<Student> Students { get; private set; } = new List<Student>();

        // Оголошення подій
        public event EventHandler<StudentEventArgs> StudentAdded;
        public event EventHandler<StudentEventArgs> StudentRemoved;
        public void AddStudent(Student student)
        {
            if (student == null) return;
            Students.Add(student);
            StudentAdded?.Invoke(this, new StudentEventArgs(student, "Студента додано до бази"));
        }
        public void RemoveStudent(string id)
        {
            var student = Students.FirstOrDefault(s => s.RecordBookNumber == id);
            if (student != null)
            {
                Students.Remove(student);
                StudentRemoved?.Invoke(this, new StudentEventArgs(student, "Студента видалено з групи"));
            }
        }
        // Робота з Predicate (Фільтрація)
        public List<Student> FindStudents(Predicate<Student> match)
        {
            return Students.FindAll(match);
        }
        // Робота з Action (Масові операції)
        public void ApplyToStudents(Action<Student> action)
        {
            foreach (var s in Students) action?.Invoke(s);
        }
        // Робота з Func (Звіти)
        public string GenerateReport(Func<StudentGroup, string> reportStrategy)
        {
            return reportStrategy?.Invoke(this) ?? "Звіт порожній";
        }
    }
}



