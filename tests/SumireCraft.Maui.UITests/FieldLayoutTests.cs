namespace SumireCraft.Maui.UITests;

/// <summary>
/// What the sample application should show of a field's title and error on a real screen.
/// </summary>
public abstract class FieldLayoutTests : SamplePageTests
{
    private const string NameTitleDescription = "Name required";
    private const string NoteTitle = "Note (required)";
    private const string NameError = "Enter a name.";
    private const string NoteError = "Keep it short.";

    private const string NameEntry = "LayoutNameEntry";
    private const string NoteEntry = "LayoutNoteEntry";
    private const string CityEntry = "LayoutCityEntry";
    private const string DistrictEntry = "LayoutDistrictEntry";
    private const string BelowReserved = "LayoutBelowReserved";
    private const string BelowClosed = "LayoutBelowClosed";
    private const string ErrorsState = "LayoutErrorsState";
    private const string WrappedEntry = "LayoutEmailEntry";
    private const string PageScroll = "FieldLayoutPageScroll";

    // The least red a line of text drawn in it must hold, in pixels of the colour, and as much of a
    // line as a line one point thick must hold (InputBorderTests has where that is from). Text and a
    // line in another colour hold none at all.
    private const double SomeText = 20;
    private const double SomeLine = 0.3;

    private protected FieldLayoutTests(SampleAppFixture app)
        : base(app)
    {
    }

    /// <remarks>
    /// The unit tests show that the error label keeps a blank line; only a screen shows that a blank
    /// line is as high as a line of text, so that nothing below moves. Measured from the field's own
    /// entry, so that a field above it growing does not count.
    /// </remarks>
    [Fact]
    public void AnError_LeavesWhatIsBelowWhereItWas()
    {
        Open();
        SetErrors(shown: false);
        var before = Below(NameEntry, BelowReserved);

        SetErrors(shown: true);

        Assert.True(IsShowing(Ui.ByText(NameError)), "The error was not shown.");
        var after = Settled(() => Below(NameEntry, BelowReserved));
        Assert.True(Math.Abs(after - before) <= 1, $"What lies below the field moved from {before} to {after} below its entry.");
    }

    [Fact]
    public void AnErrorWithoutReservedSpace_PushesWhatIsBelowDown()
    {
        Open();
        SetErrors(shown: false);
        var before = Below(NoteEntry, BelowClosed);

        SetErrors(shown: true);

        Assert.True(IsShowing(Ui.ByText(NoteError)), "The error was not shown.");
        var after = Settled(() => Below(NoteEntry, BelowClosed));
        Assert.True(after > before, $"What lies below the field stayed {before} below its entry.");
    }

    /// <remarks>
    /// Two fields side by side, one titled and one keeping a line for a title it has not got. Only a
    /// screen shows that the blank line is as high as the title, so that the entries line up.
    /// </remarks>
    [Fact]
    public void AFieldKeepingALineForItsTitle_LinesUpWithATitledOne()
    {
        Open();

        var titled = Find(CityEntry).Location.Y;
        var untitled = Find(DistrictEntry).Location.Y;

        Assert.True(Math.Abs(titled - untitled) <= 1, $"The titled field's entry is at y={titled} and the other's at y={untitled}.");
    }

    /// <remarks>
    /// The sample indents every field's title through the <c>SmrFieldTitle</c> class, in
    /// <c>Resources/Styles/SmrStyles.xaml</c>, which App.xaml merges.
    /// Without that style the title starts where the entry does; with it, a little after.
    /// </remarks>
    [Fact]
    public void AStyleInTheApplication_ReachesTheTitle()
    {
        Open();

        var entry = Find(NameEntry);
        var title = Ui.Find(Ui.ByDescription(NameTitleDescription));

        Assert.True(
            title.Location.X > entry.Location.X,
            $"The title starts at x={title.Location.X} and the entry at x={entry.Location.X}: the application's style did not indent it.");
    }

    /// <remarks>
    /// The unit tests show the mark as a span after the title's; only a screen shows that the platform
    /// draws the two as one line of text.
    /// </remarks>
    [Fact]
    public void ARequiredField_ShowsItsMarkAfterItsTitle()
    {
        Open();

        Assert.True(IsShowing(Ui.ByText(NoteTitle)), $"No title read \"{NoteTitle}\".");
    }

