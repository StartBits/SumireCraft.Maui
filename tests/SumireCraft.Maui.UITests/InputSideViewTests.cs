namespace SumireCraft.Maui.UITests;

/// <summary>
/// Where the icons an application put at the sides of an input's text are drawn under the library's
/// border: in a view of their own on iOS and Mac Catalyst, and as a compound drawable on Android.
/// </summary>
/// <remarks>
/// The sample's IconEntry puts a blue mark before its text, always shown, under a red border eight
/// points thick at the side the text starts from and two elsewhere. On iOS and Mac Catalyst the mark
/// sits six points inside a view of its own, and a green one after the text is shown while the entry
/// is being edited, for which Android has no setting of its own. On Android the mark has no room of
/// its own before it: the platform keeps it in by the room it keeps the text in by, a few units,
/// less than the border is thick. Each test reads a row of pixels through the middle of the entry,
/// from one of its sides: the border, then the room between it and the mark, then the mark. An icon
/// put at the border instead of past it puts its mark onto the border or against it, with no room
/// between. Windows has no place for an icon in an input, and the sample shows none there.
/// </remarks>
public abstract class InputSideViewTests : SamplePageTests
{
    private const string PageTitle = "Inputs";
    private const string PageScroll = "InputsPageScroll";
    private const string FirstEntry = "ColouredEntry";
    private protected const string IconEntry = "IconEntry";
    private const string RightToLeftIconEntry = "RightToLeftIconEntry";

    // The least room, in pixels, between the border and a mark the application's view keeps six
    // points off it: Mac Catalyst on a runner's screen draws those six points across under five
    // pixels, and a pixel at each end may be blended with the border or the mark.
    private protected const int LeastRoom = 2;

    // How far in from a side of a picture its border may begin, in pixels.
    private const int EdgeSlack = 4;

    private protected InputSideViewTests(SampleAppFixture app)
        : base(app)
    {
    }

    /// <remarks>
    /// Laid out right to left, the text starts from the right, and the view before it is there,
    /// inside the thicker border.
    /// </remarks>
    [Theory]
    [InlineData(IconEntry, false)]
    [InlineData(RightToLeftIconEntry, true)]
    public void AViewBeforeTheText_IsShownInsideTheBorder(string entry, bool fromTheRight)
    {
        var scroller = Open();

        try
        {
            var picture = Png.Read(Ui.BringIntoView(Ui.ByAutomationId(entry), scroller).GetScreenshot().AsByteArray);
            var (border, room, mark) = Across(picture, fromTheRight, IsBlue);

            Assert.True(border > 0, $"{entry} has no red border at the side its text starts from.");
            Assert.True(mark > 0, $"{entry} shows no blue mark inside its border.");
            Assert.True(room >= LeastRoom, $"{entry}'s blue mark is {room} pixels inside its border, on it or against it.");
        }
        finally
        {
            Ui.ScrollToTop(scroller);
        }
    }

    // From one side of the middle row: how many pixels of the red border, then how many of neither
    // it nor the mark's colour up to the mark, then how many of the mark. Looks for the mark no
    // further than a third of the way in, where the text could be.
    private protected static (int Border, int Room, int Mark) Across(Png picture, bool fromTheRight, Func<(byte, byte, byte), bool> isMark)
    {
        var y = picture.Height / 2;
        var step = fromTheRight ? -1 : 1;
        var x = fromTheRight ? picture.Width - 1 : 0;
        var end = fromTheRight ? picture.Width - (picture.Width / 3) : picture.Width / 3;
        bool Inside(int at) => fromTheRight ? at >= end : at < end;

        // The border may begin a pixel or two in from the edge of the picture.
        for (var skipped = 0; skipped < EdgeSlack && Inside(x) && !IsRed(picture.ColourAt(x, y)); skipped++)
        {
            x += step;
        }

        var border = 0;
        while (Inside(x) && IsRed(picture.ColourAt(x, y)))
        {
            border++;
            x += step;
        }

        var room = 0;
        while (Inside(x) && !isMark(picture.ColourAt(x, y)))
        {
            room++;
            x += step;
        }

        var mark = 0;
        while (Inside(x) && isMark(picture.ColourAt(x, y)))
        {
            mark++;
            x += step;
        }

        return (border, mark > 0 ? room : 0, mark);
    }

