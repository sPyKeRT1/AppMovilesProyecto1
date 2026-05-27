using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ColorApp;

public class MainViewModel : INotifyPropertyChanged
{
    private string _billAmountText = "";
    private double _billAmount;
    private int _numberOfPeople = 1;
    private double _tipSliderValue = 10;

    public string BillAmountText
    {
        get => _billAmountText;
        set
        {
            _billAmountText = value;
            OnPropertyChanged();
            _billAmount = double.TryParse(value, out double v) ? Math.Max(0, v) : 0;
            RecalcAll();
        }
    }

    public int NumberOfPeople
    {
        get => _numberOfPeople;
        set { _numberOfPeople = value < 1 ? 1 : value; OnPropertyChanged(); RecalcAll(); }
    }

    public double TipSliderValue
    {
        get => _tipSliderValue;
        set
        {
            _tipSliderValue = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TipLabel));
            RecalcAll();
        }
    }

    public string TipLabel => $"Propina: {(int)Math.Round(_tipSliderValue)}%";

    private double _subtotalPerPerson;
    public double SubtotalPerPerson
    {
        get => _subtotalPerPerson;
        private set { _subtotalPerPerson = value; OnPropertyChanged(); }
    }

    private double _tipPerPerson;
    public double TipPerPerson
    {
        get => _tipPerPerson;
        private set { _tipPerPerson = value; OnPropertyChanged(); }
    }

    private double _totalPerPerson;
    public double TotalPerPerson
    {
        get => _totalPerPerson;
        private set { _totalPerPerson = value; OnPropertyChanged(); }
    }

    public ICommand SetTip10Command { get; }
    public ICommand SetTip15Command { get; }
    public ICommand SetTip20Command { get; }
    public ICommand IncreasePeopleCommand { get; }
    public ICommand DecreasePeopleCommand { get; }

    public MainViewModel()
    {
        SetTip10Command = new Command(() => TipSliderValue = 10);
        SetTip15Command = new Command(() => TipSliderValue = 15);
        SetTip20Command = new Command(() => TipSliderValue = 20);
        IncreasePeopleCommand = new Command(() => NumberOfPeople++);
        DecreasePeopleCommand = new Command(() => { if (NumberOfPeople > 1) NumberOfPeople--; });
        RecalcAll();
    }

    private void RecalcAll()
    {
        double sub = _numberOfPeople > 0 ? _billAmount / _numberOfPeople : 0;
        SubtotalPerPerson = sub;
        TipPerPerson = sub * _tipSliderValue / 100.0;
        TotalPerPerson = sub + TipPerPerson;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
