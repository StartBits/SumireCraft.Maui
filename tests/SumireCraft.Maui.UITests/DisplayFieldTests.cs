namespace SumireCraft.Maui.UITests;

/// <summary>
/// A trial, on a try/ branch only: taps each display on the sample's display field page and keeps
/// a picture of the screen while its hidden picker should be open. Nothing is asserted on what the
/// picture shows; it is looked at by eye.
/// </summary>
public abstract class DisplayFieldTests : SamplePageTests
{
    private const string PageTitle = "Display field (try)";

    private protected DisplayFieldTests(SampleAppFixture app)
        : base(app)
    {
    }

    [Fact]
    public void TheDateDisplay_OpensItsPicker() => Look("DateDisplay", "DateStatus", "date-open");

    [Fact]
    public void TheTimeDisplay_OpensItsPicker() => Look("TimeDisplay", "TimeStatus", "time-open");

    [Fact]
    public void TheInlineTimeDisplay_OpensItsPicker() => Look("TimeInlineDisplay", "TimeInlineStatus", "time-inline-open");

    [Fact]
    public void TheItemDisplay_OpensItsPicker() => Look("ItemDisplay", "ItemStatus", "item-open");

    private void Look(string display, string status, string name)
    {
        if (!IsShowing(Ui.ByAutomationId("DisplayFieldPageTitle")))
        {
            Ui.OpenPage(PageTitle);
        }

        Find(display).Click();
        Thread.Sleep(3000);

        TestContext.Current.AddAttachment(name, Ui.Driver.GetScreenshot().AsByteArray, "image/png");
        TestContext.Current.SendDiagnosticMessage($"{name}: {SafeText(status)}");

        // The page closes the picker eight seconds after the tap; wait for that, so that nothing is
        // left open over the next test.
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(20);
        while (DateTime.UtcNow < deadline && !SafeText(status).StartsWith("closed", StringComparison.Ordinal))
        {
            Thread.Sleep(500);
        }

        Thread.Sleep(1000);
        TestContext.Current.AddAttachment(name + "-after", Ui.Driver.GetScreenshot().AsByteArray, "image/png");
        TestContext.Current.SendDiagnosticMessage($"{name} after: {SafeText(status)}");
    }

    // The status label may be out of reach while a picker covers the page.
    private string SafeText(string automationId)
    {
        try
        {
            return FindNow(Ui.ByAutomationId(automationId))?.Text ?? "(not found)";
        }
        catch (OpenQA.Selenium.WebDriverException exception)
        {
            return $"(unreadable: {exception.GetType().Name})";
        }
    }
}

[Collection(WindowsSampleApp.Collection)]
public sealed class WindowsDisplayFieldTests(WindowsSampleApp app) : DisplayFieldTests(app);

[Collection(AndroidSampleApp.Collection)]
public sealed class AndroidDisplayFieldTests(AndroidSampleApp app) : DisplayFieldTests(app);

[Collection(IosSampleApp.Collection)]
public sealed class IosDisplayFieldTests(IosSampleApp app) : DisplayFieldTests(app);

[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystDisplayFieldTests(MacCatalystSampleApp app) : DisplayFieldTests(app);
