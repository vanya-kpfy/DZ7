using System;

namespace Tymakov_DZ7.Classes
{
    // Класс Песня
    class Song
    {
        // Поля класса
        public string name;     // название песни
        public string author;   // автор песни
        public Song prev;       // связь с предыдущей песней в списке

        // Метод для заполнения названия песни
        public void SetName(string songName)
        {
            name = songName;
        }

        // Метод для заполнения автора песни
        public void SetAuthor(string songAuthor)
        {
            author = songAuthor;
        }

        // Метод для установки предыдущей песни
        public void SetPrev(Song previousSong)
        {
            prev = previousSong;
        }

        // Метод для вывода информации о песне
        public void PrintInfo()
        {
            Console.WriteLine($"Песня: {name}");
            Console.WriteLine($"Исполнитель: {author}");

            // Проверяем есть ли предыдущая песня
            if (prev != null)
            {
                Console.WriteLine($"Предыдущая песня: {prev.name}");
            }
            else
            {
                Console.WriteLine("Предыдущая песня: нет");
            }
            Console.WriteLine("----------------------");
        }

        // Метод который возвращает название + исполнитель
        public string Title()
        {
            return $"{name} - {author}";
        }

        // Метод для сравнения двух песен
        public override bool Equals(object obj)
        {
            // Проверяем что объект не null и того же типа
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            // Преобразуем объект к типу Song
            Song otherSong = (Song)obj;

            // Сравниваем названия и авторов
            // StringComparison.OrdinalIgnoreCase - игнорирует регистр букв
            return string.Equals(name, otherSong.name, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(author, otherSong.author, StringComparison.OrdinalIgnoreCase);
        }
    }
}
