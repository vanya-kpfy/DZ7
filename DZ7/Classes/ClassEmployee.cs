using DZ7.Enum;
using System;
using System.Collections.Generic;

namespace DZ7.Classes
{
    // Класс сотрудника
    public class Employee
    {
        public string Name { get; set; }           // Имя сотрудника
        public string Position { get; set; }       // Должность
        public Employee Boss { get; set; }         // Непосредственный начальник
        public List<Employee> Subordinates { get; set; } // Подчиненные
        public TaskType? Specialization { get; set; } // Специализация (для кого задачи)

        // Конструктор
        public Employee(string name, string position, TaskType? specialization = null)
        {
            Name = name;
            Position = position;
            Specialization = specialization;
            Subordinates = new List<Employee>();
        }

        // Метод для добавления подчиненного
        public void AddSubordinate(Employee subordinate)
        {
            subordinate.Boss = this; // Устанавливаем себя как начальника
            Subordinates.Add(subordinate);
        }

        // Метод проверки, может ли сотрудник взять задачу
        public bool CanTakeTask(TaskType taskType, Employee fromEmployee)
        {
            // Правило 1: Задачи можно брать только от прямого начальника
            if (fromEmployee != Boss && fromEmployee != this)
            {
                return false;
            }

            // Правило 2: Проверяем специализацию
            if (Specialization.HasValue && Specialization.Value != taskType)
            {
                return false;
            }

            return true;
        }

        // Метод для вывода информации о сотруднике
        public void PrintInfo()
        {
            Console.WriteLine($"{Position}: {Name}");
            if (Boss != null)
            {
                Console.WriteLine($"  Начальник: {Boss.Name}");
            }
            if (Subordinates.Count > 0)
            {
                Console.WriteLine($"  Подчиненные: {Subordinates.Count} чел.");
            }
        }
    }

}
