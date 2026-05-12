using System;
using System.Collections.Generic;
using System.Text;

namespace Todo
{

    public class TaskManager
    {
       
        private readonly TaskStorage storage;
        private List<TaskItem> tasks;

        public TaskManager(TaskStorage storage)
        {
            this.storage = storage;
            tasks = this.storage.Load();
        }

        public void AddTask(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Ошибка: текст задачи пустой!");
                return;
            }

          
            int maxId = 0;
            foreach (var t in tasks)
            {
                if (t.Id > maxId) maxId = t.Id;
            }
            int newId = maxId + 1; 

            var newTask = new TaskItem(newId, text.Trim());
            tasks.Add(newTask);
            storage.Save(tasks);
            Console.WriteLine($"Задача #{newId} добавлена!");
        }

        public void ShowTasks()
        {
            Console.WriteLine("\nСписок задач ");
            if (tasks == null || tasks.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            foreach (var task in tasks)
            {
                string status = task.IsDone ? "[X]" : "[ ]";
                // Если текст по какой-то причине null, выводим "(пусто)"
                string displayText = string.IsNullOrEmpty(task.Text) ? "(пусто)" : task.Text;
                Console.WriteLine($"{task.Id}. {status} {displayText}");
            }
            Console.WriteLine("--------------------\n");
        }

        public void ToggleStatus(int id)
        {
            var found = FindById(id);
            if (found != null)
            {
                found.IsDone = !found.IsDone;
                storage.Save(tasks);
                Console.WriteLine($"Статус задачи #{id} изменен.");
            }
            else Console.WriteLine("Задача не найдена.");
        }

        public void DeleteTask(int id)
        {
            var found = FindById(id);
            if (found != null)
            {
                tasks.Remove(found);
                storage.Save(tasks);
                Console.WriteLine($"Задача #{id} удалена.");
            }
            else Console.WriteLine("Задача не найдена.");
        }

        private TaskItem FindById(int id)
        {
            foreach (var task in tasks)
                if (task.Id == id) return task;
            return null;
        }
    }

}
