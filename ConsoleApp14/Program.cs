
using System;

namespace ConsoleApp14
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("5. Возведение в квадрат");
                Console.WriteLine("0. Выход");
                Console.Write("Введите номер операции: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                double a, b;
                switch (choice)
                {
                    case "1":
                        Console.Write("Введите первое число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите второе число: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {a + b}");
                        break;
                    case "2":
                        Console.Write("Введите первое число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите второе число: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {a - b}");
                        break;
                    case "3":
                        Console.Write("Введите первое число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите второе число: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {a * b}");
                        break;
                    case "4":
                        Console.Write("Введите делимое: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите делитель: ");
                        b = double.Parse(Console.ReadLine());
                        if (b == 0)
                        {
                            Console.WriteLine("Ошибка: деление на ноль.");
                        }
                        else
                        {
                            Console.WriteLine($"Результат: {a / b}");
                        }
                        break;
                    case "5":
                        Console.Write("Введите число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {a * a}");
                        break;
                    default:
                        Console.WriteLine("Неверный ввод!");
                        break;
                }
            }
        }
    }
}
