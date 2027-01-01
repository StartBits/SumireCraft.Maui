using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.iOS;
using OpenQA.Selenium.Interactions;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// The handful of things the sample is reached by differently on each platform.
/// </summary>
internal abstract class SampleUi(AppiumDriver driver)
{
    public AppiumDriver Driver { get; } = driver;

    /// <summary>
    /// The control that opens the menu.
    /// </summary>
    public abstract By MenuToggle { get; }

    /// <summary>
    /// Finds something, waiting up to <see cref="SampleAppFixture.Patience"/> for it to turn up.
    /// </summary>
    /// <remarks>
    /// The Windows driver searches once and answers at once, whatever implicit wait it was given
    /// (WinCore 6.2.2), so a page still on its way is not found. The other drivers wait for
    /// themselves, and then this searches only once.
    /// </remarks>
    public AppiumElement Find(By locator)
    {
        var deadline = DateTime.UtcNow + SampleAppFixture.Patience;

        while (true)
        {
            try
            {
                return Driver.FindElement(locator);
            }
            catch (NoSuchElementException) when (DateTime.UtcNow < deadline)
            {
                Thread.Sleep(100);
            }
        }
    }

    /// <summary>
    /// Opens the menu, for a test to pick a page out of it.
    /// </summary>
    public virtual void OpenMenu() => Find(MenuToggle).Click();

    /// <summary>
    /// Picks a page out of the menu by the title its entry shows, and gives it time to finish
    /// coming in.
    /// </summary>
    /// <remarks>
    /// A page can be found, and read, while it is still sliding in, and on Windows, where WinCore
    /// clicks with the real mouse, a click on it then reached nothing. Tests press a button on a
    /// page they have just opened, so the wait is here, once. It is on every platform, a second a
    /// page, since which others need it was not looked into.
    ///
    /// On iOS on a GitHub-hosted Mac a tap on an entry while the menu was still sliding in went
    /// nowhere, or found the entry gone, and left the menu open over the toggle, which no test
    /// after it could then find. So the menu is given a moment to open, and while the toggle stays
    /// out of sight the entry is tapped again, up to three times in all.
    /// </remarks>
    public void OpenPage(string title)
    {
        OpenMenu();

        for (var attempt = 1; ; attempt++)
        {
            Thread.Sleep(500);

            try
            {
                Find(ByText(title)).Click();
            }
            catch (StaleElementReferenceException) when (attempt < 3)
            {
                continue;
            }

            Thread.Sleep(1000);

            if (attempt == 3 || IsShowingNow(MenuToggle))
            {
                return;
            }
        }
    }

    /// <summary>
    /// Whether something is there now, without waiting for it to turn up.
    /// </summary>
    private bool IsShowingNow(By locator) => FindNow(locator) is not null;

    /// <summary>
    /// Finds something that is there now, or answers <see langword="null"/> at once rather than
    /// wait for it to turn up.
    /// </summary>
    public AppiumElement? FindNow(By locator)
    {
        var timeouts = Driver.Manage().Timeouts();

        // Asking whether something is absent is the one question the implicit wait makes slow.
        // The old value is put back from the constant rather than read: the driver before WinCore
        // had no answer for a request to read it, and the constant is what was set.
        timeouts.ImplicitWait = TimeSpan.Zero;

        try
        {
            return Driver.FindElements(locator).FirstOrDefault();
        }
        finally
        {
            timeouts.ImplicitWait = SampleAppFixture.Patience;
        }
    }

    /// <summary>
    /// Finds a view by the <c>AutomationId</c> the sample gave it.
    /// </summary>
    public abstract By ByAutomationId(string automationId);

    /// <summary>
    /// Finds something by the text it displays, ignoring anything that text could have been typed
    /// into. Used for menu entries, which are found by the <c>Title</c> their <c>ShellContent</c>
    /// carries, and for a badge, which has no id of its own to be found by.
    /// </summary>
    /// <remarks>
    /// Both of those are the sample's own strings, so they read the same whatever language the
    /// machine is set to.
    /// </remarks>
    public abstract By ByText(string text);

