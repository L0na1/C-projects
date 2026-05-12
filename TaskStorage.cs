using System;
using System.Collections.Generic;
using System.Text;

namespace Todo
{
    public class TaskStorage
    {

        private readonly string filePath;
        public TaskStorage(string filePath = "tasks.txt") => this.filePath = filePath;

        public List<TaskItem> Load()
        {
            var tasks = new List<TaskItem>();
            if (!File.Exists(filePath)) return tasks;

            try
            {
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                   
                    var clean = line.Trim().Replace("\ufeff", "");
                    if (string.IsNullOrEmpty(clean)) continue;

                    
                    var parts = clean.Split(new[] { '|' }, 3);
                    if (parts.Length < 2) continue; 

                    if (int.TryParse(parts[0], out int id))
                    {
                        string text = parts[1].Trim();
                        bool isDone = false;
                        if (parts.Length == 3)
                            bool.TryParse(parts[2], out isDone);

                        tasks.Add(new TaskItem(id, text) { IsDone = isDone });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
            }
            return tasks;
        }

        public void Save(List<TaskItem> tasks)
        {
            var lines = new List<string>();
            foreach (var t in tasks)
                lines.Add($"{t.Id}|{t.Text}|{t.IsDone}");
            File.WriteAllLines(filePath, lines);
        }

    }
}
