using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibrary
{
    public class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b) 
        { 
            return a * b; 
        }

        public static double Divide(double a, double b) 
        { 
            if(b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю");
            }
            return a / b; 
        }

        public static double Power(double a, double b)
        {
            if (b == 0) return 1;
            if (b == 1) return a;

            bool negative = b < 0;
            int intB = (int)(negative ? -b : b);

            double result = 1;
            for (int i = 0; i < intB; i++)
            {
                result *= a;
            }

            return negative ? 1 / result : result;
        }

        public static double Factorial(int n)
        {
            if (n < 0)
                return -1; 

            if (n == 0 || n == 1)
                return 1;

            double result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        public static bool SolveQuadratic(double a, double b, double c,
            out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (a == 0)
            {
                if (b == 0)
                    return false;

                x1 = -c / b;
                return true;
            }

            // дискриминант
            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0)
            {
                return false; 
            }

            //  квадратный корень
            double sqrtD = 0;
            if (discriminant > 0)
            {
                double guess = discriminant / 2;
                for (int i = 0; i < 20; i++) 
                {
                    guess = (guess + discriminant / guess) / 2;
                }
                sqrtD = guess;
            }

            if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }
            else
            {
                x1 = (-b + sqrtD) / (2 * a);
                x2 = (-b - sqrtD) / (2 * a);
                return true;
            }
        }

        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }
    }
}