    /// <summary>
    /// Finds a button by the text it displays, which is what a screen reader reads for it: something
    /// that shows the text and is no button to the platform is not found.
    /// </summary>
    public abstract By ByButtonText(string text);

    /// <summary>
    /// Finds a view by what a screen reader is given to read for it, its
    /// <c>SemanticProperties.Description</c>.
    /// </summary>
    /// <remarks>
    /// On Windows and Apple's platforms that takes the place of the text the view displays, so it is
    /// found the way text is. Android keeps the two apart.
    /// </remarks>
    public virtual By ByDescription(string description) => ByText(description);

    /// <summary>
    /// Finds what a screen reader would stop on to read a text, and not the text where it is only drawn
    /// as part of something else.
    /// </summary>
    public virtual By ByTextReadOut(string text) => ByText(text);

    /// <summary>
    /// Finds a button on an alert by the text the application gave it.
    /// </summary>
    public virtual By ByAlertButton(string text) => ByText(text);

    /// <summary>
    /// Whether what is typed goes to an element, for the platforms whose driver has keys to press.
    /// </summary>
    /// <remarks>
    /// On Windows it is so only while the sample's window is the one in front: with another there, the
    /// element that had the keyboard says it has not (seen on Windows 11).
    /// </remarks>
    public virtual bool HasKeyboard(AppiumElement element) =>
        throw new NotSupportedException("No test here types without saying into what.");

    /// <summary>
    /// Why the line of an input that has the focus cannot be read from a picture, or
    /// <see langword="null"/> where it can.
    /// </summary>
    public virtual string? WhyTheFocusedLineIsHidden => null;

    /// <summary>
    /// Scrolls until something below the fold is on screen, so that its position can be read.
    /// </summary>
    /// <param name="target">What has to be on screen.</param>
    /// <param name="scroller">The scroll view holding it.</param>
    /// <returns>The target, found again once it is on screen.</returns>
    public virtual AppiumElement BringIntoView(By target, By scroller) => Find(target);

    /// <summary>
    /// Scrolls a scroll view back to its top, for the tests that expect to find the page as it
    /// opened.
    /// </summary>
    /// <remarks>
    /// It undoes what <see cref="BringIntoView"/> scrolled. On iOS that is all it undoes: a scroll
    /// the platform makes by itself, to show a focused input, stays.
    /// </remarks>
    public virtual void ScrollToTop(By scroller)
    {
    }

    /// <summary>
    /// Puts away anything that came up to type with, so it stops covering the page.
    /// </summary>
    public virtual void DismissKeyboard()
    {
    }

    /// <summary>
    /// Presses a place on the screen, in the units elements are placed in: for what is no element of
    /// its own, such as a picture that is only looked at.
    /// </summary>
    /// <remarks>
    /// A finger put down and lifted: W3C actions, as the drag of <see cref="DragUp"/> is, rather than a
    /// driver extension.
    /// </remarks>
    public virtual void TapAt(int x, int y)
    {
        var finger = new PointerInputDevice(PointerKind.Touch, "finger");
        var tap = new ActionSequence(finger);
        tap.AddAction(finger.CreatePointerMove(CoordinateOrigin.Viewport, x, y, TimeSpan.Zero));
        tap.AddAction(finger.CreatePointerDown(MouseButton.Touch));
        tap.AddAction(finger.CreatePause(TimeSpan.FromMilliseconds(100)));
        tap.AddAction(finger.CreatePointerUp(MouseButton.Touch));
        Driver.PerformActions([tap]);
    }

    // How many times DragUp has dragged the page up since it was last at its top.
    private int _drags;

    /// <summary>
    /// Drags the page up by a finger on a touch screen, for <see cref="BringIntoView"/> on Android
    /// and iOS, and keeps count for <see cref="DragBackToTop"/>.
    /// </summary>
    protected void DragUp(AppiumElement view)
    {
        Drag(view, from: 0.7, to: 0.3);
        _drags++;
    }

