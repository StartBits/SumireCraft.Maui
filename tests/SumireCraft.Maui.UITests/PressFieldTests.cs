using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Interactions;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// A trial, on try/press-field only: presses the fields and the marks inside them on the sample's
/// "Press field" page, on the two platforms the maintainer's main PC cannot run, and keeps pictures to
/// be looked at by eye.
/// </summary>
public abstract class PressFieldTests : SamplePageTests
{
    private const string PageTitle = "Press field";
    private const string Said = "Said";

    private protected PressFieldTests(SampleAppFixture app)
        : base(app)
    {
    }

    [Fact]
    public void ThePage_IsPhotographed()
    {
        Open();

        Photograph("page");
        TestContext.Current.AddAttachment("tree", Ui.Driver.PageSource);
    }

    [Fact]
    public void AField_IsPressed()
    {
        Open();

        Press("CRound", "C round pressed");
    }

    [Fact]
    public void TheClearMark_ClearsWithoutPressingTheField()
    {
        Open();
        Press("CClear", "C clear pressed");
        Photograph("long text");

        Press("CClear.Clear", "cleared");

        Assert.False(IsShowing(Ui.ByAutomationId("CClear.Clear")), "The mark was still there with nothing to clear.");
        Photograph("cleared");
        Press("CClear", "C clear pressed");
        Assert.True(IsShowing(Ui.ByAutomationId("CClear.Clear")), "The mark did not come back with the text.");
    }

    [Fact]
    public void AMarkOnlyLookedAt_IsThePressOfTheField()
    {
        Open();
        Press("CClear", "C clear pressed");
        var clear = Find("CClear.Clear");

        // The triangle stands next to the clear mark, further out, and takes as much room.
        var before = Text(Said);
        TapAt(clear.Location.X + (clear.Size.Width * 3 / 2), clear.Location.Y + (clear.Size.Height / 2));

        ExpectNext(before, "C clear pressed");
    }

    [Fact]
    public void MarksRightToLeft_StandAtTheLeft()
    {
        Open();

        Press("CTwo.Clear", "two cleared");
        Press("CTwo.Search", "search pressed");
        Press("CTwo", "C two pressed");

        var clear = Find("CTwo.Clear").Location.X;
        var search = Find("CTwo.Search").Location.X;
        var round = Find("CRound");
        Assert.True(search < clear, $"The outer mark was at {search}, the inner one at {clear}.");
        Assert.True(clear < round.Location.X + (round.Size.Width / 2), "The marks were not at the left.");
    }

    /// <remarks>
    /// The page gives the clear mark 40 of padding and 30 of margin at its end.
    /// </remarks>
    [Theory]
    [InlineData("CSized", 1)]
    [InlineData("CSizedTurned", -1)]
    public void PaddingIsTheMarks_AndMarginIsTheFields(string field, int towardsEnd)
    {
        Open();
        var clear = Find(field + ".Clear");
        var middle = clear.Location.Y + (clear.Size.Height / 2);
        var end = towardsEnd > 0 ? clear.Location.X + clear.Size.Width : clear.Location.X;

        // Against a mark with no more than the usual padding, because Mac Catalyst reports an iPad
        // application at 77 per cent of its size.
        var plain = Find("CTwo.Clear").Size.Width;
        Assert.True(clear.Size.Width > plain * 1.2, $"The mark was {clear.Size.Width} wide, a plain one {plain}: its padding was left out.");
        Photograph(field);

        var before = Text(Said);
        TapAt(end - (10 * towardsEnd), middle);
        ExpectNext(before, "sized cleared");

        before = Text(Said);
        TapAt(end + (15 * towardsEnd), middle);
        ExpectNext(before, "sized pressed");
    }

    [Fact]
    public void ALeadingMarkOnlyLookedAt_IsThePressOfTheField()
    {
        Open();
        Photograph("leading");
        var field = Find("CLead.Clear");
        var page = Find("CRound");

        var before = Text(Said);
        TapAt(page.Location.X + 18, field.Location.Y + (field.Size.Height / 2));

        ExpectNext(before, "lead field pressed");
    }

