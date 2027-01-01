---
name: ui-tests
description: Running, writing or debugging the Appium UI tests in tests/SumireCraft.Maui.UITests, and adding or changing a page of the sample application they drive. Covers the commands, how the sample and the tests are laid out, and what the Windows, Android, iOS (XCUITest) and Mac Catalyst (Mac2) drivers do that they do not document.
---

# UI tests and the sample application

What a unit test cannot see is a real platform: gestures arriving, a layout measured on a screen, a
dialog coming up. UI tests drive the sample application through Appium for those.

## Running them

```powershell
# Appium, from tools/appium; leave it running in another terminal, or run it in the background.
$env:APPIUM_HOME = "$PWD\tools\appium"; node tools/appium/node_modules/appium/index.js --address 127.0.0.1

dotnet build samples/SumireCraft.Maui.Sample -f net10.0-windows10.0.19041.0
dotnet build samples/SumireCraft.Maui.Sample -f net10.0-android    # with an emulator running

dotnet test --project tests/SumireCraft.Maui.UITests/SumireCraft.Maui.UITests.csproj
dotnet test --project tests/SumireCraft.Maui.UITests/SumireCraft.Maui.UITests.csproj -- --filter-class "*.Android*"
```

Start Appium with `--address 127.0.0.1`, on the Mac too. `.appiumrc.json` at the root of the
repository says the same, for when the flag is forgotten: Appium looks for its configuration from
the folder it starts in upwards, so it takes effect when Appium is started from the repository,
as above (Appium 4.0.2, on Windows and on the Mac). Without either, Appium listens on every network
the machine is on (`0.0.0.0`, seen on Windows with Appium 3.7.0), and whoever reaches the port can
drive the emulator, the simulator or, through the WinCore and Mac2 drivers, the desktop. The tests
connect to `127.0.0.1` already. The flag covers Appium's own port, 4723, and nothing a driver opens
for itself. Mac2's agent listens on `127.0.0.1:10100` by itself. WebDriverAgent, on an iOS
simulator, listens on `*:8100`, every network the Mac is on, whatever Appium's address, unless
the session says otherwise (XCUITest 13.8.4, iOS 27.0 simulator), and whoever reaches it drives
the simulator. So `IosSampleApp` sets `wdaBindingIP` to `127.0.0.1`, which the driver hands to
the agent as `USE_IP`: the agent then listens on `127.0.0.1:8100`, and its screen stream on
`127.0.0.1:9100` (seen again with XCUITest 13.10.1 on an iOS 27.2 simulator; what an agent told no
address does was not measured again). The driver reuses an agent already running, whatever
address it listens on, and leaves it running when the session ends, so `IosSampleApp` sets
`useNewWDA` as well: an agent left on `*:8100` by an earlier session was stopped as the run began,
and nothing was listening on either port after it. A session started some other way -- by hand,
from another tool -- sets both, or the ports stay open for as long as its agent lives. During a
run, `Get-NetTCPConnection -State Listen` on Windows or `lsof -nP -iTCP -sTCP:LISTEN` on a Mac
shows them. WinCore opens none: Appium starts its `WincoreServer.exe` and talks to it over
standard input and output (WinCore 6.2.2).

On Windows the address is the only guard there is. WinCore runs any PowerShell a session sends it
-- `windows: powerShell`, and the `prerun` and `postrun` capabilities -- with no
`--allow-insecure` needed, as the driver before it required (WinCore 6.2.2). So whoever reaches
the port runs commands as the maintainer. A test calls no driver extension beyond `windows: scroll`,
`macos: click`, `macos: keys` and `macos: queryAppState` without the maintainer's word, and never
sets `prerun` or `postrun`. `macos: keys` types on the real keyboard, into whatever is in front, so
a test sends one through `MacCatalystUi.PressKey` alone, which asks `macos: queryAppState` first
whether that is the sample.

On a Mac, for iOS (on a simulator that is already running) and Mac Catalyst:

```sh
# Appium, from tools/appium; leave it running in another terminal, or run it in the background.
APPIUM_HOME="$PWD/tools/appium" node tools/appium/node_modules/appium/index.js --address 127.0.0.1
xcrun simctl shutdown all                       # the tests drive the first iPhone running, so leave one
xcrun simctl boot <udid>                        # an iPhone on an iOS no newer than Xcode's SDK (below)

dotnet build samples/SumireCraft.Maui.Sample -f net10.0-ios -p:RuntimeIdentifier=iossimulator-arm64
dotnet build samples/SumireCraft.Maui.Sample -f net10.0-maccatalyst

dotnet test --project tests/SumireCraft.Maui.UITests/SumireCraft.Maui.UITests.csproj -- --filter-class "*.Ios*" --filter-class "*.MacCatalyst*"
```

