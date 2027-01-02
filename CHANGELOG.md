# Changelog

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project
adheres to [Semantic Versioning](https://semver.org/).

`SumireCraft.Maui.Controls` is published with every release. `SumireCraft.Maui.Core` and
`SumireCraft.Core` are published only in a release that changes them, and otherwise keep the
version of the last release that did; a release's heading says what it leaves out
(*Controls only*, *without SumireCraft.Maui.Core* or *without SumireCraft.Core*).

A release that raises the minimum version of .NET MAUI says so under *Changed*.

## [2.0.0]

### Added

- `SmrChooserField`: a field that shows a value, or a placeholder while there is none, and is pressed
  to choose another on a screen of the application's own. It has the border of `SmrEntry`, and is a
  button to a screen reader and to the keyboard. It needs `UseSumireCraft()`, which registers what
  draws it.
- `SmrAccessory`: a small picture at the end of an `SmrChooserField`, a character or a glyph of an icon
  font, which is a button of its own when it has a command. `SmrDropDownAccessory` is a triangle that
  says the field opens something, and `SmrClearAccessory` a clear mark, shown while the field has a
  text; what it clears is the application's. `SmrChooserField.LeadingAccessory` is one before the
  text, which is only looked at.

### Changed

- The XAML namespace of `SumireCraft.Maui.Controls` is `https://sumirecraft.startbits.com`, the
  documentation site, with the prefix `smr` as before. It takes the place of
  `https://github.com/startbits/SumireCraft.Maui`, deprecated since 1.2.0, which no longer works.
- `SmrBadgeView` is a layout holding what it marks and the badge itself, rather than a `ContentView`
  with a control template, so what it marks sits one level down rather than three. The XAML an
  application writes for it and the badge's properties stay the same.
- `SmrBadgeView` keeps the badge on the corner of what it marks when that has a `Margin`, rather than
  on the corner of the room the margin takes, and lets a view with a `MaximumWidthRequest` or a
  `MaximumHeightRequest` alone grow up to it, as .NET MAUI does without a badge. With what it marks
  hidden, the badge hangs from the corner of the room there is, as with nothing inside.
- On Android, padding an application gives the native view of `SmrEntry` or of the other four inputs
  is left as it was given, whenever that is, border or none. Padding given in a handler's mapper no
  longer has the border's thickness added at the left and the right, and padding given later is no
  longer taken away.
- What needs no .NET MAUI moved from `SumireCraft.Maui.Core` to `SumireCraft.Core`, so that a
  project without .NET MAUI can use it, and its namespaces lost their `Maui`:
  - `SumireCraft.Badges`: `BadgeCounter`.
  - `SumireCraft.Exceptions`: `IExceptionSink`, `ExceptionSink`, `IExceptionHandler`,
    `ExceptionReport` and `ExceptionOrigin`.
  - `SumireCraft.Gates`: `IBusyGate`, `BusyGate`, `BusyWatchdog` and `BusyTimeoutException`.
  - `SumireCraft.Lifetime`: `WeakReferenceList<T>`.
  - `SumireCraft.Taps`: `ITapTrigger`, `TapMatch`, `TapSequence` and `TapTriggeredEventArgs`.
- `LoggingExceptionHandler` and `SumireCraftExceptions` stay in `SumireCraft.Maui.Core` and are in
  the namespace `SumireCraft.Exceptions` too. The handler's log category changes with it.
- `SumireCraft.Maui.Core` depends on `SumireCraft.Core`: the version it was built with or later, up
  to the next major version of `SumireCraft.Maui.Core`.

*Moving from 1.x* in the README says what an application changes.

### Removed

- `SmrField`, obsolete since 1.2.0. `SmrFieldLayout` takes its place, with the same properties and
  the same styles; *Moving from 1.x* in the README says what to change.
- `SmrTemplatedView`, which nothing in the library is built on any more. It was never marked
  obsolete, so 1.x gave no warning of it; the same section says what a type of your own derived
  from it can derive from instead.

## [1.2.1] - 2026-12-27 (Controls only)

### Fixed

- On Android, an application no longer stops as a page closes that holds an `SmrEntry`,
  `SmrEditor`, `SmrPicker`, `SmrDatePicker` or `SmrTimePicker` given a `BorderThickness` or a
  `CornerRadius`. It stopped with an `InvalidOperationException`, "PlatformView cannot be null
  here", since 1.1.0.

## [1.2.0] - 2026-12-26

### Added

- *Planned for 2.0* in the README, which lists what 2.0.0 will break before it comes.
- `SmrFieldLayout` in `SumireCraft.Maui.Controls`, which does what `SmrField` does, with the same
  properties and the same style classes, as a layout of its own: no control template, and what it
  holds one level down rather than three. Moving to it is a change of element name. Its
  `TitlePlacement` puts the title beside the content rather than above it, in a column as wide as
  `TitleWidth`, which one style can set for every field on a page so that the inputs line up. A
  type derived from it places the title, the content and the error in some other way by overriding
  `CreateLayoutManager`.

### Changed

- Each package's project link on nuget.org leads to the documentation site,
  <https://sumirecraft.startbits.com/>, and its README on nuget.org links the security policy.
- Each package has a new icon: a single violet on a pale green ground.
- `SmrField` does less work as it is built: its title and error are given their style classes
  once rather than twice, and the style for a required mark is looked up only once a mark shows.

### Deprecated

- The XAML namespace `https://github.com/startbits/SumireCraft.Maui`, which 2.0.0 replaces with
  `https://sumirecraft.startbits.com`. It is the only one through every 1.x release, so nothing
  changes until then.
- `SmrField`, which `SmrFieldLayout` takes the place of and 2.0.0 removes. It works as before, but
  writing it now gives the warning `CS0618` in C#, and in XAML compiled by .NET MAUI's source
  generator, which stops the build of an application that treats warnings as errors until it
  moves. XAML compiled by XamlC, or inflated at run time, gives no warning.

### Fixed

- On iOS and Mac Catalyst, a view an application put at a side of an input's text field through a
  handler -- an icon, say -- no longer disappears while a border runs down that side: the border
  keeps it inside, shown as the application asked, as Android and Windows keep the application's
  padding.
- On iOS and Mac Catalyst, an input's clear button (`ClearButtonVisibility`) now shows while a
  border runs down the side the text ends at.

## [1.1.0] - 2026-11-22

### Added

- `SmrField` in `SumireCraft.Maui.Controls`, which puts a title above whatever takes the input and
  its error below. The error's line is kept by default, so that nothing below moves when an error
  comes and goes; `ReserveErrorSpace` turns that off. `ReserveTitleSpace` keeps a line for a missing
  title, so that a field without one lines up with a titled one beside it. The title and the error
  are restyled through the style classes `SmrFieldTitle` and `SmrFieldError`, from App.xaml or a
  page's resources, names which `TitleStyleClass` and `ErrorStyleClass` change. `IsRequired` puts a
  mark after the title, `*` unless `RequiredMark` says otherwise, restyled through a style for
  `Span` under the key `SmrFieldRequiredMark`; `RequiredMarkDescription` gives a screen reader the
  words to read in its place.
- `SmrTemplatedView` in `SumireCraft.Maui.Controls`, a content view that brings a default control
  template which an application's styles replace like any other, including a style for every
  templated view at once. `SmrField` is built on it, and an application's own widgets can be too.
- `SmrDateTimeInput` in `SumireCraft.Maui.Controls`, attached properties that bind a `DatePicker`
  (`Date`) and a `TimePicker` (`Time`) to a `DateTimeInput`, two-way by default. Bound to one input,
  the two take a date and a time, either of which can stay empty -- but for a time on Windows with
  .NET MAUI 10.0.20, whose `TimePicker` turns an empty time into midnight. A picker from another
  library is joined the same way once `DateTarget` or `TimeTarget` names the bindable property it
  holds its date or time in, which a style for its type can do for every page.
- `SmrEntry`, `SmrEditor`, `SmrPicker`, `SmrDatePicker` and `SmrTimePicker` in
  `SumireCraft.Maui.Controls`, .NET MAUI's five inputs with `BorderThickness`, `CornerRadius` and
  `BorderColor` (the text's colour unless set), which draw their box alike on every platform -- a
  line under the text, or a border all round with rounded corners -- in place of the platform's own
  once either of the first two is given. A style for every input of the kind reaches them too.
  `SmrDatePicker` and `SmrTimePicker` take a `DateTimeInput` in a property of their own, the
  attached one under a shorter name, and start empty.
- `ObserveHandler()` in `SumireCraft.Maui.Core`, namespace `SumireCraft.Maui.Lifetime`, an extension
  method that calls back when an element is connected to the platform and when it is disconnected,
  as .NET MAUI does to a page popped from a `Shell` or dismissed as a modal, and to every view on
  it: the moments for a page or a control to take hold of a long-lived service or a resource, and
  to let go of it.
- A new package, `SumireCraft.Core`, which depends on no UI framework and targets plain `net10.0`.
  It holds `DateTimeInput` in the namespace `SumireCraft.DateTimes`: a date and a time that are
  entered separately and can each be empty, read and written through `DateOnly`, `TimeOnly`,
  `DateTime` or `TimeSpan`. `SumireCraft.Maui.Controls` depends on it, and like
  `SumireCraft.Maui.Core` it is released only when it changes.

## [1.0.0] - 2026-11-03

The first release, of both packages.

### Added

- `UseSumireCraft()` in `SumireCraft.Maui.Controls` and `UseSumireCraftCore()` in
  `SumireCraft.Maui.Core`, which register the library with an application.
- `SumireCraftOptions`, which `UseSumireCraftCore()` and `UseSumireCraft()` take to switch the
  safety net on or to set a busy timeout.
- `SmrBadgeView` and `BadgePlacement` in `SumireCraft.Maui.Controls`, which put a small badge over
  one corner of whatever they wrap. `BadgeTemplate` puts any view in the corner instead of the
  label, and a derived type can override `CreateDefaultBadge()` to change the look for everyone who
  uses it.
- `SmrTapBehavior` and `SmrTap` in `SumireCraft.Maui.Controls`, which run a different command
  depending on how many times a view was tapped.
- The XAML namespace `https://github.com/startbits/SumireCraft.Maui`, which reaches every type in
  `SumireCraft.Maui.Controls`, with `smr` as its suggested prefix.
- `BadgeCounter` in `SumireCraft.Maui.Core`, which turns a count into the text and visibility a
  badge binds to: nothing at zero, `99+` above the maximum, both adjustable.
- `TapSequence`, `ITapTrigger`, `TapMatch` and `TapTriggeredEventArgs` in `SumireCraft.Maui.Core`,
  the tap-counting rules on their own, with no dependency on views or gestures.
- `InheritBindingContextFrom()` in `SumireCraft.Maui.Core`, which keeps one bindable object's
  binding context in step with another's. .NET MAUI does not pass a view's binding context to
  anything a behavior holds of its own, so a `{Binding}` written there resolves to nothing without
  it.
- `IExceptionSink`, `ExceptionSink`, `IExceptionHandler`, `ExceptionReport` and `ExceptionOrigin`
  in `SumireCraft.Maui.Core`: one place to report an exception that was caught, handed to every
  registered handler in order. A handler that throws never stops the others or reaches the caller.
- `LoggingExceptionHandler` in `SumireCraft.Maui.Core`, which writes every report to the
  application's logger.
- `SumireCraftExceptions` in `SumireCraft.Maui.Core`, which reports to the same sink from code
  that cannot have it injected.
- A safety net in `SumireCraft.Maui.Core` that reports what nothing caught --
  `AppDomain.UnhandledException`, `TaskScheduler.UnobservedTaskException` and, on Windows, the WinUI
  application's own event -- as `ExceptionOrigin.Unhandled`. It only records; it never marks an
  exception handled. Off unless `InstallSafetyNet` turns it on.
- `IBusyGate` and `BusyGate` in `SumireCraft.Maui.Core`, which track what is doing work so a second
  tap can be ignored while the first is still running. Owners are held weakly, so a forgotten exit
  leaks nothing.
- `BusyWatchdog` and `BusyTimeoutException` in `SumireCraft.Maui.Core`, which clear a gate that has
  stayed busy too long and report that it happened.
- `WeakReferenceList<T>` in `SumireCraft.Maui.Core`, a list that tracks objects without keeping
  them alive.
- Both packages are marked trimmable and compatible with Native AOT, and are built with the trim
  and AOT analyzers on.
- Both packages also target plain `net10.0`, so an application's unit test project can reference
  them.
- `SumireCraft.Maui.Controls` depends on `SumireCraft.Maui.Core` below its own next major version,
  so NuGet warns when an application takes a newer Core than that.

[2.0.0]: https://github.com/startbits/SumireCraft.Maui/compare/v1.2.1...v2.0.0
[1.2.1]: https://github.com/startbits/SumireCraft.Maui/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/startbits/SumireCraft.Maui/compare/v1.1.0...v1.2.0
[1.1.0]: https://github.com/startbits/SumireCraft.Maui/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/startbits/SumireCraft.Maui/releases/tag/v1.0.0
