using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Interactions;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// What the accessories of a chooser field are on a real screen: pictures inside one native view, of
/// which those with a command are pressed, and read by a screen reader, on their own.
/// </summary>
/// <remarks>
/// The unit tests show which accessories there are and what a press runs; only a platform shows which of
/// the two a finger landed on. The page counts what it says, so that the same words twice are seen to
/// be two presses.
/// </remarks>
public abstract class AccessoryTests : SamplePageTests
{
    private const string PageTitle = "SmrAccessory";
    private const string PageScroll = "AccessoryPageScroll";
    private const string Said = "Said";
    private const string TurnsField = "TurnsField";
    private const string TurnsClear = "TurnsClear";
    private const string SwitchedField = "SwitchedField";
    private const string SwitchedSearch = "SwitchedSearch";
    private const string OnceField = "OnceField";
    private const string OnceSearch = "OnceSearch";

    private protected AccessoryTests(SampleAppFixture app)
        : base(app)
    {
    }

    /// <remarks>
    /// The mark is there only while there is something to clear, and goes as it is pressed. The press of
    /// the field after that shows that what took its place is the field's.
    /// </remarks>
    [Fact]
    public void TheClearMark_ClearsWithoutPressingTheField()
    {
        Open();
        Empty();
        Assert.False(IsShowing(Ui.ByAutomationId(TurnsClear)), "There is a clear mark with nothing chosen.");

        Press(TurnsField, "field pressed");
        Press(TurnsClear, "cleared");

        Assert.True(Settled(() => !IsShowing(Ui.ByAutomationId(TurnsClear)), until: gone => gone), "The clear mark stayed once it had cleared.");
        Assert.True(IsShowing(Ui.ByButtonText("Choose a city")), "The placeholder did not come back.");
        Press(TurnsField, "field pressed");
    }

    /// <remarks>
    /// The same place on the screen, twenty-odd points from the field's end: the triangle is part of the
    /// field, and the clear mark that takes its place is not.
    /// </remarks>
    [Fact]
    public void TheTriangleAndTheClearMark_TakeTheSamePlaceInTurn()
    {
        Open();
        Empty();
        Press(TurnsField, "field pressed");
        var clear = Find(TurnsClear);
        var (x, y) = MiddleOf(clear);
        Press(TurnsClear, "cleared");

        TapAt(x, y, "field pressed");
        TapAt(x, y, "cleared");
    }

    [Fact]
    public void AccessoriesLaidOutRightToLeft_AreAtTheLeftWithTheLastOutermost()
    {
        Open();

        Press("TurnedClear", "cleared");
        Press("TurnedSearch", "searched");
        Press("TurnedField", "field pressed");

        var field = Find("TurnedField");
        var clear = Find("TurnedClear").Location.X;
        var search = Find("TurnedSearch").Location.X;
        Assert.True(search < clear, $"The last is at {search}, and the first at {clear}.");
        Assert.True(clear < field.Location.X + (field.Size.Width / 2), $"The first is at {clear}, in the right half of the field.");
    }

    /// <remarks>
    /// The page gives the mark 40 of padding and then 40 of margin at its end. Each is pressed in its
    /// middle, 20 points from the mark's edge: in shares of the mark's width, 8 and 40 of padding round
    /// its picture, since Mac Catalyst reports an application made for the iPad at 77 per cent of its
    /// size.
    /// </remarks>
    [Fact]
    public void PaddingIsTheAccessorysToPress_AndMarginTheFields()
    {
        Open();
        var clear = Find("RoomyClear");
        var end = clear.Location.X + clear.Size.Width;
        var (_, y) = MiddleOf(clear);
        var quarter = clear.Size.Width / 4;

        TapAt(end - quarter, y, "cleared");
        TapAt(end + quarter, y, "field pressed");
    }

    /// <remarks>
    /// The press that finds the command unable to run must not become one on the field either. The press
    /// on the field shows that presses arrive, and the one at the end that the accessory came back.
    /// </remarks>
    [Fact]
    public void AnAccessoryWhoseCommandCannotRun_IsShownAndDeaf()
    {
        Open();
        Press(SwitchedField, "field pressed");
        Assert.False(Find(SwitchedSearch).Enabled, "The accessory says it can be pressed.");

        var (x, y) = MiddleOf(Find(SwitchedSearch));
        var before = Text(Said);
        Ui.TapAt(x, y);
        Thread.Sleep(1000);
        Assert.Equal(before, Text(Said));

        try
        {
            Turn("SearchSwitch", () => Find(SwitchedSearch).Enabled);
            Press(SwitchedSearch, "looked up");
        }
        finally
        {
            Turn("SearchSwitch", () => !Find(SwitchedSearch).Enabled);
        }
    }

