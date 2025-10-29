using System;

namespace Tymakov_DZ7.Classes
{
    //--------------------------------------------------------------------------------------------------//
    //                               Класс БЕЗ интерфейса IFormattable                                  //
    //--------------------------------------------------------------------------------------------------//
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Обычный метод ToString
        public override string ToString()
        {
            return $"{Name}, {Age} лет";
        }
    }

    //--------------------------------------------------------------------------------------------------//
    //                               Класс С интерфейса IFormattable                                    //
    //--------------------------------------------------------------------------------------------------//
    public class Product : IFormattable
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        // Реализация метода из интерфейса IFormattable
        public string ToString(string format, IFormatProvider formatProvider)
        {
            // Проверяем формат
            if (string.IsNullOrEmpty(format))
            {
                format = "G"; // Формат по умолчанию
            }

            // Обрабатываем разные форматы с помощью switch
            switch (format.ToUpper())
            {
                case "G": // Общий формат
                    return $"{Name} - {Price.ToString("C", formatProvider)}"; // Используем formatProvider
                case "N": // Только имя
                    return Name;
                case "P": // Только цена
                    return Price.ToString("C", formatProvider); // Используем formatProvider
                case "F": // Полный формат
                    return $"{Name} | Цена: {Price.ToString("C", formatProvider)}"; // Используем formatProvider
                default: // Неизвестный формат
                    throw new FormatException($"Неизвестный формат: {format}");
            }
        }

        // Обычный метод ToString
        public override string ToString()
        {
            return ToString("G", null);
        }
    }
}
