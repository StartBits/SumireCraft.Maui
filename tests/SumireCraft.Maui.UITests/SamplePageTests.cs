using OpenQA.Selenium;
using OpenQA.Selenium.Appium;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// What one page of the sample should do, written once for every platform.
/// </summary>
/// <remarks>
/// <para>
/// Each page's tests are an abstract class derived from this one, and each platform derives a
/// class of its own from that, which says no more than which run of the sample it drives. A way of
/// reaching the sample that differs per platform belongs in <see cref="SampleUi"/>; a test only one
/// platform can run belongs in that platform's class. Neither belongs in an <c>if</c> inside a
/// test.
/// </para>
/// <para>
/// When a test fails, what was on screen is attached to its result. That is often the quickest way
/// to see why: an alert left up, a page that never opened.
/// </para>
/// </remarks>
public abstract class SamplePageTests : IDisposable
{
    private protected SamplePageTests(SampleAppFixture app)
    {
        app.SkipUnlessReady();

        Ui = app.Ui;
    }

    private protected SampleUi Ui { get; }

    /// <summary>
    /// How long a label is given to say what it should before the test fails on it.
    /// </summary>
    protected virtual TimeSpan LabelPatience => TimeSpan.FromSeconds(5);

    public void Dispose()
    {
        if (TestContext.Current.TestState?.Result == TestResult.Failed)
        {
            AttachScreenshot();

            try
            {
                CloseWhatTheTestLeftOpen();
            }
            catch (WebDriverException)
            {
                // The session is gone, or what was to be closed went first. Either way the next
                // test finds out for itself, and this one has already failed.
            }
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// After a failure, closes what the test opened over the sample's pages, once the screenshot
    /// has been taken, so that the tests after it can reach the menu.
    /// </summary>
    /// <remarks>
    /// A page left open covers the menu, and every test after it then fails on the menu instead of
    /// on what it is about: one tap that went nowhere on iOS once failed twenty-five tests.
    /// </remarks>
    private protected virtual void CloseWhatTheTestLeftOpen()
    {
    }

    protected AppiumElement Find(string automationId) => Ui.Find(Ui.ByAutomationId(automationId));

    protected string Text(string automationId) => Find(automationId).Text;

    protected bool IsShowing(By locator) => FindNow(locator) is not null;

    /// <summary>
    /// Finds something that is there now, or answers <see langword="null"/> at once rather than
    /// wait for it to turn up.
    /// </summary>
    protected AppiumElement? FindNow(By locator) => Ui.FindNow(locator);

    /// <summary>
    /// Waits for a label to say what it should, then fails with what it said instead.
    /// </summary>
    protected void Expect(string automationId, string expected)
    {
        var deadline = DateTime.UtcNow + LabelPatience;
        string actual;

        do
        {
            actual = Text(automationId);

            if (actual == expected)
            {
                return;
            }

            Thread.Sleep(100);
        }
        while (DateTime.UtcNow < deadline);

        Assert.Equal(expected, actual);
    }

    /// <summary>
    /// Measures an input that may be below the fold, and scrolls back after: on Windows, whose
    /// window's height can leave it there, a picture of an element off the screen cannot be taken.
    /// </summary>
    private protected T OnScreen<T>(string automationId, string scrollerId, Func<AppiumElement, T> measure)
    {
        var scroller = Ui.ByAutomationId(scrollerId);
        try
        {
            return measure(Ui.BringIntoView(Ui.ByAutomationId(automationId), scroller));
        }
        finally
        {
            Ui.ScrollToTop(scroller);
        }
    }

    /// <summary>
    /// Measures until the measure is what is wanted, or two seconds have passed: a platform draws a
    /// change on its next frame, not at once.
    /// </summary>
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

    private void AttachScreenshot()
    {
        try
        {
            var screenshot = Ui.Driver.GetScreenshot();

            TestContext.Current.AddAttachment("screenshot", screenshot.AsByteArray, "image/png");
        }
        catch (WebDriverException)
        {
            // The session is gone, which may well be what failed the test. There is nothing to
            // show, and the failure already says what happened.
        }
    }
}
