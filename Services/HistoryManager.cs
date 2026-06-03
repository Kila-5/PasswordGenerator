using System;
using System.Collections.Generic;
using System.IO;
using PasswordGenerator.Models;

namespace PasswordGenerator.Services
{
    public class HistoryManager
    {
        private string _filePath;
        private List<PasswordEntry> _entries;

        public HistoryManager()
        {
            _filePath = "history.txt";
            _entries = new List<PasswordEntry>();
            LoadHistory();
        }

        public void LoadHistory()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(_filePath);
                    foreach (string line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] parts = line.Split('|');
                            if (parts.Length == 4)
                            {
                                PasswordEntry entry = new PasswordEntry(parts[3], int.Parse(parts[2]), parts[1]);
                                entry.Date = parts[0];
                                _entries.Add(entry);
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    _entries = new List<PasswordEntry>();
                }
            }
        }

        public void SaveHistory()
        {
            try
            {
                List<string> lines = new List<string>();
                foreach (var entry in _entries)
                {
                    lines.Add($"{entry.Date}|{entry.Strength}|{entry.Length}|{entry.Password}");
                }
                File.WriteAllLines(_filePath, lines);
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка сохранения истории");
            }
        }

        public void AddEntry(PasswordEntry entry)
        {
            _entries.Add(entry);
            SaveHistory();
        }

        public List<PasswordEntry> GetEntries()
        {
            return _entries;
        }

        public void ClearHistory()
        {
            _entries.Clear();
            SaveHistory();
        }

        public int GetCount()
        {
            return _entries.Count;
        }
    }
}