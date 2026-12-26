using OpenQA.Selenium;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// What a page observing its handler hears from the platform as it is opened and closed, which no
/// unit test can see: .NET MAUI disconnects a page as it closes, and how it does so is each
/// platform's own.
/// </summary>
/// <remarks>
/// The sample's pages that can be opened from the ObserveHandler page count themselves in and out of
/// a long-lived service from <c>ObserveHandler</c>, and the count is what each page shows.
/// </remarks>
public abstract class ObserveHandlerTests : SamplePageTests
{
    private const string PageTitle = "ObserveHandler";
    private const string Count = "OpenPageCount";
    private const string ObservedCount = "ObservedPageCount";
    private const string Back = "ObservedPageBack";

    private protected ObserveHandlerTests(SampleAppFixture app)
        : base(app)
    {
    }

    [Fact]
    public void APushedPage_IsConnectedAndDisconnectedOnceClosed()
    {
        Open();

        Find("PushObservedPage").Click();
        Expect(ObservedCount, "Open pages: 1");

        LetThePageSettle();
        Close(Back, Count, "Open pages: 0");
    }

    [Fact]
    public void AModalPage_IsConnectedAndDisconnectedOnceClosed()
    {
        Open();

        Find("ShowObservedModal").Click();
        Expect(ObservedCount, "Open pages: 1");

        LetThePageSettle();
        Close(Back, Count, "Open pages: 0");
    }

    /// <remarks>
    /// The page underneath stays in the tree on Mac Catalyst, so the page on top is reached by the
    /// identifiers the sample numbers by how deep it is.
    /// </remarks>
    [Fact]
    public void TwoPagesOneOnAnother_AreBothConnectedAndDisconnectedAsEachCloses()
    {
        Open();

        Find("PushObservedPage").Click();
        Expect(ObservedCount, "Open pages: 1");

        LetThePageSettle();
        Find("PushAnotherObservedPage").Click();
        Expect(ObservedCount + "2", "Open pages: 2");

        LetThePageSettle();
        Close(Back + "2", ObservedCount, "Open pages: 1");

        LetThePageSettle();
        Close(Back, Count, "Open pages: 0");
    }

    /// <remarks>
    /// On Android the application stopped here: an input gave its box back to a handler .NET MAUI had
    /// already taken the platform view from. It stopped as the page was disconnected, which can be
    /// after the count has gone down, so the count is read again a moment later.
    /// </remarks>
    [Fact]
    public void APageOfBorderedInputs_ClosesAndLeavesTheApplicationRunning()
    {
        Open();

        Find("PushObservedInputs").Click();
        Expect(ObservedCount, "Open pages: 1");

        LetThePageSettle();
        Close(Back, Count, "Open pages: 0");

        LetThePageSettle();
        Expect(Count, "Open pages: 0");
    }

    private protected override void CloseWhatTheTestLeftOpen()
    {
        // The page on top first: on Mac Catalyst the one underneath is in the tree too.
        foreach (var back in new[] { Back + "2", Back })
        {
            if (IsShowing(Ui.ByAutomationId(back)))
            {
                Find(back).Click();
                LetThePageSettle();
            }
        }
    }

    // A page is connected, and shows its count, while it is still sliding in. A click on Windows
    // during that slide was seen to reach nothing at all, so a button on a page just opened is pressed
    // once the slide is over. A second is enough there and on the maintainer's machines; on iOS on a
    // GitHub-hosted Mac a press of Back a second after a modal was shown still went nowhere, so the
    // UI tests workflow lengthens it (Waits.PageSettle).
    private static void LetThePageSettle() => Thread.Sleep(Waits.PageSettle);

    /// <summary>
    /// Presses a page's Back and waits for the page it uncovers to say what it should.
    /// </summary>
    /// <remarks>
    /// A press that went nowhere left the page open over everything (iOS, a GitHub-hosted Mac). So
    /// while the label has not come to say what it should and the button is still there, it is
    /// pressed again, three times in all. Not sooner: a second press that arrived after all would
    /// close the page underneath as well. The first press may still arrive just as the button is
    /// pressed again, and the button then goes from under it; that is the page closing, not a
    /// failure. A press again is written to the test's output, which the report keeps for a test that
    /// passed as well, so that how often a press goes nowhere can be seen.
    /// </remarks>
    private void Close(string back, string label, string expected)
    {
        Find(back).Click();

        for (var press = 2; press <= 3 && !Reads(label, expected); press++)
        {
            try
            {
                if (FindNow(Ui.ByAutomationId(back)) is not { } button)
                {
                    break;
                }

                TestContext.Current.TestOutputHelper?.WriteLine(
                    $"{back} was pressed again (press {press}): the page it closes was still open.");
                button.Click();
            }
            catch (WebDriverException)
            {
                break;
            }
        }

        Expect(label, expected);
    }

    // Whether a label comes to say what it should within the patience a label is given, without
    // failing when it does not, and without waiting on a label that is not in the tree: under a
    // modal on iOS the page's own count is not.
    private bool Reads(string automationId, string expected)
    {
        var deadline = DateTime.UtcNow + LabelPatience;

        do
        {
            try
            {
                if (FindNow(Ui.ByAutomationId(automationId))?.Text == expected)
                {
                    return true;
                }
            }
            catch (WebDriverException)
            {
                // It went between being found and being read; it is looked for again.
            }

            Thread.Sleep(200);
        }
        while (DateTime.UtcNow < deadline);

        return false;
    }

    private void Open()
    {
        if (IsShowing(Ui.ByAutomationId(Count)))
        {
            Expect(Count, "Open pages: 0");

            // The test before closed a page over this one, which may still be sliding away.
            LetThePageSettle();
            return;
        }

        Ui.OpenPage(PageTitle);

        Expect(Count, "Open pages: 0");
    }
}

[Collection(WindowsSampleApp.Collection)]
public sealed class WindowsObserveHandlerTests(WindowsSampleApp app) : ObserveHandlerTests(app);

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidObserveHandlerTests(AndroidSampleApp app) : ObserveHandlerTests(app);

[Collection(IosSampleApp.Collection)]
public sealed class IosObserveHandlerTests(IosSampleApp app) : ObserveHandlerTests(app);

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystObserveHandlerTests(MacCatalystSampleApp app) : ObserveHandlerTests(app);
