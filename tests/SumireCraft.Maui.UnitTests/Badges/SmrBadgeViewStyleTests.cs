using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Badges;

// Which of an application's styles reach a badge view, which the README tells app authors who move
// from 1.x, where it was a ContentView: nothing in .NET MAUI says so when a style stops reaching a
// view, or starts to.
public class SmrBadgeViewStyleTests
{
    private static readonly Thickness Styled = new(7);

    [Fact]
    public void AStyleForTheBadgeView_ReachesIt()
    {
        Assert.Equal(Styled, MarginUnder(new Style(typeof(SmrBadgeView))));
    }

    [Fact]
    public void AStyleForEveryLayout_ReachesIt()
    {
        Assert.Equal(Styled, MarginUnder(new Style(typeof(Layout)) { ApplyToDerivedTypes = true }));
    }

    [Fact]
    public void AStyleForLayoutsAlone_DoesNot()
    {
        Assert.Equal(Thickness.Zero, MarginUnder(new Style(typeof(Layout))));
    }

    [Fact]
    public void AStyleForEveryContentView_DoesNot()
    {
        Assert.Equal(Thickness.Zero, MarginUnder(new Style(typeof(ContentView)) { ApplyToDerivedTypes = true }));
    }

    /// <summary>
    /// The margin of a badge view on a page whose resources hold the style, once the style sets one.
    /// </summary>
    private static Thickness MarginUnder(Style style)
    {
        style.Setters.Add(View.MarginProperty, Styled);
        var badge = new SmrBadgeView { Text = "7", Content = new Button() };
        var page = new ContentPage { Resources = { style } };

        page.Content = badge;

        return badge.Margin;
    }
}
