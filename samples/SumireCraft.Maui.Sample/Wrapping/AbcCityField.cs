using SumireCraft.Exceptions;
using SumireCraft.Maui.Controls;
using SumireCraft.Maui.Sample.Pages;

namespace SumireCraft.Maui.Sample.Wrapping;

/// <summary>
/// A field to choose a city with, as an application called Abc would write it: it opens the page of
/// cities by itself, and has a mark that clears it, so a page that uses it says neither how nor with
/// what command.
/// </summary>
/// <remarks>
/// The style for every <see cref="SmrChooserField"/> in Resources/Styles/SmrStyles.xaml reaches it,
/// because that style says <c>ApplyToDerivedTypes</c>.
/// </remarks>
public class AbcCityField : SmrChooserField
{
    /// <summary>
    /// Backs the <see cref="City"/> property.
    /// </summary>
    public static readonly BindableProperty CityProperty = BindableProperty.Create(
        nameof(City),
        typeof(string),
        typeof(AbcCityField),
        defaultBindingMode: BindingMode.TwoWay,
        propertyChanged: static (bindable, _, city) => ((AbcCityField)bindable).Text = (string?)city);

    /// <summary>
    /// Gives the field a triangle while no city is chosen, and a mark that clears it in the same place
    /// once one is.
    /// </summary>
    public AbcCityField()
    {
        Accessories.Add(new SmrClearAccessory());
        Accessories.Add(new SmrDropDownAccessory { Visibility = AccessoryVisibility.WhileEmpty });
    }

    /// <summary>
    /// Gets or sets the city chosen. Bound both ways by default, as an entry's text is.
    /// </summary>
    public string? City
    {
        get => (string?)GetValue(CityProperty);
        set => SetValue(CityProperty, value);
    }

    /// <inheritdoc/>
    protected override async void OnClicked()
    {
        // Nothing awaits this method, so an exception that left it could stop the application.
        try
        {
            await Navigation.PushAsync(new CitiesPage(city => City = city));
        }
        catch (Exception exception)
        {
            SumireCraftExceptions.Report(exception, ExceptionOrigin.Command, nameof(AbcCityField));
        }
    }

    /// <inheritdoc/>
    protected override void OnClearClicked() => City = null;
}
