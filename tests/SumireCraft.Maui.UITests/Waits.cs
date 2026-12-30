using System.Globalization;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// The waits a slower machine needs longer, each read from an environment variable in milliseconds.
/// </summary>
/// <remarks>
/// The defaults are what the maintainer's machines need. The UI tests workflow lengthens them for
/// GitHub-hosted runners, where a click has taken over six seconds, so that what holds there is not
/// paid for on every run here. A variable that is set but is not a whole number above zero fails
/// every test that waits on one of these, with the variable named in the inner exception, rather
/// than falling back to the default: a misspelt value in the workflow would otherwise go unnoticed
/// as flaky tests.
/// </remarks>
internal static class Waits
{
    /// <summary>
    /// The interval the tap tests dial the sample's page up to (<c>SUMIRE_UITESTS_TAP_INTERVAL_MS</c>).
    /// </summary>
    public static int TapInterval { get; } = Milliseconds("SUMIRE_UITESTS_TAP_INTERVAL_MS", 2000);

    /// <summary>
    /// How long a page that ObserveHandlerTests has just pushed, shown or uncovered is left to
    /// finish sliding before its Back is pressed (<c>SUMIRE_UITESTS_PAGE_SETTLE_MS</c>). Opening a
    /// page from the menu waits a fixed time of its own (SampleUi.OpenPage).
    /// </summary>
    public static TimeSpan PageSettle { get; } =
        TimeSpan.FromMilliseconds(Milliseconds("SUMIRE_UITESTS_PAGE_SETTLE_MS", 1000));

    /// <summary>
    /// How long iOS's keyboard is left to finish sliding away once it has left the tree
    /// (<c>SUMIRE_UITESTS_KEYBOARD_SETTLE_MS</c>).
    /// </summary>
    public static TimeSpan KeyboardSettle { get; } =
        TimeSpan.FromMilliseconds(Milliseconds("SUMIRE_UITESTS_KEYBOARD_SETTLE_MS", 500));

    private static int Milliseconds(string variable, int fallback)
    {
        var configured = Environment.GetEnvironmentVariable(variable);

        if (string.IsNullOrEmpty(configured))
        {
            return fallback;
        }

        if (int.TryParse(configured, NumberStyles.None, CultureInfo.InvariantCulture, out var milliseconds) && milliseconds > 0)
        {
            return milliseconds;
        }

        throw new InvalidOperationException($"{variable} is \"{configured}\", which is not a number of milliseconds above zero.");
    }
}
