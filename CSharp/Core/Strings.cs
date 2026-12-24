using System.Text;
namespace PM01;

public static class Strings
{
    public static string Reverse(string s) => string.Concat(s.EnumerateRunes().Reverse());
    public static string Unique(string s) => string.Concat(s.EnumerateRunes().Distinct());
    public static string NoSpaces(string s) => string.Concat(s.Where(c => !char.IsWhiteSpace(c)));
    public static int Words(string s) => s.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Length;
    public static string Upper(string s) => s.ToUpperInvariant();
    public static string Lower(string s) => s.ToLowerInvariant();
    public static int Digits(string s) => s.Count(char.IsDigit);
    public static string NoDigits(string s) => string.Concat(s.Where(c => !char.IsDigit(c)));
}
