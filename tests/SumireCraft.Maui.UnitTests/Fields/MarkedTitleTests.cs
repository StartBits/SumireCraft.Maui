using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// The mark's style is looked up only for a mark that is shown. A field is built often, a form at a
// time, and most are not required, so a style looked up for a mark never shown is work done for
// nothing in every one of them.
public class MarkedTitleTests
{
    // Where a style for the mark is found. A view holds its parent weakly, so the test holds it.
    private readonly Grid _page = new()
    {
        Resources = new ResourceDictionary
        {
            {
                "SmrFieldRequiredMark",
                new Style(typeof(Span)) { Setters = { new Setter { Property = Span.TextColorProperty, Value = Colors.Red } } }
            },
        },
    };

    // A mark that has never had a key takes its first as it is, without a new mark in its place.
    [Fact]
    public void AMarkStyleAskedForWhileNoMarkShows_TakesNoNewMark()
    {
        var label = new Label();
        var title = new MarkedTitle(label);
        title.Show("Name", "*");
        var mark = Mark(label);
        title.Show("Name", null);

        title.UseMarkStyle("SmrFieldRequiredMark");
        title.Show("Name", "*");

        Assert.Same(mark, Mark(label));
    }

    // A field not required whose XAML names a key of its own: the default key at the first refresh,
    // the application's next. Neither is looked up, so the mark is not replaced for the second.
    [Fact]
    public void AMarkStyleChangedWhileNoMarkShows_TakesNoNewMark()
    {
        var label = new Label();
        var title = new MarkedTitle(label);
        title.Show("Name", "*");
        var mark = Mark(label);
        title.Show("Name", null);

        title.UseMarkStyle("SmrFieldRequiredMark");
        title.Show("Name", null);
        title.UseMarkStyle("AppFieldRequiredMark");
        title.Show("Name", "*");

        Assert.Same(mark, Mark(label));
    }

    [Fact]
    public void AMarkStyleAskedForWhileNoMarkShows_ReachesTheMarkOnceShown()
    {
        var label = StyledLabel();
        var title = new MarkedTitle(label);

        title.UseMarkStyle("SmrFieldRequiredMark");
        title.Show("Name", null);
        title.Show("Name", "*");

        Assert.Equal(Colors.Red, Mark(label).TextColor);
    }

    [Fact]
    public void AMarkStyleTakenAwayWhileNoMarkShows_IsGoneOnceTheMarkShowsAgain()
    {
        var label = StyledLabel();
        var title = new MarkedTitle(label);
        title.UseMarkStyle("SmrFieldRequiredMark");
        title.Show("Name", "*");
        title.Show("Name", null);

        title.UseMarkStyle(null);
        title.Show("Name", "*");

        Assert.Null(Mark(label).Style);
        Assert.Null(Mark(label).TextColor);
    }

    [Fact]
    public void AMarkStyleChangedWhileTheMarkShows_ReachesItAtOnce()
    {
        var label = StyledLabel();
        var title = new MarkedTitle(label);
        title.Show("Name", "*");

        title.UseMarkStyle("SmrFieldRequiredMark");

        Assert.Equal(Colors.Red, Mark(label).TextColor);
    }

    // A label placed where a style for the mark is found.
    private Label StyledLabel()
    {
        var label = new Label();
        _page.Add(label);
        return label;
    }

    private static Span Mark(Label label) =>
        label.FormattedText is { Spans: [_, var mark] } ? mark : throw new InvalidOperationException("No mark is shown.");
}
