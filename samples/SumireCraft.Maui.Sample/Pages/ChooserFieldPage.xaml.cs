namespace SumireCraft.Maui.Sample.Pages;

public partial class ChooserFieldPage : ContentPage
{
    private readonly Command _count;

    private int _presses;

    private int _taps;

    private int _fieldTaps;

    public ChooserFieldPage()
    {
        InitializeComponent();

        CityField.Command = new Command(() => CitiesPopup.OpenUnder(CityField, city => CityField.Text = city));

        _count = new Command(
            () => PressCountLabel.Text = $"Pressed {++_presses} times",
            () => AllowSwitch.IsToggled);
        CountingField.Command = _count;
    }

    private async void OnOpenLeavingPageClicked(object? sender, EventArgs e) => await Navigation.PushAsync(new LeavingPage());

    private void OnTappedRoundTheField(object? sender, TappedEventArgs e) => TapCountLabel.Text = $"Tapped {++_taps} times";

    private void OnFieldTapped(object? sender, TappedEventArgs e) => FieldTapCountLabel.Text = $"Heard {++_fieldTaps}";

    // Raised while the page is still being made too, as the switch is given its first value.
    private void OnAllowToggled(object? sender, ToggledEventArgs e) => _count?.ChangeCanExecute();
}
