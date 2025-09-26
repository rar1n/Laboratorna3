using System.Diagnostics.CodeAnalysis;
using System.Xml;

class Program
{
    const int R = 5;
    const int C = 6;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        double[,] ar = new double[R, C];
        Console.WriteLine("Оберіть спосіб введення масиву: ");
        Console.WriteLine("1 - з клавіатури");
        Console.WriteLine("2 - з файлу");
        Console.Write("Обрати: ");
        string o = Console.ReadLine();

        if (o == "2")
        {
            Console.WriteLine("\nВведіть назву файла: ");
            string fn = Console.ReadLine();
            if (!File.Exists(fn))
            {
                Console.WriteLine("Файл не знайдено");
                Console.WriteLine();
                Console.ReadKey();
                return;
            }
            try
            {
                ar = ReadArFromF(fn);
            }
            catch (Exception excp)
            {
                Console.WriteLine($"\nПомилка при зчитуванні файлу: {excp.Message}");
                Console.WriteLine();
                Console.ReadKey();
                return;
            }
        }
        else
        {
            ar = ReadArFromK();
        }
        Console.WriteLine("\nВведений масив: ");
        PrintAr(ar);
        try
        {
            double aver = CalcPosAver(ar);
            Console.WriteLine($"\nСереднє арифметичне позитивних елементів: {aver:F2}");
        }
        catch (Exception excp)
        {
            Console.WriteLine($"\nПомилка: {excp.Message}");
        }
        Console.WriteLine();
        Console.ReadKey();
    }
    static double[,] ReadArFromK()
    {
        double[,] ar = new double[R, C];
        Console.WriteLine($"\nВведіть 5 рядків по 6 чисел у кожному: ");
        for (int i = 0; i < R; i++)
        {
            while (true)
            {
                Console.Write($"Рядок {i + 1}: ");
                string l = Console.ReadLine();
                string[] p = l.Trim().Split();
                if (p.Length != C)
                {
                    Console.WriteLine("Потрібно ввести 6 чисел");
                    continue;
                }
                try
                {
                    for (int j = 0; j < C; j++)
                    {
                        ar[i, j] = double.Parse(p[j]);
                    }
                    break;
                }
                catch
                {
                    Console.WriteLine("Некоректний ввід. Введіть числа");
                }
            }
        }
        return ar;
    }
    static double[,] ReadArFromF(string fn)
    {
        double[,] ar = new double[R, C];
        string[] l = File.ReadAllLines(fn);
        if (l.Length != R)
        {
            throw new Exception("Файл повинен містити рівно 5 рядків");
        }
        for (int i = 0; i < R; i++)
        {
            string[] p = l[i].Trim().Split();
            if (p.Length != C)
            {
                throw new Exception($"У {i + 1} рядку повинно бути 6 чисел");
            }
            for (int j = 0; j < C; j++)
            {
                ar[i, j] = double.Parse(p[j]);
            }
        }
        return ar;
    }
    static double CalcPosAver(double[,] ar)
    {
        double s = 0;
        int ct = 0;
        foreach(double value in ar)
        {
            if (value > 0)
            {
                s += value;
                ct++;
            }
        }
        if (ct == 0)
        {
            throw new Exception("У масиві немає позитивних елементів");
        }
        return s / ct;
    }
    static void PrintAr(double[,] ar)
    {
        for (int i = 0; i < R; i++)
        {
            for (int j = 0; j < C; j++)
            {
                Console.Write($"{ar[i, j],8:F2}");
            }
            Console.WriteLine();
        }
    }
}