    [Fact]
    public void ADisabledField_ShowsNoAccessory()
    {
        Open();
        Assert.True(IsShowing(Ui.ByAutomationId(SwitchedSearch)), "The accessory is not there to begin with.");

        try
        {
            Turn("FieldSwitch", () => !Find(SwitchedField).Enabled);
            Assert.False(IsShowing(Ui.ByAutomationId(SwitchedSearch)), "The accessory is still there.");
        }
        finally
        {
            Turn("FieldSwitch", () => Find(SwitchedField).Enabled);
        }

        Assert.True(IsShowing(Ui.ByAutomationId(SwitchedSearch)), "The accessory did not come back.");
    }

    /// <remarks>
    /// The field is a button by its text and each accessory another by its description: the clear mark's
    /// own where the application gave none. The triangle says nothing the button does not.
    /// </remarks>
    [Fact]
    public void AScreenReader_IsGivenTheFieldAndEachAccessoryByName()
    {
        Open();

        Assert.True(IsShowing(Ui.ByButtonText("Osaka")), "No button shows the field's text.");
        Assert.True(IsShowing(Ui.ByButtonText("Nara")), "No button shows the text of a field with a picture before it alone.");
        Assert.True(IsShowing(Ui.ByDescription("Search")), "Nothing is called what the application called the accessory.");
        Assert.True(IsShowing(Ui.ByDescription("Clear")), "Nothing is called what the clear mark is called by itself.");

        Empty();
        Assert.False(IsShowing(Ui.ByTextReadOut("\u25BC")), "The triangle is read out.");
        Assert.False(IsShowing(Ui.ByTextReadOut("\u25A0")), "The picture before the text is read out.");
    }

    /// <remarks>
    /// The picture is blue and the text black, with light between them. One of the fields has an accessory
    /// after its text as well.
    /// </remarks>
    [Theory]
    [InlineData("CrowdedField")]
    [InlineData("LeadingField")]
    public void TheLeadingAccessory_StandsBeforeTheText(string field)
    {
        Open();
        var picture = OnScreen(field, PageScroll, element => Png.Read(element.GetScreenshot().AsByteArray));

        var blue = Columns(picture, IsBlue).DefaultIfEmpty(-1).ToArray();
        var text = Columns(picture, IsBlack).DefaultIfEmpty(-1).Min();
        Assert.True(blue[0] > 0, "There is no picture, or it is cut at the field's start.");
        Assert.True(blue[^1] < text, $"The picture ends {blue[^1]} pixels in, and the text starts {text} in.");
    }

    [Fact]
    public void TheLeadingAccessoryLaidOutRightToLeft_IsAtTheRight()
    {
        Open();
        var picture = Png.Read(Find("TurnedField").GetScreenshot().AsByteArray);

        var start = Columns(picture, IsBlue).DefaultIfEmpty(-1).Min();
        Assert.True(start > picture.Width * 3 / 4, $"The picture starts {start} pixels in, of {picture.Width}.");
    }

    [Theory]
    [InlineData(TurnsField)]
    [InlineData("LeadingField")]
    public void APressOnTheLeadingAccessory_IsTheFields(string automationId)
    {
        Open();
        var field = Find(automationId);
        var picture = Png.Read(field.GetScreenshot().AsByteArray);
        var blue = Columns(picture, IsBlue).ToArray();
        Assert.NotEmpty(blue);

        TapAt(field.Location.X + (int)(field.Size.Width * blue.Average() / picture.Width), MiddleOf(field).Y, "field pressed");
    }

    [Fact]
    public void ADisabledField_KeepsItsLeadingAccessoryDimmed()
    {
        Open();
        double Blue() => Ink.OfText(Find(SwitchedField), 0, 0, 255);
        var before = Blue();
        Assert.True(before > 0, "The picture is not there to begin with.");

        try
        {
            Turn("FieldSwitch", () => !Find(SwitchedField).Enabled);
            var left = Settled(Blue, until: blue => blue < before * 0.6) / before;
            Assert.True(left is > 0.2 and < 0.6, $"There is {left:P0} of the picture left.");
        }
        finally
        {
            Turn("FieldSwitch", () => Find(SwitchedField).Enabled);
        }
    }