    /// <summary>
    /// Drags back down as many times as <see cref="DragUp"/> dragged up, and once more: a drag that
    /// finds the page at its top only bounces.
    /// </summary>
    /// <remarks>
    /// On Android that bounce stretches the page past its top, and it springs back after the finger
    /// is lifted. A switch at the top of the page, found and tapped straight after, did not turn
    /// (an emulator, API 36): the tap went where the switch was while the page was stretched. So the
    /// page is given a moment to come to rest.
    /// </remarks>
    protected void DragBackToTop(By scroller)
    {
        if (_drags == 0)
        {
            return;
        }

        var view = Find(scroller);
        for (var drag = 0; drag <= _drags; drag++)
        {
            Drag(view, from: 0.3, to: 0.7);
        }

        _drags = 0;
        Thread.Sleep(500);
    }

    // A finger put down near the scroll view's left edge, in the page's margin rather than on an
    // input, moved between two fractions of its height, and held still before it is lifted, so that
    // the page stops where the finger did rather than gliding on. W3C actions, which reach a scroll
    // view on both, rather than a driver extension.
    private void Drag(AppiumElement view, double from, double to)
    {
        var x = view.Location.X + 8;
        var finger = new PointerInputDevice(PointerKind.Touch, "finger");
        var drag = new ActionSequence(finger);
        drag.AddAction(finger.CreatePointerMove(CoordinateOrigin.Viewport, x, view.Location.Y + (int)(view.Size.Height * from), TimeSpan.Zero));
        drag.AddAction(finger.CreatePointerDown(MouseButton.Touch));
        drag.AddAction(finger.CreatePointerMove(CoordinateOrigin.Viewport, x, view.Location.Y + (int)(view.Size.Height * to), TimeSpan.FromMilliseconds(600)));
        drag.AddAction(finger.CreatePause(TimeSpan.FromMilliseconds(300)));
        drag.AddAction(finger.CreatePointerUp(MouseButton.Touch));
        Driver.PerformActions([drag]);
    }
}

internal sealed class WindowsUi(AppiumDriver driver) : SampleUi(driver)
{
    // WinUI's NavigationView calls its own toggle "OK". Meaningless, but at least it is a
    // constant; the only other handle on that control is a label in the display language.
    public override By MenuToggle { get; } = new ByAccessibilityId("OK");

    public override By ByAutomationId(string automationId) => new ByAccessibilityId(automationId);

    // Text reaches UI Automation as the element's name. By.Name was no use here: Selenium turns
    // that into a CSS selector, which the driver before WinCore had no idea what to do with. A
    // text box holds its contents as a value rather than a name, so nothing has to be excluded.
    public override By ByText(string text) => By.XPath($"//*[@Name='{text}']");

    public override By ByButtonText(string text) => By.XPath($"//Button[@Name='{text}']");

    public override bool HasKeyboard(AppiumElement element) =>
        string.Equals(element.GetAttribute("HasKeyboardFocus"), "true", StringComparison.OrdinalIgnoreCase);

    // The tree holds what is off screen as well, but with nowhere for it: a zero size and a
    // position that means nothing. So the wheel is turned over the scroll view until the target
    // has a size and sits in the upper two thirds of the scroll view, or will scroll no further.
    // That keeps it well clear of the window's bottom edge, which, before the window was maximized
    // (WindowsSampleApp), could lie behind the taskbar. The driver turns no wheel through its own
    // actions; this extension is the way.
    public override AppiumElement BringIntoView(By target, By scroller)
    {
        int? last = null;
        for (var turn = 0; turn < 20; turn++)
        {
            var element = Find(target);
            var view = Find(scroller);
            var shown = element.Size.Width > 0 && element.Size.Height > 0;

            if (shown && (element.Location.Y + element.Size.Height <= view.Location.Y + (view.Size.Height * 2 / 3)
                || element.Location.Y == last))
            {
                return element;
            }

            last = shown ? element.Location.Y : null;
            TurnWheel(scroller, -3);
        }

        return Find(target);
    }

    public override void ScrollToTop(By scroller) => TurnWheel(scroller, 60);

    public override void TapAt(int x, int y)
    {
        var mouse = new PointerInputDevice(PointerKind.Mouse, "mouse");
        var click = new ActionSequence(mouse);
        click.AddAction(mouse.CreatePointerMove(CoordinateOrigin.Viewport, x, y, TimeSpan.Zero));
        click.AddAction(mouse.CreatePointerDown(MouseButton.Left));
        click.AddAction(mouse.CreatePointerUp(MouseButton.Left));
        Driver.PerformActions([click]);
    }

