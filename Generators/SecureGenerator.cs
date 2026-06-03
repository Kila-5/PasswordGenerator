using System;
using System.Security.Cryptography;
using System.Text;

namespace PasswordGenerator.Generators
{
    public class SecureGenerator : IPasswordGenerator
    {
        private RandomNumberGenerator _rng = RandomNumberGenerator.Create();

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
                int index = GetRandomNumber(0, chars.Length);
                result.Append(chars[index]);
            }
            
            return result.ToString();
        }

        private int GetRandomNumber(int min, int max)
        {
            byte[] data = new byte[4];
            _rng.GetBytes(data);
            int value = BitConverter.ToInt32(data, 0);
            value = Math.Abs(value);
            return min + (value % (max - min));
        }

        public string GetName()
        {
            return "Криптостойкий генератор";
        }
    }
}