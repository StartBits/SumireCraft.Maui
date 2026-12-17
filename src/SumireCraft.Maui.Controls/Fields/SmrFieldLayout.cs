using Microsoft.Maui.Layouts;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// One field of a form, around the one view that takes its input: a title above that view or beside
/// it, and an error below it, laid out by the field itself.
/// </summary>
/// <remarks>
/// <para>
/// The view inside is <see cref="Content"/>: an <c>Entry</c>, a <c>Picker</c> or any other view, and
/// in XAML whatever is written between the field's tags. The field reads no validation of its own:
/// the error is whatever text <see cref="ErrorText"/> is given, and <see cref="HasError"/> says
/// whether there is one, for a trigger on the content to follow.
/// </para>
/// <para>
/// The title and the error take the height of their text and the content whatever is left, so a
/// field given a height of its own grows its content. A missing title leaves no line behind, unless
/// <see cref="ReserveTitleSpace"/> keeps one for it, so that a field without a title lines up with a
/// titled one beside it. A missing error keeps its line by default, so that an error coming and going
/// does not push what lies below the field up and down; <see cref="ReserveErrorSpace"/> set to
/// <see langword="false"/> lets the field close up instead. A label that shows nothing and keeps no
/// line is not in the field at all.
/// </para>
/// <para>
/// <see cref="TitlePlacement"/> set to <see cref="FieldTitlePlacement.Start"/> puts the title beside
/// the content instead, at its start edge, and the error under the content alone. The title's column
/// is as wide as the title unless <see cref="TitleWidth"/> says how wide, which one style for the
/// field can say for every field on a page, so that the inputs line up. Beside the content the title
/// starts from a look of its own: its text sits level with a one-line input, and the space between
/// them is at its end.
/// </para>
/// <para>
/// A field marked <see cref="IsRequired"/> puts <see cref="RequiredMark"/> after its title. The mark
/// looks like the title unless a style for <c>Span</c> under the key <c>SmrFieldRequiredMark</c> says
/// otherwise (<see cref="RequiredMarkStyleKey"/>), and a screen reader reads it as drawn unless
/// <see cref="RequiredMarkDescription"/> gives the words to read in its place.
/// </para>
/// <para>
/// The title and the error are labels with the style classes <c>SmrFieldTitle</c> and
/// <c>SmrFieldError</c>, the same as <see cref="SmrField"/>'s, names which
/// <see cref="TitleStyleClass"/> and <see cref="ErrorStyleClass"/> change. A style for either class in
/// App.xaml restyles every field, and one in a page's resources the fields on that page; whatever
/// such a style leaves unset keeps the field's own default. A page's style for a class takes the
/// place of App.xaml's for that class altogether, as with any style in .NET MAUI, so what App.xaml set
/// and the page did not falls back to the field's default too. By default the error is Material 3's
/// error red, in the light theme and the dark, following <c>Application.RequestedTheme</c>.
/// </para>
/// <para>
/// A screen reader reads the title, the content and the error in the order they are drawn, and does
/// not stop on the blank line kept for an error. The field writes nothing on the content, so a name or
/// a hint the application gives it stays the application's. An error that appears is read when it is
/// reached, not announced the moment it appears.
/// </para>
/// <para>
/// The field is a layout, but the views in it are its own: the title, the content and the error, in
/// that order. Adding a view to <c>Children</c>, taking one away, or giving the field a
/// <c>BindableLayout.ItemsSource</c>, leaves the field as it was and throws
/// <see cref="InvalidOperationException"/>; the view goes in <see cref="Content"/>. A type of the
/// application's own derived from the field places the three in some other way by overriding
/// <see cref="CreateLayoutManager"/>, reaching the labels through <see cref="TitleLabel"/> and
/// <see cref="ErrorLabel"/>.
/// </para>
/// </remarks>
/// <example>
/// <code lang="xml"><![CDATA[
/// <smr:SmrFieldLayout Title="Name" ErrorText="{Binding NameError}"
///                     IsRequired="True" RequiredMarkDescription="required">
///     <Entry Text="{Binding Name}" />
/// </smr:SmrFieldLayout>
///
/// <!-- In App.xaml or a page's resources -->
/// <Style TargetType="Label" Class="SmrFieldError">
///     <Setter Property="TextColor" Value="DarkOrange" />
/// </Style>
///
/// <!-- In a page's resources: every title on the page beside its input, in a column 120 wide -->
/// <Style TargetType="smr:SmrFieldLayout">
///     <Setter Property="TitlePlacement" Value="Start" />
///     <Setter Property="TitleWidth" Value="120" />
/// </Style>
/// ]]></code>
/// </example>
[ContentProperty(nameof(Content))]
public class SmrFieldLayout : Layout
{
    /// <summary>
    /// Backs the <see cref="Content"/> property.
    /// </summary>
    public static readonly BindableProperty ContentProperty = BindableProperty.Create(
        nameof(Content),
        typeof(View),
        typeof(SmrFieldLayout),
        propertyChanged: (bindable, oldValue, newValue) => ((SmrFieldLayout)bindable).OnContentChanged((View?)oldValue, (View?)newValue));

