using OpenQA.Selenium;
using OpenQA.Selenium.Appium;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// Where the icons an application put at the sides of an input's text are drawn under the library's
/// border: in a view of their own on iOS and Mac Catalyst, and as a compound drawable on Android.
/// </summary>
/// <remarks>
/// The sample's IconEntry puts a blue mark before its text, always shown, under a red border eight
/// points thick at the sides the text starts and ends at and two elsewhere; the one laid out right
/// to left is two at the side its text ends at. On iOS and Mac Catalyst the mark sits six points
/// inside a view of its own, and a green one after the text is shown while the entry is being
/// edited, for which Android has no setting of its own. On Android the mark has no room of its own
/// before it: the platform keeps it in by the room it keeps the text in by, a few units, less than
/// the border is thick. Each test reads a row of pixels through the middle of the entry, from one of
/// its sides: the border, then the room between it and the mark, then the mark. An icon put at the
/// border instead of past it puts its mark onto the border or against it, with no room between.
/// Windows has no place for an icon in an input, and the sample shows none there.
/// </remarks>
public abstract class InputSideViewTests : SamplePageTests
{
    private const string PageTitle = "Inputs";
    private const string PageScroll = "InputsPageScroll";
    private protected const string FirstEntry = "ColouredEntry";
    private protected const string IconEntry = "IconEntry";
    private const string RightToLeftIconEntry = "RightToLeftIconEntry";

    // The least room, in pixels, between the border and a mark the application's view keeps six
    // points off it: Mac Catalyst on a runner's screen draws those six points across under five
    // pixels, and a pixel at each end may be blended with the border or the mark.
    private protected const int LeastRoom = 2;

    // How far in from a side of a picture its border may begin, in pixels.
    private protected const int EdgeSlack = 4;

    // What the tests that edit an entry type: letters alone, which every keyboard has.
    private protected const string Typed = "Sumire";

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

    private protected static bool IsBlue((byte Red, byte Green, byte Blue) c) => c.Blue - c.Red > 60 && c.Blue - c.Green > 60;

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

    private protected By Open()
    {
        if (!IsShowing(Ui.ByAutomationId(FirstEntry)))
        {
            Ui.OpenPage(PageTitle);
            Find(FirstEntry);
        }

        return Ui.ByAutomationId(PageScroll);
    }
}

