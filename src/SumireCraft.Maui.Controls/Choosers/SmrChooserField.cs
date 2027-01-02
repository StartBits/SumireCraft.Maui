using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Font = Microsoft.Maui.Font;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// A field that shows a value and is pressed to choose another: what opens is the application's own,
/// a page, a popup or a picker.
/// </summary>
/// <remarks>
/// <para>
/// The field shows <see cref="Text"/>, or <see cref="Placeholder"/> while there is none, and a press
/// runs <see cref="Command"/>. It holds no list of what can be chosen, so a value that is in no list is
/// shown like any other. To a screen reader and the keyboard it is a button, and one line high: longer
/// text ends in an ellipsis.
/// </para>
/// <para>
/// It has no border until <see cref="BorderThickness"/> or <see cref="CornerRadius"/> is given, and is
/// then drawn as a <see cref="SmrEntry"/> is: one thick all round unless given, with square corners
/// unless given, in <see cref="BorderColor"/>, or with none <see cref="TextColor"/>, or with neither
/// the platform's own text colour. A background colour fills the same shape.
/// </para>
/// <para>
/// <see cref="Accessories"/> are small pictures after the text, such as a triangle or a
/// <see cref="SmrClearAccessory"/>, written inside the field in XAML, and
/// <see cref="LeadingAccessory"/> is one before it. They take up width and never height.
/// </para>
/// <para>
/// A field of the application's own derives from this one and overrides <see cref="OnClicked"/> to
/// open its screen.
/// </para>
/// <para>
/// The field is drawn by a handler of the library's, which <c>UseSumireCraft()</c> registers: without
/// that call .NET MAUI throws as the page opens.
/// </para>
/// </remarks>
/// <example>
/// <code lang="xml"><![CDATA[
/// <smr:SmrChooserField
///     Text="{Binding City}"
///     Placeholder="Choose a city"
///     BorderThickness="0,0,0,1"
///     Command="{Binding ChooseCityCommand}" />
/// ]]></code>
/// </example>
[ContentProperty(nameof(Accessories))]
public class SmrChooserField : View, IBorderedInput, ITextStyle
{
    /// <summary>
    /// Backs the <see cref="Text"/> property.
    /// </summary>
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(SmrChooserField));

    /// <summary>
    /// Backs the <see cref="Placeholder"/> property.
    /// </summary>
    public static readonly BindableProperty PlaceholderProperty =
        BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(SmrChooserField));

    /// <summary>
    /// Backs the <see cref="TextColor"/> property.
    /// </summary>
    public static readonly BindableProperty TextColorProperty =
        BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(SmrChooserField));

    /// <summary>
    /// Backs the <see cref="PlaceholderColor"/> property.
    /// </summary>
    public static readonly BindableProperty PlaceholderColorProperty =
        BindableProperty.Create(nameof(PlaceholderColor), typeof(Color), typeof(SmrChooserField));

    /// <summary>
    /// Backs the <see cref="FontFamily"/> property.
    /// </summary>
    public static readonly BindableProperty FontFamilyProperty =
        BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(SmrChooserField));

    /// <summary>
    /// Backs the <see cref="FontSize"/> property.
    /// </summary>
    public static readonly BindableProperty FontSizeProperty =
        BindableProperty.Create(nameof(FontSize), typeof(double), typeof(SmrChooserField), 0d);

    /// <summary>
    /// Backs the <see cref="FontAttributes"/> property.
    /// </summary>
    public static readonly BindableProperty FontAttributesProperty =
        BindableProperty.Create(nameof(FontAttributes), typeof(FontAttributes), typeof(SmrChooserField), FontAttributes.None);

    /// <summary>
    /// Backs the <see cref="FontAutoScalingEnabled"/> property.
    /// </summary>
    public static readonly BindableProperty FontAutoScalingEnabledProperty =
        BindableProperty.Create(nameof(FontAutoScalingEnabled), typeof(bool), typeof(SmrChooserField), true);

    /// <summary>
    /// Backs the <see cref="BorderThickness"/> property.
    /// </summary>
    public static readonly BindableProperty BorderThicknessProperty =
        InputBorder.CreateBorderThicknessProperty(typeof(SmrChooserField), drawnHere: false);

    /// <summary>
    /// Backs the <see cref="CornerRadius"/> property.
    /// </summary>
    public static readonly BindableProperty CornerRadiusProperty =
        InputBorder.CreateCornerRadiusProperty(typeof(SmrChooserField), drawnHere: false);

    /// <summary>
    /// Backs the <see cref="BorderColor"/> property.
    /// </summary>
    public static readonly BindableProperty BorderColorProperty =
        InputBorder.CreateBorderColorProperty(typeof(SmrChooserField), drawnHere: false);

    /// <summary>
    /// Backs the <see cref="Padding"/> property.
    /// </summary>
    public static readonly BindableProperty PaddingProperty =
        BindableProperty.Create(nameof(Padding), typeof(Thickness?), typeof(SmrChooserField), validateValue: InputBorder.IsThickness);

    /// <summary>
    /// Backs the <see cref="Command"/> property.
    /// </summary>
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(SmrChooserField), propertyChanged: OnCommandChanged);

    /// <summary>
    /// Backs the <see cref="CommandParameter"/> property.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(SmrChooserField), propertyChanged: OnCommandParameterChanged);

    /// <summary>
    /// Backs the <see cref="LeadingAccessory"/> property.
    /// </summary>
    public static readonly BindableProperty LeadingAccessoryProperty = BindableProperty.Create(
        nameof(LeadingAccessory),
        typeof(SmrAccessory),
        typeof(SmrChooserField),
        validateValue: MayLead,
        propertyChanged: OnLeadingAccessoryChanged);

    // Hears whether the command can run.
    private CommandListener<SmrChooserField>? _listener;

    // Made when it is first asked for, which can be before this type's constructor has run: .NET MAUI gives
    // a view its application's styles in a constructor of its own.
    private AccessoryCollection? _accessories;

    /// <summary>
    /// Gets or sets the text shown, which stands for the value chosen.
    /// </summary>
    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// Gets or sets what is shown, and read by a screen reader, while there is no <see cref="Text"/>.
    /// </summary>
    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>
    /// Gets or sets the text's colour, or <see langword="null"/> for the platform's own.
    /// </summary>
    public Color? TextColor
    {
        get => (Color?)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the placeholder's colour, or <see langword="null"/> for the platform's own.
    /// </summary>
    public Color? PlaceholderColor
    {
        get => (Color?)GetValue(PlaceholderColorProperty);
        set => SetValue(PlaceholderColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family, or <see langword="null"/> for the platform's own.
    /// </summary>
    public string? FontFamily
    {
        get => (string?)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the font's size, in device-independent units. Zero, the default, is the size
    /// .NET MAUI gives text that has none.
    /// </summary>
    [TypeConverter(typeof(FontSizeConverter))]
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the font is bold, italic or both.
    /// </summary>
    public FontAttributes FontAttributes
    {
        get => (FontAttributes)GetValue(FontAttributesProperty);
        set => SetValue(FontAttributesProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the text grows with the text size the reader set in the operating system.
    /// It does unless told not to.
    /// </summary>
    public bool FontAutoScalingEnabled
    {
        get => (bool)GetValue(FontAutoScalingEnabledProperty);
        set => SetValue(FontAutoScalingEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets each side's thickness, or <see langword="null"/> for no border.
    /// </summary>
    [TypeConverter(typeof(Microsoft.Maui.Converters.ThicknessTypeConverter))]
    public Thickness? BorderThickness
    {
        get => (Thickness?)GetValue(BorderThicknessProperty);
        set => SetValue(BorderThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets each corner's radius, or <see langword="null"/> for none.
    /// </summary>
    [TypeConverter(typeof(Microsoft.Maui.Converters.CornerRadiusTypeConverter))]
    public CornerRadius? CornerRadius
    {
        get => (CornerRadius?)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the border's colour, or <see langword="null"/> for the text's.
    /// </summary>
    public Color? BorderColor
    {
        get => (Color?)GetValue(BorderColorProperty);
        set => SetValue(BorderColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the room between the border and the text, or <see langword="null"/> for as much as
    /// keeps the text in line with that of a <see cref="SmrEntry"/> with the same border.
    /// </summary>
    /// <remarks>
    /// It is counted from inside the border, and laid out right to left its left is at the right, as
    /// the border's is. <see cref="Accessories"/> lie against the border, so while any show they take
    /// the place of the room at the text's end, and <see cref="LeadingAccessory"/> of that at its start.
    /// </remarks>
    [TypeConverter(typeof(Microsoft.Maui.Converters.ThicknessTypeConverter))]
    public Thickness? Padding
    {
        get => (Thickness?)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets what runs when the field is pressed. While it cannot run, the field is disabled.
    /// </summary>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>
    /// Gets or sets what <see cref="Command"/> is given.
    /// </summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <inheritdoc/>
    Font ITextStyle.Font => Font.OfSize(FontFamily, FontSize, enableScaling: FontAutoScalingEnabled).WithAttributes(FontAttributes);

    // The text's own, which .NET MAUI's interface does not say can be missing.
    /// <inheritdoc/>
    Color ITextStyle.TextColor => TextColor!;

    /// <inheritdoc/>
    double ITextStyle.CharacterSpacing => 0;

    // Whether the placeholder is what the field shows.
    internal bool ShowsPlaceholder => string.IsNullOrEmpty(Text) && !string.IsNullOrEmpty(Placeholder);

    // What the field shows: the text, or the placeholder while there is none.
    internal string ShownText => (string.IsNullOrEmpty(Text) ? Placeholder : Text) ?? string.Empty;

    // The colour of what the field shows, or null for the platform's own for it.
    internal Color? ShownColor => ShowsPlaceholder ? PlaceholderColor : TextColor;

    /// <inheritdoc/>
    protected override bool IsEnabledCore => base.IsEnabledCore && (Command?.CanExecute(CommandParameter) ?? true);

    // What the platform's button calls when it is pressed.
    internal void SendClicked()
    {
        if (IsEnabled)
        {
            OnClicked();
        }
    }

    /// <summary>
    /// Gets the accessories after the text, each further out than the one before it. Few fields have room
    /// for more than two.
    /// </summary>
    public IList<SmrAccessory> Accessories => _accessories ??= new AccessoryCollection(this);

    /// <summary>
    /// Gets or sets the accessory before the text, such as a picture of what the field is for, or
    /// <see langword="null"/> for none.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It is only looked at: a press on it is the field's, a screen reader is not told of it, and one that
    /// can be pressed -- with a <see cref="SmrAccessory.Command"/>, or a <see cref="SmrClearAccessory"/> --
    /// is refused with an <see cref="InvalidOperationException"/>. A disabled field keeps it: in the
    /// colour of the text where it follows that, and dimmed where it does not.
    /// </para>
    /// <para>
    /// A style cannot give it, since it would give every field the same one. A field of the application's
    /// own makes its own in its constructor.
    /// </para>
    /// </remarks>
    public SmrAccessory? LeadingAccessory
    {
        get => (SmrAccessory?)GetValue(LeadingAccessoryProperty);
        set => SetValue(LeadingAccessoryProperty, value);
    }

    // Whether the field has accessories after its text at all, those that do not show now among them.
    internal bool HasAccessories => _accessories is { Count: > 0 };

    // What the platform shows of the accessory before the text now, as ShownAccessories does of the others.
    internal AccessoryLook? ShownLeadingAccessory(double defaultFontSize)
    {
        if (LeadingAccessory is not { } leading || !leading.ShowsIn(this))
        {
            return null;
        }

        // In the text's own colour it is as pale as the text already, which an application gives another
        // colour while the field is disabled.
        var followsText = leading.Color is null && TextColor is not null;

        return leading.LookIn(this, defaultFontSize) with { IsDimmed = !IsEnabled && !followsText };
    }

    // What the platform shows of the accessories now, given the size it gives text that has none.
    internal IReadOnlyList<AccessoryLook> ShownAccessories(double defaultFontSize)
    {
        if (_accessories is not { Count: > 0 } || !IsEnabled)
        {
            return [];
        }

        var shown = new List<AccessoryLook>(_accessories.Count);
        foreach (var accessory in _accessories)
        {
            if (accessory.ShowsIn(this))
            {
                shown.Add(accessory.LookIn(this, defaultFontSize));
            }
        }

        return shown;
    }

    // What the platform calls when an accessory is pressed.
    internal void SendAccessoryClicked(int number)
    {
        if (IsEnabled && _accessories?.FirstOrDefault(accessory => accessory.Number == number) is { } pressed && pressed.ShowsIn(this))
        {
            pressed.SendClicked();
        }
    }

    internal void SendClearClicked() => OnClearClicked();

    // Shows the accessories again, and where they may take another width measures the field again.
    internal void OnAccessoriesChanged(bool resized)
    {
        Handler?.UpdateValue(nameof(Accessories));
        if (resized)
        {
            InvalidateMeasure();
        }
    }

    /// <summary>
    /// Called when a <see cref="SmrClearAccessory"/> with no command of its own is pressed: does
    /// nothing.
    /// </summary>
    protected virtual void OnClearClicked()
    {
    }

    /// <summary>
    /// Called when the field is pressed: runs <see cref="Command"/>.
    /// </summary>
    /// <remarks>
    /// A derived field opens its own screen here. One that does not call this implementation leaves
    /// <see cref="Command"/> alone, though a command that cannot run still disables the field.
    /// </remarks>
    protected virtual void OnClicked()
    {
        if (Command is { } command && command.CanExecute(CommandParameter))
        {
            command.Execute(CommandParameter);
        }
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        // The handler hears of it here, and has the new value by the time the field is measured.
        base.OnPropertyChanged(propertyName);

        switch (propertyName)
        {
            case nameof(Text):
            case nameof(Placeholder):
            case nameof(FontFamily):
            case nameof(FontSize):
            case nameof(FontAttributes):
            case nameof(FontAutoScalingEnabled):
            case nameof(BorderThickness):
            case nameof(CornerRadius):
            case nameof(Padding):
            case nameof(IsEnabled) when _accessories is { Count: > 0 }:
                InvalidateMeasure();
                break;
        }
    }

    private static void OnCommandChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var field = (SmrChooserField)bindable;
        field._listener?.Stop();
        field._listener = newValue is ICommand command ? new CommandListener<SmrChooserField>(field, command, static field => field.RefreshIsEnabledProperty()) : null;
        field.RefreshIsEnabledProperty();
    }

    // Throws rather than answer no, which .NET MAUI would pass over but for a line in the log. Here and
    // not as the property changes: .NET MAUI takes one that threw then to be changing still, and sets it
    // no more.
    private static bool MayLead(BindableObject bindable, object? value)
    {
        if (value is SmrAccessory accessory && accessory != ((SmrChooserField)bindable).LeadingAccessory)
        {
            accessory.ThrowIfInAField();

            // For a command bound to what the field is bound to, which would arrive only once the field had
            // taken the accessory.
            SetInheritedBindingContext(accessory, bindable.BindingContext);
            if (accessory.IsPressable)
            {
                throw SmrAccessory.OnlyLookedAt();
            }
        }

        return true;
    }

    private static void OnLeadingAccessoryChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var field = (SmrChooserField)bindable;
        if (oldValue is SmrAccessory old)
        {
            field.RemoveLogicalChild(old);
        }

        if (newValue is SmrAccessory now)
        {
            field.AddLogicalChild(now);
        }

        field.OnAccessoriesChanged(resized: true);
    }

    private static void OnCommandParameterChanged(BindableObject bindable, object? oldValue, object? newValue) =>
        ((SmrChooserField)bindable).RefreshIsEnabledProperty();
}
