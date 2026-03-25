using System.Text.Json;
using ExpenseTracker.Models;

namespace ExpenseTracker.Storage
{
    public class JsonStorage
    {
        
        private readonly string _filePath;

        public JsonStorage(string filePath)
        {
            _filePath = filePath;
        }

        public List<Expense> Load()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Expense>();
            }

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Expense>>(json) ?? new List<Expense>();
        }
        public void Save(List<Expense> expenses)
        {
            var json = JsonSerializer.Serialize(expenses, new JsonSerializerOptions() { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}