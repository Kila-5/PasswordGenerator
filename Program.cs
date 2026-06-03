using System;
using PasswordGenerator.Generators;
using PasswordGenerator.Models;
using PasswordGenerator.Services;
using PasswordGenerator.Utils;

namespace PasswordGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            HistoryManager history = new HistoryManager();
            SimpleGenerator simpleGen = new SimpleGenerator();
            SecureGenerator secureGen = new SecureGenerator();
            PasswordAnalyzer analyzer = new PasswordAnalyzer();
            
            bool exit = false;
            
            while (!exit)
            {
                ConsoleHelper.ShowMenu();
                string choice = Console.ReadLine();
                
                if (choice == null)
                {
                    choice = "";
                }
                
                switch (choice)
                {
                    case "1":
                        GeneratePassword(history, simpleGen, secureGen, analyzer);
                        break;
                    case "2":
                        ShowHistory(history);
                        break;
                    case "3":
                        ClearHistory(history);
                        break;
                    case "4":
                        exit = true;
                        ConsoleHelper.WriteSuccess("До свидания!");
                        break;
                    default:
                        ConsoleHelper.WriteError("Неверный выбор!");
                        ConsoleHelper.PressAnyKey();
                        break;
                }
            }
        }
        
        static void GeneratePassword(HistoryManager history, SimpleGenerator simpleGen, SecureGenerator secureGen, PasswordAnalyzer analyzer)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.WriteTitle("ГЕНЕРАЦИЯ ПАРОЛЯ");
            
            // Выбор генератора
            Console.WriteLine("Выберите генератор:");
            Console.WriteLine("1. Простой");
            Console.WriteLine("2. Криптостойкий");
            Console.Write("Ваш выбор: ");
            string genChoice = Console.ReadLine();
            
            if (genChoice == null)
            {
                genChoice = "";
            }
            
            IPasswordGenerator generator;
            if (genChoice == "1")
                generator = simpleGen;
            else
                generator = secureGen;
            
            // Параметры
            Console.WriteLine("\n--- Настройки пароля ---");
            
            Console.Write("Длина пароля (6-30): ");
            string lengthInput = Console.ReadLine();
            int length = 12;
            
            if (lengthInput != null)
            {
                if (!int.TryParse(lengthInput, out length))
                {
                    length = 12;
                }
            }
            
            if (length < 6) length = 6;
            if (length > 30) length = 30;
            
            Console.Write("Использовать строчные буквы (a-z)? (y/n): ");
            string lowerInput = Console.ReadLine();
            bool useLower = false;
            if (lowerInput != null && lowerInput.ToLower() == "y")
            {
                useLower = true;
            }
            
            Console.Write("Использовать заглавные буквы (A-Z)? (y/n): ");
            string upperInput = Console.ReadLine();
            bool useUpper = false;
            if (upperInput != null && upperInput.ToLower() == "y")
            {
                useUpper = true;
            }
            
            Console.Write("Использовать цифры (0-9)? (y/n): ");
            string digitInput = Console.ReadLine();
            bool useDigits = false;
            if (digitInput != null && digitInput.ToLower() == "y")
            {
                useDigits = true;
            }
            
            Console.Write("Использовать спецсимволы (!@#$%^&*)? (y/n): ");
            string specialInput = Console.ReadLine();
            bool useSpecial = false;
            if (specialInput != null && specialInput.ToLower() == "y")
            {
                useSpecial = true;
            }
            
            // Проверка
            if (!useLower && !useUpper && !useDigits && !useSpecial)
            {
                ConsoleHelper.WriteError("Ошибка: выберите хотя бы один тип символов!");
                ConsoleHelper.PressAnyKey();
                return;
            }
            
            // Генерация
            try
            {
                Console.WriteLine("\nГенерация пароля...");
                string password = generator.Generate(length, useLower, useUpper, useDigits, useSpecial);
                
                // Анализ сложности
                string strength = analyzer.GetStrengthLevel(password);
                double entropy = analyzer.CalculateEntropy(password);
                string crackTime = analyzer.EstimateCrackTime(entropy);
                
                // Вывод
                ConsoleHelper.WriteTitle("РЕЗУЛЬТАТ");
                ConsoleHelper.WriteSuccess($"Пароль: {password}");
                Console.WriteLine($"Генератор: {generator.GetName()}");
                Console.WriteLine($"Длина: {password.Length}");
                Console.Write("Сложность: ");
                ShowStrengthColor(strength);
                Console.WriteLine($"Энтропия: {entropy:F2} бит");
                Console.WriteLine($"Время взлома: {crackTime}");
                
                // Сохранение
                PasswordEntry entry = new PasswordEntry(password, password.Length, strength);
                history.AddEntry(entry);
                ConsoleHelper.WriteSuccess("\nПароль сохранен в историю!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteError($"Ошибка: {ex.Message}");
            }
            
            ConsoleHelper.PressAnyKey();
        }
        
        static void ShowStrengthColor(string strength)
        {
            switch (strength)
            {
                case "Ненадежный":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case "Средний":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case "Надежный":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "Максимальный":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
            }
            Console.WriteLine(strength);
            Console.ResetColor();
        }
        
        static void ShowHistory(HistoryManager history)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.WriteTitle("ИСТОРИЯ ПАРОЛЕЙ");
            
            var entries = history.GetEntries();
            if (entries.Count == 0)
            {
                ConsoleHelper.WriteError("История пуста");
            }
            else
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {entries[i]}");
                }
                Console.WriteLine($"\nВсего паролей: {entries.Count}");
            }
            
            ConsoleHelper.PressAnyKey();
        }
        
        static void ClearHistory(HistoryManager history)
        {
            ConsoleHelper.Clear();
            ConsoleHelper.WriteTitle("ОЧИСТКА ИСТОРИИ");
            Console.Write("Вы уверены? (y/n): ");
            string confirm = Console.ReadLine();
            
            bool isConfirmed = false;
            if (confirm != null && confirm.ToLower() == "y")
            {
                isConfirmed = true;
            }
            
            if (isConfirmed)
            {
                history.ClearHistory();
                ConsoleHelper.WriteSuccess("История очищена");
            }
            else
            {
                ConsoleHelper.WriteError("Очистка отменена");
            }
            
            ConsoleHelper.PressAnyKey();
        }
    }
}