    /// <param name="clicks">Wheel clicks; negative scrolls down, as a wheel turned towards you does.</param>
    private void TurnWheel(By scroller, int clicks)
    {
        Driver.ExecuteScript(
            "windows: scroll",
            new Dictionary<string, object>
            {
                ["elementId"] = Find(scroller).Id,
                // The driver counts as the web does, downwards, and in the units Windows gives a
                // wheel, 120 to a click (WinCore 6.2.2).
                ["deltaY"] = -120 * clicks,
            });

        // The driver answers at once, while the page is still gliding: for up to 270 ms, three
        // clicks down or sixty up, on the maintainer's PC (WinCore 6.2.2).
        Thread.Sleep(500);
    }
}

internal sealed class AndroidUi(AppiumDriver driver) : SampleUi(driver)
{
    // The toolbar's only image button. Its description is in the display language; being the only
    // one is not. Only in the sample's own package (its ApplicationId): a keyboard left up is in the
    // tree as well, and the first image button there was Gboard's, which opened Google Lens over the
    // sample (an emulator on a GitHub-hosted runner, API 36).
    public override By MenuToggle { get; } =
        By.XPath("//android.widget.ImageButton[@package='com.companyname.sumirecraft.maui.sample']");

    public override By ByAutomationId(string automationId) => By.Id(automationId);

    // The entries carry no resource id of their own, only the title as text. An entry box holds
    // its contents under the same attribute, so it has to be left out or a badge showing what was
    // typed would match the box it was typed into as well.
    public override By ByText(string text) =>
        By.XPath($"//*[@text='{text}' and not(self::android.widget.EditText)]");

    public override By ByButtonText(string text) => By.XPath($"//android.widget.Button[@text='{text}']");

    // A description is the view's content description, which TalkBack reads instead of its text.
    public override By ByDescription(string description) => By.XPath($"//*[@content-desc='{description}']");

    public override By ByTextReadOut(string text) => By.XPath($"//*[@text='{text}' or @content-desc='{text}']");

    public override bool HasKeyboard(AppiumElement element) => element.GetAttribute("focused") == "true";

    // Compared without regard to case. A dialog button may be styled to draw its text in
    // capitals, and whether the driver then reports the text as written or as drawn depends on the
    // Android version.
    public override By ByAlertButton(string text) =>
        By.XPath(
            "//android.widget.Button[translate(@text, 'abcdefghijklmnopqrstuvwxyz', " +
            $"'ABCDEFGHIJKLMNOPQRSTUVWXYZ')='{text.ToUpperInvariant()}']");

    // An element below the fold is not in the tree at all, and one partly on screen is reported cut
    // to the part that shows, so where it is cannot tell whether it is whole (an emulator, API 36).
    // So the page is dragged up until the target is in the tree and sits in the upper two thirds of
    // the scroll view, as on Windows and iOS, or until a drag no longer moves it.
    public override AppiumElement BringIntoView(By target, By scroller)
    {
        var view = Find(scroller);
        int? before = null;

        for (var drag = 0; drag < 10; drag++)
        {
            if (FindNow(target) is { } element)
            {
                if (element.Location.Y + element.Size.Height <= view.Location.Y + (view.Size.Height * 2 / 3)
                    || element.Location.Y == before)
                {
                    return element;
                }

                before = element.Location.Y;
            }

            DragUp(view);
        }

        return Find(target);
    }

    public override void ScrollToTop(By scroller) => DragBackToTop(scroller);

    // No keyboard comes up on Android: the session runs with an input method that shows nothing
    // (AndroidSampleApp). So nothing is put away here, and above all no key is pressed: the driver's
    // own way of hiding a keyboard presses Escape and then perhaps Back, and the sample was seen
    // closed right after. A keyboard that came up all the same would cover the page, and the first
    // image button in the tree was once Gboard's, so the test stops here and says so rather than
    // going on beneath it.
    public override void DismissKeyboard()
    {
        if (InputMethodIsInTree())
        {
            throw new InvalidOperationException(
                "An on-screen keyboard came up although the session asks for none, and it covers the page.");
        }
    }

