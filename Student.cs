using System;
using System.Collections.Generic;
using System.Linq;
namespace Praktychna1
{
    public class Student
    {
        private string _fullName;
        private string _recordBookNumber;

        private double _averageGrade;
        // Подія, що спрацьовує при зміні середнього балу
        public event Action<double> AverageGradeChanged;
        public required string FullName { get; set; }
        public required string RecordBookNumber { get; set; }
        public DateTime DateOfBirth { get; init; }
        public double AverageGrade
        {
            get => _averageGrade;
            private set
            {
                if (Math.Abs(_averageGrade - value) > 0.001)
                {
                    _averageGrade = value;
                    AverageGradeChanged?.Invoke(_averageGrade);
                }
            }
        }
        // Журнал оцінок (інтеграція з ПР №1)
        public GradeJournal Journal { get; } = new GradeJournal();
        // Метод для оновлення балу через журнал
        public void UpdateFromJournal()
        {
            AverageGrade = Journal.CalculateAverage();
        }
        public string GetInfo() => $"[{RecordBookNumber}] {FullName} - бал: {AverageGrade}";
    }
}