The simulator's iOS must be one the installed Xcode's SDK reaches. The XCUITest driver builds
WebDriverAgent with the simulator's version as its deployment target, and an Xcode older than the
simulator refuses it: every session fails with "xcodebuild failed with code 65", and the agent's
result bundle under `~/Library/Developer/Xcode/DerivedData/WebDriverAgent-*/Logs/Test/` says the
deployment target is out of range (Xcode 27.1 with an iOS 27.2 simulator). New simulator runtimes
arrive ahead of the Xcode .NET for iOS accepts, so the tests run on an older one rather than on a
newer Xcode: `xcrun simctl list devices available` lists each iPhone under its runtime, and
`xcodebuild -showsdks` the SDK. Boot it by its udid, since the same name sits under every runtime.

When the installed .NET for iOS asks for a different Xcode than the one installed, the build stops
before compiling anything. Stop there and ask the maintainer to install the Xcode it names: what is
tested should be a combination Microsoft supports. `-p:ValidateXcodeVersion=false` gets past the
check, but it switches a check off, so it is the maintainer's call alone, and a report of what ran
says it was used.

After the Xcode, the .NET SDK or the workload set changes, delete the Debug output for
`net10.0-ios` and `net10.0-maccatalyst` -- `bin/Debug/<tfm>` and `obj/Debug/<tfm>` in the sample,
Controls and Core -- and uninstall the sample from the simulator
(`xcrun simctl uninstall booted com.companyname.sumirecraft.maui.sample`) before building it
again. On iOS, an incremental build on top of the old output built at 0 warnings, and the sample
then stopped at launch, every session failing with "Cannot launch com.companyname.sumirecraft.maui.sample";
`xcrun simctl launch --console-pty booted com.companyname.sumirecraft.maui.sample` showed an
`ArgumentNullException` from `ObjCRuntime.Class.ResolveTokenReference` under
`UIWindow.set_RootViewController` (SDK, workload set and Xcode moved together, from 10.0.403 and
27.1 to 10.0.404 and 27.2). Built afresh, it started. Mac Catalyst was not run on the old output;
its output is deleted too because doing so costs a rebuild and nothing more. When the sample stops
at launch on the iOS simulator, run that `xcrun simctl launch --console-pty` line before anything
else: it prints the managed exception that Appium's "Cannot launch" leaves out.

.NET for Mac Catalyst 27.0 refuses to build an application whose `SupportedOSPlatformVersion` is
below 17.0. The libraries keep 15.0 (`Directory.Build.props`), which they still build at, because
what the packages promise is the maintainer's decision and not the SDK's; the sample asks for 17.0
(`samples/Directory.Build.props`). When an SDK raises what it accepts from an application again,
raise the sample's and leave the libraries' alone.

Without a server on port 4723, or without a built sample for that platform, the tests report
themselves as skipped rather than failing. A test that fails attaches a screenshot of the sample as
it was, under `TestResults/`.

## On GitHub-hosted runners

