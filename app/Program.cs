// Точка входа в приложение


using app;
using System.IO;

int ReadInt(int min = 0, int max = 100)
{
    while (true)
    {
        string valueStr = Console.ReadLine()!;
        if (valueStr.Trim() == "#")
        {
            return -1;
        }
        if (!int.TryParse(valueStr, out var value))
        {
            Console.WriteLine("Пожалуйста, введите целое число!");
            continue;
        }
        if (value < min || value > max)
        {
            Console.WriteLine("Число выходит за допустимый диапазон! Пожалуйста, введите повторно.");
            continue;
        }
        return value;
    }
}

double ReadDouble(double min = 0.0, double max = 100.0)
{
    while (true)
    {
        string valueStr = Console.ReadLine()!;
        if (!double.TryParse(valueStr, out var value))
        {
            Console.WriteLine("Пожалуйста, введите дробное число!");
            continue;
        }
        if (value < min || value > max)
        {
            Console.WriteLine("Число выходит за допустимый диапазон! Введите повторно.");
            continue;
        }
        return value;
    }
}

string ReadString()
{
    while (true)
    {
        string valueStr = Console.ReadLine()!;
        if (valueStr.Trim() == "")
        {
            Console.WriteLine("Используется файл по умолчанию.");
            return "map.txt";
        }
        if (!Path.Exists(valueStr))
        {
            Console.WriteLine("Файл не существует! Используется файл по умолчанию map.txt");
            return "map.txt";
        }
        return valueStr;
    }
}

while (true)
{
    FloydCalculator.n = 0;
    Console.WriteLine("Название файла с предзагруженными данными - map.txt. При вводе пустой строки используется данный файл");
    Console.Write("Введите имя файла (непустая строка для своего файла, пустая - по умолчанию): ");
    var filename = ReadString();
    string[] lines = File.ReadAllLines(filename);
    FloydCalculator.n = lines.Length;
    Console.Write("Введите точку 1 (целое число): ");
    var pointOne = ReadInt(1, FloydCalculator.n);
    if (pointOne == -1)
    {
        Console.WriteLine("Программа завершена!");
        break;
    }
    Console.Write("Введите точку 2 (целое число): ");
    var pointTwo = ReadInt(1, FloydCalculator.n);
    if (pointTwo == -1)
    {
        Console.Write("Программа завершена!");
        break;
    }
    Console.Write("Введите расход топлива на 100км (дробное число): ");
    var literCost = ReadDouble();

    if (pointOne == pointTwo)
    {
        Console.WriteLine("Вы уже находитесь в этой точке!");
        Console.WriteLine("Расход топлива - 0 литров");
        Console.WriteLine("\n");
        continue;
    }

    Console.WriteLine("Исходная матрица инцидентности");
    double[,] matrix = new double[FloydCalculator.n, FloydCalculator.n];
    for (int i = 0; i < FloydCalculator.n; i++) 
    {
        var line = lines[i].Split(" ");
        for (int j = 0; j < line.Length; j++)
        {
            if (line[j] == "INF")
            {
                matrix[i, j] = double.MaxValue;
                Console.Write($"- ");
                continue;
            }
            matrix[i, j] = Math.Round(double.Parse(line[j]), 2);
            Console.Write($"{matrix[i, j]} ");
            if (matrix[i, j] == 0.0)
            {
                matrix[i, j] = double.MaxValue;
            }
        }
        Console.WriteLine();
    }

    var shortestPaths = FloydCalculator.FloydPublic(matrix);

    Console.WriteLine("Матрица кратчайших расстояний");

    for ( int i = 0; i < FloydCalculator.n; i++)
    {
        for ( int j = 0; j < FloydCalculator.n; j++)
        {
            if (shortestPaths[i, j] == double.MaxValue)
            {
                Console.Write("- ");
                continue;
            }
            Console.Write($"{Math.Round(shortestPaths[i, j], 2)} ");
        }
        Console.WriteLine();
    }

    var shortestPath = Math.Round(shortestPaths[pointOne - 1, pointTwo - 1], 2);

    Console.WriteLine($"Кратчайший путь: {shortestPath} км.");
    Console.WriteLine($"Расход топлива: {Math.Round(shortestPath * literCost / 100, 2)} литров.");

    Console.WriteLine("=======================\n");
}
