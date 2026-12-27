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
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(ButtonBackedField), propertyChanged: OnCommandChanged);

    private readonly FieldAccessory _clear;

    /// <summary>
    /// Styles the native view once there is one.
    /// </summary>
    public ButtonBackedField()
    {
        _clear = new FieldAccessory(new FontImageSource { Glyph = "\u00D7", FontFamily = "OpenSansRegular", Size = 22, Color = Colors.DimGray }, "Clear", OnCleared)
        {
            Visibility = FieldAccessoryVisibility.WhileFilled,
        };
        HandlerChanged += (_, _) => NativeLook.OnButton(this, BorderThickness, CornerRadius);
    }

    /// <summary>Raised when the clear mark is pressed. What the field stands for is the listener's to empty.</summary>
    public event EventHandler? Cleared;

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

    /// <summary>Gets or sets what runs when the field is pressed. One that cannot run disables the field.</summary>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the border's thickness.</summary>
    public Thickness BorderThickness { get; set; } = new(1);

    /// <summary>Gets or sets the corners' radius.</summary>
    public double CornerRadius { get; set; }

    /// <summary>Gets or sets whether there is a clear mark, which shows while there is text.</summary>
    public bool ShowsClear { get; set; }

    /// <summary>Gets the clear mark, to size it.</summary>
    public FieldAccessory Clear => _clear;

    /// <summary>Gets or sets an accessory of the application's own, outside the clear mark.</summary>
    public FieldAccessory? Accessory { get; set; }

    /// <summary>Gets or sets the one accessory before the text.</summary>
    public FieldAccessory? LeadingAccessory { get; set; }

    /// <summary>
    /// Gets the accessories that show now: the leading one, then those after the text, outwards. The
    /// keyboard goes through them in this order. A disabled field keeps the leading one alone, since that
    /// says what the field is about and the others what can be done with it.
    /// </summary>
    internal List<FieldAccessory> VisibleAccessories
    {
        get
        {
            var icons = new List<FieldAccessory>(3);
            if (ShownLeading is { } leading)
            {
                icons.Add(leading);
            }

            if (ShowsClear && IsEnabled && Shows(_clear))
            {
                icons.Add(_clear);
            }

            if (Accessory is not null && IsEnabled && Shows(Accessory))
            {
                icons.Add(Accessory);
            }

            return icons;
        }
    }

    /// <summary>Gets the leading accessory while it shows.</summary>
    internal FieldAccessory? ShownLeading => LeadingAccessory is { } leading && Shows(leading) ? leading : null;

    /// <summary>Gets a number that stays an icon's own while others come and go.</summary>
    /// <param name="icon">One of the field's icons.</param>
    /// <returns>The number.</returns>
    internal int IdOf(FieldAccessory icon) => icon == _clear ? 0 : icon == LeadingAccessory ? 2 : 1;

    /// <summary>
    /// Says where an accessory is, for the platforms that place it themselves: the last of them outermost,
    /// and margins and padding turned right to left as .NET MAUI turns a view's.
    /// </summary>
    /// <param name="accessory">One of <see cref="VisibleAccessories"/>.</param>
    /// <param name="width">The field's width.</param>
    /// <param name="height">The field's height.</param>
    /// <returns>Where a press is on it, and the middle of its picture.</returns>
    internal (Rect Bounds, Point Middle) PlaceOf(FieldAccessory accessory, double width, double height)
    {
        var fromEnd = accessory == LeadingAccessory ? width - accessory.Margin.Left - accessory.WidthTaken : 0;
        foreach (var other in accessory == LeadingAccessory ? [] : Enumerable.Reverse(VisibleAccessories))
        {
            fromEnd += other.Margin.Right;
            if (other == accessory)
            {
                break;
            }

            fromEnd += other.WidthTaken + other.Margin.Left;
        }

        var taken = accessory.WidthTaken;
        var margin = accessory.Margin;
        var padding = accessory.Padding;
        var bounds = new Rect(IsRightToLeft ? fromEnd : width - fromEnd - taken, margin.Top, taken, Math.Max(0, height - margin.VerticalThickness));
        var shift = (padding.Left - padding.Right) / 2;
        return (bounds, new Point(bounds.Center.X + (IsRightToLeft ? -shift : shift), bounds.Center.Y + ((padding.Top - padding.Bottom) / 2)));
    }

    /// <inheritdoc/>
    string IText.Text => (IsEmpty ? Placeholder : Text) ?? string.Empty;

    /// <inheritdoc/>
    Color ITextStyle.TextColor => !IsEnabled ? Colors.Black.WithAlpha(0.38f) : IsEmpty ? Colors.Gray : Colors.Black;

    /// <inheritdoc/>
    Font ITextStyle.Font => Font.OfSize("OpenSansRegular", 14);

    /// <inheritdoc/>
    double ITextStyle.CharacterSpacing => 0;

    /// <inheritdoc/>
    Thickness IPadding.Padding
    {
        get
        {
            // On Windows the text keeps its own distance, so that the icons reach the field's edge.
            if (OperatingSystem.IsWindows())
            {
                return default;
            }

            // The icons' room is kept free of text. Padding has no start and end, so it is turned here.
            var start = Math.Max(8, LeadingRoom);
            var end = Math.Max(8, TrailingRoom);
            return IsRightToLeft ? new(end, 10, start, 10) : new(start, 10, end, 10);
        }
    }

    /// <inheritdoc/>
    Color IButtonStroke.StrokeColor => null!;

    /// <inheritdoc/>
    double IButtonStroke.StrokeThickness => -1;

    /// <inheritdoc/>
    int IButtonStroke.CornerRadius => -1;

    /// <inheritdoc/>
    protected override bool IsEnabledCore => base.IsEnabledCore && (Command?.CanExecute(null) ?? true);

    /// <summary>Gets the width the leading accessory takes with its margin.</summary>
    internal double LeadingRoom => ShownLeading is { } leading ? leading.WidthTaken + leading.Margin.HorizontalThickness : 0;

    /// <summary>Gets the width the accessories after the text take with their margins.</summary>
    internal double TrailingRoom => VisibleAccessories
        .Where(accessory => accessory != LeadingAccessory)
        .Sum(accessory => accessory.WidthTaken + accessory.Margin.HorizontalThickness);

    private bool IsRightToLeft => ((IVisualElementController)this).EffectiveFlowDirection.HasFlag(EffectiveFlowDirection.RightToLeft);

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

    /// <summary>
    /// Raises <see cref="Cleared"/>. A derived type empties its own value here instead.
    /// </summary>
    protected virtual void OnCleared() => Cleared?.Invoke(this, EventArgs.Empty);

    /// <inheritdoc/>
    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(IsEnabled))
        {
            OnShownChanged(this, null, null);
            NativeLook.OnButton(this, BorderThickness, CornerRadius);
        }
    }

    private bool Shows(FieldAccessory accessory) => accessory.Visibility switch
    {
        FieldAccessoryVisibility.WhileEmpty => IsEmpty,
        FieldAccessoryVisibility.WhileFilled => !IsEmpty,
        _ => true,
    };

    private static void OnShownChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var handler = ((ButtonBackedField)bindable).Handler;
        handler?.UpdateValue(nameof(IText.Text));
        handler?.UpdateValue(nameof(ITextStyle.TextColor));
        handler?.UpdateValue(nameof(IPadding.Padding));
        handler?.UpdateValue(FieldHandler.Icons);
    }

    private static void OnCommandChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var field = (ButtonBackedField)bindable;
        if (oldValue is ICommand old)
        {
            old.CanExecuteChanged -= field.OnCanExecuteChanged;
        }

        if (newValue is ICommand command)
        {
            command.CanExecuteChanged += field.OnCanExecuteChanged;
        }

        field.RefreshIsEnabledProperty();
    }

    private void OnCanExecuteChanged(object? sender, EventArgs e) => RefreshIsEnabledProperty();
}
