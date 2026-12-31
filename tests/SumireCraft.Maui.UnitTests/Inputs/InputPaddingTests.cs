using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Inputs;

/// <summary>
/// Whose padding each side of an input holds, and what the library gives it: worked out here, and set
/// on an EditText on Android alone.
/// </summary>
public class InputPaddingTests
{
    private static readonly Sides Platform = new(10, 26, 10, 29);

    [Fact]
    public void ThePlatformsPadding_IsMovedInByTheBorderAtTheSidesAlone()
    {
        var padding = new InputPadding(Platform);

        Assert.Equal(new Sides(18, 26, 13, 29), padding.Next(Platform, 8, 3));
    }

    [Fact]
    public void ThePlatformsPadding_FollowsTheBorderAndComesBackWithoutOne()
    {
        var padding = new InputPadding(Platform);
        var now = padding.Next(Platform, 8, 8);

        now = padding.Next(now, 2, 4);
        Assert.Equal(new Sides(12, 26, 14, 29), now);

        Assert.Equal(Platform, padding.Next(now, 0, 0));
    }

    /// <remarks>
    /// As a mapper gives it, before the border is first drawn.
    /// </remarks>
    [Fact]
    public void PaddingGivenBeforeTheBorder_IsKeptAsItIs()
    {
        var padding = new InputPadding(Platform);

        var now = padding.Next(Platform with { Left = 63 }, 8, 8);
        Assert.Equal(new Sides(63, 26, 18, 29), now);

        Assert.Equal(new Sides(63, 26, 10, 29), padding.Next(now, 0, 0));
    }

    [Fact]
    public void PaddingGivenAfterTheBorder_IsKeptAsItIs()
    {
        var padding = new InputPadding(Platform);
        var now = padding.Next(Platform, 8, 8);

        now = padding.Next(now with { Left = 63 }, 8, 8);
        Assert.Equal(new Sides(63, 26, 18, 29), now);

        now = padding.Next(now, 12, 12);
        Assert.Equal(new Sides(63, 26, 22, 29), now);

        Assert.Equal(new Sides(63, 26, 10, 29), padding.Next(now, 0, 0));
    }

    [Fact]
    public void PaddingGivenAtEverySide_IsKeptAtEverySide()
    {
        var padding = new InputPadding(Platform);
        var now = padding.Next(Platform, 8, 8);
        var given = new Sides(1, 2, 3, 4);

        now = padding.Next(given, 8, 8);
        Assert.Equal(given, now);

        Assert.Equal(given, padding.Next(now, 0, 0));
    }

    /// <remarks>
    /// Less than the border's thickness runs the text onto the border, which is the application's to
    /// choose.
    /// </remarks>
    [Fact]
    public void PaddingThinnerThanTheBorder_IsKeptAsItIs()
    {
        var padding = new InputPadding(Platform);

        Assert.Equal(0, padding.Next(Platform with { Left = 0 }, 8, 8).Left);
    }

    [Fact]
    public void PaddingGivenAgain_TakesThePlaceOfWhatWasGivenBefore()
    {
        var padding = new InputPadding(Platform);
        var now = padding.Next(Platform with { Left = 63 }, 8, 8);

        now = padding.Next(now with { Left = 40 }, 8, 8);

        Assert.Equal(40, now.Left);
        Assert.Equal(40, padding.Next(now, 0, 0).Left);
    }

    /// <remarks>
    /// Laid out right to left, an application gives the start 63 where it had the right: what was left
    /// at the right is the start's now, and the end is still the library's.
    /// </remarks>
    [Fact]
    public void Turned_ASideIsComparedWithWhatTheOtherWasLeftAt()
    {
        var padding = new InputPadding(new Sides(10, 26, 12, 29));
        padding.Next(new Sides(10, 26, 12, 29), 2, 8);

        padding.Turn();

        Assert.Equal(new Sides(63, 26, 12, 29), padding.Next(new Sides(63, 26, 12, 29), 8, 2));
        Assert.Equal(new Sides(63, 26, 10, 29), padding.Next(new Sides(63, 26, 12, 29), 0, 0));
    }

    [Fact]
    public void Turned_PaddingGivenAtOneSideIsTheOthers()
    {
        var padding = new InputPadding(Platform);
        padding.Next(Platform with { Left = 63 }, 8, 8);

        padding.Turn();

        Assert.Equal(new Sides(22, 26, 63, 29), padding.Next(new Sides(18, 26, 63, 29), 12, 12));
    }
}
