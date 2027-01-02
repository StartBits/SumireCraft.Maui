using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Font = Microsoft.Maui.Font;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// A small picture in a <see cref="SmrChooserField"/>, after its text or before it, such as one that
/// looks something up. <see cref="SmrDropDownAccessory"/> is the triangle that says a field opens, and
/// <see cref="SmrClearAccessory"/> the mark that clears it.
/// </summary>
/// <remarks>
/// <para>
/// The picture is <see cref="Glyph"/>: a plain character, or one of an icon font named in
/// <see cref="FontFamily"/>. What is not given -- the font, its size, the colour -- is the field's.
/// </para>
/// <para>
/// With a <see cref="Command"/> it is a button of its own inside the field, to a finger, the keyboard
/// and a screen reader alike, and wants a <c>SemanticProperties.Description</c> for the last to read.
/// With none it is only looked at: a press on it is the field's, and a screen reader is not told of it.
/// </para>
/// <para>
/// It goes in <see cref="SmrChooserField.Accessories"/>, or with no command in
/// <see cref="SmrChooserField.LeadingAccessory"/>, and is no view: it shows only there. One belongs to
/// one field. A disabled field shows none but the leading one.
/// </para>
/// </remarks>
/// <example>
/// <code lang="xml"><![CDATA[
/// <smr:SmrChooserField Text="{Binding City}" Placeholder="Choose a city">
///     <smr:SmrAccessory
///         Glyph="&#xF3C5;"
///         FontFamily="FontAwesomeSolid"
///         Command="{Binding FindMeCommand}"
///         SemanticProperties.Description="Use my location" />
/// </smr:SmrChooserField>
/// ]]></code>
/// </example>
public class SmrAccessory : StyleableElement
{
    /// <summary>
    /// Backs the <see cref="Glyph"/> property.
    /// </summary>
    public static readonly BindableProperty GlyphProperty = BindableProperty.Create(
        nameof(Glyph), typeof(string), typeof(SmrAccessory), defaultValueCreator: static bindable => ((SmrAccessory)bindable).OwnGlyph);

