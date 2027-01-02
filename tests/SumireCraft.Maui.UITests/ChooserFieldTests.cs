using OpenQA.Selenium.Appium;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// What a chooser field is on a real screen: a button to the platform, which opens what the
/// application opens and is drawn as the library's inputs are.
/// </summary>
/// <remarks>
/// The unit tests show what the field shows and when it can be pressed; only a platform shows that a
/// press arrives, that a screen reader is given a button, and where the text and the border are.
/// </remarks>
public abstract class ChooserFieldTests : SamplePageTests
{
    private const string PageTitle = "SmrChooserField";
    private const string PageScroll = "ChooserFieldPageScroll";
    private const string CityField = "CityField";
    private const string CityPlaceholder = "Choose a city";
    private const string AbcCityField = "AbcCityField";
    private const string CountingField = "CountingField";
    private const string PressCount = "PressCount";
    private const string TapCount = "TapCount";
    private const string TappedField = "TappedField";
    private const string FieldTapCount = "FieldTapCount";
    private const string BoxedField = "BoxedField";
    private const string RightToLeftField = "RightToLeftField";
    private const string LongField = "LongField";
    private const string LeavingField = "LeavingField";

    private protected ChooserFieldTests(SampleAppFixture app)
        : base(app)
    {
    }

    /// <remarks>
    /// The first field's command opens a popup, another library's, and the second is a type of the
    /// application's own that opens it by itself. Either shows its placeholder until something is
    /// chosen, and a screen reader is given a button by what the field shows. With the choice taken
    /// back, the placeholder is back.
    /// </remarks>
    [Theory]
    [InlineData(CityField, CityPlaceholder)]
    [InlineData(AbcCityField, "Choose another city")]
    public void APress_OpensWhatTheApplicationOpensAndShowsWhatWasChosen(string field, string placeholder)
    {
        Open();
        ExpectButton(placeholder);

        try
        {
            Choose(field, "ChooseKyoto");
            ExpectButton("Kyoto");
            Assert.False(IsShowing(Ui.ByButtonText(placeholder)), "The placeholder is still there beside what was chosen.");
        }
        finally
        {
            Choose(field, "ChooseNone");
        }

        ExpectButton(placeholder);
    }

    /// <remarks>
    /// A press outside the popup closes it and chooses nothing, so the field shows what it showed. The
    /// popup opens again after it.
    /// </remarks>
    [Fact]
    public void APopupClosedWithoutAChoice_LeavesTheFieldAsItWas()
    {
        Open();

        try
        {
            Choose(CityField, "ChooseKyoto");
            ExpectButton("Kyoto");

            Find(CityField).Click();
            var last = Find("ChooseNone");
            Thread.Sleep(Waits.PageSettle);
            Ui.TapAt(last.Location.X + (last.Size.Width / 2), last.Location.Y + (last.Size.Height * 4));
            ExpectClosed("ChooseNone");
            ExpectButton("Kyoto");
        }
        finally
        {
            // A popup still open covers the field, and looking for it would hide that the popup did not
            // close; CloseWhatTheTestLeftOpen chooses none in it then.
            if (!IsShowing(Ui.ByAutomationId("ChooseNone")))
            {
                Choose(CityField, "ChooseNone");
            }
        }

        ExpectButton(CityPlaceholder);
    }

    /// <remarks>
    /// The page goes by itself ten seconds after the press, with the popup over it. The popup was there
    /// before, is not over the page below after, and opens again there.
    /// </remarks>
    [Fact]
    public void APageThatGoesWithItsPopupOpen_TakesThePopupAlong()
    {
        Open();

        var scroller = Ui.ByAutomationId(PageScroll);
        Ui.BringIntoView(Ui.ByAutomationId("OpenLeavingPage"), scroller).Click();
        Find(LeavingField);
        Thread.Sleep(Waits.PageSettle);
        Find(LeavingField).Click();
        Find("ChooseNone");

        // The popup first: a field it covers may not be in the tree while the page is still there.
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(30);
        while (IsShowing(Ui.ByAutomationId("ChooseNone")) && DateTime.UtcNow < deadline)
        {
            Thread.Sleep(500);
        }

        ExpectClosed("ChooseNone");
        Thread.Sleep(Waits.PageSettle);
        Assert.False(IsShowing(Ui.ByAutomationId(LeavingField)), "The popup closed and its page did not go.");

        Ui.ScrollToTop(scroller);
        try
        {
            Choose(CityField, "ChooseKyoto");
            ExpectButton("Kyoto");
        }
        finally
        {
            Choose(CityField, "ChooseNone");
        }
    }