    /// <summary>
    /// Backs the <see cref="Title"/> property.
    /// </summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(SmrFieldLayout),
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="ErrorText"/> property.
    /// </summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(SmrFieldLayout),
        propertyChanged: OnErrorTextChanged);

    private static readonly BindablePropertyKey HasErrorPropertyKey = BindableProperty.CreateReadOnly(
        nameof(HasError),
        typeof(bool),
        typeof(SmrFieldLayout),
        false);

    /// <summary>
    /// Backs the <see cref="HasError"/> property.
    /// </summary>
    public static readonly BindableProperty HasErrorProperty = HasErrorPropertyKey.BindableProperty;

    /// <summary>
    /// Backs the <see cref="ReserveErrorSpace"/> property.
    /// </summary>
    public static readonly BindableProperty ReserveErrorSpaceProperty = BindableProperty.Create(
        nameof(ReserveErrorSpace),
        typeof(bool),
        typeof(SmrFieldLayout),
        true,
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="ReserveTitleSpace"/> property.
    /// </summary>
    public static readonly BindableProperty ReserveTitleSpaceProperty = BindableProperty.Create(
        nameof(ReserveTitleSpace),
        typeof(bool),
        typeof(SmrFieldLayout),
        false,
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="IsRequired"/> property.
    /// </summary>
    public static readonly BindableProperty IsRequiredProperty = BindableProperty.Create(
        nameof(IsRequired),
        typeof(bool),
        typeof(SmrFieldLayout),
        false,
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="RequiredMark"/> property.
    /// </summary>
    public static readonly BindableProperty RequiredMarkProperty = BindableProperty.Create(
        nameof(RequiredMark),
        typeof(string),
        typeof(SmrFieldLayout),
        "*",
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="RequiredMarkDescription"/> property.
    /// </summary>
    public static readonly BindableProperty RequiredMarkDescriptionProperty = BindableProperty.Create(
        nameof(RequiredMarkDescription),
        typeof(string),
        typeof(SmrFieldLayout),
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="RequiredMarkStyleKey"/> property.
    /// </summary>
    public static readonly BindableProperty RequiredMarkStyleKeyProperty = BindableProperty.Create(
        nameof(RequiredMarkStyleKey),
        typeof(string),
        typeof(SmrFieldLayout),
        "SmrFieldRequiredMark",
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="TitleStyleClass"/> property.
    /// </summary>
    public static readonly BindableProperty TitleStyleClassProperty = BindableProperty.Create(
        nameof(TitleStyleClass),
        typeof(string),
        typeof(SmrFieldLayout),
        "SmrFieldTitle",
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="ErrorStyleClass"/> property.
    /// </summary>
    public static readonly BindableProperty ErrorStyleClassProperty = BindableProperty.Create(
        nameof(ErrorStyleClass),
        typeof(string),
        typeof(SmrFieldLayout),
        "SmrFieldError",
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).Refresh());

    /// <summary>
    /// Backs the <see cref="TitlePlacement"/> property.
    /// </summary>
    public static readonly BindableProperty TitlePlacementProperty = BindableProperty.Create(
        nameof(TitlePlacement),
        typeof(FieldTitlePlacement),
        typeof(SmrFieldLayout),
        FieldTitlePlacement.Top,
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).OnTitlePlacementChanged());

    /// <summary>
    /// Backs the <see cref="TitleWidth"/> property.
    /// </summary>
    public static readonly BindableProperty TitleWidthProperty = BindableProperty.Create(
        nameof(TitleWidth),
        typeof(double),
        typeof(SmrFieldLayout),
        -1d,
        propertyChanged: (bindable, _, _) => ((SmrFieldLayout)bindable).InvalidateMeasure());

    // A class whose style sets nothing, which a label takes for a moment when its classes change, so
    // that .NET MAUI takes the old class's style off (see ForgetClassStyle).
    private static readonly Style ClassReset = new(typeof(Label)) { Class = "SmrFieldLayoutClassReset" };

    private readonly MarkedTitle _title;

    // Whether each label is in the field, and whether the field is changing its children itself
    // rather than being changed from outside.
    private bool _titleShown;
    private bool _errorShown;
    private bool _placing;

    // Whether the field has ever been on a page, where a class style could have reached its labels.
    private bool _placed;

    /// <summary>
    /// Initializes a new instance of the <see cref="SmrFieldLayout"/> class.
    /// </summary>
    public SmrFieldLayout()
    {
        TitleLabel = new Label { Style = FieldLabelStyles.Instance.Title };
        ErrorLabel = new Label { Style = FieldLabelStyles.Instance.Error };
        _title = new MarkedTitle(TitleLabel);

        Refresh();
    }

    /// <summary>
    /// Gets or sets the view that takes the field's input, shown between the title and the error. In
    /// XAML it is whatever is written between the field's tags.
    /// </summary>
    public View? Content
    {
        get => (View?)GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the title shown above the content, or beside it as <see cref="TitlePlacement"/>
    /// says. Null or empty shows no title, and leaves no room for it unless
    /// <see cref="ReserveTitleSpace"/> keeps some.
    /// </summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Gets or sets the error shown below the content. Null or empty means there is none.
    /// </summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>
    /// Gets whether <see cref="ErrorText"/> holds an error, for a trigger on the content to follow.
    /// </summary>
    public bool HasError => (bool)GetValue(HasErrorProperty);

    /// <summary>
    /// Gets or sets whether the error keeps a line's height when there is none, so that an error coming
    /// and going does not move what lies below. <see langword="true"/> by default.
    /// </summary>
    public bool ReserveErrorSpace
    {
        get => (bool)GetValue(ReserveErrorSpaceProperty);
        set => SetValue(ReserveErrorSpaceProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the title keeps its room when there is none, so that a field without one
    /// lines up with titled fields: a line's height above the content, or beside it the column
    /// <see cref="TitleWidth"/> sets. <see langword="false"/> by default.
    /// </summary>
    public bool ReserveTitleSpace
    {
        get => (bool)GetValue(ReserveTitleSpaceProperty);
        set => SetValue(ReserveTitleSpaceProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the field is required, which puts <see cref="RequiredMark"/> after its
    /// title. A field without a title shows no mark. <see langword="false"/> by default.
    /// </summary>
    /// <remarks>
    /// The field only shows the mark; whether the input is there is the application's to check, and
    /// its error to give through <see cref="ErrorText"/>.
    /// </remarks>
    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    /// <summary>
    /// Gets or sets the mark a required field puts after its title, <c>*</c> by default. It follows the
    /// title as it is, with nothing between them, so a mark that wants a space before it says so:
    /// <c>" (required)"</c>. Null or empty shows none.
    /// </summary>
    public string? RequiredMark
    {
        get => (string?)GetValue(RequiredMarkProperty);
        set => SetValue(RequiredMarkProperty, value);
    }

    /// <summary>
    /// Gets or sets what a screen reader reads in place of the mark, after the title and a space: with
    /// <c>"required"</c>, a field titled Name is read as "Name required". Null by default, which leaves
    /// the title read as it is drawn, mark and all; most screen readers read <c>*</c> as "star" or
    /// "asterisk". The words are the application's, in its own language.
    /// </summary>
    public string? RequiredMarkDescription
    {
        get => (string?)GetValue(RequiredMarkDescriptionProperty);
        set => SetValue(RequiredMarkDescriptionProperty, value);
    }

    /// <summary>
    /// Gets or sets the resource key of the style for the mark, <c>SmrFieldRequiredMark</c> by default.
    /// Null or empty leaves the mark looking like the title.
    /// </summary>
    /// <remarks>
    /// The mark is a <c>Span</c> after the title's text, and a span takes no style class in .NET MAUI,
    /// so its look is a style for <c>Span</c> under this key, in App.xaml or a page's resources. It is
    /// found the way a dynamic resource is: the nearest one wins, and one added later still reaches
    /// it. With no such style the mark looks like the title it follows.
    /// </remarks>
    /// <example>
    /// <code lang="xml"><![CDATA[
    /// <Style x:Key="SmrFieldRequiredMark" TargetType="Span">
    ///     <Setter Property="TextColor" Value="Red" />
    ///     <Setter Property="FontAttributes" Value="Bold" />
    /// </Style>
    /// ]]></code>
    /// </example>
    public string? RequiredMarkStyleKey
    {
        get => (string?)GetValue(RequiredMarkStyleKeyProperty);
        set => SetValue(RequiredMarkStyleKeyProperty, value);
    }

    /// <summary>
    /// Gets or sets the style class an application styles the title through, <c>SmrFieldTitle</c> by
    /// default. Null or empty gives the title none, and leaves it as the field draws it by default.
    /// </summary>
    /// <remarks>
    /// A type of the application's own derived from the field can set this in its constructor, so that
    /// the application's styles name its own class and no Smr name is left in them. A style for
    /// <see cref="SmrFieldLayout"/> that sets it reaches fields of that type alone, as an implicit style
    /// does, not those of a derived type, unless it sets <c>ApplyToDerivedTypes</c>.
    /// </remarks>
    public string? TitleStyleClass
    {
        get => (string?)GetValue(TitleStyleClassProperty);
        set => SetValue(TitleStyleClassProperty, value);
    }

    /// <summary>
    /// Gets or sets the style class an application styles the error through, <c>SmrFieldError</c> by
    /// default. Null or empty gives the error none, and leaves it as the field draws it by default.
    /// </summary>
    /// <remarks>
    /// Named the way <see cref="TitleStyleClass"/> is.
    /// </remarks>
    public string? ErrorStyleClass
    {
        get => (string?)GetValue(ErrorStyleClassProperty);
        set => SetValue(ErrorStyleClassProperty, value);
    }

    /// <summary>
    /// Gets or sets where the title goes: <see cref="FieldTitlePlacement.Top"/>, above the content, by
    /// default, or <see cref="FieldTitlePlacement.Start"/>, beside it.
    /// </summary>
    /// <remarks>
    /// Beside the content, the title is as high as the content's line and its text sits in the middle
    /// of it, level with the text of a one-line input; a style for the title's class that sets
    /// <c>VerticalTextAlignment</c> to <c>Start</c> puts it at the top instead, as beside an editor.
    /// The space between the title and the content is the end of the title's <c>Margin</c>, 8 by
    /// default. A right-to-left layout puts the title on the right.
    /// <para>
    /// A style for the title's class wins over that look where the two meet, beside the content as
    /// above it, so a <c>Margin</c> written for a title above takes the space at the end away. Fields
    /// whose titles go beside can name a class of their own through <see cref="TitleStyleClass"/>, in
    /// the same style that places them.
    /// </para>
    /// </remarks>
    public FieldTitlePlacement TitlePlacement
    {
        get => (FieldTitlePlacement)GetValue(TitlePlacementProperty);
        set => SetValue(TitlePlacementProperty, value);
    }

    /// <summary>
    /// Gets or sets the width of the title's column when the title is beside the content, its margin
    /// included, and a title too long for it wraps. Less than zero, the default, makes the column as
    /// wide as the title, which then takes from the content whatever width it needs. It does nothing
    /// while the title is above the content.
    /// </summary>
    /// <remarks>
    /// Fields whose titles differ in length line up only with one width for all of them, which one
    /// implicit style for <see cref="SmrFieldLayout"/> gives every field on a page.
    /// </remarks>
    public double TitleWidth
    {
        get => (double)GetValue(TitleWidthProperty);
        set => SetValue(TitleWidthProperty, value);
    }

    /// <summary>
    /// Gets the label that shows the title, for a layout manager of a derived type to place.
    /// </summary>
    /// <remarks>
    /// It is in <c>Children</c> only while it shows a title or keeps room for one. Its text, its
    /// style classes and what a screen reader reads of it are the field's to set.
    /// </remarks>
    protected Label TitleLabel { get; }

    /// <summary>
    /// Gets the label that shows the error, for a layout manager of a derived type to place.
    /// </summary>
    /// <remarks>
    /// It is in <c>Children</c> only while it shows an error or keeps a line for one. Its text, its
    /// style classes and what a screen reader reads of it are the field's to set.
    /// </remarks>
    protected Label ErrorLabel { get; }

    /// <summary>
    /// Creates what places the title, the content and the error as <see cref="TitlePlacement"/> says,
    /// the content taking whatever room is left.
    /// </summary>
    /// <returns>The layout manager for this field.</returns>
    /// <remarks>
    /// A derived type overrides this to place them otherwise. The manager it returns places what is in
    /// <c>Children</c>, which holds <see cref="TitleLabel"/> and <see cref="ErrorLabel"/> only while they
    /// show.
    /// </remarks>
    protected override ILayoutManager CreateLayoutManager() => new FieldStack(this);

    /// <inheritdoc/>
    protected override void OnParentSet()
    {
        base.OnParentSet();
        _placed |= Parent is not null;
    }

    // A change to the children from outside has already been made when .NET MAUI says so, and the
    // platform told of it. Each is undone the same way, so that the platform is told of that too,
    // before the caller is told why.

    /// <summary>
    /// Called once a view has been added to <c>Children</c>. A view the field did not add itself is
    /// taken out again, and <see cref="InvalidOperationException"/> thrown: the views in the field are
    /// its own.
    /// </summary>
    /// <param name="index">Where the view was added.</param>
    /// <param name="view">The view added.</param>
    /// <remarks>
    /// An override that does not call this lets views in, and leaves the field's own placing of its
    /// title and error to go wrong.
    /// </remarks>
    protected override void OnAdd(int index, IView view)
    {
        base.OnAdd(index, view);
        Refuse(() => RemoveAt(index));
    }

    /// <summary>
    /// Called once a view has been inserted into <c>Children</c>. A view the field did not insert
    /// itself is taken out again, and <see cref="InvalidOperationException"/> thrown.
    /// </summary>
    /// <param name="index">Where the view was inserted.</param>
    /// <param name="view">The view inserted.</param>
    /// <remarks>
    /// An override that does not call this lets views in, as <see cref="OnAdd"/> says.
    /// </remarks>
    protected override void OnInsert(int index, IView view)
    {
        base.OnInsert(index, view);
        Refuse(() => RemoveAt(index));
    }

    /// <summary>
    /// Called once a view has been taken out of <c>Children</c>. A view the field did not take out
    /// itself is put back where it was, and <see cref="InvalidOperationException"/> thrown.
    /// </summary>
    /// <param name="index">Where the view was.</param>
    /// <param name="view">The view taken out.</param>
    /// <remarks>
    /// An override that does not call this lets views go, as <see cref="OnAdd"/> says.
    /// </remarks>
    protected override void OnRemove(int index, IView view)
    {
        base.OnRemove(index, view);
        Refuse(() => Insert(index, view));
    }

    /// <summary>
    /// Called once <c>Children</c> has been cleared. Unless the field cleared it itself, what the
    /// field shows is put back, and <see cref="InvalidOperationException"/> thrown.
    /// </summary>
    /// <remarks>
    /// An override that does not call this leaves the field empty, as <see cref="OnAdd"/> says.
    /// </remarks>
    protected override void OnClear()
    {
        base.OnClear();
        Refuse(PutBack);
    }

    /// <summary>
    /// Called once a view in <c>Children</c> has been replaced. Unless the field replaced it itself,
    /// the old view is put back, and <see cref="InvalidOperationException"/> thrown.
    /// </summary>
    /// <param name="index">Where the view was replaced.</param>
    /// <param name="view">The view put in.</param>
    /// <param name="oldView">The view replaced.</param>
    /// <remarks>
    /// An override that does not call this lets views be replaced, as <see cref="OnAdd"/> says.
    /// </remarks>
    protected override void OnUpdate(int index, IView view, IView oldView)
    {
        base.OnUpdate(index, view, oldView);
        Refuse(() => this[index] = oldView);
    }

    private void OnTitlePlacementChanged()
    {
        TitleLabel.Style = TitlePlacement == FieldTitlePlacement.Start ? FieldLabelStyles.Instance.TitleAtStart : FieldLabelStyles.Instance.Title;
        InvalidateMeasure();
    }

    private static void OnErrorTextChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var field = (SmrFieldLayout)bindable;
        field.SetValue(HasErrorPropertyKey, !string.IsNullOrEmpty((string?)newValue));
        field.Refresh();
    }

    // The text, or with none, a blank line when its height is to be kept and nothing otherwise. A
    // blank line, not an empty one: an empty label measures no height at all.
    private static string? Kept(string? text, bool keepLine) => text ?? (keepLine ? " " : null);

    // The application's class alone: the field's own look is the label's Style, which a class style
    // wins over where the two meet.
    private void UseClass(Label label, string? name)
    {
        var had = label.StyleClass is { Count: > 0 } classes ? classes : null;
        if (string.IsNullOrEmpty(name) ? had is null : had is [var only] && only == name)
        {
            return;
        }

        if (had is not null && _placed)
        {
            ForgetClassStyle(label);
        }

        label.StyleClass = string.IsNullOrEmpty(name) ? [] : [name];
    }

    // .NET MAUI 10 takes a class style off a view only when the view's new classes find a style of
    // their own, so a class taken away, or changed to one that nothing styles, would leave the old
    // class's style on the label. Taking a class whose style is found first, one that sets nothing,
    // takes the old style off. Only a field that has been on a page needs it, so the reset goes into
    // its resources only then, and the many fields whose classes are set once never hold it. It is
    // looked for each time rather than remembered, since the application may replace the resources.
    private void ForgetClassStyle(Label label)
    {
        var resources = Resources;
        if (!resources.Values.Any(value => value is IList<Style> styles && styles.Contains(ClassReset)))
        {
            resources.Add(ClassReset);
        }

        label.StyleClass = [ClassReset.Class];
    }

    // What a screen reader reads of the title: as drawn, unless the application has said what to read
    // in the mark's place.
    private static void Describe(Label label, string? title, string? markDescription)
    {
        if (title is null || string.IsNullOrEmpty(markDescription))
        {
            label.ClearValue(SemanticProperties.DescriptionProperty);
        }
        else
        {
            SemanticProperties.SetDescription(label, $"{title} {markDescription}");
        }
    }

    private void Refresh()
    {
        UseClass(TitleLabel, TitleStyleClass);
        UseClass(ErrorLabel, ErrorStyleClass);
        _title.UseMarkStyle(RequiredMarkStyleKey);

        var title = string.IsNullOrEmpty(Title) ? null : Title;
        var mark = IsRequired && title is not null && !string.IsNullOrEmpty(RequiredMark) ? RequiredMark : null;
        _title.Show(Kept(title, ReserveTitleSpace), mark);
        AutomationProperties.SetIsInAccessibleTree(TitleLabel, title is not null);
        Describe(TitleLabel, title, mark is null ? null : RequiredMarkDescription);
        PlaceTitle(title is not null || ReserveTitleSpace);

        // The blank line is there for its height, and a screen reader is not to stop on it.
        var error = HasError ? ErrorText : null;
        ErrorLabel.Text = Kept(error, ReserveErrorSpace);
        AutomationProperties.SetIsInAccessibleTree(ErrorLabel, error is not null);
        PlaceError(error is not null || ReserveErrorSpace);
    }

    // A label is in the field only while it shows, so that a field without a title or an error has
    // nothing of it to measure. The content is never taken out for a label's sake: an entry being
    // typed in would lose its focus.
    private void PlaceTitle(bool shown)
    {
        if (shown != _titleShown)
        {
            _titleShown = shown;
            Placing(() =>
            {
                if (shown)
                {
                    Insert(0, TitleLabel);
                }
                else
                {
                    Remove(TitleLabel);
                }
            });
        }
    }

    private void PlaceError(bool shown)
    {
        if (shown != _errorShown)
        {
            _errorShown = shown;
            Placing(() =>
            {
                if (shown)
                {
                    Add(ErrorLabel);
                }
                else
                {
                    Remove(ErrorLabel);
                }
            });
        }
    }

    private void OnContentChanged(View? oldValue, View? newValue) => Placing(() =>
    {
        if (oldValue is not null)
        {
            Remove(oldValue);
        }

        if (newValue is not null)
        {
            Insert(_titleShown ? 1 : 0, newValue);
        }
    });

    // Puts back what the field shows, in the order it is drawn and read.
    private void PutBack()
    {
        if (_titleShown)
        {
            Add(TitleLabel);
        }

        if (Content is { } content)
        {
            Add(content);
        }

        if (_errorShown)
        {
            Add(ErrorLabel);
        }
    }

    private void Placing(Action change)
    {
        var placing = _placing;
        _placing = true;

        try
        {
            change();
        }
        finally
        {
            _placing = placing;
        }
    }

    private void Refuse(Action undo)
    {
        if (_placing)
        {
            return;
        }

        Placing(undo);

        throw new InvalidOperationException(
            $"The views in a {nameof(SmrFieldLayout)} are its own: the title, the content and the error. " +
            $"Give it the view that takes the input as its {nameof(Content)} instead.");
    }

    // With the title on top, the title, the content and the error one under another, as they are in
    // the children: each line takes the height it asks for, and the content whatever is left of a
    // height the field is given, or what it asks for when the field is given none.
    //
    // With the title at the start, the title in a column of its own beside the content, and the error
    // under the content alone. The column is TitleWidth wide, or as wide as the title asks without
    // one, and as high as the content's line, which is whatever height the error leaves. The platform
    // mirrors the whole for a right-to-left layout, as it does .NET MAUI's own layouts.
    private sealed class FieldStack(SmrFieldLayout field) : LayoutManager(field)
    {
        public override Size Measure(double widthConstraint, double heightConstraint)
        {
            var padding = field.Padding;
            var width = widthConstraint - padding.HorizontalThickness;
            var height = heightConstraint - padding.VerticalThickness;

            var measured = field.TitlePlacement == FieldTitlePlacement.Start
                ? MeasureBeside(width, height)
                : MeasureAbove(width, height);

            var layout = (IView)field;
            return new Size(
                ResolveConstraints(widthConstraint, layout.Width, measured.Width + padding.HorizontalThickness, layout.MinimumWidth, layout.MaximumWidth),
                ResolveConstraints(heightConstraint, layout.Height, measured.Height + padding.VerticalThickness, layout.MinimumHeight, layout.MaximumHeight));
        }

        public override Size ArrangeChildren(Rect bounds)
        {
            var padding = field.Padding;
            var inside = new Rect(
                bounds.Left + padding.Left,
                bounds.Top + padding.Top,
                bounds.Width - padding.HorizontalThickness,
                bounds.Height - padding.VerticalThickness);

            if (field.TitlePlacement == FieldTitlePlacement.Start)
            {
                ArrangeBeside(inside);
            }
            else
            {
                ArrangeAbove(inside);
            }

            return bounds.Size;
        }

        private Size MeasureBeside(double width, double height)
        {
            var title = Shown(field.TitleLabel);
            var error = Shown(field.ErrorLabel);
            var content = Shown(field.Content);

            double column = 0;
            double titleHeight = 0;
            if (title is not null)
            {
                var size = title.Measure(TitleWidth() ?? width, double.PositiveInfinity);
                column = TitleWidth() ?? size.Width;
                titleHeight = size.Height;
            }

            var rest = Math.Max(0, width - column);
            var errorSize = error?.Measure(rest, double.PositiveInfinity) ?? Size.Zero;
            var contentSize = content?.Measure(rest, Math.Max(0, height - errorSize.Height)) ?? Size.Zero;

            return new Size(
                column + Math.Max(contentSize.Width, errorSize.Width),
                Math.Max(titleHeight, contentSize.Height) + errorSize.Height);
        }

        private void ArrangeBeside(Rect inside)
        {
            var title = Shown(field.TitleLabel);
            var error = Shown(field.ErrorLabel);
            var content = Shown(field.Content);

            var column = title is null ? 0 : TitleWidth() ?? title.DesiredSize.Width;
            var errorHeight = error?.DesiredSize.Height ?? 0;
            var line = Math.Max(0, inside.Height - errorHeight);
            var rest = Math.Max(0, inside.Width - column);

            title?.Arrange(new Rect(inside.Left, inside.Top, column, line));
            content?.Arrange(new Rect(inside.Left + column, inside.Top, rest, line));
            error?.Arrange(new Rect(inside.Left + column, inside.Top + line, rest, errorHeight));
        }

        // The width the application set for the title's column, or null for as wide as the title asks.
        // An infinite width is read as unset too, as a column that wide could not be laid out.
        private double? TitleWidth() => double.IsFinite(field.TitleWidth) && field.TitleWidth >= 0 ? field.TitleWidth : null;

        // The view if it is in the field and takes room there, otherwise null.
        private IView? Shown(IView? view) =>
            view is not null && view.Visibility != Visibility.Collapsed && field.Contains(view) ? view : null;

        private Size MeasureAbove(double width, double height)
        {
            double measuredWidth = 0;
            double lines = 0;
            IView? content = null;

            foreach (var child in field)
            {
                if (child.Visibility == Visibility.Collapsed)
                {
                    continue;
                }

                if (child == field.Content)
                {
                    content = child;
                    continue;
                }

                var line = child.Measure(width, double.PositiveInfinity);
                measuredWidth = Math.Max(measuredWidth, line.Width);
                lines += line.Height;
            }

            var measuredHeight = lines;
            if (content is not null)
            {
                var size = content.Measure(width, Math.Max(0, height - lines));
                measuredWidth = Math.Max(measuredWidth, size.Width);
                measuredHeight += size.Height;
            }

            return new Size(measuredWidth, measuredHeight);
        }

        private void ArrangeAbove(Rect inside)
        {
            var y = inside.Top;

            double lines = 0;
            foreach (var child in field)
            {
                if (child.Visibility != Visibility.Collapsed && child != field.Content)
                {
                    lines += child.DesiredSize.Height;
                }
            }

            foreach (var child in field)
            {
                if (child.Visibility == Visibility.Collapsed)
                {
                    continue;
                }

                var line = child == field.Content ? Math.Max(0, inside.Height - lines) : child.DesiredSize.Height;
                child.Arrange(new Rect(inside.Left, y, inside.Width, line));
                y += line;
            }
        }
    }
}
