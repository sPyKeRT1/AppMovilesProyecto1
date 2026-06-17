using System.Globalization;
using SQLite;

namespace BillsApp.Models;

public class Transaction
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Glosa { get; set; } = string.Empty;

    public double Amount { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;

    public bool IsIncome { get; set; }

    [Ignore]
    public string AmountDisplay => (IsIncome ? "+ " : "- ") + Money.Format(Amount);

    [Ignore]
    public Color AmountColor => IsIncome ? Color.FromArgb("#2E7D32") : Color.FromArgb("#C62828");

    [Ignore]
    public string DateDisplay => Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
}