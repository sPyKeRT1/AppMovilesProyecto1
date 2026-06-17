using System.Globalization;

namespace BillsApp;

public static class Money
{
    private static readonly CultureInfo Culture = new("es-CL");
    public static string Format(double value) => value.ToString("C0", Culture);
}