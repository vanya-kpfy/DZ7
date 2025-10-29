using System;
using System.Collections.Generic;
using System.IO;
using Tymakov_DZ7.Classes;
using Tymakov_DZ7.EnumBankScore;

namespace Tymakov_DZ7
{
    internal class Program
    {
        //--------------------------------------------------------------------------------------------------//
        //                                  МЕТОД(Ы) ДЛЯ УПРАЖНЕНИЯ 8.2                                     //
        //--------------------------------------------------------------------------------------------------//

        // Метод обращения строки
        public static string ReverseString(string text)
        {
            // Проверка на пустую строку или null
            if (string.IsNullOrEmpty(text))
                return text;

            // Создаем массив символов из строки
            char[] chars = text.ToCharArray();

            // Используем встроенную функцию для обращения массива
            Array.Reverse(chars);

            // Создаем новую строку из массива и возвращаем
            return new string(chars);
        }

        //--------------------------------------------------------------------------------------------------//
        //                                  МЕТОД(Ы) ДЛЯ УПРАЖНЕНИЯ 8.4                                     //
        //--------------------------------------------------------------------------------------------------//

        public static void CheckIFormattable(object obj)
        {
            Console.WriteLine($"\n=== Проверка объекта типа: {obj?.GetType().Name ?? "null"} ===");

            // СПОСОБ 1: Использование оператора IS
            Console.WriteLine("\n1. Проверка с оператором IS:");

            // Проверяем, реализует ли объект интерфейс IFormattable
            if (obj is IFormattable)
            {
                Console.WriteLine("Объект реализует интерфейс IFormattable");

                // Преобразуем объект к IFormattable
                IFormattable formattableObj = (IFormattable)obj;

                // ВЫЗЫВАЕМ МЕТОД ФОРМАТИРОВАНИЯ С ОБРАБОТКОЙ ИСКЛЮЧЕНИЙ
                try
                {
                    string formatted = formattableObj.ToString("G", null);
                    Console.WriteLine($"Форматированное представление: {formatted}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при форматировании: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Объект НЕ реализует интерфейс IFormattable");
            }

            // СПОСОБ 2: Использование оператора AS
            Console.WriteLine("\n2. Проверка с оператором AS:");

            // Пытаемся преобразовать объект к IFormattable
            IFormattable formattable = obj as IFormattable;

            // Проверяем, удалось ли преобразование
            if (formattable != null)
            {
                Console.WriteLine("Преобразование с 'as' успешно");

                // ВЫЗЫВАЕМ МЕТОД ФОРМАТИРОВАНИЯ С ОБРАБОТКОЙ ИСКЛЮЧЕНИЙ
                try
                {
                    string formatted = formattable.ToString("F2", null);
                    Console.WriteLine($"Форматированное представление: {formatted}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при форматировании: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Преобразование с 'as' вернуло null");
            }

            // Дополнительная информация об объекте
            Console.WriteLine("\n3. Дополнительная информация:");
            if (obj != null)
            {
                Console.WriteLine($"Обычный ToString(): {obj.ToString()}");
            }
            else
            {
                Console.WriteLine("Объект равен null");
            }
        }

        public static void TestWithDifferentTypes()
        {
            Console.WriteLine("=== ТЕСТИРОВАНИЕ НА РАЗНЫХ ТИПАХ ДАННЫХ ===");

            // Числовые типы (реализуют IFormattable)
            Console.WriteLine("\n--- Числовые типы ---");
            int number = 42;
            double pi = 3.14159;
            decimal money = 1234.56m;

            CheckIFormattable(number);
            CheckIFormattable(pi);
            CheckIFormattable(money);

            // Дата и время (реализует IFormattable)
            Console.WriteLine("\n--- Дата и время ---");
            DateTime now = DateTime.Now;
            CheckIFormattable(now);

            // Строка (НЕ реализует IFormattable)
            Console.WriteLine("\n--- Строка ---");
            string text = "Hello World";
            CheckIFormattable(text);

            // Пользовательский класс без IFormattable
            Console.WriteLine("\n--- Пользовательские классы ---");
            Person person = new Person("Иван", 25);
            CheckIFormattable(person);

            // Null
            Console.WriteLine("\n--- Null ---");
            CheckIFormattable(null);

            // Массив (НЕ реализует IFormattable)
            Console.WriteLine("\n--- Массив ---");
            int[] array = { 1, 2, 3 };
            CheckIFormattable(array);
        }

        public static void DemonstrateFormatting()
        {
            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ ФОРМАТИРОВАНИЯ ===");

            // Форматирование чисел
            double value = 1234.5678;
            IFormattable formattableValue = value as IFormattable;

            if (formattableValue != null)
            {
                Console.WriteLine($"Исходное число: {value}");
                Console.WriteLine($"Формат Currency: {formattableValue.ToString("C", null)}");
                Console.WriteLine($"Формат Fixed 2: {formattableValue.ToString("F2", null)}");
                Console.WriteLine($"Формат Number: {formattableValue.ToString("N", null)}");
                Console.WriteLine($"Формат Exponential: {formattableValue.ToString("E", null)}");
            }

            // Форматирование дат
            DateTime date = new DateTime(2024, 12, 25, 15, 30, 0);
            IFormattable formattableDate = date as IFormattable;

            if (formattableDate != null)
            {
                Console.WriteLine($"\nИсходная дата: {date}");
                Console.WriteLine($"Формат Short Date: {formattableDate.ToString("d", null)}");
                Console.WriteLine($"Формат Long Date: {formattableDate.ToString("D", null)}");
                Console.WriteLine($"Формат Full: {formattableDate.ToString("F", null)}");
                Console.WriteLine($"Формат Time: {formattableDate.ToString("T", null)}");
            }
        }

        //--------------------------------------------------------------------------------------------------//
        //                              МЕТОД(Ы) ДЛЯ ДОМАШНЕГО ЗАДАНИЯ 8.1                                  //
        //--------------------------------------------------------------------------------------------------//

        // Метод выделяет email адрес из строки
        public static void SearchMail(ref string s)
        {
            // Ищем позицию символа # в строке
            int hashIndex = s.IndexOf('#');

            // Если символ # найден
            if (hashIndex >= 0)
            {
                // Выделяем подстроку после символа #
                // +1 чтобы пропустить сам символ #
                // Trim() убирает пробелы в начале и конце
                s = s.Substring(hashIndex + 1).Trim();
            }
            else
            {
                // Если символ # не найден, очищаем строку
                s = "";
            }
        }

        // Создает пример файла с ФИО и email
        static void CreateExampleFile(string filename)
        {
            // Пример данных
            string[] exampleData = {
            "Иванов Иван Иванович # ivanov@mail.ru",
            "Петров Петр Петрович # petr@gmail.com",
            "Сидорова Мария Сергеевна # maria@yandex.ru",
            "Кузнецов Алексей # alex@company.org",
            "Смирнова Анна # anna.smirnova@mail.ru"
        };

            // Записываем данные в файл
            File.WriteAllLines(filename, exampleData);
            Console.WriteLine($"Создан пример файла: {filename}");
        }

        static void Main(string[] args)
        {

            //--------------------------------------------------------------------------------------------------//
            //                                         УПРАЖНЕНИЕ 8.1                                           //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n----------------------------->  УПРАЖНЕНИЕ 8.1  <------------------------------");

            Console.WriteLine("================= БАНКОВСКИЙ СЧЕТ =================");
            Console.WriteLine("Включая новый метод перевода денег между счетами\n");

            // СОЗДАНИЕ СЧЕТОВ С АВТОМАТИЧЕСКОЙ ГЕНЕРАЦИЕЙ НОМЕРОВ

            // Счет 1: Текущий счет с начальным балансом
            BankAccount account1 = new BankAccount(5000m, BankScore.Текущий);
            Console.WriteLine("Создан счет 1:");
            account1.PrintAccountInfo();

            // Счет 2: Сберегательный счет с начальным балансом
            BankAccount account2 = new BankAccount(10000m, BankScore.Сберегательный);
            Console.WriteLine("Создан счет 2:");
            account2.PrintAccountInfo();

            // Счет 3: Кредитный счет без начального баланса
            BankAccount account3 = new BankAccount(0m, BankScore.Кредитный);
            Console.WriteLine("Создан счет 3:");
            account3.PrintAccountInfo();

            // ДЕМОНСТРАЦИЯ ОСНОВНЫХ ОПЕРАЦИЙ

            Console.WriteLine("\n--- Демонстрация операций пополнения и снятия ---");

            // Пополнение счета 1
            account1.Deposit(1500m);

            // Снятие со счета 2
            account2.Withdraw(2000m);

            // Попытка снять больше чем есть на счете
            account1.Withdraw(10000m);

            // ДЕМОНСТРАЦИЯ НОВОГО МЕТОДА ПЕРЕВОДА

            Console.WriteLine("\n--- Демонстрация переводов между счетами ---");

            // Перевод 1: Успешный перевод
            Console.WriteLine("\n>>> Перевод 1: 1000 руб со счета 1 на счет 3");
            bool transfer1 = account1.TransferTo(account3, 1000m);
            Console.WriteLine($"Результат перевода: {(transfer1 ? "УСПЕХ" : "НЕУДАЧА")}");

            // Перевод 2: Попытка перевода недостаточной суммы
            Console.WriteLine("\n>>> Перевод 2: 5000 руб со счета 3 на счет 1 (недостаточно средств)");
            bool transfer2 = account3.TransferTo(account1, 5000m);
            Console.WriteLine($"Результат перевода: {(transfer2 ? "УСПЕХ" : "НЕУДАЧА")}");

            // Перевод 3: Успешный перевод между другими счетами
            Console.WriteLine("\n>>> Перевод 3: 2500 руб со счета 2 на счет 1");
            bool transfer3 = account2.TransferTo(account1, 2500m);
            Console.WriteLine($"Результат перевода: {(transfer3 ? "УСПЕХ" : "НЕУДАЧА")}");

            // Перевод 4: Попытка перевода отрицательной суммы
            Console.WriteLine("\n>>> Перевод 4: -500 руб со счета 1 на счет 2 (отрицательная сумма)");
            bool transfer4 = account1.TransferTo(account2, -500m);
            Console.WriteLine($"Результат перевода: {(transfer4 ? "УСПЕХ" : "НЕУДАЧА")}");

            // ИТОГОВОЕ СОСТОЯНИЕ СЧЕТОВ

            Console.WriteLine("\n--- Итоговое состояние всех счетов ---");
            account1.PrintAccountInfo();
            account2.PrintAccountInfo();
            account3.PrintAccountInfo();

            // СТАТИСТИКА

            Console.WriteLine($"\nВсего создано счетов: {BankAccount.GetLastAccountNumber()}");

            //--------------------------------------------------------------------------------------------------//
            //                                         УПРАЖНЕНИЕ 8.2                                           //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n----------------------------->  УПРАЖНЕНИЕ 8.2  <------------------------------");
            Console.WriteLine("==============================> ТЕСТИРОВАНИЕ <=================================");

            // Ввод строки
            Console.Write("Введите строку --> ");
            string text = Console.ReadLine();

            // Вывод строки
            Console.WriteLine("Обращенная строка --> " + ReverseString(text));

            //--------------------------------------------------------------------------------------------------//
            //                                         УПРАЖНЕНИЕ 8.3                                           //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n----------------------------->  УПРАЖНЕНИЕ 8.3  <------------------------------");
            Console.WriteLine("=== ПРОГРАММА ДЛЯ КОНВЕРТАЦИИ ФАЙЛА В ЗАГЛАВНЫЕ БУКВЫ ===");

            // ЗАПРАШИВАЕМ ИМЯ ФАЙЛА У ПОЛЬЗОВАТЕЛЯ
            Console.Write("Введите имя файла для чтения: ");
            string inputFileName = Console.ReadLine();

            // ПРОВЕРЯЕМ СУЩЕСТВУЕТ ЛИ ФАЙЛ
            if (!File.Exists(inputFileName))
            {
                // Если файл не существует - выводим сообщение, но НЕ завершаем программу
                Console.WriteLine($"\nОШИБКА: Файл '{inputFileName}' не существует!");
                Console.WriteLine("Продолжаем выполнение следующих упражнений...");
                // УБИРАЕМ return, чтобы программа продолжала работу
            }
            else
            {
                // СОЗДАЕМ ИМЯ ДЛЯ ВЫХОДНОГО ФАЙЛА
                string outputFileName = Path.GetFileNameWithoutExtension(inputFileName) + "_UPPERCASE" + Path.GetExtension(inputFileName);

                Console.WriteLine($"\nФайл найден! Обработка...");
                Console.WriteLine($"Входной файл: {inputFileName}");
                Console.WriteLine($"Выходной файл: {outputFileName}");

                try
                {
                    // ЧИТАЕМ СОДЕРЖИМОЕ ФАЙЛА
                    string fileContent;
                    using (StreamReader reader = new StreamReader(inputFileName))
                    {
                        fileContent = reader.ReadToEnd();
                    }

                    Console.WriteLine($"\nПрочитано {fileContent.Length} символов из файла");

                    // ПРЕОБРАЗУЕМ ТЕКСТ В ЗАГЛАВНЫЕ БУКВЫ
                    string upperCaseContent = fileContent.ToUpper();

                    // ЗАПИСЫВАЕМ РЕЗУЛЬТАТ В НОВЫЙ ФАЙЛ
                    using (StreamWriter writer = new StreamWriter(outputFileName))
                    {
                        writer.Write(upperCaseContent);
                    }

                    // ВЫВОДИМ ИНФОРМАЦИЮ ОБ УСПЕШНОМ ВЫПОЛНЕНИИ
                    Console.WriteLine($"\n УСПЕХ: Файл успешно обработан!");
                    Console.WriteLine($"Результат записан в: {outputFileName}");

                    // ПОКАЗЫВАЕМ ПРЕДПРОСМОТР РЕЗУЛЬТАТА (первые 200 символов)
                    if (upperCaseContent.Length > 0)
                    {
                        string preview = upperCaseContent.Length > 200 ? upperCaseContent.Substring(0, 200) + "..." : upperCaseContent;

                        Console.WriteLine($"\nПредпросмотр результата:");
                        Console.WriteLine(new string('-', 50));
                        Console.WriteLine(preview);
                        Console.WriteLine(new string('-', 50));
                    }
                }
                catch (Exception ex)
                {
                    // ОБРАБАТЫВАЕМ ВОЗМОЖНЫЕ ОШИБКИ ПРИ РАБОТЕ С ФАЙЛОМ
                    Console.WriteLine($"\nОШИБКА: Не удалось обработать файл!");
                    Console.WriteLine($"Сообщение об ошибке: {ex.Message}");
                }
            }

            //--------------------------------------------------------------------------------------------------//
            //                                         УПРАЖНЕНИЕ 8.4                                           //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n----------------------------->  УПРАЖНЕНИЕ 8.4  <------------------------------");

            Console.WriteLine("=== ПРОВЕРКА РЕАЛИЗАЦИИ ИНТЕРФЕЙСА IFormattable ===");
            Console.WriteLine("IFormattable позволяет форматировать объекты в строки");
            Console.WriteLine("с использованием различных форматов\n");

            // Тестируем на разных типах
            TestWithDifferentTypes();

            // Показываем форматирование
            DemonstrateFormatting();

            // Тестируем пользовательский класс с IFormattable
            Console.WriteLine("\n=== ПОЛЬЗОВАТЕЛЬСКИЙ КЛАСС С IFormattable ===");
            Product product = new Product("Ноутбук", 1500.99m);
            CheckIFormattable(product);

            // Демонстрируем форматирование продукта
            IFormattable formattableProduct = product as IFormattable;
            if (formattableProduct != null)
            {
                Console.WriteLine($"\nРазные форматы продукта:");
                Console.WriteLine($"G (общий): {formattableProduct.ToString("G", null)}");
                Console.WriteLine($"N (имя): {formattableProduct.ToString("N", null)}");
                Console.WriteLine($"P (цена): {formattableProduct.ToString("P", null)}");
                Console.WriteLine($"F (полный): {formattableProduct.ToString("F", null)}");
            }
            //--------------------------------------------------------------------------------------------------//
            //                                     ДОМАШНЕЕ ЗАДАНИЕ 8.1                                         //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n----------------------------->  ДОМАШНЕЕ ЗАДАНИЕ 8.1  <------------------------------");

            Console.WriteLine("=== ПРОГРАММА ДЛЯ ИЗВЛЕЧЕНИЯ EMAIL АДРЕСОВ ===");

            // Шаг 1: Запрашиваем имя исходного файла
            Console.Write("Введите имя файла с ФИО и email: ");
            string inputFile = Console.ReadLine();

            // Шаг 2: Проверяем существует ли файл
            if (!File.Exists(inputFile))
            {
                Console.WriteLine($"Файл {inputFile} не найден!");
                Console.WriteLine("Создаем пример файла...");

                // Создаем пример файла
                CreateExampleFile(inputFile);
            }

            // Шаг 3: Создаем имя для выходного файла
            string outputFile = "emails_" + inputFile;

            // Шаг 4: Обрабатываем файл
            try
            {
                // Список для хранения email адресов
                List<string> emails = new List<string>();

                // Читаем все строки из файла
                string[] lines = File.ReadAllLines(inputFile);

                Console.WriteLine($"\nНайдено {lines.Length} строк в файле");

                // Обрабатываем каждую строку
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        // Создаем копию строки для обработки
                        string emailLine = line;

                        // Вызываем метод для извлечения email
                        SearchMail(ref emailLine);

                        // Если email найден и не пустой, добавляем в список
                        if (!string.IsNullOrWhiteSpace(emailLine))
                        {
                            emails.Add(emailLine);
                            Console.WriteLine($"Найден email: {emailLine}");
                        }
                    }
                }

                // Шаг 5: Записываем результат в новый файл
                File.WriteAllLines(outputFile, emails);

                Console.WriteLine($"\n Готово! Создан файл: {outputFile}");
                Console.WriteLine($"Найдено email адресов: {emails.Count}");

                // Показываем содержимое нового файла
                if (emails.Count > 0)
                {
                    Console.WriteLine("\nСодержимое нового файла:");
                    Console.WriteLine("------------------------");
                    foreach (string email in emails)
                    {
                        Console.WriteLine(email);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //--------------------------------------------------------------------------------------------------//
            //                                     ДОМАШНЕЕ ЗАДАНИЕ 8.2                                         //
            //--------------------------------------------------------------------------------------------------//

            Console.WriteLine("\n=== СПИСОК ПЕСЕН ===");

            // Создаем список песен
            List<Song> songs = new List<Song>();

            // ПЕСНЯ 1
            Song song1 = new Song();
            song1.SetName("Белая ночь");
            song1.SetAuthor("Кино");
            song1.SetPrev(null); // Первая песня, предыдущей нет
            songs.Add(song1);

            // ПЕСНЯ 2
            Song song2 = new Song();
            song2.SetName("Группа крови");
            song2.SetAuthor("Кино");
            song2.SetPrev(song1); // Предыдущая песня - song1
            songs.Add(song2);

            // ПЕСНЯ 3
            Song song3 = new Song();
            song3.SetName("Yesterday");
            song3.SetAuthor("The Beatles");
            song3.SetPrev(song2); // Предыдущая песня - song2
            songs.Add(song3);

            // ПЕСНЯ 4
            Song song4 = new Song();
            song4.SetName("Группа крови");
            song4.SetAuthor("КИНО"); // Тот же исполнитель, но в другом регистре
            song4.SetPrev(song3); // Предыдущая песня - song3
            songs.Add(song4);

            // ВЫВОДИМ ИНФОРМАЦИЮ О ВСЕХ ПЕСНЯХ В ЦИКЛЕ
            Console.WriteLine("--- ВСЕ ПЕСНИ В СПИСКЕ ---");
            for (int i = 0; i < songs.Count; i++)
            {
                Console.WriteLine($"Песня {i + 1}:");
                songs[i].PrintInfo();
            }

            // СРАВНИВАЕМ ПЕРВУЮ И ВТОРУЮ ПЕСНИ
            Console.WriteLine("\n--- СРАВНЕНИЕ ПЕСЕН ---");

            // Сравниваем song1 и song2
            bool areEqual1 = song1.Equals(song2);
            Console.WriteLine($"Песня 1 и Песня 2 одинаковые: {areEqual1}");
            Console.WriteLine($"Песня 1: {song1.Title()}");
            Console.WriteLine($"Песня 2: {song2.Title()}");

            // Сравниваем song2 и song4 (одинаковые названия и авторы)
            bool areEqual2 = song2.Equals(song4);
            Console.WriteLine($"\nПесня 2 и Песня 4 одинаковые: {areEqual2}");
            Console.WriteLine($"Песня 2: {song2.Title()}");
            Console.WriteLine($"Песня 4: {song4.Title()}");

            // ДОПОЛНИТЕЛЬНАЯ ИНФОРМАЦИЯ
            Console.WriteLine("\n--- ДОПОЛНИТЕЛЬНАЯ ИНФОРМАЦИЯ ---");

            // Выводим все названия песен
            Console.WriteLine("Названия всех песен:");
            foreach (Song song in songs)
            {
                Console.WriteLine($"- {song.Title()}");
            }

            // Проверяем связи между песнями
            Console.WriteLine("\nСвязи между песнями:");
            for (int i = 1; i < songs.Count; i++)
            {
                Console.WriteLine($"{songs[i].name} ← {songs[i].prev.name}");
            }
        }
    }
}

