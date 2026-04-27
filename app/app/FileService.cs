using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace app
{
    public static class FileService
    {
        private static string path = "expenses.json";

        public static void Save(List<Expense> expenses)
        {
            var json = JsonSerializer.Serialize(expenses);
            File.WriteAllText(path, json);
        }

        public static List<Expense> Load()
        {
            if (!File.Exists(path)) return new List<Expense>();
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Expense>>(json);
        }
    }
}