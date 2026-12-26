using System.Windows.Input;
using Font = Microsoft.Maui.Font;

namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: candidate C. A view of its own that shows text and says when it is
/// pressed, drawn by .NET MAUI's own button handler, so that the native view is a button.
/// </summary>
public class ButtonBackedField : View, ITextButton
{
    /// <summary>Backs <see cref="Text"/>.</summary>
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(ButtonBackedField), propertyChanged: OnShownChanged);

    /// <summary>Backs <see cref="Placeholder"/>.</summary>
    public static readonly BindableProperty PlaceholderProperty =
        BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(ButtonBackedField), propertyChanged: OnShownChanged);

    /// <summary>Backs <see cref="Command"/>.</summary>
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(ButtonBackedField));

    /// <summary>
    /// Styles the native view once there is one.
    /// </summary>
    public ButtonBackedField() => HandlerChanged += (_, _) => NativeLook.OnButton(this, BorderThickness, CornerRadius);

    /// <summary>Gets or sets the text shown.</summary>
    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets what is shown while there is no text.</summary>
    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets what runs when the field is pressed.</summary>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the border's thickness.</summary>
    public Thickness BorderThickness { get; set; } = new(1);

    /// <summary>Gets or sets the corners' radius.</summary>
    public double CornerRadius { get; set; }

    /// <inheritdoc/>
    string IText.Text => (IsEmpty ? Placeholder : Text) ?? string.Empty;

    /// <inheritdoc/>
    Color ITextStyle.TextColor => IsEmpty ? Colors.Gray : Colors.Black;

    /// <inheritdoc/>
    Font ITextStyle.Font => Font.OfSize("OpenSansRegular", 14);

    /// <inheritdoc/>
    double ITextStyle.CharacterSpacing => 0;

    /// <inheritdoc/>
    Thickness IPadding.Padding => new(8, 10);

    /// <inheritdoc/>
    Color IButtonStroke.StrokeColor => null!;

    /// <inheritdoc/>
    double IButtonStroke.StrokeThickness => -1;

    /// <inheritdoc/>
    int IButtonStroke.CornerRadius => -1;

    private bool IsEmpty => string.IsNullOrEmpty(Text);

    /// <inheritdoc/>
    void IButton.Clicked() => OnPressed();

    /// <inheritdoc/>
    void IButton.Pressed()
    {
    }

    /// <inheritdoc/>
    void IButton.Released()
    {
    }

    /// <summary>
    /// Runs the command. A derived type opens its own screen here instead.
    /// </summary>
    protected virtual void OnPressed()
    {
        if (Command?.CanExecute(null) == true)
        {
            Command.Execute(null);
        }
    }

    private static void OnShownChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var handler = ((ButtonBackedField)bindable).Handler;
        handler?.UpdateValue(nameof(IText.Text));
        handler?.UpdateValue(nameof(ITextStyle.TextColor));
    }
}