    /// <remarks>
    /// The command says it cannot run while the switch is off. The press before shows that presses
    /// arrive, and the one after that the field came back.
    /// </remarks>
    [Fact]
    public void ACommandThatCannotRun_LeavesTheFieldDeafToPresses()
    {
        Open();
        var presses = Count(PressCount);

        Find(CountingField).Click();
        Expect(PressCount, $"Pressed {presses + 1} times");

        try
        {
            Turn(false);
            Find(CountingField).Click();
            Thread.Sleep(1000);
            Assert.Equal($"Pressed {presses + 1} times", Text(PressCount));
        }
        finally
        {
            Turn(true);
        }

        Find(CountingField).Click();
        Expect(PressCount, $"Pressed {presses + 2} times");
    }

    /// <remarks>
    /// The layout round the field has a tap gesture of its own, which would run beside the field's
    /// command. The tap beside the field shows that the gesture does hear one, and the count of
    /// presses that the press arrived.
    /// </remarks>
    [Fact]
    public void APress_IsNotATapOnWhatTheFieldIsIn()
    {
        Open();
        var presses = Count(PressCount);
        var taps = Count(TapCount);

        Find(TapCount).Click();
        Expect(TapCount, $"Tapped {taps + 1} times");

        Find(CountingField).Click();
        Expect(PressCount, $"Pressed {presses + 1} times");
        Thread.Sleep(1000);
        Assert.Equal($"Tapped {taps + 1} times", Text(TapCount));

        // Two in quick succession are a double tap as well, which Windows tells apart from a tap.
        var field = Find(CountingField);
        field.Click();
        field.Click();
        Expect(PressCount, $"Pressed {presses + 3} times");
        Thread.Sleep(1000);
        Assert.Equal($"Tapped {taps + 1} times", Text(TapCount));
    }

    /// <remarks>
    /// The gesture is the field's own, which an <c>SmrTapBehavior</c> listens through as well. On Apple's
    /// platforms it is a button inside the field's view that is touched, and a button keeps taps from the
    /// gestures of what it is in.
    /// </remarks>
    [Fact]
    public void APress_IsATapToAGestureOfTheFieldsOwn()
    {
        Open();
        var taps = Count(FieldTapCount);

        Find(TappedField).Click();

        Expect(FieldTapCount, $"Heard {taps + 1}");
    }

    /// <remarks>
    /// As an application's own UI tests would look for it: what goes by the field's AutomationId has its
    /// text as well as its place.
    /// </remarks>
    [Fact]
    public void TheField_IsFoundByItsAutomationIdWithItsText()
    {
        Open();

        Assert.Equal("Tap", Text(TappedField));
    }

    /// <remarks>
    /// Side by side on the page, an entry and a field with the same border, font and text: under a
    /// line, and in a box with a border down its sides.
    /// </remarks>
    [Theory]
    [InlineData("LinedEntry", "LinedField")]
    [InlineData("BoxedEntry", BoxedField)]
    public void TheText_StartsWhereAnEntrysDoes(string entry, string field)
    {
        Open();

        var entrys = OnScreen(entry, PageScroll, element => Ink.TextStart(Picture(element)));
        var fields = OnScreen(field, PageScroll, element => Ink.TextStart(Picture(element)));

        Assert.True(Math.Abs(entrys - fields) <= 2, $"The entry's text starts {entrys} pixels in, and the field's {fields}.");
    }

