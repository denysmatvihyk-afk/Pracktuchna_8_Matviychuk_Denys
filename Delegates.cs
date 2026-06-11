using System;
namespace Praktychna1
{
    public class Delegates
    {
        // Делегат для операцій над одним студентом
        public delegate void StudentOperation(Student student);
        // Делегат для операцій над групою
        public delegate string GroupOperation(StudentGroup group);
        // Делегат для математичного калькулятора (Варіант 5)
        public delegate double MathOperation(double x, double y);
    }
}
