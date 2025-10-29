using System;
using Tymakov_DZ7.EnumBankScore;

namespace Tymakov_DZ7.Classes
{
    internal class BankAccount
    {
        // Статическая переменная для генерации уникальных номеров счетов
        private static long _lastAccountNumber = 1;

        // Закрытые поля класса
        private string _accountNumber;     // Номер счета
        private decimal _balance;          // Баланс
        private BankScore _accountType;  // Тип счета

        // Статический метод для генерации следующего номера счета
        private static long GenerateNextAccountNumber()
        {
            _lastAccountNumber++;  // Увеличиваем статическую переменную
            return _lastAccountNumber;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                         КОНСТРУКТОРЫ                                             //
        //--------------------------------------------------------------------------------------------------//

        // Конструктор по умолчанию
        public BankAccount()
        {
            _accountNumber = GenerateNextAccountNumber().ToString();  // Автогенерация номера
            _balance = 0;                                             // Начальный баланс 0
            _accountType = BankScore.Текущий;                         // Тип по умолчанию
        }

        // Конструктор с параметрами (без номера счета)
        public BankAccount(decimal balance, BankScore accountType)
        {
            _accountNumber = GenerateNextAccountNumber().ToString();  // Автогенерация номера
            _balance = balance;
            _accountType = accountType;
        }

        // Конструктор с полным набором параметров
        public BankAccount(string accountNumber, decimal balance, BankScore accountType)
        {
            // Проверка валидности номера счета
            if (string.IsNullOrEmpty(accountNumber)) throw new ArgumentException("Номер счета не может быть пустым");

            // Проверка что номер счета состоит только из цифр
            foreach (char c in accountNumber)
            {
                if (!char.IsDigit(c)) throw new ArgumentException("Номер счета должен содержать только цифры");
            }
            _accountNumber = accountNumber;
            _balance = balance;
            _accountType = accountType;
        }

        //--------------------------------------------------------------------------------------------------//
        //                               МЕТОД ДЛЯ ЗАПОЛНЕНИЯ ДАННЫХ (СЕТТЕРЫ)                              //
        //--------------------------------------------------------------------------------------------------//

        // Установить баланс и тип счета
        public void SetBalanceBankScore(decimal balance, BankScore accountType)
        {
            if (balance < 0) throw new ArgumentException("Баланс не может быть отрицательным");
            _balance = balance;
            _accountType = accountType;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                  МЕТОДЫ ДЛЯ ОПЕРАЦИЙ СО СЧЁТОМ                                   //
        //--------------------------------------------------------------------------------------------------//

        // Пополнить счет
        public bool Deposit(decimal amount)
        {
            // Проверка что сумма пополнения положительная
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма пополнения должна быть положительной. Запрошенная сумма: {amount}");
                return false;
            }
            // Увеличиваем баланс
            _balance += amount;
            Console.WriteLine($"Успешно пополнено: {amount}. Новый баланс: {_balance}");
            return true;
        }

        // Снять со счета
        public bool Withdraw(decimal amount)
        {
            // Проверка что сумма снятия положительная
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма снятия должна быть положительной. Запрошенная сумма: {amount}");
                return false;
            }

            // Проверка что достаточно средств
            if (amount > _balance)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств. Запрошено: {amount}, доступно: {_balance}");
                return false;
            }
            // Уменьшаем баланс
            _balance -= amount;
            Console.WriteLine($"Успешно снято: {amount}. Новый баланс: {_balance}");
            return true;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                         ПЕРЕВОД ДЕНЕГ                                            //
        //--------------------------------------------------------------------------------------------------//

        public bool TransferTo(BankAccount targetAccount, decimal amount)
        {
            Console.WriteLine($"\n=== Попытка перевода {amount} ===");
            Console.WriteLine($"Со счета: {this._accountNumber}");
            Console.WriteLine($"На счет: {targetAccount._accountNumber}");

            // Проверка что сумма перевода положительная
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма перевода должна быть положительной");
                return false;
            }

            // Проверка что на текущем счете достаточно средств
            if (amount > this._balance)
            {
                Console.WriteLine($"Ошибка: Недостаточно средств для перевода. Запрошено: {amount}, доступно: {this._balance}");
                return false;
            }

            // Проверка что целевой счет существует
            if (targetAccount == null)
            {
                Console.WriteLine("Ошибка: Целевой счет не существует");
                return false;
            }

            //--------------------------------------------------------------------------------------------------//
            //                                     ВЫПОЛНЕНИЕ ПЕРЕВОДА:                                         //
            //--------------------------------------------------------------------------------------------------//

            // 1. Снимаем деньги с текущего счета
            this._balance -= amount;

            // 2. Кладем деньги на целевой счет
            targetAccount._balance += amount;
            Console.WriteLine($"Перевод успешно выполнен!");
            Console.WriteLine($"Списано с {this._accountNumber}: {amount}");
            Console.WriteLine($"Зачислено на {targetAccount._accountNumber}: {amount}");
            Console.WriteLine($"Баланс счета {this._accountNumber}: {this._balance}");
            Console.WriteLine($"Баланс счета {targetAccount._accountNumber}: {targetAccount._balance}");
            return true;
        }

        //--------------------------------------------------------------------------------------------------//
        //                                 МЕТОДЫ ДЛЯ ЧТЕНИЯ ДАННЫХ (ГЕТТЕРЫ)                               //
        //--------------------------------------------------------------------------------------------------//

        // Получить номер счета
        public string GetAccountNumber()
        {
            return _accountNumber;
        }

        // Получить баланс
        public decimal GetBalance()
        {
            return _balance;
        }

        // Получить тип счета
        public BankScore GetAccountType()
        {
            return _accountType;
        }

        // Статический метод для получения последнего использованного номера счета
        public static long GetLastAccountNumber()
        {
            return _lastAccountNumber;
        }

        // МЕТОДЫ ДЛЯ ВЫВОДА ИНФОРМАЦИИ
        //--------------------------------------------------------------------------------------------------//
        //                                    МЕТОД ДЛЯ ВЫВОДА ИНФОРМАЦИИ                                   //
        //--------------------------------------------------------------------------------------------------//

        // Вывести информацию о счете
        public void PrintAccountInfo()
        {
            Console.WriteLine("\n============= Информация о банковском счете =============");
            Console.WriteLine($"\t\tНомер счета: {_accountNumber}");
            Console.WriteLine($"\t\tБаланс: {_balance}");
            Console.WriteLine($"\t\tТип счета: {_accountType}");
            Console.WriteLine("===========================================================");
        }

        // Переопределение метода ToString()
        public override string ToString()
        {
            return $"Счет: {_accountNumber}, Баланс: {_balance}, Тип: {_accountType}";
        }
    }
}
