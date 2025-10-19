using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathLibrary;

namespace Client
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы MathLibrary.dll ===\n");
            double x = 10, y = 4, a = 1;
            double? root1, root2;
            int z = 5;
            
            // все методы
            Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x,y)}");
            Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}");
            Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");
            Console.WriteLine($"Возведение в степень: {x} ^ {y} = {Calculator.Power(x, y)}");
            Console.WriteLine($"Факториал: {z}! = {Calculator.Factorial(z)}");

            bool hasRoots = Calculator.SolveQuadratic(a, x, y, out root1, out root2);
            Console.WriteLine($"Решение квадратного уравнения: \"{a}x^2 + {x}x + {y} = . " +
                $"Корни есть -> {hasRoots}, x1 = {root1}, x2 = {root2}\" ");


            //обработчик ошибок деления на ноль
            try
            {
                Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, 0)}");
            }
            catch (DivideByZeroException ex) 
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\n --- Проверка чисел на простоту ---");

            //массив целых чисел
            int[] numberToCheck = { 1, 2, 3, 4, 5, 17, 43, 65, 98};

            foreach (int num in numberToCheck)
            {
                bool isPrime = Calculator.IsPrime(num);
                Console.WriteLine($" Число {num} является простым? -> {isPrime}");
            }
        }
    }
}