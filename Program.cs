using System;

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
                case "1":
                    {
                        Console.Write("Введите первое число: ");
                        if (!double.TryParse(Console.ReadLine(), out double a))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.Write("Введите второе число: ");
                        if (!double.TryParse(Console.ReadLine(), out double b))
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
                        if (!double.TryParse(Console.ReadLine(), out double a))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.Write("Введите второе число: ");
                        if (!double.TryParse(Console.ReadLine(), out double b))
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
                        if (!double.TryParse(Console.ReadLine(), out double a))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.Write("Введите второе число: ");
                        if (!double.TryParse(Console.ReadLine(), out double b))
                        {
                            Console.WriteLine("Ошибка: введите число");
                            break;
                        }

                        Console.WriteLine($"Результат: {Multiplication(a, b)}");
                        break;
                    }

                case "4":
                    Console.WriteLine("Функция ещё не реализована");
                    break;

                case "0":
                    Console.WriteLine("Выход из программы");
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню");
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
}
