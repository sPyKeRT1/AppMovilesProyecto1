namespace ColorApp;

public partial class MainPage : ContentPage
{
    private readonly Random _random = new();
    private string _currentHex = string.Empty;
    private bool _updating = false;

    public MainPage()
    {
        InitializeComponent();
        ApplyColor(0, 0, 0);
    }

    // Sincroniza slider → entry y actualiza color en tiempo real
    private void OnSliderChanged(object sender, ValueChangedEventArgs e)
    {
        if (_updating) return;
        _updating = true;

        var slider = (Slider)sender;
        int val = (int)slider.Value;

        if (slider == SliderR) EntryR.Text = val.ToString();
        else if (slider == SliderG) EntryG.Text = val.ToString();
        else EntryB.Text = val.ToString();

        UpdateColorFromSliders();
        _updating = false;
    }

    // Cada entry tiene su handler para identificarlo sin boxing
    private void OnEntryRChanged(object sender, TextChangedEventArgs e) => SyncEntryToSlider(EntryR, SliderR);
    private void OnEntryGChanged(object sender, TextChangedEventArgs e) => SyncEntryToSlider(EntryG, SliderG);
    private void OnEntryBChanged(object sender, TextChangedEventArgs e) => SyncEntryToSlider(EntryB, SliderB);

    // Sincroniza entry → slider y actualiza color; ignora valores fuera de rango
    private void SyncEntryToSlider(Entry entry, Slider slider)
    {
        if (_updating) return;
        if (!int.TryParse(entry.Text, out int val) || val is < 0 or > 255) return;

        _updating = true;
        slider.Value = val;
        UpdateColorFromSliders();
        _updating = false;
    }

    private void OnRandomClicked(object sender, EventArgs e)
    {
        _updating = true;
        SliderR.Value = _random.Next(256);
        SliderG.Value = _random.Next(256);
        SliderB.Value = _random.Next(256);
        EntryR.Text = ((int)SliderR.Value).ToString();
        EntryG.Text = ((int)SliderG.Value).ToString();
        EntryB.Text = ((int)SliderB.Value).ToString();
        _updating = false;
        UpdateColorFromSliders();
    }

    private async void OnCopyHexClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_currentHex)) return;
        await Clipboard.SetTextAsync(_currentHex);
        LabelCopied.IsVisible = true;
        await Task.Delay(2000);
        LabelCopied.IsVisible = false;
    }

    private void UpdateColorFromSliders() =>
        ApplyColor((int)SliderR.Value, (int)SliderG.Value, (int)SliderB.Value);

    private void ApplyColor(int r, int g, int b)
    {
        _currentHex = $"#{r:X2}{g:X2}{b:X2}";
        this.BackgroundColor = Color.FromRgb(r, g, b);
        LabelHex.Text = $"HEX: {_currentHex}";
    }
}
