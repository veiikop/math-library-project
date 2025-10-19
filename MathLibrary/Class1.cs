using System;

namespace MathLibrary
{
    /// <summary>
    /// Библиотека математических функций для выполнения различных вычислений
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Сложение двух чисел
        /// </summary>
        /// <param name="a">Первое слагаемое</param>
        /// <param name="b">Второе слагаемое</param>
        /// <returns>Сумма a и b</returns>
        /// <example>
        /// <code>
        /// double result = Calculator.Add(5, 3); // returns 8
        /// </code>
        /// </example>
        public static double Add(double a, double b)
        {
            return a + b;
        }

        /// <summary>
        /// Вычитание двух чисел
        /// </summary>
        /// <param name="a">Уменьшаемое</param>
        /// <param name="b">Вычитаемое</param>
        /// <returns>Разность a и b</returns>
        /// <example>
        /// <code>
        /// double result = Calculator.Subtract(10, 4); // returns 6
        /// </code>
        /// </example>
        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        /// <summary>
        /// Умножение двух чисел
        /// </summary>
        /// <param name="a">Первый множитель</param>
        /// <param name="b">Второй множитель</param>
        /// <returns>Произведение a и b</returns>
        /// <example>
        /// <code>
        /// double result = Calculator.Multiply(6, 7); // returns 42
        /// </code>
        /// </example>
        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        /// <summary>
        /// Деление двух чисел
        /// </summary>
        /// <param name="a">Делимое</param>
        /// <param name="b">Делитель</param>
        /// <returns>Частное a и b</returns>
        /// <exception cref="DivideByZeroException">Выбрасывается когда делитель равен нулю</exception>
        /// <example>
        /// <code>
        /// double result = Calculator.Divide(15, 3); // returns 5
        /// </code>
        /// </example>
        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю");
            }
            return a / b;
        }

        /// <summary>
        /// Возведение числа в целую степень
        /// </summary>
        /// <param name="a">Основание</param>
        /// <param name="b">Показатель степени (целое число)</param>
        /// <returns>Результат возведения a в степень b</returns>
        /// <remarks>
        /// Поддерживает отрицательные степени. Для дробных степеней используйте Math.Pow
        /// </remarks>
        /// <example>
        /// <code>
        /// double result1 = Calculator.Power(2, 3);  // returns 8
        /// double result2 = Calculator.Power(2, -3); // returns 0.125
        /// </code>
        /// </example>
        public static double Power(double a, double b)
        {
            // Обработка особых случаев
            if (b == 0) return 1;
            if (b == 1) return a;
            if (a == 0 && b > 0) return 0;
            if (a == 0 && b < 0) throw new ArgumentException("Ноль не может быть возведен в отрицательную степень");

            bool negative = b < 0;
            int intB = (int)(negative ? -b : b);

            double result = 1;
            for (int i = 0; i < intB; i++)
            {
                result *= a;
            }

            return negative ? 1 / result : result;
        }

        /// <summary>
        /// Вычисление факториала числа
        /// </summary>
        /// <param name="n">Неотрицательное целое число</param>
        /// <returns>Факториал числа n</returns>
        /// <exception cref="ArgumentException">Выбрасывается когда n отрицательное или слишком большое</exception>
        /// <remarks>
        /// Максимальное поддерживаемое значение: 170 (ограничение типа double)
        /// </remarks>
        /// <example>
        /// <code>
        /// double result = Calculator.Factorial(5); // returns 120
        /// </code>
        /// </example>
        public static double Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал определен только для неотрицательных чисел", nameof(n));

            if (n > 170)
                throw new ArgumentException("Слишком большое число для вычисления факториала", nameof(n));

            if (n == 0 || n == 1)
                return 1;

            double result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        /// <summary>
        /// Решение квадратного уравнения ax² + bx + c = 0
        /// </summary>
        /// <param name="a">Коэффициент при x²</param>
        /// <param name="b">Коэффициент при x</param>
        /// <param name="c">Свободный член</param>
        /// <param name="x1">Первый корень уравнения (null если корней нет)</param>
        /// <param name="x2">Второй корень уравнения (null если корней нет)</param>
        /// <returns>True если уравнение имеет действительные корни, иначе False</returns>
        /// <exception cref="ArgumentException">Выбрасывается когда коэффициент a равен нулю</exception>
        /// <example>
        /// <code>
        /// bool hasRoots = Calculator.SolveQuadratic(1, -3, 2, out double? x1, out double? x2);
        /// // returns true, x1 = 2, x2 = 1
        /// </code>
        /// </example>
        public static bool SolveQuadratic(double a, double b, double c,
            out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            // Проверка коэффициента a
            if (Math.Abs(a) < 1e-15)
            {
                throw new ArgumentException("Коэффициент 'a' не может быть нулевым", nameof(a));
            }

            // Вычисление дискриминанта
            double discriminant = b * b - 4 * a * c;

            // Анализ дискриминанта
            if (discriminant < 0)
            {
                return false; // Действительных корней нет
            }

            // Вычисление квадратного корня из дискриминанта
            double sqrtD = Math.Sqrt(discriminant);

            if (Math.Abs(discriminant) < 1e-10) // discriminant == 0 с учетом погрешности
            {
                // Один корень (кратности 2)
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }
            else
            {
                // Два различных корня
                x1 = (-b + sqrtD) / (2 * a);
                x2 = (-b - sqrtD) / (2 * a);
                return true;
            }
        }

        /// <summary>
        /// Проверка числа на простоту
        /// </summary>
        /// <param name="number">Проверяемое число</param>
        /// <returns>True если число простое, иначе False</returns>
        /// <remarks>
        /// Использует оптимизированный алгоритм проверки с пропуском четных чисел
        /// </remarks>
        /// <example>
        /// <code>
        /// bool prime = Calculator.IsPrime(17); // returns true
        /// bool notPrime = Calculator.IsPrime(15); // returns false
        /// </code>
        /// </example>
        public static bool IsPrime(int number)
        {
            // Обработка особых случаев
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            // Проверка нечетных делителей до квадратного корня из числа
            int boundary = (int)Math.Sqrt(number);
            for (int i = 3; i <= boundary; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Вычисление наибольшего общего делителя (НОД) двух чисел
        /// </summary>
        /// <param name="a">Первое число</param>
        /// <param name="b">Второе число</param>
        /// <returns>НОД чисел a и b</returns>
        /// <example>
        /// <code>
        /// int gcd = Calculator.GCD(48, 18); // returns 6
        /// </code>
        /// </example>
        public static int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            // Алгоритм Евклида
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }

            return a;
        }

        /// <summary>
        /// Вычисление наименьшего общего кратного (НОК) двух чисел
        /// </summary>
        /// <param name="a">Первое число</param>
        /// <param name="b">Второе число</param>
        /// <returns>НОК чисел a и b</returns>
        /// <example>
        /// <code>
        /// int lcm = Calculator.LCM(12, 18); // returns 36
        /// </code>
        /// </example>
        public static int LCM(int a, int b)
        {
            if (a == 0 || b == 0)
                return 0;

            return Math.Abs(a * b) / GCD(a, b);
        }

        /// <summary>
        /// Вычисление площади круга
        /// </summary>
        /// <param name="radius">Радиус круга</param>
        /// <returns>Площадь круга</returns>
        /// <exception cref="ArgumentException">Выбрасывается когда радиус отрицательный</exception>
        public static double CircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным", nameof(radius));

            return Math.PI * radius * radius;
        }

        /// <summary>
        /// Конвертация температуры из Цельсия в Фаренгейт
        /// </summary>
        /// <param name="celsius">Температура в Цельсиях</param>
        /// <returns>Температура в Фаренгейтах</returns>
        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        /// <summary>
        /// Конвертация температуры из Фаренгейта в Цельсий
        /// </summary>
        /// <param name="fahrenheit">Температура в Фаренгейтах</param>
        /// <returns>Температура в Цельсиях</returns>
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        /// <summary>
        /// Вычисление гипотенузы прямоугольного треугольника
        /// </summary>
        /// <param name="a">Первый катет</param>
        /// <param name="b">Второй катет</param>
        /// <returns>Длина гипотенузы</returns>
        /// <exception cref="ArgumentException">Выбрасывается когда катеты отрицательные</exception>
        public static double Hypotenuse(double a, double b)
        {
            if (a < 0 || b < 0)
                throw new ArgumentException("Длины катетов не могут быть отрицательными");

            return Math.Sqrt(a * a + b * b);
        }

    }
}