    [Fact]
    public void ALeadingMark_StandsWhereReadingStartsAndIsPressedAlone()
    {
        Open();

        Press("CLeadTurned.Search", "lead pressed");
        Press("CLeadTurned.Clear", "lead cleared");
        Press("CLeadTurned", "turned field pressed");

        var leading = Find("CLeadTurned.Search").Location.X;
        var clear = Find("CLeadTurned.Clear").Location.X;
        Assert.True(clear < leading, $"The leading mark was at {leading}, the clear mark at {clear}.");
    }

    [Fact]
    public void TheTriangleAndTheClearMark_TakeTheSamePlaceInTurn()
    {
        Open();
        Assert.False(IsShowing(Ui.ByAutomationId("CSwap.Clear")), "The clear mark was showing with nothing chosen.");

        // Without a mark that can be pressed the field is one element, its triangle included.
        var field = Find("CSwap");
        var (x, y) = (field.Location.X + field.Size.Width - 22, field.Location.Y + (field.Size.Height / 2));
        var before = Text(Said);
        TapAt(x, y);
        ExpectNext(before, "swap pressed");
        Photograph("chosen");

        before = Text(Said);
        TapAt(x, y);
        ExpectNext(before, "swap cleared");
        Photograph("nothing chosen");
    }

    [Fact]
    public void AFieldThatCannotExecute_SaysNothing()
    {
        Open();
        Press("CRound", "C round pressed");
        var before = Text(Said);

        var off = Find("COff");
        Assert.False(off.Enabled, "The field was enabled.");
        TapAt(off.Location.X + (off.Size.Width / 2), off.Location.Y + (off.Size.Height / 2));

        // The leading mark is all that stays, and says nothing either.
        var leading = Find("COff.Search");
        TapAt(leading.Location.X + (leading.Size.Width / 2), leading.Location.Y + (leading.Size.Height / 2));
        Assert.False(IsShowing(Ui.ByAutomationId("COff.Clear")), "The clear mark was showing.");
        Thread.Sleep(2000);

        Assert.Equal(before, Text(Said));
    }

    /// <summary>Presses a point on the screen, where there may be no element.</summary>
    private protected abstract void TapAt(int x, int y);

    private void Open()
    {
        if (!IsShowing(Ui.ByAutomationId("CRound")))
        {
            Ui.OpenPage(PageTitle);
        }
    }

    private void Press(string automationId, string expected)
    {
        var before = Text(Said);
        Find(automationId).Click();
        ExpectNext(before, expected);
    }

    // The page counts what it says, so that the same words twice are still seen to have changed.
    private void ExpectNext(string before, string expected)
    {
        var until = DateTime.UtcNow + TimeSpan.FromSeconds(8);
        string said;
        while ((said = Text(Said)) == before && DateTime.UtcNow < until)
        {
            Thread.Sleep(100);
        }

        Assert.NotEqual(before, said);
        Assert.StartsWith(expected + " (", said, StringComparison.Ordinal);
    }

    private void Photograph(string name) =>
        TestContext.Current.AddAttachment(name, Ui.Driver.GetScreenshot().AsByteArray, "image/png");
}

[Collection(IosSampleApp.Collection)]
public sealed class IosPressFieldTests(IosSampleApp app) : PressFieldTests(app)
{
    private protected override void TapAt(int x, int y)
    {
        var finger = new PointerInputDevice(PointerKind.Touch, "finger");
        var tap = new ActionSequence(finger);
        tap.AddAction(finger.CreatePointerMove(CoordinateOrigin.Viewport, x, y, TimeSpan.Zero));
        tap.AddAction(finger.CreatePointerDown(MouseButton.Touch));
        tap.AddAction(finger.CreatePause(TimeSpan.FromMilliseconds(100)));
        tap.AddAction(finger.CreatePointerUp(MouseButton.Touch));
        Ui.Driver.PerformActions([tap]);
    }
}

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystPressFieldTests(MacCatalystSampleApp app) : PressFieldTests(app)
{
    private protected override void TapAt(int x, int y) =>
        Ui.Driver.ExecuteScript("macos: click", new Dictionary<string, object> { ["x"] = x, ["y"] = y });
}
