using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите номер задания (4-13): ");
        int task = int.Parse(Console.ReadLine());

        switch (task)
        {
            case 4:
                Task4();
                break;
            case 5:
                Task5();
                break;
            case 6:
                Task6();
                break;
            case 7:
                Task7();
                break;
            case 8:
                Task8();
                break;
            case 9:
                Task9();
                break;
            case 10:
                Task10();
                break;
            case 11:
                Task11();
                break;
            case 12:
                Task12();
                break;
            case 13:
                Task13();
                break;
            default:
                Console.WriteLine("Неверный номер задания");
                break;
        }
    }

    // 4
    static void Task4()
    {
        double a = 3, b = 4, c = 5;

        if (a + b > c && a + c > b && b + c > a)
            Console.WriteLine("Треугольник существует");
        else
            Console.WriteLine("Треугольник не существует");
    }

    // 5
    static void Task5()
    {
        Console.Write("Введите номер месяца: ");
        int m = int.Parse(Console.ReadLine());

        switch (m)
        {
            case 12:
            case 1:
            case 2:
                Console.WriteLine("Зима");
                break;
            case 3:
            case 4:
            case 5:
                Console.WriteLine("Весна");
                break;
            case 6:
            case 7:
            case 8:
                Console.WriteLine("Лето");
                break;
            case 9:
            case 10:
            case 11:
                Console.WriteLine("Осень");
                break;
            default:
                Console.WriteLine("Ошибка");
                break;
        }
    }

    // 6
    static void Task6()
    {
        double A = 2, B = 3, C = 4;

        if (A < B && A < C)
            A *= 2;
        else if (B < A && B < C)
            B *= 2;
        else
            C *= 2;

        Console.WriteLine($"A={A}, B={B}, C={C}");
    }

    // 7
    static void Task7()
    {
        double xA = 1, yA = 2;
        double xB = 3, yB = 4;

        double distA = Math.Sqrt(xA * xA + yA * yA);
        double distB = Math.Sqrt(xB * xB + yB * yB);

        if (distA < distB)
            Console.WriteLine("Точка A ближе");
        else
            Console.WriteLine("Точка B ближе");
    }

    // 8
    static void Task8()
    {
        double a = 5, b = 5, c = 5;

        if (a == b && b == c)
            Console.WriteLine("Равносторонний");
        else if (a == b || b == c || a == c)
            Console.WriteLine("Равнобедренный");
        else
            Console.WriteLine("Обычный");
    }

    // 9
    static void Task9()
    {
        double minutes = 100;

        double price1 = minutes * 50 * 0.9;
        double price2 = minutes * 45 * 0.92;
        double price3 = minutes * 55 * 0.88;

        Console.WriteLine($"Оператор 1: {price1}");
        Console.WriteLine($"Оператор 2: {price2}");
        Console.WriteLine($"Оператор 3: {price3}");
    }

    // 10
    static void Task10()
    {
        Console.Write("Введите вариант (1-3): ");
        int v = int.Parse(Console.ReadLine());

        switch (v)
        {
            case 1:
                Console.WriteLine("Новогодние");
                break;
            case 2:
                Console.WriteLine("С Днем Рождения");
                break;
            case 3:
                Console.WriteLine("С Днем Защитника Отечества");
                break;
            default:
                Console.WriteLine("Ошибка");
                break;
        }
    }

    // 11
    static void Task11()
    {
        int a = -3, b = 5;

        if (a * b < 0)
        {
            int temp = a;
            a = b;
            b = temp;


        }

        Console.WriteLine($"a={a}, b={b}");
    }

    // 12
    static void Task12()
    {
        int a = 5, b = 3, c = 7;

        int min = a;

        if (b < min) min = b;
        if (c < min) min = c;

        Console.WriteLine($"Минимум: {min}");
    }

    // 13
    static void Task13()
    {
        double x = 1, y = 2, z = 3;

        double avg = (x + y + z) / 3;

        if (Math.Abs(x) > avg) Console.WriteLine(x);
        if (Math.Abs(y) > avg) Console.WriteLine(y);
        if (Math.Abs(z) > avg) Console.WriteLine(z);
    }
}