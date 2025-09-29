using System;

class Program
{
    static void Main()
    {
        // задание 1 перевод из двоичной в десятичную 
        Console.WriteLine("Задание 1: Введите двоичное число:");
        string binary = Console.ReadLine();
        binary = binary.Length > 8 ? binary.Substring(0, 8) : binary;
        int decimalResult = Convert.ToInt32(binary, 2);
        Console.WriteLine($"Десятичное число: {decimalResult}");

        Console.WriteLine();

        // задание 2 перевод из десятичной в двоичную 
        Console.WriteLine("Задание 2: Введите десятичное число:");
        int decimalNumber = int.Parse(Console.ReadLine());
        string binaryResult = Convert.ToString(decimalNumber, 2);
        Console.WriteLine($"Двоичное число: {binaryResult}");

        Console.WriteLine();

        // задание 3 электронные часы
        Console.WriteLine("Задание 3: Введите время доставки");
        Console.WriteLine("Часы N (0 ≤ N < 24):");
        int N = int.Parse(Console.ReadLine());
        Console.WriteLine("Минуты M (0 ≤ M < 60):");
        int M = int.Parse(Console.ReadLine());
        Console.WriteLine("Время доставки T (30 ≤ T < 10^9):");
        int T = int.Parse(Console.ReadLine());

        int totalMinutes = N * 60 + M + T;
        int hours = (totalMinutes / 60) % 24;
        int minutes = totalMinutes % 60;

        Console.WriteLine($"Время доставки: {hours:D2}:{minutes:D2}");
    }
}