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

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Функция ещё не реализована");
                    break;

                case "2":
                    Console.WriteLine("Функция ещё не реализована");
                    break;

                case "3":
                    Console.WriteLine("Функция ещё не реализована");
                    break;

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
}
