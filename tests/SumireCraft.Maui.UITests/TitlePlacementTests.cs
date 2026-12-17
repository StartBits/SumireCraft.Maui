using OpenQA.Selenium.Appium;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// What the sample application should show of fields whose titles are beside their inputs, on a
/// real screen.
/// </summary>
/// <remarks>
/// The unit tests place the title, the input and the error with sizes made up for them; only a
/// screen shows that the platform draws them there, and that it mirrors them for a right-to-left
/// layout.
/// </remarks>
public abstract class TitlePlacementTests : SamplePageTests
{
    private const string PageTitle = "TitlePlacement";
    private const string FamilyNameTitle = "Family name";
    private const string FamilyNameError = "Enter a family name.";
    private const string MirroredTitle = "Mirrored";

    private const string FamilyNameEntry = "BesideFamilyNameEntry";
    private const string PostalCodeEntry = "BesidePostalCodeEntry";
    private const string UntitledEntry = "BesideUntitledEntry";
    private const string MirroredEntry = "BesideMirroredEntry";

    private protected TitlePlacementTests(SampleAppFixture app)
        : base(app)
    {
    }

    /// <remarks>
    /// The title is given the entry's line, the two sharing a middle. Where its text sits inside that
    /// line is the label's vertical alignment, which no driver reports; only the eye sees it.
    /// </remarks>
    [Fact]
    public void ATitleAtTheStart_IsBesideItsEntryOnTheEntrysLine()
    {
        Open();

        var title = Ui.Find(Ui.ByText(FamilyNameTitle));
        var entry = Find(FamilyNameEntry);

        Assert.True(
            Right(title) <= entry.Location.X,
            $"The title ends at x={Right(title)} and the entry starts at x={entry.Location.X}: the title is not beside it.");
        Assert.True(
            Math.Abs(Middle(title) - Middle(entry)) <= 2,
            $"The title's middle is at y={Middle(title)} and the entry's at y={Middle(entry)}.");
    }

    /// <remarks>
    /// Three fields under one style that sets the title's width: one titled, one with a longer title
    /// and a mark, and one keeping the column for a title it has not got.
    /// </remarks>
    [Fact]
    public void TheEntriesOfFieldsSharingATitleWidth_LineUp()
    {
        Open();

        var first = Find(FamilyNameEntry).Location.X;
        var second = Find(PostalCodeEntry).Location.X;
        var untitled = Find(UntitledEntry).Location.X;

        Assert.True(
            Math.Abs(first - second) <= 1 && Math.Abs(first - untitled) <= 1,
            $"The entries start at x={first}, x={second} and x={untitled}.");
    }

    [Fact]
    public void TheError_IsUnderTheEntryAlone()
    {
        Open();

        var entry = Find(FamilyNameEntry);
        var error = Ui.Find(Ui.ByText(FamilyNameError));

        Assert.True(
            Math.Abs(error.Location.X - entry.Location.X) <= 1,
            $"The error starts at x={error.Location.X} and the entry at x={entry.Location.X}.");
        Assert.True(
            error.Location.Y >= Bottom(entry) - 1,
            $"The error starts at y={error.Location.Y}, above the bottom of the entry at y={Bottom(entry)}.");
    }

    /// <remarks>
    /// The space at the title's end, between the two, is mirrored with them, so the title is set
    /// apart from the entry rather than touching it. This field's title has no width set, so its
    /// column is the title and that space alone.
    /// </remarks>
    [Fact]
    public void ARightToLeftField_PutsItsTitleOnTheRightOfItsEntrySetApartFromIt()
    {
        Open();

        var title = Ui.Find(Ui.ByText(MirroredTitle));
        var entry = Find(MirroredEntry);

        Assert.True(
            title.Location.X - Right(entry) > 2,
            $"The title starts at x={title.Location.X} and the entry ends at x={Right(entry)}: the title is not on its right, set apart from it.");
    }

    private static int Right(AppiumElement element) => element.Location.X + element.Size.Width;

    private static int Bottom(AppiumElement element) => element.Location.Y + element.Size.Height;

    private static int Middle(AppiumElement element) => element.Location.Y + (element.Size.Height / 2);

    private void Open()
    {
        if (IsShowing(Ui.ByAutomationId(FamilyNameEntry)))
        {
            return;
        }

        Ui.OpenPage(PageTitle);

        Find(FamilyNameEntry);
    }
}

[Collection(WindowsSampleApp.Collection)]
public sealed class WindowsTitlePlacementTests(WindowsSampleApp app) : TitlePlacementTests(app);

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidTitlePlacementTests(AndroidSampleApp app) : TitlePlacementTests(app);

[Collection(IosSampleApp.Collection)]
public sealed class IosTitlePlacementTests(IosSampleApp app) : TitlePlacementTests(app);

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystTitlePlacementTests(MacCatalystSampleApp app) : TitlePlacementTests(app);
