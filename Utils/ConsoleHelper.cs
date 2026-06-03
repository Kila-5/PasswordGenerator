using System;

namespace PasswordGenerator.Utils
{
    public static class ConsoleHelper
    {
        public static void ShowMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================");
            Console.WriteLine("       ГЕНЕРАТОР ПАРОЛЕЙ");
            Console.WriteLine("========================================");
            Console.ResetColor();
            Console.WriteLine("\n1. Сгенерировать пароль");
            Console.WriteLine("2. Показать историю");
            Console.WriteLine("3. Очистить историю");
            Console.WriteLine("4. Выход");
            Console.WriteLine("\n========================================");
            Console.Write("Выберите действие: ");
        }

        public static void PressAnyKey()
        {
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        public static void Clear()
        {
            Console.Clear();
        }

        public static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WriteSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void WriteTitle(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine(title);
            Console.WriteLine(new string('=', 50));
            Console.ResetColor();
        }
    }
}