`.github/workflows/ui-tests.yml` runs all four platforms, one job each, on GitHub's runners: iOS on
a simulator and Mac Catalyst on the runner itself, both on `xcode-27` with Xcode 27.2 selected by
name (the image's default is older); Windows on `windows-latest`, its screen raised to 1920x1080;
Android on an emulator on `ubuntu-latest`, through KVM. CI, which runs the unit tests by name, does
not run them. The workflow runs by hand at any time (`gh workflow run ui-tests.yml --ref <branch>`;
asking the maintainer first how often and when), and on a pull request into `main` or a release
branch that touches what the tests drive or are built from, except while it is a draft: marking it
ready runs them. A newer push cancels the run before it. It is not a required check. A run takes
about half an hour, of which the wait for a macOS runner can be ten minutes.

A click there takes far longer than on the maintainer's machines -- over six seconds, at worst, on a
macOS runner -- so the workflow lengthens three waits through environment variables, in
milliseconds, which `Waits` reads: `SUMIRE_UITESTS_TAP_INTERVAL_MS` (the interval the tap tests dial
up), `SUMIRE_UITESTS_PAGE_SETTLE_MS` (before `ObserveHandlerTests` presses Back on a page just
shown) and `SUMIRE_UITESTS_KEYBOARD_SETTLE_MS` (after iOS's keyboard leaves the tree). Unset, they
are what the maintainer's machines need, so that what holds on a runner is not paid for on every run
here. A value that is not a whole number above zero fails every test that waits on it, naming the
variable. Run by hand with the `default-waits` input on, the workflow leaves them unset, to see
whether a runner -- a new image, a faster label -- still needs them longer.

Each job uploads `artifacts/logs/` (Appium's log, the build's binlog, on Android the emulator's log
and a picture of the screen as the tests start) and `TestResults/` (the report and the screenshots
of failed tests), kept a week. The iOS simulator is booted with `simctl` and shown in Device Hub,
which from Xcode 27 takes Simulator.app's place (`com.apple.dt.Devices`, in the Xcode's
`Contents/Applications`; Xcode 27.2 on the runner ships no Simulator.app at all). The driver
restarts a device when no process runs from that one app's path. The boot
is waited on two minutes at a time, three times in all: `simctl bootstatus` once said nothing for
ten minutes with the window gone. On Android, error dialogs are switched off as soon as the
emulator has booted, while the sample is still building: the launcher once stopped answering during
the build, and its "isn't responding" dialog covered every test. On a macOS runner Mac Catalyst
needs `automationmodetool` alone, not the Accessibility permission (macos-15, and xcode-27 on
macOS 27.0.1). The runner's screen is one pixel to the point, so a test that reads pixels counts
how much of a line's colour a column holds (`Ink.OfLine`) rather than how many rows it
takes.

When dozens of tests fail at once because nothing can be found, look at the first one's screenshot
before anything else: the home screen, or the desktop, means the sample stopped, and every test
after it fails for that alone. Why it stopped is kept when a job fails. On iOS, search
`artifacts/logs/sample.log` for "Unhandled managed exception", which comes with the file and the
line. macOS's own report, with the native stack, is under `artifacts/logs/crashes/`, and on Mac
Catalyst it is all there is: the system's log shows .NET's message as `<private>`. An exception
thrown in an `async void` event handler stopped the sample on iOS but not on Mac Catalyst (.NET
MAUI 10.0.20, Xcode 27.2). On Android, read `logcat-crash.txt`.

The tests drive whichever build is **newest**, looking in `bin/Debug` and `bin/Consumer` and
ignoring `bin/Release`. So building one configuration and then testing is enough, but building two
and then testing drives the second. `SUMIRE_SAMPLE_WINDOWS`, `SUMIRE_SAMPLE_ANDROID`,
`SUMIRE_SAMPLE_IOS` and `SUMIRE_SAMPLE_MACCATALYST` name a file (or, for the last two, an `.app`
bundle) outright when that guess is not wanted. Testing against the packages rather than the
projects is the `consumer-build` skill.

**The Windows tests move the maintainer's real mouse cursor** with every click and scroll, and the
sample's window, maximized, covers the screen while they run. Say so before running them. A test
that fails once and passes again may have collided with the maintainer rather than found a bug.

**The Mac Catalyst tests move the maintainer's real mouse cursor too**, and take over the screen
while they run. Say so before running them.

An Appium server started in the background survives stopping the task: stop the `node.exe` whose
command line contains `appium`, and look again before starting another
(`Get-CimInstance Win32_Process -Filter "Name='node.exe'"`, its `CommandLine`), stopping any
Appium one still there, and no other: Claude Code and its hooks run on `node.exe` too. One left
over holds port 4723, so the new server fails with `EADDRINUSE` and the tests talk to the old one,
which can fail every Windows and Android session with connection errors.

On a Mac, the Mac2 driver's agent can outlive its session as well, and holds port 10100 so that
the next session fails at once with "port #10100 is busy" or
`ECONNREFUSED 127.0.0.1:10100`: `pkill -f WebDriverAgentRunner`. A session started straight after
that can fail once or twice with the agent's xcodebuild exiting with code 65; the next one starts.
An agent left over from an earlier run can also accept the next session and never answer it: the
run sits for four minutes per session ("timeout of 240000ms exceeded" in Appium's log) and every
test fails. So stop it, and any sample still open, before each Mac Catalyst run
(`pkill -f WebDriverAgentRunner; pkill -f 'SumireCraft.Maui.Sample.app/'`; macOS 27.2, Mac2
4.5.1; the steps were run with 5.2.1 too, and with 5.3.2 on macOS 27.3). The second matches the
application alone, not a `dotnet build` of the sample's project.

Stop them after every run that includes Mac Catalyst as well -- the iOS and Mac Catalyst run above
is one -- whether it passed, failed or was cut short: while the agent lives, the Mac stays under
automation, and the maintainer may be waiting on VS Code behind it. So such a run takes this form,
with its own filters:

```sh
perl -e 'alarm 900; exec @ARGV' dotnet test --project tests/SumireCraft.Maui.UITests/SumireCraft.Maui.UITests.csproj -- --filter-class "*.MacCatalyst*"; pkill -f 'SumireCraft.Maui.UITests/bin/'; pkill -f WebDriverAgentRunner; pkill -f 'SumireCraft.Maui.Sample.app/'
```

- Run it in the background. Claude Code cuts a command in the foreground off at ten minutes at
  most, shell and all, and the `pkill`s after it never run. `alarm` bounds the run instead; raise
  it when a run needs longer.
- The `pkill`s go tests first. `alarm` ends `dotnet test` alone, and the tests' own executable,
  which Microsoft.Testing.Platform starts as a process of its own, could open another session and
  bring the agent back. Its pattern is the executable's folder, which matches neither the line
  itself nor a build.
- When the line is cut off all the same, or the maintainer interrupts it, run the `pkill`s on
  their own straight away.

Start the emulator before Appium, when `adb devices` lists none. It does not end, so start it in
the background, in a command of its own (stopping a command stops what it started):
`& "$env:ANDROID_HOME\emulator\emulator.exe" -avd <name>`, with a name `-list-avds` gives. It has
booted when `adb shell getprop sys.boot_completed` prints `1`. `adb` is in
`$env:ANDROID_HOME\platform-tools`, which need not be on `PATH`; the commands here mean that one.
When the sample will not install on the emulator, look at the
space left on `/data` (`adb shell df /data`): installs that failed leave their temporary files
there until it fills, and `adb reboot` clears them (355 MB free before, 1.1 GB after, on API 36).
Install again only once the emulator is back at its home screen (`adb wait-for-device` waits for
the connection alone).
Close the sample before building, or its running executable fails the build.

To look at the sample by hand on Windows, build it, then start
`samples/SumireCraft.Maui.Sample/bin/Debug/net10.0-windows10.0.19041.0/win-x64/SumireCraft.Maui.Sample.exe`.
`dotnet build -t:Run` for Windows did not build, and started what an earlier build had left
(SDK 10.0.405). For Android, the `readme-images` skill builds and starts it with `-t:Run`.

## The sample

The sample is a flyout with one page per thing worth showing, under `Pages/`. A widget that needs a
demonstration gets a page of its own rather than another section on a shared one, so that a test
can open exactly the page it is about, and so that a page stays small enough to take in at a
glance.

Tests reach a page through the menu, the same way a person does. `SampleUi` holds the things
said differently per platform, with the reason next to each; the short version is that an entry is
found by the `Title` its `ShellContent` carries, because the `AutomationId` reaches neither
platform's flyout.

Keep a page narrow. Android leaves anything off the right-hand edge out of the tree altogether, so
a row that overflows is a row whose last element no test can find.

## The tests

The tests for a page are written once, in an abstract `<Feature>Tests` (`TapTests`, `BadgeTests`,
`ExceptionTests`) derived from `SamplePageTests`. At the bottom of the same file,
`Windows<Feature>Tests`, `Android<Feature>Tests`, `Ios<Feature>Tests` and
`MacCatalyst<Feature>Tests` derive from it in one line each, which says no
more than which collection, and so which run of the sample, they belong to. A platform is added by
adding a line. Where the platforms differ, the difference goes in `SampleUi` if it is in how the
sample is reached, or in that platform's class if only that platform can run the test -- never in
an `if` inside a test.

The Windows driver applies no implicit wait at all (WinCore 6.2.2): it searches once and answers at
once that something still on its way -- a page sliding in, an alert -- does not exist. So a test
finds an element with `SampleUi.Find`, or `Find` for an `AutomationId`, which searches again until
`SampleAppFixture.Patience` runs out, and never with `Driver.FindElement`. The other drivers wait
for themselves, and there `Find` searches once. A test that asks whether something came up rather
than fail on a search polls `IsShowing`, as `ExceptionTests.WaitFor` does; `FindNow` answers at
once with the element or nothing.

The tests of one platform share one run of the sample, so what a failed test leaves open over the
pages -- a page pushed or shown, an alert -- covers the menu, and every test after it fails on the
menu instead of on what it is about: one tap that went nowhere on iOS once failed twenty-five tests.
After a failure, `SamplePageTests` takes the screenshot and then calls `CloseWhatTheTestLeftOpen`,
which a feature's tests override to close what they open (`ObserveHandlerTests` presses Back on
the pages left, `ExceptionTests` puts the alert away). A feature whose tests open something over
the pages overrides it too. The Mac
Catalyst keyboard tests are the exception to the one run: each ends the sample and starts it again
(`SampleAppFixture.Close`), because what they look for shows only on a page nobody has touched.

## Red first, on Android

A UI test is written test-first like any other (*Working test-first* in `CLAUDE.md`), and its red
is seen on Android, on the maintainer's main PC. The body of a test is shared by every platform, so
an assertion too weak to fail is caught by one red. The Windows, iOS and Mac Catalyst classes are
then written from what Android showed and from how the platforms differ, and CI runs all four.

- **Only an assertion's failure counts as red.** A skeleton that throws `NotImplementedException`
  mostly fails because the sample did, which says nothing about whether the test can tell. Once
  it is implemented, break one line and see the assertion fail.
- **A test that looks differently on another platform is seen red there too**: one that reads
  pixels, one that adds to or changes a platform's part (`AndroidUi`, `IosUi`, `Png` and the
  like), one that leans on code under `Platforms/`, and one whose expectation differs by platform.
  Break the line it is about on a `try/` branch and run the workflow by hand on that branch, with
  the maintainer's word on when, to see that platform's job fail; then throw the branch away.
