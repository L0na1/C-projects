namespace Todo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var storage = new TaskStorage("tasks.txt");
            var manager = new TaskManager(storage);
            bool isRunning = true;

            Console.WriteLine("Добро пожаловать в Todo list");

            while (isRunning)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Показать задачи");
                Console.WriteLine("2. Добавить задачу");
                Console.WriteLine("3. Отметить как выполненную");
                Console.WriteLine("4. Удалить задачу");
                Console.WriteLine("5. Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": manager.ShowTasks(); break;
                    case "2":
                        Console.Write("Введите текст задачи: ");
                        manager.AddTask(Console.ReadLine());
                        break;
                    case "3":
                        Console.Write("Введите ID задачи: ");
                        if (int.TryParse(Console.ReadLine(), out int idToggle))
                            manager.ToggleStatus(idToggle);
                        else Console.WriteLine("Нужно ввести число!");
                        break;
                    case "4":
                        Console.Write("Введите ID задачи для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int idDelete))
                            manager.DeleteTask(idDelete);
                        else Console.WriteLine("Нужно ввести число!");
                        break;
                    case "5":
                        isRunning = false;
                        Console.WriteLine("Программа завершена.");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор, попробуйте снова.");
                        break;
                }







            }
        }
    }
}