    /// <summary>
    /// Backs the <see cref="FontFamily"/> property.
    /// </summary>
    public static readonly BindableProperty FontFamilyProperty =
        BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(SmrAccessory));

    /// <summary>
    /// Backs the <see cref="FontSize"/> property.
    /// </summary>
    public static readonly BindableProperty FontSizeProperty =
        BindableProperty.Create(nameof(FontSize), typeof(double), typeof(SmrAccessory), 0d);

    /// <summary>
    /// Backs the <see cref="Color"/> property.
    /// </summary>
    public static readonly BindableProperty ColorProperty =
        BindableProperty.Create(nameof(Color), typeof(Color), typeof(SmrAccessory));

    /// <summary>
    /// Backs the <see cref="Margin"/> property.
    /// </summary>
    public static readonly BindableProperty MarginProperty =
        BindableProperty.Create(nameof(Margin), typeof(Thickness), typeof(SmrAccessory), default(Thickness), validateValue: InputBorder.IsThickness);

    /// <summary>
    /// Backs the <see cref="Padding"/> property.
    /// </summary>
    public static readonly BindableProperty PaddingProperty =
        BindableProperty.Create(nameof(Padding), typeof(Thickness), typeof(SmrAccessory), new Thickness(8, 0), validateValue: InputBorder.IsThickness);

    /// <summary>
    /// Backs the <see cref="Width"/> property.
    /// </summary>
    public static readonly BindableProperty WidthProperty =
        BindableProperty.Create(
            nameof(Width),
            typeof(double),
            typeof(SmrAccessory),
            validateValue: static (_, value) => double.IsFinite((double)value),
            defaultValueCreator: static bindable => ((SmrAccessory)bindable).OwnWidth);

    /// <summary>
    /// Backs the <see cref="Visibility"/> property.
    /// </summary>
    public static readonly BindableProperty VisibilityProperty = BindableProperty.Create(
        nameof(Visibility), typeof(AccessoryVisibility), typeof(SmrAccessory), defaultValueCreator: static bindable => ((SmrAccessory)bindable).OwnVisibility);

    /// <summary>
    /// Backs the <see cref="Command"/> property.
    /// </summary>
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(SmrAccessory), validateValue: MayHaveCommand, propertyChanged: OnCommandChanged);

    /// <summary>
    /// Backs the <see cref="CommandParameter"/> property.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(SmrAccessory));

    // Hears whether the command can run.
    private CommandListener<SmrAccessory>? _listener;

    /// <summary>
    /// Gets or sets the picture, as text: a character, or a glyph of an icon font.
    /// </summary>
    public string? Glyph
    {
        get => (string?)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    /// <summary>
    /// Gets or sets the font <see cref="Glyph"/> is drawn in, or <see langword="null"/> for the field's.
    /// </summary>
    public string? FontFamily
    {
        get => (string?)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the font's size, in device-independent units. Zero, the default, is the field's. It
    /// makes no field higher.
    /// </summary>
    [TypeConverter(typeof(FontSizeConverter))]
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the picture's colour, or <see langword="null"/> for the
    /// <see cref="SmrChooserField.TextColor"/> of the field.
    /// </summary>
    public Color? Color
    {
        get => (Color?)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the room outside the accessory, where a press is the field's.
    /// </summary>
    public Thickness Margin
    {
        get => (Thickness)GetValue(MarginProperty);
        set => SetValue(MarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the room round the picture, where a press is still the accessory's: eight at either
    /// side unless given.
    /// </summary>
    public Thickness Padding
    {
        get => (Thickness)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets how wide the accessory is, <see cref="Padding"/> included. Below zero, the default,
    /// it is as wide as the picture and the padding, and no less than 44 where it can be pressed.
    /// </summary>
    /// <remarks>
    /// Two that take turns in the same place, by their <see cref="Visibility"/>, want the same width, or
    /// their pictures stand apart.
    /// </remarks>
    public double Width
    {
        get => (double)GetValue(WidthProperty);
        set => SetValue(WidthProperty, value);
    }

    /// <summary>
    /// Gets or sets when the accessory shows. It does always unless told otherwise.
    /// </summary>
    public AccessoryVisibility Visibility
    {
        get => (AccessoryVisibility)GetValue(VisibilityProperty);
        set => SetValue(VisibilityProperty, value);
    }

    /// <summary>
    /// Gets or sets what runs when the accessory is pressed. While it cannot run, the accessory is
    /// dimmed, and a press on it does nothing.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The accessory is its field's <see cref="SmrChooserField.LeadingAccessory"/>, which is only looked at.
    /// </exception>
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

    // What sets a derived accessory of the library's apart. They are defaults rather than values set as
    // it is made, which no style could replace.
    internal virtual string? OwnGlyph => null;

    internal virtual AccessoryVisibility OwnVisibility => AccessoryVisibility.Always;

    internal virtual string? OwnDescription => null;

    internal virtual double OwnWidth => -1;

    // How large it is beside the field's text, while it is given no size.
    internal virtual double OwnScale => 1;

    // Whether it is a button, rather than looked at only.
    internal virtual bool IsPressable => Command is not null;

    // Which of its field's accessories it is, for as long as it is in it.
    internal int Number { get; set; }

    private bool CanRun => Command?.CanExecute(CommandParameter) ?? true;

    internal bool ShowsIn(SmrChooserField field) => Visibility switch
    {
        AccessoryVisibility.Always => true,
        AccessoryVisibility.WhileEmpty => string.IsNullOrEmpty(field.Text),
        AccessoryVisibility.WhileFilled => !string.IsNullOrEmpty(field.Text),
        _ => false,
    };

    // One accessory has one field to take its look from and to tell of a press.
    internal void ThrowIfInAField()
    {
        if (Parent is not null)
        {
            throw new InvalidOperationException("The accessory is in a field already. Each field needs an accessory of its own.");
        }
    }

    // What the one before the text throws where it is given something to press it for.
    internal static InvalidOperationException OnlyLookedAt() =>
        new("The accessory before a field's text is only looked at, and a press on it is the field's. Put one that can be pressed in Accessories.");

    // What the field shows of it, given the size the platform gives text that has none.
    internal AccessoryLook LookIn(SmrChooserField field, double defaultFontSize)
    {
        var size = FontSize > 0 ? FontSize : OwnScale * (field.FontSize > 0 ? field.FontSize : defaultFontSize);

        return new AccessoryLook(
            Number,
            Glyph ?? string.Empty,
            Font.OfSize(FontFamily ?? field.FontFamily, size, enableScaling: field.FontAutoScalingEnabled),
            Color ?? field.TextColor,
            Margin,
            Padding,
            Width,
            IsPressable,
            CanRun,
            SemanticProperties.GetDescription(this) ?? OwnDescription,
            AutomationId);
    }

    // What its field calls when it is pressed.
    internal virtual void SendClicked()
    {
        if (Command is { } command && command.CanExecute(CommandParameter))
        {
            command.Execute(CommandParameter);
        }
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);

        switch (propertyName)
        {
            case nameof(Glyph):
            case nameof(FontFamily):
            case nameof(FontSize):
            case nameof(Margin):
            case nameof(Padding):
            case nameof(Width):
            case nameof(Visibility):
            case nameof(Command):
                Tell(resized: true);
                break;
            case nameof(Color):
            case nameof(CommandParameter):
            case "Description": // SemanticProperties', attached.
                Tell(resized: false);
                break;
        }
    }

    // Throws here for the reason SmrChooserField.MayLead does.
    private static bool MayHaveCommand(BindableObject bindable, object? value)
    {
        var accessory = (SmrAccessory)bindable;
        if (value is not null && accessory.Parent is SmrChooserField field && field.LeadingAccessory == accessory)
        {
            throw OnlyLookedAt();
        }

        return true;
    }

    private static void OnCommandChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var accessory = (SmrAccessory)bindable;
        accessory._listener?.Stop();
        accessory._listener = newValue is ICommand command
            ? new CommandListener<SmrAccessory>(accessory, command, static accessory => accessory.Tell(resized: false))
            : null;
    }

    private void Tell(bool resized) => (Parent as SmrChooserField)?.OnAccessoriesChanged(resized);
}
