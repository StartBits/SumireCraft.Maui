namespace SumireCraft.Maui.Sample.Pages;

/// <summary>
/// A page to choose a city on, opened by a field and closed by the choice.
/// </summary>
public partial class CitiesPage : ContentPage
{
    private readonly Action<string?> _choose;

    /// <param name="choose">Given the city chosen, or nothing for none.</param>
    public CitiesPage(Action<string?> choose)
    {
        _choose = choose;

        InitializeComponent();
    }

    private async void OnCityClicked(object? sender, EventArgs e) => await CloseWithAsync(((Button)sender!).Text);

    private async void OnNoneClicked(object? sender, EventArgs e) => await CloseWithAsync(null);

    private async Task CloseWithAsync(string? city)
    {
        _choose(city);
        await Navigation.PopAsync();
    }
}
