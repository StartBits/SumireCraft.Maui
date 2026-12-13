using System.ComponentModel;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// Shows a <see cref="SmrFieldLayout"/>'s title in its label, with a required mark after it when there
/// is one.
/// </summary>
/// <remarks>
/// The mark is a span of its own, so that a style can reach it alone, and it follows the title's text
/// so that it stays right after the last word of a title that wraps. Its style is found under a
/// resource key, the way a dynamic resource is, since a span takes no style class in .NET MAUI.
/// </remarks>
internal sealed class MarkedTitle
{
    // What a span does not take from its label by itself. .NET MAUI hands a span its label's whole
    // font only when the span's own font is unset, and it never is, since the label's size always
    // fills it in; so a span keeps the label's size and colour but loses its family and attributes.
    // A label and a span share these properties, both taking them from FontElement.
    private static readonly BindableProperty[] Font =
        [Label.FontFamilyProperty, Label.FontAttributesProperty, Label.FontAutoScalingEnabledProperty];

    private readonly Label _label;
    private readonly Span _titleSpan = new();
    private readonly FormattedString _marked;

    private Span _markSpan = new();

    // The key asked for, and the one the mark has been given. The mark is given the key only when it
    // is shown: most fields are not required, and looking up a style for a mark never shown is work
    // for nothing.
    private string? _markStyleKey;
    private string? _markSpanKey;

    public MarkedTitle(Label label)
    {
        _label = label;
        _marked = new FormattedString { Spans = { _titleSpan, _markSpan } };

        // The label and the spans live and die with the field, so listening to them holds nothing
        // longer than it lives.
        label.PropertyChanged += OnLabelPropertyChanged;
        _markSpan.PropertyChanged += OnMarkPropertyChanged;
        ShowFont();
    }

    /// <summary>
    /// Shows the text, with the mark after it when one is given.
    /// </summary>
    public void Show(string? text, string? mark)
    {
        if (string.IsNullOrEmpty(mark))
        {
            _label.FormattedText = null;
            _label.Text = text;
            return;
        }

        _titleSpan.Text = text;
        KeyMark();
        _markSpan.Text = mark;
        _label.FormattedText = _marked;
    }

    /// <summary>
    /// Has the mark take the style found under the key. Null or empty leaves it looking like the
    /// title. A mark not shown takes it when it is.
    /// </summary>
    public void UseMarkStyle(string? key)
    {
        _markStyleKey = key;

        if (_label.FormattedText == _marked)
        {
            KeyMark();
        }
    }

    // What a style and the styles it is based on set.
    private static HashSet<BindableProperty> SetBy(Style? style)
    {
        var set = new HashSet<BindableProperty>();
        for (; style is not null; style = style.BasedOn)
        {
            foreach (var setter in style.Setters)
            {
                if (setter.Property is { } property)
                {
                    set.Add(property);
                }
            }
        }

        return set;
    }

    private void OnLabelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (Array.Exists(Font, property => property.PropertyName == e.PropertyName))
        {
            ShowFont();
        }
    }

    private void OnMarkPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == Span.StyleProperty.PropertyName)
        {
            ShowFont();
        }
    }

    // Gives the mark the key asked for, unless it has it already.
    private void KeyMark()
    {
        if (_markStyleKey == _markSpanKey)
        {
            return;
        }

        var key = _markStyleKey;
        var mark = _markSpan;

        // A style found through a dynamic resource stays on a span after the resource is let go of,
        // and nothing public takes it off again without hiding the next one found. So each key gets
        // a mark of its own, which has never held another key's style. A mark that has had none can
        // take one as it is.
        if (!string.IsNullOrEmpty(_markSpanKey))
        {
            mark.PropertyChanged -= OnMarkPropertyChanged;
            mark = new Span { Text = mark.Text };
            mark.PropertyChanged += OnMarkPropertyChanged;
            _marked.Spans[1] = mark;
            _markSpan = mark;
        }

        _markSpanKey = key;

        if (!string.IsNullOrEmpty(key))
        {
            mark.SetDynamicResource(Span.StyleProperty, key);
        }

        ShowFont();
    }

    // Hands the label's font to the title's span, and to the mark wherever the mark's style says
    // nothing of it. Where the style does say, the mark's own value is cleared, so the style shows.
    private void ShowFont()
    {
        var styled = SetBy(_markSpan.Style);
        foreach (var property in Font)
        {
            var value = _label.GetValue(property);
            _titleSpan.SetValue(property, value);

            if (styled.Contains(property))
            {
                _markSpan.ClearValue(property);
            }
            else
            {
                _markSpan.SetValue(property, value);
            }
        }
    }
}
