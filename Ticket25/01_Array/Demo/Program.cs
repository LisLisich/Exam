using System;
using Ticket25;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Элементы через пробел (Enter для пустого массива): ");
            string line = Console.ReadLine() ?? "";
            string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int[] a = Array.ConvertAll(parts, s => int.Parse(s));
            Console.Write("Индекс вставки от 0 до " + a.Length + ": ");
            int k = int.Parse(Console.ReadLine() ?? "");
            Console.Write("Значение: ");
            int x = int.Parse(Console.ReadLine() ?? "");
            int[] b = ArrayTools.Insert(a, k, x);
            Console.WriteLine("Результат: [" + string.Join(", ", b) + "]");
        }
        catch (ArgumentOutOfRangeException) { Console.WriteLine("Недопустимый индекс."); }
        catch (FormatException) { Console.WriteLine("Введите целые числа."); }
        catch (OverflowException) { Console.WriteLine("Число вне диапазона Int32."); }
    }
}
