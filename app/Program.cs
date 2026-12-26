// Точка входа в приложение


using app;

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
            Console.WriteLine("Пожалуйста, целое введите число!");
            continue;
        }
        if (value < min || value > max)
        {
            Console.WriteLine("Число выходит за допустимый диапазон!");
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
            Console.WriteLine("Пожалуйста, дробное введите число!");
            continue;
        }
        if (value < min || value > max)
        {
            Console.WriteLine("Число выходит за допустимый диапазон!");
            continue;
        }
        return value;
    }
}

string ReadString(int min = 0, int max = 10)
{
    while (true)
    {
        string valueStr = Console.ReadLine()!;
        if (valueStr.Trim() == "")
        {
            Console.WriteLine("Используется файл по умолчанию.");
            return "map.txt";
        }
        return valueStr;
    }
}

while (true)
{
    FloydCalculator.n = 0;
    Console.Write("Введите точку 1: ");
    var pointOne = ReadInt();
    if (pointOne == -1)
    {
        Console.WriteLine("Программа завершена!");
        break;
    }
    Console.Write("Введите точку 2: ");
    var pointTwo = ReadInt();
    if (pointTwo == -1)
    {
        Console.Write("Программа завершена!");
        break;
    }
    Console.WriteLine("Название файла с предзагруженными данными - map.txt. При вводе пустой строки используется данный файл");
    Console.Write("Введите имя файла: ");
    var filename = ReadString();
    Console.Write("Введите расход топлива: ");
    var literCost = ReadDouble();
}
