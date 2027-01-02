using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Choosers;

// Where the accessories lie in a field, which Android and Apple's platforms are told rather than work
// out by themselves.
public class AccessoryRowTests
{
    // A field 200 by 44, with a border of 2 but for 6 at its end.
    private static readonly Rect Inside = new(2, 2, 192, 40);

    [Fact]
    public void TheLast_IsOutermostAndReachesTheBorder()
    {
        var row = Place(false, Box(44), Box(30));

        Assert.Equal(new Rect(120, 2, 44, 40), row[0].Bounds);
        Assert.Equal(new Rect(164, 2, 30, 40), row[1].Bounds);
        Assert.Equal(new Point(142, 22), row[0].Middle);
    }

    // The border's sides have been turned already.
    [Fact]
    public void LaidOutRightToLeft_TheLastIsAtTheLeft()
    {
        var row = Place(true, Box(44), Box(30));

        Assert.Equal(new Rect(32, 2, 44, 40), row[0].Bounds);
        Assert.Equal(new Rect(2, 2, 30, 40), row[1].Bounds);
    }

    // The margin is outside what is pressed, and the padding inside it, round the picture.
    [Theory]
    [InlineData(false, 140, 160)]
    [InlineData(true, 12, 36)]
    public void MarginAndPadding_TurnWithTheField(bool rightToLeft, double left, double middle)
    {
        var box = new AccessoryBox(44, new Thickness(6, 3, 10, 1), new Thickness(10, 8, 14, 4));

        var (bounds, centre) = Assert.Single(Place(rightToLeft, box));

        Assert.Equal(new Rect(left, 5, 44, 36), bounds);
        Assert.Equal(new Point(middle, 25), centre);
    }

    // At the field's start, with its margin and padding turned as the others' are.
    [Theory]
    [InlineData(false, 8, 28)]
    [InlineData(true, 144, 168)]
    public void TheLeadingOne_LiesAgainstTheBorderAtTheStart(bool rightToLeft, double left, double middle)
    {
        var box = new AccessoryBox(44, new Thickness(6, 3, 10, 1), new Thickness(10, 8, 14, 4));

        var (bounds, centre) = AccessoryRow.PlaceLeading(box, Inside, rightToLeft);

        Assert.Equal(new Rect(left, 5, 44, 36), bounds);
        Assert.Equal(new Point(middle, 25), centre);
    }

    [Fact]
    public void TheRoomTaken_IsEveryWidthAndMargin()
    {
        Assert.Equal(0, AccessoryRow.RoomOf([]));
        Assert.Equal(90, AccessoryRow.RoomOf([Box(44), new AccessoryBox(30, new Thickness(6, 3, 10, 1), new Thickness(8))]));
    }

    private static AccessoryBox Box(double width) => new(width, default, new Thickness(8, 0));

    private static IReadOnlyList<(Rect Bounds, Point Middle)> Place(bool rightToLeft, params AccessoryBox[] boxes) =>
        AccessoryRow.Place(boxes, Inside, rightToLeft);
}
