using System;

class Program
{
        static void Main()
        {
                Console.WriteLine("=== Task Manager ===");
                TaskManager.ShowTasks();
                TaskManager.AddTask();
                TaskManager.DeleteTask();
                TaskManager.EditTask();
        }
}