    /// <remarks>
    /// Neither of the two is given a font or a size, so both have what .NET MAUI gives an entry: the
    /// same word is as wide in both.
    /// </remarks>
    [Fact]
    public void TheText_WithNoFontGiven_IsAsLargeAsAnEntrys()
    {
        Open();

        var entrys = OnScreen("LinedEntry", PageScroll, element => TextWidth(Picture(element)));
        var fields = OnScreen("LinedField", PageScroll, element => TextWidth(Picture(element)));

        Assert.True(entrys > 0 && Math.Abs(entrys - fields) <= Math.Max(2, entrys / 20), $"The entry's text is {entrys} pixels wide, and the field's {fields}.");
    }

    [Fact]
    public void ALineUnderTheText_IsDrawnInItsColour()
    {
        Open();

        var ink = OnScreen(CityField, PageScroll, element => Ink.OfLine(element, 128, 0, 128));

        Assert.True(ink >= 0.3, $"The field has no purple line at its bottom: {ink:0.00} of one.");
    }

    /// <remarks>
    /// Red at the middle of its top and its left, and none in its very corner, which is rounded by more
    /// than the border is thick.
    /// </remarks>
    [Fact]
    public void ABorderWithRoundedCorners_IsDrawnAllRoundAndNotInTheCorner()
    {
        Open();
        var picture = OnScreen(BoxedField, PageScroll, Picture);

        Assert.True(InkFrom(picture, 255, 0, 0, across: false) > 0, "The field has no red border at its top.");
        Assert.True(InkFrom(picture, 255, 0, 0, across: true) > 0, "The field has no red border down its left.");
        Assert.True(Ink.Share(255, 0, 0)(picture.ColourAt(0, 0)) < 0.3, "The field's top left corner is not rounded.");
    }

    /// <remarks>
    /// Neither a border nor the background a platform gives its buttons: the picture's edges are as
    /// light as the page.
    /// </remarks>
    [Fact]
    public void AFieldGivenNoBorder_HasNothingRoundIt()
    {
        Open();
        var picture = OnScreen("PlainField", PageScroll, Picture);

        foreach (var (x, y) in new[] { (picture.Width / 2, 1), (picture.Width / 2, picture.Height - 2), (1, picture.Height / 2), (picture.Width - 2, picture.Height / 2) })
        {
            var (red, green, blue) = picture.ColourAt(x, y);
            Assert.True(red > 240 && green > 240 && blue > 240, $"The field is ({red}, {green}, {blue}) at ({x}, {y}) of {picture.Width} by {picture.Height}.");
        }
    }

    /// <remarks>
    /// The field is given eight points at the left and two elsewhere, a padding of 32 at the left, and a
    /// background: laid out right to left, its right is the thicker side, and its text starts there,
    /// past both. The background is there beside the border, which .NET MAUI's own button on Android
    /// takes away once it has one.
    /// </remarks>
    [Fact]
    public void AFieldLaidOutRightToLeft_HasItsStartAtTheRight()
    {
        Open();
        var picture = OnScreen(RightToLeftField, PageScroll, Picture);
        var y = picture.Height / 2;

        var left = InkFrom(picture, 255, 0, 255, across: true);
        var right = InkFrom(picture, 255, 0, 255, across: true, fromTheEnd: true);
        Assert.True(left > 0 && right >= 2.5 * left, $"The border is {left:0.0} pixels thick at its left and {right:0.0} at its right.");

        var (red, green, blue) = picture.ColourAt(picture.Width / 4, y);
        Assert.True(Math.Abs(red - 243) < 8 && Math.Abs(green - 237) < 8 && Math.Abs(blue - 247) < 8, $"The background is ({red}, {green}, {blue}).");

        // Eight points of border and 32 of padding are five times the border alone.
        var start = Ink.TextStart(picture, fromTheRight: true);
        Assert.True(start >= 4 * right && start < picture.Width / 2, $"The text starts {start} pixels in from the right, where the border is {right:0.0} thick.");
    }

