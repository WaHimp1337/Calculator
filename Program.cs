using System;
using System.Globalization;
class Program {
    static void Main(string[] args) {
        while (true)
        {
            Console.WriteLine("=== Calculator ===");
            Console.WriteLine("1. Сложение");
            Console.WriteLine("2. Вычитание");
            Console.WriteLine("3. Умножение");
            Console.WriteLine("4. Деление");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();


            switch (choice)
            {
                case "0":
                    return;

                case "1":
                    {
                        Console.Write("Введите первое число: ");
                        if (!TryParseNumber(Console.ReadLine(), out double a))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.Write("Введите второе число: ");
                        if (!TryParseNumber(Console.ReadLine(), out double b))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.WriteLine($"Результат: {Addition(a, b)}");
                        break;
                    }

                case "2":
                    {
                        Console.Write("Введите первое число: ");
                        if (!TryParseNumber(Console.ReadLine(), out double a))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.Write("Введите второе число: ");
                        if (!TryParseNumber(Console.ReadLine(), out double b))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.WriteLine($"Результат: {Subtraction(a, b)}");
                        break;
                    }

                case "3":
                    {
                        Console.Write("Введите первое число: ");
                        if (!TryParseNumber(Console.ReadLine(), out double a))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.Write("Введите второе число: ");
                        if (!TryParseNumber(Console.ReadLine(), out double b))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.WriteLine($"Результат: {Multiplication(a, b)}");
                        break;
                    }

                case "4":
                    {
                        Console.Write("Введите первое число: ");
                        if (!TryParseNumber(Console.ReadLine(), out double a))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.Write("Введите второе число: ");
                        if (!TryParseNumber(Console.ReadLine(), out double b))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        if (b == 0)
                        {
                            Console.WriteLine("Ошибка: деление на ноль невозможно");
                            break;
                        }

                        Console.WriteLine($"Результат: {Division(a, b)}");
                        break;
                    }
                default:
                    Console.WriteLine("Ошибка: такого пункта меню нет");
                    break;
            }


            Console.WriteLine();
        }
    }
    static double Addition(double a, double b) {
        return a + b;
    }
    static double Subtraction(double a, double b) {
        return a - b;
    }
    static double Multiplication(double a, double b) {
        return a * b;
    }
    static double Division(double a, double b) {
        return a / b;
    }
    static bool TryParseNumber(string? input, out double value) {
        input = input?.Replace(',', '.');

        if (!double.TryParse(
            input,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value))
        {
            return false;
        }

        return double.IsFinite(value);
    }
}
