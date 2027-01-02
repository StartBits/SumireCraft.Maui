# SumireCraft.Maui.Controls

Fills the gaps .NET MAUI leaves to every application -- without taking a decision away from yours.

- **SmrBadgeView** -- a count or a dot over the corner of any view. It stays on the content's own
  corner, mirrors for right-to-left, and never pushes the layout around as the count grows.
- **SmrTapBehavior** -- a different command for one tap, a double tap, or five, read once when the
  tapping stops. For a view that does not answer taps itself, such as a label or an image; not
  for a `Button`.
- **SmrFieldLayout** -- a title above an input or beside it, and its error below. The error's line
  is held so nothing below jumps, and both labels are restyled from App.xaml through two style
  classes.
- **SmrEntry**, **SmrEditor**, **SmrPicker**, **SmrDatePicker** and **SmrTimePicker** -- .NET
  MAUI's inputs with a box you draw, alike on every platform: a line under the text, or a border all
  round with rounded corners, in the text's colour unless given one.
- **SmrChooserField** -- a field that shows a value and is pressed to choose another, on a page or a
  popup of your own. It takes the same border, and is a button to a screen reader and the keyboard.
  **SmrDropDownAccessory**, **SmrClearAccessory** and **SmrAccessory** put a triangle, a clear mark or
  a button of your own at its end, or a picture before its text.
- **SmrDateTimeInput** -- binds a date picker and a time picker to one `DateTimeInput`: a value whose
  date and time are entered separately and can each stay empty. `SmrDatePicker` and `SmrTimePicker`
  take it in a property of their own; a picker from another library is told once in a style which
  of its properties holds the date or the time.

This package brings in [SumireCraft.Maui.Core](https://www.nuget.org/packages/SumireCraft.Maui.Core)
as well, which plugs exception reporting, an opt-in safety net and a busy gate into your
application, and [SumireCraft.Core](https://www.nuget.org/packages/SumireCraft.Core), which holds
`DateTimeInput` and whatever else depends on no UI framework. Each is released only when it changes,
so its version can be lower than this package's.

.NET 10 with .NET MAUI 10.0.20+ · Android 21+ · iOS 15+ · Mac Catalyst 15+ · Windows 10 1809+ · trimming and Native AOT compatible · MIT

.NET 11 has not been tried yet; see
[Supported versions](https://github.com/startbits/SumireCraft.Maui#supported-versions).

## Getting started

```csharp
builder
    .UseMauiApp<App>()
    .UseSumireCraft();
```

```xml
xmlns:smr="https://sumirecraft.startbits.com"

<smr:SmrBadgeView Text="7">
    <Button Text="Inbox" />
</smr:SmrBadgeView>
```

## Documentation

Everything else -- screenshots, every property and its default, and how each widget behaves and
why -- is in the [README on GitHub](https://github.com/startbits/SumireCraft.Maui#readme).

- [Changelog](https://github.com/startbits/SumireCraft.Maui/blob/main/CHANGELOG.md)
- [Issues](https://github.com/startbits/SumireCraft.Maui/issues)
- [Security policy](https://github.com/startbits/SumireCraft.Maui/blob/main/SECURITY.md) -- a
  security problem is reported privately, not in an issue