- **A test that something does not happen also checks that what should start it arrived**: that a
  tap reached the target before it checks that nothing fired. A click that arrives late or not at
  all passes it otherwise, and on a runner a click has taken over six seconds.
- **A test changed is seen red again**, above all one loosened for the runners: the red seen
  before belonged to the test as it was.

## What the drivers do not document, found by trying

- Only `element.Click()` reaches MAUI's gesture recognizers. W3C actions and the old Windows
  driver's `windows: click` did not (WinCore's has not been tried), so a burst of taps is one round
  trip per tap. That is why the tap tests dial the page's interval up to
  `TapTests.SampleInterval` (2000 ms, lengthened on GitHub's runners) rather than leave the default.
- On Android an `AutomationId` lands in `resource-id`, so `SampleUi` finds it with `By.Id`.
  `appWaitActivity` is `*` because MAUI starts from a splash activity, and `enforceAppInstall` is on
  because UiAutomator2 otherwise keeps an APK of the same version code and drives the old build.
- A Debug APK starts only with `-p:EmbedAssembliesIntoApk=true`; without it, Fast Deployment leaves the
  assemblies out and the application exits at once. A Debug build of the whole solution rebuilds the
  APK without it, so build the sample again before running the Android tests.
- When the Android application stops at once in any configuration, read `adb logcat -d -b crash`
  before guessing. For a Release or Consumer build, *When every Android test fails at once* in the
  `consumer-build` skill names one cause.
- On Windows the sample's window opens taller than the screen's working area, its bottom behind
  the taskbar (a 1536x864 screen at 125% leaves 816 pixels). WinCore clicks with the real mouse and
  takes a picture of an element from the screen, so a click there lands on the taskbar and does
  nothing, and a picture fails with "InvalidArgument: Parameter is not valid" or shows the taskbar.
  `WindowsSampleApp` maximizes the window as the session starts, which fits it to the working area.
  `Ui.BringIntoView` also scrolls a target into the upper two thirds of its scroll view on Windows
  (`WindowsUi` overrides it); a test that reads an element's pixels calls it first, as
  `InputBorderTests` does.
- On iOS an element below the fold is in the tree with its place on the page, past the bottom of
  the screen, and a picture of it comes out black (iPhone 17, iOS 27.2). `IosUi.BringIntoView`
  drags the page up with a touch -- W3C actions, not a driver extension, which do reach a scroll
  view -- when the target is not wholly inside the scroll view, and `ScrollToTop` drags it back
  as many times and once more. The finger is held still before it is lifted, so the page does not
  glide on. Mac Catalyst does not scroll: what its tests read stays on the window's first screen.
- On Android an element below the fold is not in the tree at all, and one partly on screen is
  reported cut to the part that shows (API 36). `AndroidUi.BringIntoView` drags the page up the
  same way as iOS, until the target is in the tree and in the upper two thirds of the scroll view.
  The last drag back to the top stretches the page past it, and a switch at the top tapped while it
  sprang back did not turn, so `ScrollToTop` waits half a second after it.
- On Windows a page can be found and read while it is still sliding in, or while the page closed
  over it is still sliding away, and a click on it then reaches nothing. Open a page with
  `Ui.OpenPage`, which waits a second once the menu has picked it, and taps the entry again while
  the toggle stays out of sight (a tap while the menu was still sliding in went nowhere on iOS on a
  runner). Wait before pressing a button on a page just shown or uncovered, as
  `ObserveHandlerTests` does (`Waits.PageSettle`, a second here, two on the runners), and press
  again while the page below has not come to say what it should, as its `Close` does.
- Shapes such as `Ellipse` have no automation peer on Windows and cannot be found. Draw anything a test
  must find with a `Label`.
- Avoid "OK" and "Close" as the text of an alert's buttons: Windows already shows elements with those
  names. (WinUI's `NavigationView` calls its own menu toggle "OK".)
- An alert from `DisplayAlertAsync` does appear in the Windows tree; its title, message and buttons
  are found by their text.
- Search by text on Windows with XPath, as `SampleUi.ByText` does. Selenium 4 turns `By.Name` into a
  CSS selector, which the driver before WinCore refused; whether WinCore takes it has not been tried.
- To lower the implicit wait for a moment, put it back from the constant
  (`SampleAppFixture.Patience`) rather than from a value read: the driver before WinCore could not
  report it.
- `Appium.WebDriver` 9.0.0 has no `AppiumBy`: use `new ByAccessibilityId(...)`. The application goes
  in `AppiumOptions.App`; `AddAdditionalAppiumOption("app", ...)` throws.
- On iOS and Mac Catalyst an `AutomationId` is the accessibility identifier, and what a view shows is
  its `label`. The flyout's toggle is called "OK" there too.
- iOS's on-screen keyboard is in the tree, and its keys are labelled with digits, so a search for a
  badge's "7" finds the key unless the keyboard is left out (`AppleUi.ByText` does).
- iOS: the driver cannot hide a numeric keyboard ("Did not know how to dismiss the keyboard"), and
  a test that goes on regardless finds and taps the page under it, so it can pass while seeing
  nothing. `IosUi.DismissKeyboard` presses the done button .NET MAUI puts on the keyboard's
  toolbar. Look at a screenshot whenever a test types into an entry. On iOS 27 one press now and
  then left the keyboard up with the button in view, and a keyboard that went could stay in the
  tree a moment longer, so the method gives it a second after each press and presses again, for up
  to five seconds. Once it has left the tree, the keyboard is still sliding away, and a tap then
  went nowhere, so the method waits again (`Waits.KeyboardSettle`, half a second here, a second on
  the runners).
- iOS, built in Release: the done button is drawn but left out of the tree, while its toolbar is
  still there (.NET MAUI 10, iOS 27.2 simulator); a Debug build lists it. Every test that typed
  into an entry failed on the keyboard, 28 of them. `IosUi.PressDone` then taps the toolbar where
  the button is drawn, 40 points in from its trailing edge, with W3C actions -- but only once the
  whole keyboard is on the screen and the toolbar above it. While the keyboard slides in, the
  toolbar is reported near the bottom of the screen, and a tap there lands on the page; just after
  the keyboard comes up, the toolbar may not be in the tree at all, and the driver's own way of
  hiding the keyboard, tried then, failed slowly enough to use up the five seconds. A new device,
  iOS or .NET MAUI may draw the button elsewhere: if a Release run fails on the keyboard again,
  compare `Driver.PageSource` from a Debug build and move the inset.
- Android: the session asks for no on-screen keyboard (`hideKeyboard`, in `AndroidSampleApp`): the
  driver switches to an input method that shows nothing, and back when the session ends, and typing
  still reaches the boxes. Putting a keyboard away was what went wrong: the driver's own way presses
  Escape, and Back when the keyboard still seems up a second later, and on a slow emulator the
  sample was gone to the home screen right after, most likely closed by a Back that arrived once
  the keyboard had gone. So `AndroidUi.DismissKeyboard`
  presses nothing, and stops the test if a keyboard is in the tree after all. A session stopped
  without being ended -- Appium killed -- leaves the emulator on that input method; `adb shell ime
  reset` gives the keyboard back.
- Android: a keyboard that is up is in the tree, its buttons beside the sample's, so a search by
  class alone can find one of its buttons: the menu toggle, the toolbar's only image button, once
  found Gboard's and opened Google Lens. `AndroidUi.MenuToggle` looks in the sample's own package.
- iOS is tested on an iPhone simulator only, and `Simulators.FirstBooted` passes over an iPad. On
  an iPad (iOS 27.0) the driver reported the done button well below where it was drawn, and
  pressing it left the keyboard up; in another run the keyboard had become a floating one over the
  page, which stayed on the simulator until `xcrun simctl erase`.
- An iOS runtime may ship for one device alone: iOS 27.1 and one of the iOS 27.2 runtimes take only
  the iPhone Duo. `xcrun simctl list runtimes -j` lists what each runtime supports; an iPhone on the
  general runtime nearest the version wanted is the one to boot.
- iOS and Mac Catalyst report an element whole, past its parent's edge, as Windows does, so the
  badge tests that measure the overhang (`UnclippedBadgeTests`) run there; Android alone cuts an
  element to its parent. Because the frame is reported whole either way, where an element is says
  nothing about whether it was drawn: `ABadge_IsDrawnPastItsCorner` reads the pixels past the
  corner instead. To see it fail, set `IsClippedToBounds="True"` on the `HorizontalStackLayout`
  holding the badged buttons; on the `SmrBadgeView` itself it clipped nothing on
  iOS while that was a `ContentView`, before 2.0.0.
- Mac Catalyst: clicking the flyout's toggle as an element aborts the Mac2 driver's agent inside
  XCTest (`SLSGetDisplaysWithRect`; macOS 27.2, Xcode 27.2), because the toggle is in the toolbar
  AppKit draws. `MacCatalystUi.OpenMenu` clicks the same point with `macos: click`. Other elements
  click normally.
- Mac Catalyst: an alert is an AppKit sheet. Its title and message are a static text's `value`, its
  buttons' text their `title`.
- Mac Catalyst: a page pushed onto another leaves the one underneath in the tree, and a search finds
  its element first, so a test presses a button nobody can see. A page that can be pushed onto
  itself numbers its identifiers by depth (`ObservedPage`). Give them in code, not in XAML: an
  `AutomationId` can be set only once, and a second setting throws.
- Mac Catalyst: the driver does not say what has the keyboard. `amHasKeyboardInputFocus` is false for
  every element and the active element is none, while UIKit moved the focus at each Tab (Mac2 5.3.2,
  macOS 27.3). So `MacCatalystKeyboardTests` looks for the ring UIKit draws. A field's ring runs round
  its accessories too, so a picture of an accessory changes while the field has the keyboard. How
  many Tabs reach the first field of a page just opened varies, and a click of the mouse does not
  move the keyboard.
- Mac Catalyst: to drive one build and then another, in two runs of the tests, stop Appium and the
  agent in between and start Appium again. With the same Appium left running, the next session was
  never answered. Sessions one after another within one run are fine.
- Built with Xcode 27 or later, an iOS or Mac Catalyst application that does not adopt the UIScene
  lifecycle stops at launch with `EXC_BREAKPOINT` in
  `_UIApplicationEvaluateRuntimeIssueForNoSceneLifecycleAdoption`. The sample's `SceneDelegate` and
  the `UIApplicationSceneManifest` in its Info.plist files are what prevent it; an iOS 26 simulator
  does not enforce it, a Mac on macOS 27 does.
- A Debug Mac Catalyst build updates the bundle for this machine's architecture alone and leaves a
  universal one beside it from an earlier build, which is why the tests pick a bundle by when its
  Info.plist was written.
- When stuck, save `driver.GetScreenshot()` and `driver.PageSource` and look at them before guessing,
  and change one thing at a time.

## One-time setup

Appium and all four drivers are pinned in `tools/appium/` -- its `package.json` and
`package-lock.json` -- so that the same versions are on every machine and Dependabot's alerts watch
them. Install them from the lockfile, as it stands, with no scripts run:
`npm ci --ignore-scripts`, in `tools/appium/`, whose `.npmrc` sets `ignore-scripts` too -- the
flag outranks an `npm_config_ignore_scripts` in the environment, which the file alone does not. Appium is then started from there with
`APPIUM_HOME` set to that folder in the same command, as above: without it, Appium falls back to
`~/.appium` and whatever drivers are left there. A global `appium` and `~/.appium` go once the
lockfile works on a machine: the maintainer removes them (`npm uninstall -g appium`, and the
`.appium` folder in the home folder), so that a missing `APPIUM_HOME` fails instead of running
something unwatched.

Turning scripts back on -- `npm ci` without `--ignore-scripts` or without the `.npmrc`,
`npm rebuild` -- or running
`appium driver install`, `update` or `uninstall` with `APPIUM_HOME` set here, which rewrites
`package.json` and the lockfile without `--before`, is the maintainer's word, even when a driver
fails without it. Changing a version is the `keeping-current` skill.

Windows needs nothing more. The WinCore driver drives UI Automation through the
`WincoreServer.exe` its package ships, ready built, and declares no install script of its own
(WinCore 6.2.2). The one `ignore-scripts` skips there is that of `koffi`, which it depends on;
`koffi` loads the ready-built `@koromix/koffi-win32-x64` instead, and the Windows tests pass
without the script. WinAppDriver, which the driver before WinCore needed, is not used any longer;
the maintainer may uninstall it. Developer mode, which WinAppDriver needed, is not needed either:
the Windows tests pass with it switched off (WinCore 6.2.2, the sample built unpackaged).

The Mac needs nothing more, either. The XCUITest driver bundles three packages with install scripts
that `ignore-scripts` skips -- `@appium/coresim`, `@appium/media-proxy` and `appium-ios-tuntap` --
and the iOS and Mac Catalyst tests pass without them (XCUITest 13.8.4, Mac2 5.2.1, macOS 27.2,
Xcode 27.1; again with Appium 4.1.0, XCUITest 13.10.1, Mac2 5.3.2, macOS 27.3 and Xcode 27.2). On
the Mac the WinCore driver fails to load, looking for `user32.dll`, and Appium says so as it
starts; the other three load.

Android needs `JAVA_HOME` and `ANDROID_HOME` set **in the environment the Appium server is started
from** -- the driver shells out to `java` and to the SDK's own tools, and says so plainly when
either is missing. Every Android test then fails as its session starts. A Visual Studio update can
do that by itself: it replaced the JDK it had installed with a newer one, in a folder named after
the new version, and left `JAVA_HOME` on the folder that was gone (21.0.8 to 21.0.13.1). Until the
maintainer has set the variable again, give the new folder to Appium alone, as `$env:JAVA_HOME` in
the command that starts it.

Two things WinCore can do bring programs from outside `tools/appium/` onto the machine, which no
lockfile watches: recording the screen downloads the latest `ffmpeg.exe` from a third party's
GitHub releases, unpinned and unchecked, and a WebView context downloads `chromedriver` or
`msedgedriver`, from a URL the session may choose. The driver refuses one from such a URL when it
does not know its checksum, but the environment Appium starts in can name a URL it trusts without
asking (`WINCORE_CHROMEDRIVER_CDN_URL`, `WINCORE_EDGEDRIVER_CDN_URL`; read in WinCore 6.2.2's
code). The tests use neither. Using one is the maintainer's word, and then with
`ffmpegExecutablePath` or `chromedriverExecutablePath` pointing at a file whose origin has been
checked.

Appium keeps a list of the drivers it found in `tools/appium/node_modules/.cache/appium/`. After a
driver is replaced, as WinCore replaced the old Windows driver, Appium goes on trying to load the
old one from that list and warns that it cannot. `npm ci` starts `node_modules` afresh and the list
with it.

On a Mac, Xcode installed. The first session of the XCUITest and Mac2 drivers builds each one's
agent with Xcode, which takes minutes. `xcode-select -p` should print that Xcode's
`Contents/Developer`: installing Homebrew once switched it to the Command Line Tools (putting it
back is below).

What follows needs `sudo` or changes the whole machine. The maintainer does it by hand; Claude
names the command and does not run it.

- Mac Catalyst needs `automationmodetool enable-automationmode-without-authentication`, and
  nothing more: every Mac Catalyst test passed without the Accessibility permission (macOS 27.3,
  Mac2 5.3.2), as on the runners. On macOS 27.3 it is run without `sudo`, which it refuses there
  ("must not be run as root or via sudo"); the runners, on macOS 27.0.1, still run it with
  `sudo`. It is switched off again by
  `automationmodetool disable-automationmode-without-authentication`, also without `sudo` on
  27.3. On 27.3 both open a dialog asking for an administrator's password, so the maintainer runs
  them at the Mac, and `automationmodetool` alone says which it is ("This device requires user
  authentication to enable Automation Mode" once it is off).
  The setting is the whole Mac's, not one app's: while it is on, any process of the logged-in
  user can start driving other applications' UI without being asked -- Claude Code included,
  wherever it runs, and so its own permission prompts and System Settings too. So it is on for a
  test run alone, and off straight after. The maintainer may run the tests from a terminal of
  their own, such as Terminal.app, or Claude may run them in the background as above; either way,
  while it is on, Claude drives the sample alone: no `osascript` or System Events, no
  `macos: click` outside the sample's window, and no `macos: keys` but through
  `MacCatalystUi.PressKey`. When the run is over, Claude reminds the maintainer
  to switch it off and to check with `automationmodetool` that it is. If a test is ever found to
  need another permission, Claude names it to the maintainer with what it allows and why, and
  nothing broader is given.
- The Mac Catalyst keyboard tests need Keyboard navigation on, in System Settings under Keyboard:
  without it UIKit is sent the Tab key and moves nothing. They are skipped while it is off, which
  `defaults read -g AppleKeyboardUIMode` says with a 0, or with an error where it was never set
  (macOS 27.3). With it on, a ring round the entry that has the focus covers its line (seen on a
  runner, macOS 27.0.1), so `AVisualStateForTheFocus_ThickensTheLine` is skipped instead. One
  setting cannot run them all: the workflow runs the keyboard tests by themselves, last, and turns
  it on for them alone.
- When `xcode-select -p` names anything but the Xcode, put it back:
  `sudo xcode-select -s /Applications/Xcode.app/Contents/Developer`.
- Install the workload as `sudo TMPDIR=/tmp dotnet workload install maui`, from inside the
  repository so that it installs the workload set `global.json` names: without `TMPDIR`, NuGet
  fails with "'NuGet-Migrations' ... lstat("")". It also leaves `~/.local/share/NuGet` owned by
  root, which turns every later restore's vulnerability check into warning NU1900 until
  `sudo chown -R $(whoami) ~/.local/share/NuGet`.
