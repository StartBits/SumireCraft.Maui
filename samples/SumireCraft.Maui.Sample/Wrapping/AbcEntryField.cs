using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.Sample.Wrapping;

/// <summary>
/// A field with its entry built in, as an application called Abc would write it: its pages name
/// neither the field nor the entry inside, and its styles name its own classes and keys, not the
/// library's.
/// </summary>
/// <remarks>
/// <para>
/// The entry is the field's own, so a page reaches it only through what the field passes on. Here
/// that is <see cref="Text"/>; a placeholder or a keyboard would be one more property each, passed on
/// the same way.
/// </para>
/// <para>
/// While the field has an error, the entry's text and line take <see cref="ErrorColor"/>, which a
/// style in Wrapping/AbcStyles.xaml sets. The library's field writes nothing on what it holds; this
/// one knows its entry, so it can.
/// </para>
/// </remarks>
public class AbcEntryField : SmrFieldLayout
{
    /// <summary>
    /// Backs the <see cref="Text"/> property.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(AbcEntryField),
        defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Backs the <see cref="ErrorColor"/> property.
    /// </summary>
    public static readonly BindableProperty ErrorColorProperty = BindableProperty.Create(
        nameof(ErrorColor),
        typeof(Color),
        typeof(AbcEntryField),
        defaultValueCreator: static _ => Colors.Red);

    private readonly AbcEntry _entry;

    /// <summary>
    /// Initializes a new instance of the <see cref="AbcEntryField"/> class.
    /// </summary>
    public AbcEntryField()
    {
        TitleStyleClass = "AbcEntryFieldTitle";
        ErrorStyleClass = "AbcEntryFieldError";
        RequiredMarkStyleKey = "AbcEntryFieldRequiredMark";

        _entry = new AbcEntry();
        _entry.SetBinding(Entry.TextProperty, static (AbcEntryField field) => field.Text, BindingMode.TwoWay, source: this);
        Content = _entry;

        // A trigger rather than setting the colours: the entry's own come back by themselves when
        // the error goes.
        _entry.Triggers.Add(new DataTrigger(typeof(AbcEntry))
        {
            Binding = BindingBase.Create(static (AbcEntryField field) => field.HasError, source: this),
            Value = true,
            Setters =
            {
                new Setter { Property = Entry.TextColorProperty, Value = BindingBase.Create(static (AbcEntryField field) => field.ErrorColor, source: this) },
                new Setter { Property = SmrEntry.BorderColorProperty, Value = BindingBase.Create(static (AbcEntryField field) => field.ErrorColor, source: this) },
            },
        });
        ErrorLabel.SetBinding(Label.TextColorProperty, static (AbcEntryField field) => field.ErrorColor, source: this);
    }

    /// <summary>
    /// Gets or sets the text in the entry. Bound both ways by default, as an entry's own text is.
    /// </summary>
    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// Gets or sets the colour of the error, and of the entry's text and line while there is one.
    /// </summary>
    public Color ErrorColor
    {
        get => (Color)GetValue(ErrorColorProperty);
        set => SetValue(ErrorColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the entry's <c>AutomationId</c>, for a UI test to find it by. The field's own
    /// names the field.
    /// </summary>
    public string? EntryAutomationId
    {
        get => _entry.AutomationId;
        set => _entry.AutomationId = value;
    }
}