    // An input method's package names itself one: Gboard's is com.google.android.inputmethod.latin.
    private bool InputMethodIsInTree() => FindNow(By.XPath("//*[contains(@package, 'inputmethod')]")) is not null;
}

/// <summary>
/// What iOS and Mac Catalyst have in common: both are UIKit, and both drivers read it through
/// XCTest.
/// </summary>
internal abstract class AppleUi(AppiumDriver driver) : SampleUi(driver)
{
    // UIKit gives the flyout's toggle the same constant name as WinUI does, with "Menu" as its
    // label in the display language.
    public override By MenuToggle { get; } = new ByAccessibilityId("OK");

    // An AutomationId becomes the accessibility identifier.
    public override By ByAutomationId(string automationId) => new ByAccessibilityId(automationId);

    // What a view displays is its label. A text field holds what was typed as its value, but it
    // may carry it as its label as well, so it is left out as on Android. So is the on-screen
    // keyboard, whose keys are labelled with the digits a badge shows.
    public override By ByText(string text) =>
        By.XPath(
            $"//*[@label='{text}' and not(self::XCUIElementTypeTextField) " +
            "and not(ancestor-or-self::XCUIElementTypeKeyboard)]");

    public override By ByButtonText(string text) => By.XPath($"//XCUIElementTypeButton[@label='{text}']");

    // XCTest lists the labels inside a button too, as texts that VoiceOver goes past: it takes the button
    // as a whole. An accessory it would stop on is listed as the button it is.
    public override By ByTextReadOut(string text) => ByButtonText(text);
}

internal sealed class IosUi(AppiumDriver driver) : AppleUi(driver)
{
    // XPath rather than By.ClassName, which Selenium 4 turns into a CSS selector the driver refuses.
    private static readonly By Keyboard = By.XPath("//XCUIElementTypeKeyboard");

    // The toolbar .NET MAUI puts above a keyboard is a sibling of the keyboard, not inside it, so
    // it is told apart from any other toolbar by sitting just above one.
    private static readonly By KeyboardDone = By.XPath(
        "//XCUIElementTypeToolbar[following::XCUIElementTypeKeyboard]/XCUIElementTypeButton");

    // Built in Release, the sample shows the done button but leaves it out of the tree, toolbar and
    // all still there (.NET MAUI 10, iOS 27.2 simulator); a Debug build lists it. The page has a
    // toolbar the size of the window as well, which this finds too.
    private static readonly By KeyboardToolbars = By.XPath(
        "//XCUIElementTypeToolbar[following::XCUIElementTypeKeyboard]");

    // How far in from the toolbar's trailing edge the middle of the done button is drawn: 362 of
    // 402 points on an iPhone 17, where a Debug build reports the button.
    private const int DoneInset = 40;

    // The keyboard covers the lower half of the page, and anything under it cannot be tapped.
    // The driver's own way of hiding it looks for a key to press, and a numeric keyboard has none:
    // it answers "Did not know how to dismiss the keyboard". .NET MAUI puts a toolbar with a done
    // button above that keyboard, and pressing it is what a person would do.
    //
    // A keyboard still up afterwards fails the test. Going on would tap whatever lies under it and
    // read the keyboard's keys as the page's text, which is how these tests once passed seeing
    // nothing.
    //
    // On iOS 27 one press now and then left the keyboard up with its done button in view, and a
    // keyboard that did go could stay in the tree a moment longer. So the keyboard is given a second
    // to go after each press, and pressed again only if it is still there: pressing while it slides
    // away could land on whatever the toolbar was over.
    public override void DismissKeyboard()
    {
        var timeouts = Driver.Manage().Timeouts();
        timeouts.ImplicitWait = TimeSpan.Zero;

        try
        {
            if (!KeyboardIsUp())
            {
                return;
            }

            var start = DateTime.UtcNow;
            var deadline = start + TimeSpan.FromSeconds(5);

            do
            {
                if (DateTime.UtcNow > deadline)
                {
                    throw new InvalidOperationException("The keyboard could not be put away, and it covers the page.");
                }

                PressDone(mayHide: DateTime.UtcNow - start > TimeSpan.FromSeconds(2));
            }
            while (!GoneWithin(TimeSpan.FromSeconds(1)));
        }
        finally
        {
            timeouts.ImplicitWait = SampleAppFixture.Patience;
        }

        // The keyboard leaves the tree before it has finished sliding away, and a tap sent in that
        // moment was seen to go nowhere: the next button pressed did not count, now and then. Half a
        // second is enough on the maintainer's Mac. On a GitHub-hosted Mac a tap landing about a
        // second after the keyboard left the tree -- the wait plus finding and clicking the button --
        // still went nowhere, so the UI tests workflow lengthens it (Waits.KeyboardSettle).
        Thread.Sleep(Waits.KeyboardSettle);
    }

