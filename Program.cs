// // PrintLine();

// // static void PrintLine()
// // {
// //     Console.WriteLine("^_^");
// // }
// // === Шаг 2: параметры и return ===

// // Задание 2.1
// Console.WriteLine("Max(3, 5) = " + Max(3, 5));
// Console.WriteLine("Max(10, 2) = " + Max(10, 2));
// Console.WriteLine("Max(-7, -3) = " + Max(-7, -3));
// Console.WriteLine("Max(4, 4) = " + Max(4, 4));

// // Задание 2.2
// Console.WriteLine("IsEven(4) = " + IsEven(4));
// Console.WriteLine("IsEven(7) = " + IsEven(7));
// Console.WriteLine("IsEven(0) = " + IsEven(0));


// static void PrintLine()
// {
//     Console.WriteLine("^_^");
// }

// static int Sum(int a, int b)
// {
//     return a + b;
// }

// // Задание 2.1
// static int Max(int a, int b)
// {
//     if (a > b)
//     {
//         return a;
//     }
//     else
//     {
//         return b;
//     }
// }

// // Задание 2.2
// static bool IsEven(int n)
// {
//     return n % 2 == 0;
// }
// === Шаг 3: методы и массивы ===

// int[] arr = { 120, 45, 300, 80, 15, 210 };
// Console.WriteLine("Average = " + Average(arr));
// Console.WriteLine("CountGreater(arr, 100) = " + CountGreater(arr, 100));
// Console.WriteLine("CountGreater(arr, 50) = " + CountGreater(arr, 50));


// static double Average(int[] arr)
// {
//     int sum = 0;
//     for (int i = 0; i < arr.Length; i++)
//     {
//         sum = sum + arr[i];
//     }
//     return (double)sum / arr.Length;
// }

// static int CountGreater(int[] arr, int limit)
// {
//     int count = 0;
//     for (int i = 0; i < arr.Length; i++)
//     {
//         if (arr[i] > limit)
//         {
//             count = count + 1;
//         }
//     }
//     return count;
// }
// double c1 = 0;
// double f1 = ToFahrenheit(c1);
// Console.WriteLine($"{c1} °C = {f1} °F");

// double c2 = 100;
// double f2 = ToFahrenheit(c2);
// Console.WriteLine($"{c2} °C = {f2} °F");

// double c3 = 37;
// double f3 = ToFahrenheit(c3);
// Console.WriteLine($"{c3} °C = {f3} °F");
// === Задание 5: факториал и простое число ===
// Console.WriteLine("Factorial(5) = " + Factorial(5));
// Console.WriteLine("Factorial(0) = " + Factorial(0));

// Console.Write("Простые числа от 2 до 50: ");
// for (int i = 2; i <= 50; i++)
// {
//     if (IsPrime(i))
//     {
//         Console.Write(i + " ");
//     }
// }
// Console.WriteLine();
// === Задание 6: ввод с проверкой ===
// int num1 = ReadPositive("Введите первое положительное число: ");
// int num2 = ReadPositive("Введите второе положительное число: ");
// Console.WriteLine("Сумма: " + (num1 + num2));
// === ИТОГОВАЯ ЗАДАЧА: Меню-калькулятор ===
int choice;
do
{
    Console.WriteLine();
    Console.WriteLine("1 - Сложить два числа");
    Console.WriteLine("2 - Найти максимум из двух");
    Console.WriteLine("3 - Факториал числа");
    Console.WriteLine("0 - Выход");
    Console.Write("Выберите пункт: ");

    if (!int.TryParse(Console.ReadLine(), out choice))
    {
        choice = -1;
    }

    switch (choice)
    {
        case 1:
            int a = ReadPositive("Первое число: ");
            int b = ReadPositive("Второе число: ");
            Console.WriteLine("Сумма: " + Sum(a, b));
            break;

        case 2:
            int x = ReadPositive("Первое число: ");
            int y = ReadPositive("Второе число: ");
            Console.WriteLine("Максимум: " + Max(x, y));
            break;

        case 3:
            int n = ReadPositive("Число: ");
            Console.WriteLine("Факториал: " + Factorial(n));
            break;

        case 0:
            Console.WriteLine("До свидания!");
            break;

        default:
            Console.WriteLine("Нет такого пункта");
            break;
    }
} while (choice != 0);


// ================= МЕТОДЫ (внизу) =================

static int Sum(int a, int b)
{
    return a + b;
}

static int Max(int a, int b)
{
    if (a > b)
    {
        return a;
    }
    else
    {
        return b;
    }
}

static bool IsEven(int n)
{
    return n % 2 == 0;
}

static double Average(int[] arr)
{
    int sum = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        sum = sum + arr[i];
    }
    return (double)sum / arr.Length;
}

static int CountGreater(int[] arr, int limit)
{
    int count = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] > limit)
        {
            count = count + 1;
        }
    }
    return count;
}

static double ToFahrenheit(double celsius)
{
    return celsius * 9 / 5 + 32;
}

static long Factorial(int n)
{
    long result = 1;
    for (int i = 1; i <= n; i++)
    {
        result = result * i;
    }
    return result;
}

static int ReadPositive(string message)
{
    int value;
    do
    {
        Console.Write(message);
        string input = Console.ReadLine();
        if (!int.TryParse(input, out value))
        {
            value = 0;
        }
    } while (value <= 0);

    return value;
}