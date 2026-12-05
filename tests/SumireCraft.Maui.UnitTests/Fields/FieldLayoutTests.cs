using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// The default template's root does no work the field has not asked for: a field is built often, a
// form at a time, and each class given or style looked up is work done again for every field.
public class FieldLayoutTests
{
    // The field tells its classes as soon as its template is applied. Shown at construction as well,
    // they were given twice for every field built.

    [Fact]
    public void TheLabels_CarryNoClassesUntilTheLayoutIsToldWhich()
    {
        var layout = new FieldLayout();

        AssertNoClasses(layout.TitleLabel);
        AssertNoClasses(layout.ErrorLabel);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void TheFirstClassesTold_AreShownEvenWhenThereAreNone(string? name)
    {
        var layout = new FieldLayout();

        layout.UseClasses(name, name);

        Assert.Equal([FieldLayout.TitleDefaultClass], layout.TitleLabel.StyleClass);
        Assert.Contains(FieldLayout.ErrorDefaultClass, layout.ErrorLabel.StyleClass);
    }

    [Fact]
    public void TheClassesTold_FollowTheDefaults()
    {
        var layout = new FieldLayout();

        layout.UseClasses("AppFieldTitle", "AppFieldError");

        Assert.Equal([FieldLayout.TitleDefaultClass, "AppFieldTitle"], layout.TitleLabel.StyleClass);
        Assert.Equal("AppFieldError", layout.ErrorLabel.StyleClass[^1]);
    }

    // The mark's style is looked up only for a mark that is shown. A field not required, as most
    // are, asked for the default key at its first refresh and got a new span looked up for nothing.

    [Fact]
    public void AMarkStyleAskedForWhileNoMarkShows_TakesNoNewMark()
    {
        var layout = new FieldLayout();
        layout.ShowTitle("Name", "*");
        var mark = Mark(layout);
        layout.ShowTitle("Name", null);

        layout.UseMarkStyle("SmrFieldRequiredMark");
        layout.ShowTitle("Name", "*");

        Assert.Same(mark, Mark(layout));
    }

    // A field not required whose XAML names a key of its own: the default key at the first refresh,
    // the application's next. Neither is looked up, so the mark is not replaced for the second.
    [Fact]
    public void AMarkStyleChangedWhileNoMarkShows_TakesNoNewMark()
    {
        var layout = new FieldLayout();
        layout.ShowTitle("Name", "*");
        var mark = Mark(layout);
        layout.ShowTitle("Name", null);

        layout.UseMarkStyle("SmrFieldRequiredMark");
        layout.ShowTitle("Name", null);
        layout.UseMarkStyle("AppFieldRequiredMark");
        layout.ShowTitle("Name", "*");

        Assert.Same(mark, Mark(layout));
    }

    [Fact]
    public void AMarkStyleAskedForWhileNoMarkShows_ReachesTheMarkOnceShown()
    {
        var layout = new FieldLayout();
        _ = new Grid { Resources = new ResourceDictionary { { "SmrFieldRequiredMark", RedMark() } }, Children = { layout } };

        layout.UseMarkStyle("SmrFieldRequiredMark");
        layout.ShowTitle("Name", null);
        layout.ShowTitle("Name", "*");

        Assert.Equal(Colors.Red, Mark(layout).TextColor);
    }

    [Fact]
    public void AMarkStyleTakenAwayWhileNoMarkShows_IsGoneOnceTheMarkShowsAgain()
    {
        var layout = new FieldLayout();
        _ = new Grid { Resources = new ResourceDictionary { { "SmrFieldRequiredMark", RedMark() } }, Children = { layout } };
        layout.UseMarkStyle("SmrFieldRequiredMark");
        layout.ShowTitle("Name", "*");
        layout.ShowTitle("Name", null);

        layout.UseMarkStyle(null);
        layout.ShowTitle("Name", "*");

        Assert.Null(Mark(layout).Style);
        Assert.Null(Mark(layout).TextColor);
    }

    [Fact]
    public void AMarkStyleChangedWhileTheMarkShows_ReachesItAtOnce()
    {
        var layout = new FieldLayout();
        var resources = new ResourceDictionary { { "SmrFieldRequiredMark", RedMark() } };
        _ = new Grid { Resources = resources, Children = { layout } };
        layout.ShowTitle("Name", "*");

        layout.UseMarkStyle("SmrFieldRequiredMark");

        Assert.Equal(Colors.Red, Mark(layout).TextColor);
    }

    private static Style RedMark() => new(typeof(Span))
    {
        Setters = { new Setter { Property = Span.TextColorProperty, Value = Colors.Red } },
    };

    private static Span Mark(FieldLayout layout) =>
        layout.TitleLabel.FormattedText is { Spans: [_, var mark] } ? mark : throw new InvalidOperationException("No mark is shown.");

    private static void AssertNoClasses(Label label) =>
        Assert.True(label.StyleClass is null or { Count: 0 }, $"The label carries {string.Join(", ", label.StyleClass ?? [])}.");
}
