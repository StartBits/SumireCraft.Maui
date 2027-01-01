using System.Diagnostics;
using System.Globalization;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// What the keyboard does on a chooser field with accessories on a Mac, where UIKit keeps the keyboard's
/// place and hands its keys out by rules of its own.
/// </summary>
/// <remarks>
/// <para>
/// Apart from <see cref="AccessoryTests"/>, whose keyboard tests first ask an element whether it has the
/// keyboard. The Mac2 driver answers no for every one of them (5.3.2, macOS 27.3), so these find the
/// keyboard by the ring drawn round what has it, and then go by what a key pressed, which the page counts.
/// </para>
/// <para>
/// Each test starts the sample again. A field shown its first clear mark once sent the next Tab to the
/// top of the window, and never again after that, so only a page nobody has touched shows it. Return
/// presses nothing on a Mac, as it presses no <c>Button</c> of .NET MAUI's.
/// </para>
/// </remarks>
[Collection(MacCatalystSampleApp.Collection)]
public sealed class MacCatalystKeyboardTests(MacCatalystSampleApp app) : SamplePageTests(StartedAgain(app))
{
    private const string Said = "Said";

    /// <remarks>
    /// The mark goes as it is pressed, and the keyboard then has to be on the field it was in. Every
    /// press is counted: the key that pressed an accessory once pressed its field as well.
    /// </remarks>
    [Fact]
    public void TheKeyboard_GoesFromTheFieldToItsFirstClearMarkAndComesBackAsThatGoes()
    {
        Open();

        GoTo("TurnsField");
        PressSpace("field pressed");

        for (var time = 0; time < 2; time++)
        {
            PressTab();
            PressSpace("cleared");
            PressSpace("field pressed");
        }
    }

    /// <remarks>
    /// Were the keyboard to leave it for the field, the second press would open what the field opens. The
    /// step back at the end shows that the keyboard was on the accessory for that press, and not nowhere:
    /// only from there is the field the one before.
    /// </remarks>
    [Fact]
    public void TheKeyboard_StaysOnAnAccessoryWhoseCommandStopsBeingAbleToRun()
    {
        Open();

        GoTo("OnceField");
        PressTab();
        PressSpace("found");

        var before = Text(Said);
        Keyboard.PressKey(MacCatalystUi.Space);
        Thread.Sleep(1000);
        Assert.Equal(before, Text(Said));

        Keyboard.PressKey(MacCatalystUi.Tab, shift: true);
        PressSpace("field pressed");
    }

    private MacCatalystUi Keyboard => (MacCatalystUi)Ui;

    private static MacCatalystSampleApp StartedAgain(MacCatalystSampleApp app)
    {
        app.SkipUnlessReady();
        Assert.SkipUnless(KeyboardNavigationIsOn(), "Turn Keyboard navigation on in System Settings, under Keyboard.");
        app.Close();

        return app;
    }

    // With it off, UIKit is sent the key and moves nothing.
    private static bool KeyboardNavigationIsOn()
    {
        var start = new ProcessStartInfo("/usr/bin/defaults", ["read", "-g", "AppleKeyboardUIMode"])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var defaults = Process.Start(start)!;
        var mode = defaults.StandardOutput.ReadToEnd().Trim();
        defaults.WaitForExit();

        return mode is not ("" or "0");
    }

    private void Open()
    {
        Ui.OpenPage("SmrAccessory");
        Assert.Equal("nothing (0)", Text(Said));
    }

    /// <summary>
    /// Presses Tab until something looks different from how it did, which is the ring round it.
    /// </summary>
    /// <remarks>
    /// How many it takes is not always the same: the first field on a page just opened took one, and
    /// three another time. It is for a field and not for its accessory, which the field's ring runs round
    /// as well.
    /// </remarks>
    private void GoTo(string automationId)
    {
        var bare = PictureOf(automationId);
        for (var tab = 0; tab < 30; tab++)
        {
            PressTab();
            Thread.Sleep(500);
            if (Differ(bare, PictureOf(automationId)))
            {
                return;
            }
        }

        Assert.Fail($"The keyboard never came to {automationId}.");
    }

    private Png PictureOf(string automationId) => Png.Read(Find(automationId).GetScreenshot().AsByteArray);

    // A ring runs along whole edges: a stray pixel is none.
    private static bool Differ(Png one, Png other) =>
        (one.Width, one.Height) != (other.Width, other.Height)
        || Enumerable.Range(0, one.Height).Sum(y =>
            Enumerable.Range(0, one.Width).Count(x => one.ColourAt(x, y) != other.ColourAt(x, y))) > 20;

    private void PressTab() => Keyboard.PressKey(MacCatalystUi.Tab);

    private void PressSpace(string expected)
    {
        var before = Text(Said);
        Keyboard.PressKey(MacCatalystUi.Space);
        Settled(() => FindNow(Ui.ByAutomationId(Said))?.Text, until: said => said != before);

        // A second press, where there is one, comes with the first or right after it.
        Thread.Sleep(500);

        // A space bar the menu heard picks a page out of it.
        Assert.True(IsShowing(Ui.ByAutomationId(Said)), "The keyboard was not on the page, which the space bar closed.");
        Assert.Equal($"{expected} ({Count(before) + 1})", Text(Said));
    }

    private static int Count(string said) => int.Parse(said[(said.IndexOf('(') + 1)..^1], CultureInfo.InvariantCulture);
}