/// <summary>
/// The side view tests on Android, with the one that edits the entry.
/// </summary>
[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidInputSideViewTests(AndroidSampleApp app) : InputSideViewTests(app)
{
    /// <remarks>
    /// The mark is a compound drawable, where .NET MAUI puts an entry's clear button too. An entry
    /// that asks for a clear button loses the mark as it takes the focus, and does not get it back
    /// (.NET MAUI 10.0.20, an Android 16 emulator). The sample asks for one on iOS and Mac Catalyst
    /// alone. The text is read first, to know the typing arrived, and the mark is
    /// looked at once, not waited for: one that went would not come back. The cursor after the text is
    /// blue enough to pass for the mark, so the mark is looked for where it was before the editing.
    /// </remarks>
    [Fact]
    public void AViewBeforeTheText_StaysInsideTheBorderWhileEditingText()
    {
        var scroller = Open();

        try
        {
            var entry = Ui.BringIntoView(Ui.ByAutomationId(IconEntry), scroller);
            var (_, roomBefore, markBefore) = Across(Png.Read(entry.GetScreenshot().AsByteArray), fromTheRight: false, IsBlue);
            Assert.True(markBefore > 0, $"{IconEntry} shows no blue mark inside its border before it is being edited.");

            entry.Click();
            entry.SendKeys(Typed);
            Assert.True(Find(IconEntry).Text.Contains(Typed, StringComparison.Ordinal), $"{IconEntry} did not take the text typed into it.");

            // A pixel either way: the pixel between the room and the mark may be blended with both.
            var (_, room, mark) = Across(Png.Read(Find(IconEntry).GetScreenshot().AsByteArray), fromTheRight: false, IsBlue);
            Assert.True(mark > 0 && Math.Abs(room - roomBefore) <= 1, $"{IconEntry}'s blue mark, {roomBefore} pixels inside its border before the editing, is not there while it is being edited and holds text: {(mark > 0 ? $"the first blue is {room} pixels in" : "no blue is near that side")}.");
        }
        finally
        {
            Find(IconEntry).Clear();
            Ui.DismissKeyboard();
            Ui.ScrollToTop(scroller);
        }
    }
}

/// <summary>
/// The side view tests on iOS and Mac Catalyst, with those about the clear button UIKit puts at the
/// side the text ends at, where the library keeps a room for a border down that side.
/// </summary>
public abstract class UIKitInputSideViewTests : InputSideViewTests
{
    private const string BoxedEntry = "BoxedEntry";
    private const string RightToLeftBoxedEntry = "RightToLeftBoxedEntry";
    private const string ToggledEntry = "ToggledEntry";

    // Text longer than any of the entries is wide, a Mac's window included, which runs on to the side
    // the text ends at.
    private static readonly string LongText = string.Join(' ', Enumerable.Repeat(Typed, 24));

    // A text field's clear button is the one button inside it.
    private static readonly By ClearButton = By.XPath("./XCUIElementTypeButton");

    // The least room, in points, between the border and text that runs on to it. The library keeps
    // eight; with none kept, UIKit truncates the text about two points from the field's edge.
    private const double LeastTextRoom = 5;

    private protected UIKitInputSideViewTests(SampleAppFixture app)
        : base(app)
    {
    }

    /// <remarks>
    /// UIKit shows a text field's clear button where its view after the text would be, and the room
    /// the library keeps there for a border must not take its place. The first entry has no border at
    /// that side and keeps no room there; the other two do, at the right of one laid out left to
    /// right and at the left of one laid out right to left. The button is looked for in the tree, not
    /// pressed: on an iPhone the keyboard covers the last entry, which sits too near the end of the
    /// page to be dragged above it.
    /// </remarks>
    [Theory]
    [InlineData(FirstEntry)]
    [InlineData(BoxedEntry)]
    [InlineData(RightToLeftBoxedEntry)]
    public void TheClearButton_IsShownWhileEditingText(string entry)
    {
        var scroller = Open();

        try
        {
            Assert.True(TypeAndFindTheClearButton(entry, scroller) is not null, $"{entry} shows no clear button while it is being edited and holds text.");
        }
        finally
        {
            Find(entry).Clear();
            Ui.DismissKeyboard();
            Ui.ScrollToTop(scroller);
        }
    }

    /// <remarks>
    /// The clear button shown inside a border clears the text, as it does with none.
    /// </remarks>
    [Fact]
    public void TheClearButton_InsideABorder_ClearsTheText()
    {
        var scroller = Open();

        try
        {
            var clear = TypeAndFindTheClearButton(BoxedEntry, scroller);
            Assert.True(clear is not null, $"{BoxedEntry} shows no clear button while it is being edited and holds text.");

            clear.Click();

            var value = Settled(() => Find(BoxedEntry).GetAttribute("value") ?? string.Empty, until: text => !text.Contains(Typed, StringComparison.Ordinal));
            Assert.False(value.Contains(Typed, StringComparison.Ordinal), $"{BoxedEntry} still holds \"{value}\" after its clear button was pressed.");
        }
        finally
        {
            Find(BoxedEntry).Clear();
            Ui.DismissKeyboard();
            Ui.ScrollToTop(scroller);
        }
    }

    /// <remarks>
    /// The side after the text is handed to the clear button only while UIKit shows it. Text that
    /// runs on past the end keeps off the border there when no clear button is asked for, and once
    /// the editing that showed one has ended.
    /// </remarks>
    [Theory]
    [InlineData(ToggledEntry)]
    [InlineData(BoxedEntry)]
    public void TextWithNoClearButtonShown_KeepsOffTheBorderAtItsEnd(string entry)
    {
        var scroller = Open();

        try
        {
            var field = Ui.BringIntoView(Ui.ByAutomationId(entry), scroller);
            field.Click();
            field.SendKeys(LongText);

            // Another entry takes the focus, which ends this one's editing, and the keyboard goes.
            Find(FirstEntry).Click();
            Ui.DismissKeyboard();

            var (border, room, text) = Settled(() => AtTheEnd(Find(entry)), until: seen => seen.Room >= LeastTextRoom);
            Assert.True(border > 0, $"{entry} has no border at the side its text ends at.");
            Assert.True(text, $"{entry}'s text does not run on to the side it ends at.");
            Assert.True(room >= LeastTextRoom, $"{entry}'s text is {room:0.0} points inside its border.");
        }
        finally
        {
            Find(entry).Clear();
            Ui.DismissKeyboard();
            Ui.ScrollToTop(scroller);
        }
    }

    // From the right of the entry's picture: how many columns of its border, then how many points up
    // to the first column holding text in the middle half of its rows, which the dots of a truncated
    // text reach where the middle row alone does not. Looks no further than a third of the way in.
    private static (int Border, double Room, bool Text) AtTheEnd(AppiumElement entry)
    {
        var picture = Png.Read(entry.GetScreenshot().AsByteArray);
        var pixelsPerPoint = (double)picture.Width / entry.Size.Width;
        var x = picture.Width - 1;
        var end = picture.Width - (picture.Width / 3);
        bool Holds(int column, Func<(byte, byte, byte), bool> what) =>
            Enumerable.Range(picture.Height / 4, picture.Height / 2).Any(row => what(picture.ColourAt(column, row)));

        for (var skipped = 0; skipped < EdgeSlack && x >= end && !IsBorder(picture.ColourAt(x, picture.Height / 2)); skipped++)
        {
            x--;
        }

        var border = 0;
        while (x >= end && IsBorder(picture.ColourAt(x, picture.Height / 2)))
        {
            border++;
            x--;
        }

        var room = 0;
        while (x >= end && !Holds(x, IsText))
        {
            room++;
            x--;
        }

        return (border, room / pixelsPerPoint, x >= end);
    }

    // Types into the entry and looks for its clear button, which UIKit shows once the text is there.
    private AppiumElement? TypeAndFindTheClearButton(string entry, By scroller)
    {
        var field = Ui.BringIntoView(Ui.ByAutomationId(entry), scroller);
        field.Click();
        field.SendKeys(Typed);
        Assert.True(Find(entry).GetAttribute("value")?.Contains(Typed, StringComparison.Ordinal), $"{entry} did not take the text typed into it.");

        return Settled(() => Find(entry).FindElements(ClearButton).FirstOrDefault(), until: button => button is not null);
    }

    // Red and magenta, the borders of the entries the text tests type into.
    private static bool IsBorder((byte Red, byte Green, byte Blue) c) => c.Red > 180 && c.Green < 100;

    // The text, black, as much as blended with what is around it.
    private static bool IsText((byte Red, byte Green, byte Blue) c) => c.Red < 120 && c.Green < 120 && c.Blue < 120;
}

[Collection(IosSampleApp.Collection)]
public sealed class IosInputSideViewTests(IosSampleApp app) : UIKitInputSideViewTests(app);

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
public sealed class MacCatalystInputSideViewTests(MacCatalystSampleApp app) : UIKitInputSideViewTests(app)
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

    /// <remarks>
    /// The entry asks for a clear button too, which UIKit does not show while the green view is
    /// shown: with text typed, the green view stays inside the border rather than giving its side
    /// to a clear button that would not come.
    /// </remarks>
    [Fact]
    public void AViewShownWhileEditing_StaysInsideTheBorderWithText()
    {
        var scroller = Open();

        try
        {
            var entry = Ui.BringIntoView(Ui.ByAutomationId(IconEntry), scroller);
            entry.Click();
            entry.SendKeys(Typed);

            var (_, room, mark) = Settled(
                () => Across(Png.Read(Find(IconEntry).GetScreenshot().AsByteArray), fromTheRight: true, IsGreen),
                until: seen => seen.Mark > 0 && seen.Room >= LeastRoom);
            Assert.True(mark > 0, $"{IconEntry} shows no green mark while it is being edited and holds text.");
            Assert.True(room >= LeastRoom, $"{IconEntry}'s green mark is {room} pixels inside its border, on it or against it.");
        }
        finally
        {
            Find(IconEntry).Clear();
            Ui.DismissKeyboard();
            Ui.ScrollToTop(scroller);
        }
    }
}
