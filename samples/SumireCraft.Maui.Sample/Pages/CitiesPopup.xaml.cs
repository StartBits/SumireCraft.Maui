using System.Runtime.CompilerServices;
using Syncfusion.Maui.Toolkit.Popup;

namespace SumireCraft.Maui.Sample.Pages;

/// <summary>
/// A popup to choose a city in, opened by a field and closed by the choice, or by a press outside it,
/// which chooses nothing.
/// </summary>
/// <remarks>
/// <para>
/// The popup is Syncfusion's <see cref="SfPopup"/>, from the open source Syncfusion.Maui.Toolkit, which
/// the application adds and sets up by itself (MauiProgram): SumireCraft depends on no popup, and a
/// field opens any.
/// </para>
/// <para>
/// One popup serves every field in a window, and holds a field only while it is open for it. An
/// <see cref="SfPopup"/> is not let go of once it is made on Android, nor on Windows when its page went
/// while it was open (Syncfusion.Maui.Toolkit 1.0.11; iOS and Mac Catalyst were not measured), and one
/// made for each field would keep that field, and its page, alive with it. One for the whole
/// application would outlive its window: Android makes the window again when the size of the system's
/// text changes, and opening the old window's popup in the new one stops the application.
/// </para>
/// </remarks>
public partial class CitiesPopup : SfPopup
{
    private static readonly ConditionalWeakTable<Window, CitiesPopup> Popups = [];

    private View? _field;

    private Action<string?>? _choose;

    private CitiesPopup() => InitializeComponent();

    /// <summary>
    /// Opens the popup under a field. It closes by itself if the field leaves the screen.
    /// </summary>
    /// <param name="field">The field the city is for, on the screen.</param>
    /// <param name="choose">Given the city chosen, or nothing for none.</param>
    public static void OpenUnder(View field, Action<string?> choose)
    {
        if (field.Window is not { } window)
        {
            return;
        }

        var popup = Popups.GetValue(window, static _ => new CitiesPopup());
        popup.Forget();
        popup._field = field;
        popup._choose = choose;
        field.Unloaded += popup.OnFieldUnloaded;
        popup.ShowRelativeToView(field, PopupRelativePosition.AlignBottom);
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);

        if (propertyName == nameof(IsOpen) && !IsOpen)
        {
            Forget();
        }
    }

    private void OnFieldUnloaded(object? sender, EventArgs e) => Dismiss();

    private void OnCityClicked(object? sender, EventArgs e) => CloseWith(((Button)sender!).Text);

    private void OnNoneClicked(object? sender, EventArgs e) => CloseWith(null);

    private void CloseWith(string? city)
    {
        _choose?.Invoke(city);
        Dismiss();
    }

    private void Forget()
    {
        _field?.Unloaded -= OnFieldUnloaded;
        _field = null;
        _choose = null;
    }
}
