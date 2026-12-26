namespace SumireCraft.Maui.UITests;

/// <summary>
/// What the sample application should show of a field's title and error on a real screen.
/// </summary>
/// <remarks>
/// <c>SmrField</c> and <c>SmrFieldLayout</c> promise the same, each on a page of its own holding the
/// same fields (the second page has one more, below what the tests look at), so the same tests run
/// on both. The identifiers on the second page start with <c>Layout</c>, so that a search on one page
/// never finds the other's.
/// </remarks>
public abstract class FieldTests : SamplePageTests
{
    private const string NameTitleDescription = "Name required";
    private const string NoteTitle = "Note (required)";
    private const string NameError = "Enter a name.";
    private const string NoteError = "Keep it short.";

    private readonly string _menuTitle;
    private readonly string _ids;

    private protected FieldTests(SampleAppFixture app, string menuTitle, string ids)
        : base(app)
    {
        _menuTitle = menuTitle;
        _ids = ids;
    }

    private string NameEntry => _ids + "NameEntry";

    private string NoteEntry => _ids + "NoteEntry";

    private string CityEntry => _ids + "CityEntry";

    private string DistrictEntry => _ids + "DistrictEntry";

    private string BelowReserved => _ids + "BelowReserved";

    private string BelowClosed => _ids + "BelowClosed";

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

        Ui.OpenPage(_menuTitle);

        Find(NameEntry);
    }

    private void SetErrors(bool shown)
    {
        var wanted = shown ? "Errors shown" : "No errors";
        if (Text(_ids + "ErrorsState") != wanted)
        {
            Find(_ids + "ToggleErrors").Click();
        }

        Expect(_ids + "ErrorsState", wanted);
    }
}

// SmrField is obsolete, and its entry in the menu says so; its tests stay until 2.0 removes it.
[Collection(WindowsSampleApp.Collection)]
public sealed class WindowsFieldTests(WindowsSampleApp app) : FieldTests(app, "SmrField (obsolete)", "");

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidFieldTests(AndroidSampleApp app) : FieldTests(app, "SmrField (obsolete)", "");

[Collection(IosSampleApp.Collection)]
public sealed class IosFieldTests(IosSampleApp app) : FieldTests(app, "SmrField (obsolete)", "");

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystFieldTests(MacCatalystSampleApp app) : FieldTests(app, "SmrField (obsolete)", "");

[Collection(WindowsSampleApp.Collection)]
public sealed class WindowsFieldLayoutTests(WindowsSampleApp app) : FieldTests(app, "SmrFieldLayout", "Layout");

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidFieldLayoutTests(AndroidSampleApp app) : FieldTests(app, "SmrFieldLayout", "Layout");

[Collection(IosSampleApp.Collection)]
public sealed class IosFieldLayoutTests(IosSampleApp app) : FieldTests(app, "SmrFieldLayout", "Layout");

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystFieldLayoutTests(MacCatalystSampleApp app) : FieldTests(app, "SmrFieldLayout", "Layout");
