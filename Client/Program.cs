using System;
using MathLibrary;

namespace MathLibraryDemo
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Math Library Demo ===\n");

            // Тест базовых операций
            Console.WriteLine("Базовые операции:");
            Console.WriteLine($"5 + 3 = {Calculator.Add(5, 3)}");
            Console.WriteLine($"10 - 4 = {Calculator.Subtract(10, 4)}");
            Console.WriteLine($"6 * 7 = {Calculator.Multiply(6, 7)}");
            Console.WriteLine($"15 / 3 = {Calculator.Divide(15, 3)}");

            // Тест степени и факториала
            Console.WriteLine("\nСтепень и факториал:");
            Console.WriteLine($"2^8 = {Calculator.Power(2, 8)}");
            Console.WriteLine($"5! = {Calculator.Factorial(5)}");

            // Тест квадратных уравнений
            Console.WriteLine("\nКвадратные уравнения:");
            TestQuadratic(1, -3, 2);   // x² - 3x + 2 = 0
            TestQuadratic(1, -2, 1);   // x² - 2x + 1 = 0
            TestQuadratic(1, 0, 1);    // x² + 1 = 0

            // Тест простых чисел
            Console.WriteLine("\nПростые числа:");
            int[] testNumbers = { 2, 3, 4, 17, 25, 29 };
            foreach (int num in testNumbers)
            {
                Console.WriteLine($"{num} - {(Calculator.IsPrime(num) ? "простое" : "составное")}");
            }

            // Тест обработки ошибок
            Console.WriteLine("\nОбработка ошибок:");
            try
            {
                Console.WriteLine($"Деление на ноль: {Calculator.Divide(5, 0)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                Console.WriteLine($"Факториал -5: {Calculator.Factorial(-5)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void TestQuadratic(double a, double b, double c)
        {
            bool hasRoots = Calculator.SolveQuadratic(a, b, c, out double? x1, out double? x2);

            if (hasRoots)
            {
                Console.WriteLine($"{a}x² + {b}x + {c} = 0 -> Корни: x1 = {x1:F2}, x2 = {x2:F2}");
            }
            else
            {
                Console.WriteLine($"{a}x² + {b}x + {c} = 0 -> Действительных корней нет");
            }
        }
    }
}