    /// <remarks>
    /// The text is black and the mark red, with light between them.
    /// </remarks>
    [Fact]
    public void ALongText_EndsBeforeTheAccessories()
    {
        Open();
        var picture = OnScreen("CrowdedField", PageScroll, element => Png.Read(element.GetScreenshot().AsByteArray));

        var red = Ink.Share(255, 0, 0);
        var mark = Columns(picture, colour => red(colour) > 0.5).DefaultIfEmpty(-1).Min();
        Assert.True(mark > picture.Width / 2, $"The mark starts {mark} pixels in, of {picture.Width}.");

        var text = Columns(picture, IsBlack).Max();
        Assert.True(text > picture.Width / 2 && text < mark, $"The text ends {text} pixels in, and the mark starts {mark} in.");
        Assert.True(Columns(picture, colour => red(colour) > 0.5).Max() < picture.Width - 1, "The mark is cut at the field's end.");
    }

    [Fact]
    public void AnAccessory_MakesNoFieldHigher()
    {
        Open();
        var bare = OnScreen("BareField", PageScroll, element => element.Size.Height);
        var large = OnScreen("LargeField", PageScroll, element => element.Size.Height);

        Assert.True(Math.Abs(bare - large) <= 1, $"The field is {large} high with a large accessory, and {bare} without.");
    }

    /// <remarks>
    /// The mark reaches far past the field, above it and below, where nothing cuts it. The label lies
    /// right against the field, and is drawn before it.
    /// </remarks>
    [Fact]
    public void AnAccessoryTooLargeForItsField_IsCut()
    {
        Open();

        Assert.True(OnScreen("LargeField", PageScroll, RedIn) > 0, "The accessory is not there to begin with.");
        Assert.Equal(0, OnScreen("AboveLarge", PageScroll, RedIn));
    }

    /// <summary>
    /// Goes from a field to its clear mark and back with the keyboard, for the platforms whose driver has
    /// one to press.
    /// </summary>
    /// <remarks>
    /// The mark goes as it is pressed, and the keyboard then has to be on the field it was in, rather than
    /// on some other control or nowhere. The press after that one shows that the mark did not take the
    /// keyboard with it as it came back.
    /// </remarks>
    private protected void GoThroughWithTheKeyboard()
    {
        Open();
        Empty();
        Press(TurnsField, "field pressed");
        GoTo(TurnsField);

        foreach (var key in new[] { Keys.Enter, Keys.Space })
        {
            Type(Keys.Tab, on: TurnsField, expected: null);
            Type(key, on: TurnsClear, "cleared");
            Type(key, on: TurnsField, "field pressed");
            Type(key, on: TurnsField, "field pressed");
        }
    }

    /// <summary>
    /// Presses, with the keyboard, an accessory whose command cannot run again at once.
    /// </summary>
    /// <remarks>
    /// Were the keyboard to leave it for the field, the second press would open what the field opens.
    /// </remarks>
    private protected void PressWithTheKeyboardWhatRunsOnce()
    {
        Open();
        var scroller = Ui.ByAutomationId(PageScroll);
        try
        {
            Ui.BringIntoView(Ui.ByAutomationId(OnceField), scroller);
            Press(OnceField, "field pressed");
            GoTo(OnceField);

            Type(Keys.Tab, on: OnceField, expected: null);
            Type(Keys.Enter, on: OnceSearch, "found");
            Assert.False(Find(OnceSearch).Enabled, "The accessory says it can be pressed again.");

            foreach (var key in new[] { Keys.Enter, Keys.Space })
            {
                var before = Text(Said);
                Type(key, on: OnceSearch, expected: null);
                Thread.Sleep(1000);
                Assert.Equal(before, Text(Said));
            }
        }
        finally
        {
            Ui.ScrollToTop(scroller);
        }
    }

    /// <summary>
    /// Puts the keyboard on the field just pressed, where the press has not.
    /// </summary>
    private protected virtual void GoTo(string field)
    {
    }

    /// <remarks>
    /// A key goes to whatever has the keyboard, and on Windows that is whatever window is in front: the
    /// maintainer's, if they turned to another while the tests ran, with a question in it that Enter
    /// would answer. So nothing is typed unless the sample says the keyboard is where it should be.
    /// </remarks>
    private protected void Type(string key, string on, string? expected)
    {
        var before = Text(Said);
        Assert.True(Settled(() => Ui.HasKeyboard(Find(on)), until: has => has), $"The keyboard is not on {on}.");
        new Actions(Ui.Driver).SendKeys(key).Perform();
        if (expected is not null)
        {
            ExpectNext(before, expected);
        }
    }

