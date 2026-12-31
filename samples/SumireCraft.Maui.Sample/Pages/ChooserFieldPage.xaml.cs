namespace SumireCraft.Maui.Sample.Pages;

public partial class ChooserFieldPage : ContentPage
{
    private readonly Command _count;

    private int _presses;

    private int _taps;

    public ChooserFieldPage()
    {
        InitializeComponent();

        CityField.Command = new Command(async () =>
            await Navigation.PushAsync(new CitiesPage(city => CityField.Text = city)));

        _count = new Command(
            () => PressCountLabel.Text = $"Pressed {++_presses} times",
            () => AllowSwitch.IsToggled);
        CountingField.Command = _count;
    }

    private void OnTappedRoundTheField(object? sender, TappedEventArgs e) => TapCountLabel.Text = $"Tapped {++_taps} times";

    // Raised while the page is still being made too, as the switch is given its first value.
    private void OnAllowToggled(object? sender, ToggledEventArgs e) => _count?.ChangeCanExecute();
}
