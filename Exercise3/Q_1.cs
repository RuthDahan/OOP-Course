using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise3
{
    
    public delegate double BinaryOperation(double a, double b);

    public class Q1
    {
        public static double Add(double a, double b) => a + b;
        public static double Multiply(double a, double b) => a * b;
        public static double Subtract(double a, double b) => a - b;

        public static double ApplyOperation(BinaryOperation bop, double a, double b)
        {
            return bop(a, b);
        }

        public static void Run()
        {
            Console.WriteLine("--- Question 1 ---");
            double x = 10.5, y = 5.5;

            // שימוש ב-Delegate
            Console.WriteLine($"{x} + {y} = {ApplyOperation(Add, x, y)}");
            Console.WriteLine($"{x} * {y} = {ApplyOperation(Multiply, x, y)}");
            Console.WriteLine($"{x} - {y} = {ApplyOperation(Subtract, x, y)}");
        }
    }
}
