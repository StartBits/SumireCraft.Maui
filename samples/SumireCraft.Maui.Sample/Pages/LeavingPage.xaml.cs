namespace SumireCraft.Maui.Sample.Pages;

/// <summary>
/// A page opened from <see cref="ChooserFieldPage"/> that goes by itself once its field has been
/// pressed, whatever is open over it then.
/// </summary>
public partial class LeavingPage : ContentPage
{
    // Long enough for a test on a slow machine to see the popup before the page goes.
    private static readonly TimeSpan Stay = TimeSpan.FromSeconds(10);

    public LeavingPage()
    {
        InitializeComponent();

        LeavingField.Command = new Command(async () =>
        {
            CitiesPopup.OpenUnder(LeavingField, city => LeavingField.Text = city);
            await Task.Delay(Stay);

            // Someone may have gone back already, or pressed the field twice.
            if (IsLoaded)
            {
                await Navigation.PopAsync();
            }
        });
    }

    private async void OnBackClicked(object? sender, EventArgs e) => await Navigation.PopAsync();
}
