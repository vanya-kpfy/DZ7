using DZ7.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ7.Classes
{
    // Класс задачи
    public class Task
    {
        public string Description { get; set; }    // Описание задачи
        public TaskType Type { get; set; }         // Тип задачи
        public Employee From { get; set; }         // Кто дает задачу
        public Employee To { get; set; }           // Кому дают задачу

        // Конструктор
        public Task(string description, TaskType type, Employee from, Employee to)
        {
            Description = description;
            Type = type;
            From = from;
            To = to;
        }

        // Метод для выполнения задачи
        public void Execute()
        {
            Console.WriteLine($"\nЗадача: '{Description}'");
            Console.WriteLine($"От: {From.Name} ({From.Position})");
            Console.WriteLine($"Кому: {To.Name} ({To.Position})");

            // Проверяем, может ли сотрудник взять задачу
            if (To.CanTakeTask(Type, From))
            {
                Console.WriteLine("Задача принята!");
            }
            else
            {
                Console.WriteLine("Задача ОТКЛОНЕНА!");
                Console.WriteLine("Причина: нарушение иерархии или специализации");
            }
        }
    }
}