    // How much red a picture of an element holds, in pixels of it.
    private static double RedIn(AppiumElement element)
    {
        var picture = Png.Read(element.GetScreenshot().AsByteArray);
        var red = Ink.Share(255, 0, 0);

        return Enumerable.Range(0, picture.Height).Sum(y => Enumerable.Range(0, picture.Width).Sum(x => red(picture.ColourAt(x, y))));
    }

    private static (int X, int Y) MiddleOf(AppiumElement element) =>
        (element.Location.X + (element.Size.Width / 2), element.Location.Y + (element.Size.Height / 2));

    private static bool IsBlack((byte, byte, byte) colour) => colour is { Item1: < 100, Item2: < 100, Item3: < 100 };

    private static bool IsBlue((byte, byte, byte) colour) => Ink.Share(0, 0, 255)(colour) > 0.5;

    // The columns that hold a colour somewhere in the middle half of the picture, above a line under it.
    private static IEnumerable<int> Columns(Png picture, Func<(byte, byte, byte), bool> holds) =>
        Enumerable.Range(0, picture.Width).Where(x =>
            Enumerable.Range(picture.Height / 4, picture.Height / 2).Any(y => holds(picture.ColourAt(x, y))));

    private void Press(string automationId, string expected)
    {
        var before = Text(Said);
        Find(automationId).Click();
        ExpectNext(before, expected);
    }

    private void TapAt(int x, int y, string expected)
    {
        var before = Text(Said);
        Ui.TapAt(x, y);
        ExpectNext(before, expected);
    }

    private void ExpectNext(string before, string expected)
    {
        var deadline = DateTime.UtcNow + LabelPatience;
        var said = Text(Said);
        while (said == before && DateTime.UtcNow < deadline)
        {
            Thread.Sleep(100);
            said = Text(Said);
        }

        Assert.NotEqual(before, said);
        Assert.StartsWith(expected + " (", said, StringComparison.Ordinal);
    }

    // The tests come in any order, and one may have left a city chosen.
    private void Empty()
    {
        if (FindNow(Ui.ByAutomationId(TurnsClear)) is not null)
        {
            Press(TurnsClear, "cleared");
        }
    }

    private void Turn(string automationId, Func<bool> turned)
    {
        if (!turned())
        {
            Find(automationId).Click();
            Assert.True(Settled(turned, until: done => done), $"{automationId} did not turn.");

            // The switch slides for a moment longer, and on iOS a tap sent meanwhile went nowhere
            // (InputBorderTests).
            Thread.Sleep(500);
        }
    }

    private void Open()
    {
        if (!IsShowing(Ui.ByAutomationId(TurnsField)))
        {
            Ui.OpenPage(PageTitle);
        }

        Find(TurnsField);
    }
}

[Collection(WindowsSampleApp.Collection)]
public sealed class WindowsAccessoryTests(WindowsSampleApp app) : AccessoryTests(app)
{
    [Fact]
    public void TheKeyboard_GoesFromTheFieldToItsAccessoryAndComesBackAsThatGoes() => GoThroughWithTheKeyboard();

    [Fact]
    public void TheKeyboard_StaysOnAnAccessoryWhoseCommandStopsBeingAbleToRun() => PressWithTheKeyboardWhatRunsOnce();
}

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidAccessoryTests(AndroidSampleApp app) : AccessoryTests(app)
{
    [Fact]
    public void TheKeyboard_GoesFromTheFieldToItsAccessoryAndComesBackAsThatGoes() => GoThroughWithTheKeyboard();

    [Fact]
    public void TheKeyboard_StaysOnAnAccessoryWhoseCommandStopsBeingAbleToRun() => PressWithTheKeyboardWhatRunsOnce();

    // A press by touch gives no focus on Android, so the keyboard looks for the field from wherever it is:
    // the menu's button comes before it on the page.
    private protected override void GoTo(string field)
    {
        for (var tab = 0; tab < 30 && !Ui.HasKeyboard(Find(field)); tab++)
        {
            new Actions(Ui.Driver).SendKeys(Keys.Tab).Perform();
        }
    }
}

[Collection(IosSampleApp.Collection)]
public sealed class IosAccessoryTests(IosSampleApp app) : AccessoryTests(app);

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystAccessoryTests(MacCatalystSampleApp app) : AccessoryTests(app);
