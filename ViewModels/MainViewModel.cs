using System.Collections.ObjectModel;
using BillsApp.Models;
using BillsApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BillsApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _database;
    public ObservableCollection<Transaction> Transactions { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BalanceDisplay))]
    private double balance;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TotalIncomeDisplay))]
    private double totalIncome;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TotalExpenseDisplay))]
    private double totalExpense;

    [ObservableProperty]
    private bool hasTransactions;

    public string BalanceDisplay => Money.Format(Balance);
    public string TotalIncomeDisplay => Money.Format(TotalIncome);
    public string TotalExpenseDisplay => Money.Format(TotalExpense);

    [ObservableProperty]
    private bool isFormVisible;

    [ObservableProperty]
    private bool isDeleteVisible;

    [ObservableProperty]
    private Transaction? selectedTransaction;

    [ObservableProperty]
    private string glosa = string.Empty;

    [ObservableProperty]
    private string amountText = string.Empty;

    [ObservableProperty]
    private DateTime date = DateTime.Now;

    [ObservableProperty]
    private bool isIncome;

    public MainViewModel(DatabaseService database)
    {
        _database = database;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var items = await _database.GetTransactionsAsync();

        Transactions.Clear();
        foreach (var item in items)
            Transactions.Add(item);

        Recalculate();
    }

    [RelayCommand]
    private void ShowForm()
    {
        Glosa = string.Empty;
        AmountText = string.Empty;
        Date = DateTime.Now;
        IsIncome = false;
        IsFormVisible = true;
    }

    [RelayCommand]
    private void Cancel()
    {
        IsFormVisible = false;
    }

    [RelayCommand]
    private void SelectTransaction(Transaction transaction)
    {
        SelectedTransaction = transaction;
        IsDeleteVisible = true;
    }

    [RelayCommand]
    private void CancelDelete()
    {
        IsDeleteVisible = false;
        SelectedTransaction = null;
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedTransaction is null)
            return;

        await _database.DeleteAsync(SelectedTransaction);

        IsDeleteVisible = false;
        SelectedTransaction = null;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var amount = double.TryParse(AmountText, out var parsed) ? parsed : 0;

        if (string.IsNullOrWhiteSpace(Glosa) || amount <= 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Datos incompletos",
                "Ingrese una glosa y una cantidad mayor a 0.",
                "OK");
            return;
        }

        await _database.AddAsync(new Transaction
        {
            Glosa = Glosa.Trim(),
            Amount = amount,
            Date = Date,
            IsIncome = IsIncome
        });

        IsFormVisible = false;
        await LoadAsync();
    }

    private void Recalculate()
    {
        TotalIncome = Transactions.Where(t => t.IsIncome).Sum(t => t.Amount);
        TotalExpense = Transactions.Where(t => !t.IsIncome).Sum(t => t.Amount);
        Balance = TotalIncome - TotalExpense;
        HasTransactions = Transactions.Count > 0;
    }
}