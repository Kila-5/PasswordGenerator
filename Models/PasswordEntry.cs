using System;

namespace PasswordGenerator.Models
{
    public class PasswordEntry
    {
        public string Password { get; set; }
        public string Date { get; set; }
        public int Length { get; set; }
        public string Strength { get; set; }

        public PasswordEntry(string password, int length, string strength)
        {
            Password = password;
            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Length = length;
            Strength = strength;
        }

        public override string ToString()
        {
            return $"[{Date}] Длина: {Length} | {Strength} | {Password}";
        }
    }
}