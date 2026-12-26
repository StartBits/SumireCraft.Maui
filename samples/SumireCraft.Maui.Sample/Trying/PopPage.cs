using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: opens a page holding one input and nothing else, and goes back, to
/// see which input stops the application on Android as its page is closed.
/// </summary>
public sealed class PopPage : ContentPage
{
    private static readonly Thickness Line = new(0, 0, 0, 1);

    private static readonly Dictionary<string, Func<View>> Inputs = new()
    {
        ["PlainPicker"] = () => new Picker(),
        ["PickerNoBorder"] = () => new SmrPicker(),
        ["CField"] = () => new ButtonBackedField { Text = "C" },
        ["SmrEntry"] = () => new SmrEntry { BorderThickness = Line },
        ["SmrEditor"] = () => new SmrEditor { BorderThickness = Line },
        ["SmrPicker"] = () => new SmrPicker { BorderThickness = Line },
        ["SmrDatePicker"] = () => new SmrDatePicker { BorderThickness = Line },
        ["SmrTimePicker"] = () => new SmrTimePicker { BorderThickness = Line },
    };

    private readonly Label _said = new() { Text = "ready", AutomationId = "Popped" };

    /// <summary>
    /// Builds the page.
    /// </summary>
    public PopPage()
    {
        Title = "Pop";
        var stack = new VerticalStackLayout { Padding = 24, Spacing = 6, Children = { _said } };
        foreach (var (name, create) in Inputs)
        {
            var button = new Button { Text = name, AutomationId = "Pop" + name };
            button.Clicked += async (_, _) => await OpenAndCloseAsync(name, create);
            stack.Add(button);
        }

        Content = stack;
    }

    private async Task OpenAndCloseAsync(string name, Func<View> create)
    {
        await Navigation.PushAsync(new ContentPage { Title = name, Content = new VerticalStackLayout { Padding = 24, Children = { create() } } });
        await Task.Delay(700);
        await Navigation.PopAsync();
        await Task.Delay(700);
        _said.Text = $"closed {name}";
    }
}
