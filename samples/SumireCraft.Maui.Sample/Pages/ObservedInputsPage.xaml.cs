using SumireCraft.Maui.Lifetime;
using SumireCraft.Maui.Sample.Lifetime;

namespace SumireCraft.Maui.Sample.Pages;

/// <summary>
/// A page of bordered inputs opened from <see cref="ObserveHandlerPage"/>, counted in a long-lived
/// service while it is connected.
/// </summary>
public partial class ObservedInputsPage : ContentPage
{
    public ObservedInputsPage()
    {
        InitializeComponent();

        this.ObserveHandler(
            onConnected: () =>
            {
                OpenPages.Changed += OnOpenPagesChanged;
                OpenPages.Add();
            },
            onDisconnected: () =>
            {
                OpenPages.Changed -= OnOpenPagesChanged;
                OpenPages.Remove();
            });
    }

    private void OnOpenPagesChanged(object? sender, EventArgs e) => CountLabel.Text = $"Open pages: {OpenPages.Count}";

    private async void OnBackClicked(object? sender, EventArgs e) => await Navigation.PopAsync();
}
