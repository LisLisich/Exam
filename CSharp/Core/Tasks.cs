using System.Globalization;
namespace PM01;

public static class Tasks
{
    public static double Number(string s)
    {
        if (!double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double x)
            || !double.IsFinite(x)) throw new FormatException("Введите конечное число");
        return x;
    }

    /// <summary>Среднее кратных k, включая отрицательные числа и ноль.</summary>
    /// <param name="x">Одномерный массив int[].</param>
    /// <param name="k">Ненулевой делитель int.</param>
    /// <returns>double, при отсутствии кратных возвращается 0.</returns>
    public static double Mean(int[] x, int k)
    {
        if (k == 0) throw new ArgumentException("Нулевой делитель");
        long sum = 0;
        int count = 0;
        foreach (int value in x)
            if ((long)value % k == 0) { sum += value; count++; }
        return count == 0 ? 0 : (double)sum / count;
    }

    /// <summary>Сумма положительных элементов.</summary>
    /// <param name="x">Массив int[].</param>
    /// <returns>long, ноль для пустой выборки.</returns>
    public static long SumPositive(int[] x) => x.Where(v => v > 0).Sum(v => (long)v);

    /// <summary>Индекс первого минимума.</summary>
    /// <param name="x">Массив int[].</param>
    /// <returns>int от нуля или −1 для пустого массива.</returns>
    public static int FirstMin(int[] x) => x.Length == 0 ? -1 : Array.IndexOf(x, x.Min());

    /// <summary>Поиск обеих границ массива.</summary>
    /// <param name="x">Массив int[].</param>
    /// <param name="min">Минимум int или 0.</param>
    /// <param name="max">Максимум int или 0.</param>
    /// <returns>bool, ложь для пустого массива.</returns>
    public static bool Bounds(int[] x, out int min, out int max)
    {
        min = max = 0;
        if (x.Length == 0) return false;
        min = x.Min(); max = x.Max();
        return true;
    }

    public static string Solid(int id, string line)
    {
        string[] fields = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int count = id == 15 ? 3 : id == 16 ? 1 : 2;
        if (fields.Length != count) throw new FormatException($"Нужно чисел: {count}");
        double[] a = fields.Select(Number).ToArray();
        if (a.Any(v => v <= 0)) throw new ArgumentException("Размеры должны быть положительными");
        double r = a[0], h = a.Length > 1 ? a[1] : 0;
        double b = Math.PI*r*r;
        (double area, double side, double volume) = id switch
        {
            13 => (b, 2*Math.PI*r*h, b*h),
            14 => (b, Math.PI*r*double.Hypot(r,h), b*h/3),
            15 => (r*h, 2*(r+h)*a[2], r*h*a[2]),
            16 => (r*r, 4*r*r, r*r*r),
            _ => throw new ArgumentException()
        };
        if (!double.IsFinite(area+side+volume)) throw new ArithmeticException("Переполнение");
        return FormattableString.Invariant($"Sосн = {area:0.######}   Sбок = {side:0.######}   V = {volume:0.######}");
    }

    public static double Triangle(double a, double b, double c)
    {
        if (!(a>0 && b>0 && c>0) || !double.IsFinite(a+b+c))
            throw new ArgumentException("Данные не корректны!");
        if (a+b<=c) throw new ArgumentException("Треугольник нельзя построить!");
        if (a+c<=b) throw new ArgumentException("Треугольник нельзя построить!");
        if (b+c<=a) throw new ArgumentException("Треугольник нельзя построить!");
        double p = (a+b+c)/2;
        return Math.Sqrt(p*(p-a)*(p-b)*(p-c));
    }

    public static double F(int id, double x)
    {
        if (!double.IsFinite(x) || x < -10 || x > 10)
            throw new ArgumentException("Функция не определена.");
        return id switch
        {
            25 => x>0 ? x*x-1 : x==0 ? 1 : x/Math.Sqrt(x*x+1),
            26 => Math.Abs(x),
            27 => x < 0 ? -x : Math.Sqrt(x),
            28 => x == 0 ? 0 : 1/x,
            _ => throw new ArgumentException()
        };
    }

    // В протоколе сравниваем соседние ЧЛЕНЫ, не соседние частичные суммы.
    public static (double sum, double reference, int count) Series(int id, double x, double eps)
    {
        if (!(eps>0 && eps<1)) throw new ArgumentException("Нужно 0 < ε < 1");
        if (!double.IsFinite(x) || (id==29 ? x<1 || x>2 : x<0 || x>1))
            throw new ArgumentException(id==29 ? "Нужно 1 ≤ x ≤ 2" : "Нужно 0 ≤ x ≤ 1");
        double reference = id switch
        {
            29 => Math.Log(x), 30 => Math.Exp(x), 31 => Math.Sin(x), 32 => Math.Cos(x),
            _ => throw new ArgumentException()
        };
        double term = id==29 ? x-1 : id==31 ? x : 1;
        double sum = term;
        for (int n=1; n<1000000; n++)
        {
            double next = id switch
            {
                29 => -term*(x-1)*n/(n+1),
                30 => term*x/n,
                31 => -term*x*x/(2.0*n)/(2*n+1),
                _ => -term*x*x/(2.0*n)/(2*n-1)
            };
            sum += next;
            if (!(id==30 && n==1) && Math.Abs(next-term) < eps) return (sum,reference,n+1);
            term = next;
        }
        throw new ArithmeticException("Достигнут предел в 1 000 000 членов");
    }
}