    // The tree holds what is below the fold with its place on the page, past the bottom of the
    // screen, and a picture of it comes out black. So a target not wholly inside the scroll view is
    // dragged up until it sits in the upper two thirds, as Windows does, or until it moves no
    // further. A target already inside is left where it is. Whether a keyboard brought up after
    // this leaves the target in view has not been tried.
    public override AppiumElement BringIntoView(By target, By scroller)
    {
        var element = Find(target);
        var view = Find(scroller);

        if (element.Location.Y >= view.Location.Y
            && element.Location.Y + element.Size.Height <= view.Location.Y + view.Size.Height)
        {
            return element;
        }

        for (var drag = 0; drag < 10; drag++)
        {
            if (element.Location.Y + element.Size.Height <= view.Location.Y + (view.Size.Height * 2 / 3))
            {
                break;
            }

            var before = element.Location.Y;
            DragUp(view);
            element = Find(target);

            if (element.Location.Y == before)
            {
                break;
            }
        }

        return element;
    }

    public override void ScrollToTop(By scroller) => DragBackToTop(scroller);

    private bool KeyboardIsUp() => Driver.FindElements(Keyboard).Count > 0;

    private bool GoneWithin(TimeSpan time)
    {
        var until = DateTime.UtcNow + time;

        while (KeyboardIsUp())
        {
            if (DateTime.UtcNow > until)
            {
                return false;
            }

            Thread.Sleep(100);
        }

        return true;
    }

    // A keyboard that has just come up may not have its toolbar in the tree yet, and the driver's
    // own way of hiding it, the last resort, cannot hide a numeric one and took long enough failing
    // to use up the five seconds. So for the first two seconds a keyboard without a toolbar is
    // waited on rather than hidden.
    private void PressDone(bool mayHide)
    {
        try
        {
            if (Driver.FindElements(KeyboardDone).FirstOrDefault() is { } done)
            {
                done.Click();
                return;
            }

            // A toolbar not yet in place is left alone: it is asked about again after the next second.
            var toolbar = KeyboardToolbar();
            if (toolbar is { InPlace: true, Bounds: var bounds })
            {
                TapAt(bounds.Right - DoneInset, bounds.Top + (bounds.Height / 2));
            }
            else if (toolbar is null && mayHide)
            {
                (Driver as IOSDriver)?.HideKeyboard();
            }
        }
        catch (WebDriverException)
        {
            // The keyboard is asked about again, and the attempt repeated, until time runs out.
        }
    }

    // The keyboard's toolbar is the one shorter than the keyboard: on an iPhone 17, 44 points tall
    // above a keyboard of 227 or more. The window's own toolbar is not, and tapping where its done
    // button would be puts the tap in the middle of the page.
    //
    // It is in place once the whole keyboard is on the screen and the toolbar ends above it: 17
    // points above a numeric keyboard, 45 above a text one, past its suggestions. While the keyboard
    // slides in, it is already in the tree below the screen's edge, its toolbar reported near the
    // bottom (830 of 874 points), and a tap there lands on whatever lies under it; so the toolbar is
    // pressed only in place, and otherwise asked about again.
    private (Rectangle Bounds, bool InPlace)? KeyboardToolbar()
    {
        if (Driver.FindElements(Keyboard).FirstOrDefault() is not { } keyboard)
        {
            return null;
        }

        var keyboardBounds = new Rectangle(keyboard.Location, keyboard.Size);
        var onScreen = keyboardBounds.Bottom <= Driver.Manage().Window.Size.Height;

        foreach (var toolbar in Driver.FindElements(KeyboardToolbars))
        {
            var bounds = new Rectangle(toolbar.Location, toolbar.Size);
            if (bounds.Height < keyboardBounds.Height)
            {
                return (bounds, onScreen && bounds.Bottom <= keyboardBounds.Top);
            }
        }

        return null;
    }
}

