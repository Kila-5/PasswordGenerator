using System;
using System.Text;

namespace PasswordGenerator.Generators
{
    public class SimpleGenerator : IPasswordGenerator
    {
        private Random _random = new Random();

        public string Generate(int length, bool useLower, bool useUpper, bool useDigits, bool useSpecial)
        {
            string chars = "";
            
            if (useLower) chars += "abcdefghijklmnopqrstuvwxyz";
            if (useUpper) chars += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            if (useDigits) chars += "0123456789";
            if (useSpecial) chars += "!@#$%^&*()";
            
            if (chars == "")
            {
                throw new Exception("Должна быть выбрана хотя бы одна категория символов");
            }
            
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                int index = _random.Next(chars.Length);
                result.Append(chars[index]);
            }
            
            return result.ToString();
        }

        public string GetName()
        {
            return "Простой генератор";
        }
    }
}