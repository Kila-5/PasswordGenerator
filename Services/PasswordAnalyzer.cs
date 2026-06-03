using System;
using System.Linq;

namespace PasswordGenerator.Services
{
    public class PasswordAnalyzer
    {
        public string GetStrengthLevel(string password)
        {
            bool hasLower = false;
            bool hasUpper = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            
            foreach (char c in password)
            {
                if (char.IsLower(c)) hasLower = true;
                else if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true;
            }
            
            int categories = 0;
            if (hasLower) categories++;
            if (hasUpper) categories++;
            if (hasDigit) categories++;
            if (hasSpecial) categories++;
            
            if (password.Length < 8 || categories <= 1)
                return "Ненадежный";
            else if (password.Length < 10 || categories <= 2)
                return "Средний";
            else if (password.Length < 14 || categories <= 3)
                return "Надежный";
            else
                return "Максимальный";
        }

        public double CalculateEntropy(string password)
        {
            int poolSize = 0;
            
            if (password.Any(char.IsLower)) poolSize += 26;
            if (password.Any(char.IsUpper)) poolSize += 26;
            if (password.Any(char.IsDigit)) poolSize += 10;
            if (password.Any(c => !char.IsLetterOrDigit(c))) poolSize += 32;
            
            if (poolSize == 0) return 0;
            
            return Math.Log2(Math.Pow(poolSize, password.Length));
        }

        public string EstimateCrackTime(double entropy)
        {
            if (entropy < 40) return "Мгновенно";
            if (entropy < 50) return "Несколько секунд";
            if (entropy < 60) return "Несколько минут";
            if (entropy < 70) return "Несколько часов";
            if (entropy < 80) return "Несколько дней";
            if (entropy < 90) return "Несколько лет";
            return "Миллиарды лет";
        }
    }
}