    [Fact]
    public void ALongText_StaysOnOneLineInsideTheField()
    {
        Open();
        var height = OnScreen(BoxedField, PageScroll, element => element.Size.Height);
        var (longHeight, picture) = OnScreen(LongField, PageScroll, element => (element.Size.Height, Picture(element)));

        Assert.True(Math.Abs(height - longHeight) <= 1, $"The field is {longHeight} high with a long text, and {height} with a short one.");
        Assert.True(InkFrom(picture, 255, 0, 0, across: true, fromTheEnd: true) > 0, "The text runs over the border at its end.");
    }

    private protected override void CloseWhatTheTestLeftOpen()
    {
        if (FindNow(Ui.ByAutomationId("ChooseNone")) is { } none)
        {
            none.Click();
            Thread.Sleep(Waits.PageSettle);
        }

        // The page goes by itself only once its field was pressed.
        if (FindNow(Ui.ByAutomationId("LeavingPageBack")) is { } back)
        {
            back.Click();
            Thread.Sleep(Waits.PageSettle);
        }
    }

    // How wide the text of an input with nothing down its sides is.
    private static int TextWidth(Png picture) =>
        picture.Width - Ink.TextStart(picture) - Ink.TextStart(picture, fromTheRight: true);

    private static Png Picture(AppiumElement element) => Png.Read(element.GetScreenshot().AsByteArray);

    // How much of a colour the border met first from an edge holds, in pixels of the colour itself,
    // along the middle row, or down the middle column.
    private static double InkFrom(Png picture, int red, int green, int blue, bool across, bool fromTheEnd = false)
    {
        var share = Ink.Share(red, green, blue);
        var length = across ? picture.Width : picture.Height;
        double At(int step)
        {
            var place = fromTheEnd ? length - 1 - step : step;
            return share(across ? picture.ColourAt(place, picture.Height / 2) : picture.ColourAt(picture.Width / 2, place));
        }

        var step = 0;
        while (step < length / 4 && At(step) == 0)
        {
            step++;
        }

        var ink = 0.0;
        while (step < length && At(step) is var held and > 0)
        {
            ink += held;
            step++;
        }

        return ink;
    }

    // The number in a label that says how many times something was done.
    private int Count(string label) =>
        int.Parse(Text(label).Split(' ')[1], System.Globalization.CultureInfo.InvariantCulture);

    private void ExpectButton(string text) =>
        Assert.True(Settled(() => IsShowing(Ui.ByButtonText(text)), until: shown => shown), $"No button shows \"{text}\".");

    private void ExpectClosed(string choice) =>
        Assert.False(
            Settled(() => IsShowing(Ui.ByAutomationId(choice)), until: showing => !showing),
            "What the field opened is still there.");

    // Presses the field, picks on what it opens, and waits for that to have gone.
    private void Choose(string field, string choice)
    {
        Find(field).Click();
        Find(choice);
        Thread.Sleep(Waits.PageSettle);
        Find(choice).Click();
        Thread.Sleep(Waits.PageSettle);
        ExpectClosed(choice);
    }

    private void Turn(bool on)
    {
        if (Find(CountingField).Enabled != on)
        {
            Find("AllowSwitch").Click();
            Assert.Equal(on, Settled(() => Find(CountingField).Enabled, until: enabled => enabled == on));

            // The switch slides for a moment longer, and on iOS a tap sent meanwhile went nowhere
            // (InputBorderTests).
            Thread.Sleep(500);
        }
    }

    private void Open()
    {
        if (!IsShowing(Ui.ByAutomationId(CityField)))
        {
            Ui.OpenPage(PageTitle);
        }

        Find(CityField);
    }
}

[Collection(WindowsSampleApp.Collection)]
public sealed class WindowsChooserFieldTests(WindowsSampleApp app) : ChooserFieldTests(app);

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidChooserFieldTests(AndroidSampleApp app) : ChooserFieldTests(app);

[Collection(IosSampleApp.Collection)]
public sealed class IosChooserFieldTests(IosSampleApp app) : ChooserFieldTests(app);

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystChooserFieldTests(MacCatalystSampleApp app) : ChooserFieldTests(app);