    [Fact]
    public void ADescriptionOfTheMark_IsWhatAScreenReaderIsGiven()
    {
        Open();

        Assert.True(
            IsShowing(Ui.ByDescription(NameTitleDescription)),
            $"No title was described as \"{NameTitleDescription}\".");
    }

    /// <remarks>
    /// The Note field holds a plain entry, and a style of the page's gives that entry a trigger on the
    /// field's <c>HasError</c>: the field itself writes nothing on what it holds.
    /// </remarks>
    [Fact]
    public void AnEntryStyledToFollowItsFieldsError_TakesTheErrorsColourAndGivesItBack()
    {
        Open();
        SetErrors(shown: false);
        Assert.Equal(0, RedText(NoteEntry, until: ink => ink == 0));

        SetErrors(shown: true);
        var shown = RedText(NoteEntry, until: ink => ink >= SomeText);
        Assert.True(shown >= SomeText, $"With an error, the entry's text holds {shown:0.0} pixels of the error's colour.");

        SetErrors(shown: false);
        Assert.Equal(0, RedText(NoteEntry, until: ink => ink == 0));
    }

    /// <remarks>
    /// The Email field is the application's own type with its entry inside, which stands on a violet
    /// line. The field turns the entry's text and its line the colour a style gives the field, and
    /// both go back to the entry's own.
    /// </remarks>
    [Fact]
    public void AFieldWrappedWithItsEntry_TurnsTheTextAndTheLineTheErrorsColourAndBack()
    {
        Open();
        SetErrors(shown: false);
        Assert.Equal(0, RedText(WrappedEntry, until: ink => ink == 0));
        Assert.True(VioletLine() >= SomeLine, "The entry has no violet line before the error.");

        SetErrors(shown: true);
        var text = RedText(WrappedEntry, until: ink => ink >= SomeText);
        var line = OnScreen(WrappedEntry, PageScroll, entry => Settled(() => Ink.OfLine(entry, 179, 38, 30), until: ink => ink >= SomeLine));
        Assert.True(text >= SomeText, $"With an error, the entry's text holds {text:0.0} pixels of the error's colour.");
        Assert.True(line >= SomeLine, $"With an error, the entry's line holds {line:0.00} of a line of the error's colour.");

        SetErrors(shown: false);
        Assert.Equal(0, RedText(WrappedEntry, until: ink => ink == 0));
        Assert.True(VioletLine() >= SomeLine, "The entry's violet line did not come back.");
    }

    // How much of the error's red, #B3261E, an entry's text holds.
    private double RedText(string input, Func<double, bool> until) =>
        OnScreen(input, PageScroll, entry => Settled(() => Ink.OfText(entry, 179, 38, 30), until));

    private double VioletLine() =>
        OnScreen(WrappedEntry, PageScroll, entry => Settled(() => Ink.OfLine(entry, 132, 103, 224), until: ink => ink >= SomeLine));

    // How far below a field's entry the marker under that field sits.
    private int Below(string entry, string marker) => Find(marker).Location.Y - Find(entry).Location.Y;

    // A measurement once the layout has stopped moving: the same twice running, a moment apart, or
    // whatever it is after two seconds.
    private static int Settled(Func<int> measure)
    {
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(2);
        var last = measure();

        while (DateTime.UtcNow < deadline)
        {
            Thread.Sleep(200);
            var next = measure();
            if (next == last)
            {
                return next;
            }

            last = next;
        }

        return last;
    }

    private void Open()
    {
        if (IsShowing(Ui.ByAutomationId(NameEntry)))
        {
            return;
        }

        Ui.OpenPage("SmrFieldLayout");

        Find(NameEntry);
    }

    private void SetErrors(bool shown)
    {
        var wanted = shown ? "Errors shown" : "No errors";
        if (Text(ErrorsState) != wanted)
        {
            Find("LayoutToggleErrors").Click();
        }

        Expect(ErrorsState, wanted);
    }
}

[Collection(WindowsSampleApp.Collection)]
public sealed class WindowsFieldLayoutTests(WindowsSampleApp app) : FieldLayoutTests(app);

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidFieldLayoutTests(AndroidSampleApp app) : FieldLayoutTests(app);

[Collection(IosSampleApp.Collection)]
public sealed class IosFieldLayoutTests(IosSampleApp app) : FieldLayoutTests(app);

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystFieldLayoutTests(MacCatalystSampleApp app) : FieldLayoutTests(app);