internal sealed class MacCatalystUi(AppiumDriver driver) : AppleUi(driver)
{
    /// <summary>
    /// The Tab key, by the name the driver has for it.
    /// </summary>
    public const string Tab = "XCUIKeyboardKeyTab";

    /// <summary>
    /// The space bar, by the name the driver has for it.
    /// </summary>
    public const string Space = "XCUIKeyboardKeySpace";

    // XCTest's own numbers: an application running in front, which is 3 once Finder is in front of it
    // (Mac2 5.3.2, macOS 27.3), and the Shift key.
    private const long InFront = 4;
    private const int Shift = 1 << 1;

    public override string? WhyTheFocusedLineIsHidden =>
        KeyboardNavigationIsOn()
            ? "Turn Keyboard navigation off in System Settings, under Keyboard: the ring it draws round an entry covers the line."
            : null;

    // An alert is an AppKit sheet, not a UIKit view, and AppKit says it differently: the title and
    // the message are the value of a static text, and a button's text is its title. The page's own
    // text is still a label.
    public override By ByText(string text) =>
        By.XPath(
            $"//*[(@label='{text}' or (self::XCUIElementTypeStaticText and @value='{text}')) " +
            "and not(self::XCUIElementTypeTextField)]");

    public override By ByAlertButton(string text) =>
        By.XPath($"//XCUIElementTypeSheet//XCUIElementTypeButton[@title='{text}']");

    // The toggle sits in the window's toolbar, which AppKit draws rather than UIKit. Clicking it as
    // an element aborts the driver's agent inside XCTest, while it looks for the display the
    // element is on (macOS 27.2, Xcode 27.2). A click at the same point on the screen gets there.
    public override void OpenMenu()
    {
        var toggle = Find(MenuToggle);

        Click(toggle.Location.X + (toggle.Size.Width / 2), toggle.Location.Y + (toggle.Size.Height / 2));
    }

    // The click is the real mouse's, and lands on whatever is there: a place outside the sample's window
    // is some other application's.
    public override void TapAt(int x, int y)
    {
        var window = Find(By.XPath("//XCUIElementTypeWindow"));
        Assert.True(
            new Rectangle(window.Location, window.Size).Contains(x, y),
            $"({x}, {y}) is outside the sample's window, which is {window.Size} at {window.Location}.");

        Click(x, y);
    }

    /// <summary>
    /// Whether this Mac has Keyboard navigation on. With it off, UIKit is sent the Tab key and moves
    /// nothing; with it on, a ring is drawn round whatever has the focus, an entry too.
    /// </summary>
    public static bool KeyboardNavigationIsOn()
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

    /// <summary>
    /// Presses a key, which goes to whatever has the keyboard in the sample.
    /// </summary>
    /// <remarks>
    /// The key is the real keyboard's. So nothing is pressed while another application is in front: it
    /// could be the maintainer's, with a question in it that the key would answer.
    /// </remarks>
    public void PressKey(string key, bool shift = false)
    {
        var state = Driver.ExecuteScript(
            "macos: queryAppState",
            new Dictionary<string, object> { ["bundleId"] = "com.companyname.sumirecraft.maui.sample" });
        Assert.True(Convert.ToInt64(state, CultureInfo.InvariantCulture) == InFront, "The sample is not in front.");

        var press = new Dictionary<string, object> { ["key"] = key, ["modifierFlags"] = shift ? Shift : 0 };
        Driver.ExecuteScript("macos: keys", new Dictionary<string, object> { ["keys"] = new[] { press } });
    }

    private void Click(int x, int y) =>
        Driver.ExecuteScript("macos: click", new Dictionary<string, object> { ["x"] = x, ["y"] = y });
}
