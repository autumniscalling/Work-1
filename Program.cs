using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Задание 2. Классификатор температур ===");
        TemperatureClassifier();

        Console.WriteLine("\n=== Задание 3. FizzBuzz ===");
        FizzBuzz();

        Console.WriteLine("\n=== Задание 4. Ввод пароля ===");
        PasswordCheck();

        Console.WriteLine("\n=== Задание 5. Максимум и подсчёт чётных ===");
        MaxAndEven();

        Console.WriteLine("\n=== Задание 6*. Консольный банкомат ===");
        Atm();
    }

    // 2. Классификатор температур (foreach + if-else)
    static void TemperatureClassifier()
    {
        int[] temps = { -5, 0, 12, 26, 18, -1, 31 };

        foreach (int t in temps)
        {
            string advice;

            if (t < 0)
                advice = "Холодно, наденьте пуховик";
            else if (t <= 15)
                advice = "Прохладно, нужна куртка";
            else if (t <= 25)
                advice = "Тепло, хватит кофты";
            else
                advice = "Жарко, берите футболку";

            Console.WriteLine($"{t}°C — {advice}");
        }
    }

    // 3. Логика и остаток от деления (for + if-else)
    static void FizzBuzz()
    {
        for (int i = 1; i <= 30; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
                Console.WriteLine("FizzBuzz");
            else if (i % 3 == 0)
                Console.WriteLine("Fizz");
            else if (i % 5 == 0)
                Console.WriteLine("Buzz");
            else
                Console.WriteLine(i);
        }
    }

    // 4. Ввод данных с проверкой (do-while + if)
    static void PasswordCheck()
    {
        string secret = "csharp123";
        int attempts = 0;
        bool granted = false;

        do
        {
            Console.Write("Введите пароль: ");
            string input = Console.ReadLine();
            attempts++;

            if (input == secret)
            {
                Console.WriteLine("Доступ разрешён");
                granted = true;
                break;
            }

            Console.WriteLine($"Неверный пароль. Осталось попыток: {3 - attempts}");
        } while (attempts < 3);

        if (!granted)
            Console.WriteLine("Аккаунт заблокирован");
    }

    // 5. Поиск максимума и подсчёт чётных (foreach + if)
    static void MaxAndEven()
    {
        int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };

        int max = numbers[0];
        int evenSum = 0;
        int countBetween = 0;

        foreach (int n in numbers)
        {
            if (n > max)
                max = n;

            if (n % 2 == 0)
                evenSum += n;

            if (n > 10 && n < 25)
                countBetween++;
        }

        Console.WriteLine($"Самое большое число: {max}");
        Console.WriteLine($"Сумма чётных чисел: {evenSum}");
        Console.WriteLine($"Чисел больше 10 и меньше 25: {countBetween}");
    }

    // 6*. Консольный банкомат (while + switch)
    static void Atm()
    {
        int balance = 1000;

        while (true)
        {
            Console.WriteLine("\n1 — Показать баланс");
            Console.WriteLine("2 — Пополнить счёт");
            Console.WriteLine("3 — Снять наличные");
            Console.WriteLine("4 — Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"Ваш баланс: {balance}");
                    break;

                case "2":
                    Console.Write("Введите сумму пополнения: ");
                    if (int.TryParse(Console.ReadLine(), out int deposit) && deposit > 0)
                    {
                        balance += deposit;
                        Console.WriteLine($"Счёт пополнен. Баланс: {balance}");
                    }
                    else
                    {
                        Console.WriteLine("Некорректная сумма");
                    }
                    break;

                case "3":
                    Console.Write("Введите сумму для снятия: ");
                    if (int.TryParse(Console.ReadLine(), out int withdraw) && withdraw > 0)
                    {
                        if (withdraw <= balance)
                        {
                            balance -= withdraw;
                            Console.WriteLine($"Выдано: {withdraw}. Баланс: {balance}");
                        }
                        else
                        {
                            Console.WriteLine("Недостаточно средств");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Некорректная сумма");
                    }
                    break;

                case "4":
                    Console.WriteLine("Выход из программы");
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню");
                    break;
            }
        }
    }
}
