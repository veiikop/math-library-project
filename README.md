# Math Library

Библиотека математических функций для различных вычислений.

## Возможности

- Базовые арифметические операции (сложение, вычитание, умножение, деление)
- Возведение в степень
- Вычисление факториала
- Решение квадратных уравнений
- Проверка чисел на простоту

## Примеры использования

```csharp
// Базовые операции
double sum = Calculator.Add(5, 3); // 8
double product = Calculator.Multiply(4, 2.5); // 10

// Степень и факториал
double power = Calculator.Power(2, 3); // 8
double factorial = Calculator.Factorial(5); // 120

// Квадратное уравнение
bool hasRoots = Calculator.SolveQuadratic(1, -3, 2, out double? x1, out double? x2);
// x1 = 2, x2 = 1

// Проверка на простоту
bool isPrime = Calculator.IsPrime(17); // true
