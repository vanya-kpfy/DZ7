using DZ7.Classes;
using DZ7.Enum;
using System;

namespace DZ7
{
    internal class Program
    {
        //--------------------------------------------------------------------------------------------------//
        //                             Метод для создания иерархии сотрудников                              //
        //--------------------------------------------------------------------------------------------------//

        static Employee CreateCompanyHierarchy()
        {
            // Уровень 1: Генеральный директор
            Employee timur = new Employee("Тимур", "Генеральный директор");

            // Уровень 2: Директора
            Employee rashid = new Employee("Рашид", "Финансовый директор", TaskType.Accounting);
            Employee ilham = new Employee("О Ильхам", "Директор по автоматизации", TaskType.Management);

            timur.AddSubordinate(rashid);
            timur.AddSubordinate(ilham);

            // Уровень 3: Бухгалтерия (под Рашидом)
            Employee lukas = new Employee("Лукас", "Главный бухгалтер", TaskType.Accounting);
            rashid.AddSubordinate(lukas);

            // Уровень 3: IT отдел (под О Ильхамом)
            Employee orkadiy = new Employee("Оркадий", "Начальник IT систем", TaskType.Management);
            Employee volodya = new Employee("Володя", "Зам.начальника IT", TaskType.Management);

            ilham.AddSubordinate(orkadiy);
            ilham.AddSubordinate(volodya);

            // Уровень 4: Сектор системщиков
            Employee ilshat = new Employee("Ильшат", "Главный системщик", TaskType.Systems);
            Employee ivanich = new Employee("Иваныч", "Зам.системщика", TaskType.Systems);

            orkadiy.AddSubordinate(ilshat);
            orkadiy.AddSubordinate(ivanich);

            // Сотрудники системщиков
            Employee ilya = new Employee("Илья", "Системный администратор", TaskType.Systems);
            Employee vitya = new Employee("Витя", "Сетевой инженер", TaskType.Systems);
            Employee zhenya = new Employee("Женя", "Техник", TaskType.Systems);

            ilshat.AddSubordinate(ilya);
            ilshat.AddSubordinate(vitya);
            ilshat.AddSubordinate(zhenya);

            // Уровень 4: Сектор разработчиков
            Employee sergey = new Employee("Сергей", "Главный разработчик", TaskType.Development);
            Employee lyaysan = new Employee("Ляйсан", "Зам.разработчика", TaskType.Development);

            orkadiy.AddSubordinate(sergey);
            orkadiy.AddSubordinate(lyaysan);

            // Сотрудники разработчиков
            Employee marat = new Employee("Марат", "Программист", TaskType.Development);
            Employee dina = new Employee("Дина", "Программист", TaskType.Development);
            Employee ildar = new Employee("Ильдар", "Тестировщик", TaskType.Development);
            Employee anton = new Employee("Антон", "Аналитик", TaskType.Development);

            sergey.AddSubordinate(marat);
            sergey.AddSubordinate(dina);
            sergey.AddSubordinate(ildar);
            sergey.AddSubordinate(anton);

            return timur;
        }

        //--------------------------------------------------------------------------------------------------//
        //                              Метод для вывода иерархии компании                                  //
        //--------------------------------------------------------------------------------------------------//

        static void PrintCompanyHierarchy(Employee employee, int level = 0)
        {
            // Отступ для визуализации уровня
            string indent = new string(' ', level * 2);

            Console.WriteLine($"{indent}└─ {employee.Position}: {employee.Name}");

            // Рекурсивно выводим подчиненных
            foreach (var subordinate in employee.Subordinates)
            {
                PrintCompanyHierarchy(subordinate, level + 1);
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("================== СИСТЕМА РАСПРЕДЕЛЕНИЯ ЗАДАЧ В КОМПАНИИ ==================\n");

            // Создаем иерархию компании
            Employee ceo = CreateCompanyHierarchy();

            // Выводим структуру компании
            Console.WriteLine("СТРУКТУРА КОМПАНИИ:");
            Console.WriteLine("===================");
            PrintCompanyHierarchy(ceo);

            // СОЗДАЕМ СОТРУДНИКОВ ДЛЯ ТЕСТИРОВАНИЯ
            Console.WriteLine("\n\nСОТРУДНИКИ ДЛЯ ТЕСТИРОВАНИЯ:");
            Console.WriteLine("===========================");

            // Находим сотрудников по имени (в реальной системе был бы поиск по ID)
            Employee rashid = ceo.Subordinates[0];        // Рашид
            Employee ilham = ceo.Subordinates[1];         // О Ильхам
            Employee orkadiy = ilham.Subordinates[0];     // Оркадий
            Employee volodya = ilham.Subordinates[1];     // Володя
            Employee sergey = orkadiy.Subordinates[2];    // Сергей
            Employee lyaysan = orkadiy.Subordinates[3];   // Ляйсан
            Employee dina = sergey.Subordinates[1];       // Дина
            Employee ilshat = orkadiy.Subordinates[0];    // Ильшат
            Employee ilya = ilshat.Subordinates[0];       // Илья

            // Выводим информацию о ключевых сотрудниках
            ceo.PrintInfo();
            rashid.PrintInfo();
            ilham.PrintInfo();
            orkadiy.PrintInfo();
            sergey.PrintInfo();
            dina.PrintInfo();

            // ТЕСТИРОВАНИЕ РАСПРЕДЕЛЕНИЯ ЗАДАЧ
            Console.WriteLine("\n\nТЕСТИРОВАНИЕ РАСПРЕДЕЛЕНИЯ ЗАДАЧ:");
            Console.WriteLine("=================================");

            // ТЕСТ 1: Корректная задача - начальник дает задачу подчиненному
            Task task1 = new Task("Настроить сервер", TaskType.Systems, ilshat, ilya);
            task1.Execute();

            // ТЕСТ 2: Корректная задача - в рамках специализации
            Task task2 = new Task("Разработать новый модуль", TaskType.Development, sergey, dina);
            task2.Execute();

            // ТЕСТ 3: Некорректная задача - не тот тип задачи
            Task task3 = new Task("Починить принтер", TaskType.Systems, sergey, dina);
            task3.Execute();

            // ТЕСТ 4: Некорректная задача - не прямой начальник
            Task task4 = new Task("Обновить базу данных", TaskType.Development, ilshat, dina);
            task4.Execute();

            // ТЕСТ 5: Корректная задача - начальник отдела дает задачу
            Task task5 = new Task("Провести совещание", TaskType.Management, orkadiy, sergey);
            task5.Execute();

            // ТЕСТ 6: Сам себе задача (административная)
            Task task6 = new Task("Составить отчет", TaskType.Management, orkadiy, orkadiy);
            task6.Execute();

            // ТЕСТ 7: Задача от генерального директора
            Task task7 = new Task("Разработать стратегию", TaskType.Management, ceo, ilham);
            task7.Execute();

            // ТЕСТ 8: Нарушение иерархии - подчиненный дает задачу начальнику
            Task task8 = new Task("Подписать документы", TaskType.Management, dina, sergey);
            task8.Execute();

            Console.WriteLine("\nТестирование завершено!");
        }
    }
 }
