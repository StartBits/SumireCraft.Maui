namespace SumireCraft.Maui.Controls;

/// <summary>
/// The styles a <see cref="SmrFieldLayout"/>'s title and error start from.
/// </summary>
internal sealed partial class FieldLabelStyles : ResourceDictionary
{
    /// <summary>
    /// The one instance every field takes its styles from. A style can serve many views at once.
    /// </summary>
    /// <remarks>
    /// Written as an empty collection, as the analyzers prefer for a dictionary, but not empty: the
    /// constructor fills it from the XAML.
    /// </remarks>
    public static readonly FieldLabelStyles Instance = [];

    public FieldLabelStyles()
    {
        InitializeComponent();
        Title = (Style)this[nameof(Title)];
        TitleAtStart = (Style)this[nameof(TitleAtStart)];
        Error = (Style)this[nameof(Error)];
    }

    /// <summary>
    /// Gets the style for a title above the content.
    /// </summary>
    public Style Title { get; }

    /// <summary>
    /// Gets the style for a title beside the content.
    /// </summary>
    public Style TitleAtStart { get; }

    /// <summary>
    /// Gets the style for the error.
    /// </summary>
    public Style Error { get; }
}