    // Each colour as much as blended with the white around it, so that a pixel at an edge counts;
    // one blended of two of them -- red and blue make purple -- counts as neither.
    private static bool IsRed((byte Red, byte Green, byte Blue) c) => c.Red - c.Green > 60 && c.Red - c.Blue > 60;

    private static bool IsBlue((byte Red, byte Green, byte Blue) c) => c.Blue - c.Red > 60 && c.Blue - c.Green > 60;

    private protected static bool IsGreen((byte Red, byte Green, byte Blue) c) => c.Green - c.Red > 60 && c.Green - c.Blue > 60;

    // Measures until it is what is wanted, or two seconds have passed: the platform draws a change on
    // its next frame, not at once.
    private protected static T Settled<T>(Func<T> measure, Func<T, bool> until)
    {
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(2);
        var value = measure();

        while (!until(value) && DateTime.UtcNow < deadline)
        {
            Thread.Sleep(100);
            value = measure();
        }

        return value;
    }

    private protected OpenQA.Selenium.By Open()
    {
        if (!IsShowing(Ui.ByAutomationId(FirstEntry)))
        {
            Ui.OpenPage(PageTitle);
            Find(FirstEntry);
        }

        return Ui.ByAutomationId(PageScroll);
    }
}

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidInputSideViewTests(AndroidSampleApp app) : InputSideViewTests(app);

[Collection(IosSampleApp.Collection)]
public sealed class IosInputSideViewTests(IosSampleApp app) : InputSideViewTests(app);

/// <summary>
/// The side view tests on Mac Catalyst, with the one that edits the entry.
/// </summary>
/// <remarks>
/// The view shown while editing is seen on Mac Catalyst alone. On iOS the keyboard the focus brings up
/// covered the entry, and the picture after the tap held the keyboard rather than the mark (a
/// runner's iPhone 17, iOS 27.2). That was seen before the iOS tests scrolled, with the entry low
/// on the first screen; whether it still covers the entry dragged into view has not been tried.
/// The code that shows it is the same for both.
/// </remarks>
[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystInputSideViewTests(MacCatalystSampleApp app) : InputSideViewTests(app)
{
    /// <remarks>
    /// The green view is shown while the entry is being edited, as the application asked: not before
    /// the entry has the focus, and with it, inside the border after the text.
    /// </remarks>
    [Fact]
    public void AViewShownWhileEditing_ComesInsideTheBorderWithTheEditing()
    {
        var scroller = Open();

        try
        {
            var entry = Ui.BringIntoView(Ui.ByAutomationId(IconEntry), scroller);
            var (border, _, markBefore) = Across(Png.Read(entry.GetScreenshot().AsByteArray), fromTheRight: true, IsGreen);
            Assert.True(border > 0, $"{IconEntry} has no red border at the side its text ends at.");
            Assert.True(markBefore == 0, $"{IconEntry} shows its green mark before it is being edited.");

            entry.Click();

            var (_, room, mark) = Settled(
                () => Across(Png.Read(Find(IconEntry).GetScreenshot().AsByteArray), fromTheRight: true, IsGreen),
                until: seen => seen.Mark > 0);
            Assert.True(mark > 0, $"{IconEntry} shows no green mark while it is being edited.");
            Assert.True(room >= LeastRoom, $"{IconEntry}'s green mark is {room} pixels inside its border, on it or against it.");
        }
        finally
        {
            Ui.DismissKeyboard();
            Ui.ScrollToTop(scroller);
        }
    }
}
