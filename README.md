# SumireCraft.Maui

Fills the gaps .NET MAUI leaves to every application -- without taking a decision away from yours.

![A badge counting up from 1 to 99+, then one tap opening the inbox and five taps opening the debug room without opening the inbox on the way](assets/hero.gif)

.NET 10 with .NET MAUI 10.0.20+ · Android 21+ · iOS 15+ · Mac Catalyst 15+ · Windows 10 1809+ · trimming and Native AOT compatible · MIT

Documentation and API reference: [sumirecraft.startbits.com](https://sumirecraft.startbits.com/)

## What it solves

| | | What .NET MAUI leaves to you |
| --- | --- | --- |
| **UI** | [SmrBadgeView](#smrbadgeview) -- a count or a dot over the corner of any view | A badge that stays on the content's own corner, mirrors for right-to-left, and never pushes the layout around as the count grows. |
| | [SmrFieldLayout](#smrfieldlayout) -- a title above an input or beside it, and its error below | Every form repeats a title label, the input and an error label by hand, and their spacing drifts from page to page. This holds the error's line so nothing below jumps, and is restyled from App.xaml. |
| | [SmrDateTimeInput](#smrdatetimeinput) -- a date and a time that can each stay empty | One `DateTime` bound to a `DatePicker` and a `TimePicker` loses a part each time the other writes, and cannot say that only the date was entered. `DateTimeInput` holds the two apart, and each picker takes its own. |
| | [SmrEntry and the other inputs](#smrentry-smreditor-smrpicker-smrdatepicker-and-smrtimepicker) -- an input whose box you draw | An `Entry` is a rounded box on iOS, a box with an accent on Windows and a line on Android. `BorderThickness`, `CornerRadius` and `BorderColor` draw it, and the four other inputs, alike on every platform: a line under the text, or a border all round. |
| | [SmrChooserField](#smrchooserfield) -- a field pressed to choose a value, on a screen of your own | A `Picker` opens the platform's own list. For a page with a search box, or a popup, you are left with a `Button` that does not look like an input, or a label a screen reader and the keyboard pass by. |
| **Input** | [SmrTapBehavior](#smrtapbehavior) -- a different command for one tap, a double tap, or five | A single-tap recognizer fires on the way to a double tap. This reads the whole burst once, is safe in a `Style`, and its bindings resolve. |
| **Reliability** | [Exception reporting](#exceptions) -- one place to send every exception you catch | .NET MAUI catches nothing on an application's behalf. Log it, show it, or forward it to your crash reporter, from one place. |
| | [Safety net](#the-safety-net) (opt-in) -- reports what nothing caught, as far as .NET hears of it | A throw on a background task can take the process down without a trace. |
| | [Busy gate](#busy-gate) -- is anything in flight, anywhere in the app? | `AsyncRelayCommand` guards one command. The gate spans commands, pages and layers. |
| | [ObserveHandler](#observehandler) -- when a page or a view comes in, and when it goes | A page that subscribes to a long-lived service is held by it after it closes. Which of .NET MAUI's events means "closed" -- two handler events, a null to check, an order to get right -- is easy to get wrong. |

### What gets in, and what stays out

Everything here fills a gap that .NET MAUI leaves to every application, and leaves the decisions to
yours. Nothing changes what your application does unless you ask: adding a widget never switches on
anything app-wide. Some things stay out on purpose -- an alert that shows exceptions to the user, a
weaver that writes `try`/`catch` for you -- because no two applications agree on them.

## Packages

| Package | Version | Description |
| --- | --- | --- |
| [`SumireCraft.Maui.Controls`](https://www.nuget.org/packages/SumireCraft.Maui.Controls) | [![SumireCraft.Maui.Controls on NuGet](https://img.shields.io/nuget/v/SumireCraft.Maui.Controls)](https://www.nuget.org/packages/SumireCraft.Maui.Controls) | The widgets. This is the package you normally want. |
| [`SumireCraft.Maui.Core`](https://www.nuget.org/packages/SumireCraft.Maui.Core) | [![SumireCraft.Maui.Core on NuGet](https://img.shields.io/nuget/v/SumireCraft.Maui.Core)](https://www.nuget.org/packages/SumireCraft.Maui.Core) | What plugs the pieces below into a .NET MAUI application: `UseSumireCraftCore()`, the safety net and lifetime helpers. Useful on its own, without any of the widgets. |
| [`SumireCraft.Core`](https://www.nuget.org/packages/SumireCraft.Core) | [![SumireCraft.Core on NuGet](https://img.shields.io/nuget/v/SumireCraft.Core)](https://www.nuget.org/packages/SumireCraft.Core) | Exception reporting, the busy gate, badge and tap counting and `DateTimeInput`: what depends on no UI framework. Plain `net10.0`, for a view model's or a server's project as well. The other two bring it in. |

`SumireCraft.Maui.Core` is for .NET MAUI applications, and depends on .NET MAUI itself
(`Microsoft.Maui.Controls`), since it plugs into `MauiAppBuilder`. A library that is not a .NET MAUI
project -- a networking layer shared with an ASP.NET Core server, say -- references
`SumireCraft.Core` instead, and enters the same busy gate and reports to the same exception sink
without taking .NET MAUI along. Nothing in `SumireCraft.Core` registers itself: in a .NET MAUI
application `UseSumireCraft()` does that, and anywhere else you register what you use, such as
`services.AddSingleton<IBusyGate, BusyGate>()`.

## Install

```
dotnet add package SumireCraft.Maui.Controls
```

If you only want the common building blocks:

```
dotnet add package SumireCraft.Maui.Core
```

And in a project without .NET MAUI:

```
dotnet add package SumireCraft.Core
```

The first two also target plain `net10.0`, so an application's unit test project can reference them.
`SumireCraft.Core` targets plain `net10.0` and nothing else.

## Usage

Initialize in `MauiProgram.cs`.

```csharp
using SumireCraft.Maui.Controls;

public static MauiApp CreateMauiApp()
{
    var builder = MauiApp.CreateBuilder();
    builder
        .UseMauiApp<App>()
        .UseSumireCraft();

    return builder.Build();
}
```

`UseSumireCraft()` calls `UseSumireCraftCore()` internally, so there is no need to call both. It also
registers what draws an [SmrChooserField](#smrchooserfield), which .NET MAUI cannot show without it.
If you reference only `SumireCraft.Maui.Core`, use `UseSumireCraftCore()`.

```csharp
using SumireCraft.Maui;

builder.UseSumireCraftCore();
```

**Only the first call on a builder counts.** Calling both, or one of them twice, registers nothing
twice. A later call that passes options throws an `InvalidOperationException`, since they could
only be dropped, so pass every option to the first call -- and watch for one made earlier by an
extension method of your own or another library's.

| Package | Namespace |
| --- | --- |
| `SumireCraft.Maui.Core` | `SumireCraft.Maui`, and `SumireCraft.Maui.Lifetime` for `ObserveHandler`. `LoggingExceptionHandler` and `SumireCraftExceptions` are in `SumireCraft.Exceptions`, with the rest of exception reporting |
| `SumireCraft.Maui.Controls` | `SumireCraft.Maui.Controls`, all of it, so one `xmlns` reaches every widget |
| `SumireCraft.Core` | One per feature: `SumireCraft.Badges`, `.DateTimes`, `.Exceptions`, `.Gates`, `.Lifetime`, `.Taps` |

In the two Core packages, a namespace with `Maui` in it holds what needs .NET MAUI and one
without it what does not, whichever of the two a type comes in.

In XAML, that one `xmlns` is a URI:

```xml
xmlns:smr="https://sumirecraft.startbits.com"
```

The URI only names the library; nothing is downloaded from it. Write it as it stands, with no slash
at the end. 1.x had another one ([Moving from 1.x](#moving-from-1x)). The `clr-namespace` form,
`clr-namespace:SumireCraft.Maui.Controls;assembly=SumireCraft.Maui.Controls`, works as well.

## Widgets

### SmrBadgeView

Puts a small badge over one corner of whatever it wraps.

![Buttons badged with 3, 99+ and a dot, and the same row right to left](assets/badges.png)

```xml
xmlns:smr="https://sumirecraft.startbits.com"

<smr:SmrBadgeView Text="7">
    <Button Text="Inbox" />
</smr:SmrBadgeView>
```

What goes inside is the thing being badged. A badge can be shown with nothing inside as well, but it
then has no room of its own: it hangs from the corner of an empty space, wherever the layout puts
that, and is drawn over whatever lies around it. Placing a badge shown on its own is up to you,
with `Offset` or the layout around it. A badge with nothing to say is not drawn, so binding `Text`
to something that comes back empty removes the badge and leaves the layout where it was.
What the badge says arrives already decided: whether ninety-nine hundred should read `99+`, or a
zero should show nothing, belongs to whoever works the number out.

`BadgeCounter`, in `SumireCraft.Core`, is that decision ready made. Give it a count and it
offers `Text` and `IsVisible` to bind to: nothing at zero, the number itself up to 99, and `99+`
beyond. Both rules can be changed when it is made.

```csharp
using SumireCraft.Badges;

public BadgeCounter Badge { get; } = new(maxCount: 9);   // 10 reads "9+"
// new BadgeCounter(showZero: true) keeps a zero on show

Badge.Count = unread.Count;   // Text and IsVisible follow
```

`Count` is the one thing to set. A negative count is taken as zero. The change is announced on the
thread that set it, so set it on the main thread. The number is written in the digits 0 to 9,
whatever the application's culture; an application that wants other digits works the text out
itself and binds `Text` to that.

```xml
<smr:SmrBadgeView Text="{Binding Badge.Text}">
    <Button Text="Inbox" />
</smr:SmrBadgeView>
```

Bind `Text` alone. A hidden counter's text is empty, and that is already enough to take the badge
away; `IsVisible` on `SmrBadgeView` would hide the button along with it.

Everything about how the badge looks can be said outright, and all of it has a default that suits
a notification count.

```xml
<smr:SmrBadgeView Text="NEW"
              Placement="TopEnd" Offset="8,-8"
              Fill="MidnightBlue" Stroke="White" StrokeThickness="2"
              CornerRadius="12,15,18,20">
    <smr:SmrBadgeView.BadgeShadow>
        <Shadow Brush="Black" Opacity="0.5" Offset="4,4" Radius="8" />
    </smr:SmrBadgeView.BadgeShadow>
    <Button Text="Drafts" />
</smr:SmrBadgeView>
```

| Property | Default | |
| --- | --- | --- |
| `Text` | empty | What the badge says. The built-in badge is not drawn while it is empty. |
| `IsBadgeVisible` | `true` | Shows or hides the badge alone, not what it wraps. |
| `Placement` | `TopEnd` | The corner. |
| `Offset` | `0,0` | How far to move the badge on from that corner. |
| `Fill` | `#D32F2F`, a red | What the badge is filled with. |
| `Stroke` | none | Its outline. |
| `StrokeThickness` | `0` | How thick the outline is. |
| `CornerRadius` | `12` | Enough to make a short badge a pill. |
| `TextColor` | `White` | |
| `FontSize` | `12` | |
| `FontAttributes` | `Bold` | A badge is small and read at a glance. |
| `FontFamily` | the platform's | |
| `TextFlowDirection` | `LeftToRight` | Which way the text runs: left to right, even on a right-to-left page. |
| `BadgePadding` | `6,2` | Between the text and the edge of the badge. |
| `BadgeShadow` | none | The shadow the badge casts. |
| `BadgeTemplate` | none | Draws the badge from a template instead of the label. |

`Placement` is the corner: `TopEnd` (the default), `TopStart`, `BottomEnd` or `BottomStart`. Start
and end rather than left and right, so a layout mirrored for a right-to-left language puts the
badge where the reader expects it. By default a quarter of the badge hangs out past each edge of
that corner, where Material 3 puts a badge with text. `Offset` moves it on from there without
making the whole thing any bigger. It turns with the corner: a positive X points towards the end,
so `8,-8` hangs a top-end badge further out to the right in a left-to-right page and further out
to the left in a right-to-left one.

The corner turns with the page and the text does not. Laid out right to left, `99+` would read
`+99`, because a plus sign at the end of a right-to-left paragraph moves to its other end; so the
badge's text runs left to right whichever way the page does. A word in a right-to-left script still
reads as it should in a left-to-right badge; only the punctuation at its ends could move.
`TextFlowDirection="MatchParent"` lets the text follow the page instead.

The badged thing is the size of what it wraps, however far the badge hangs out. So whatever clips
the content -- the edge of a scroll view, a cell in a collection view -- clips the badge with it,
and a view laid out after it in the same layout is drawn over the part of the badge that reaches
it. Leave space between them, or give the `SmrBadgeView` a higher `ZIndex` than its neighbour.

The properties `SmrBadgeView` inherits keep their usual meaning. `HorizontalOptions` places the
whole badged thing in its own parent, and `Shadow` is the shadow the whole badged thing casts; the
badge has `Placement` and `BadgeShadow` of its own. `Fill` rather than `Background`, and
`BadgePadding` rather than `Padding`, for the same reason.

A badge need not be a label. `BadgeTemplate` puts anything in the corner instead -- a dot, an
image -- and `SmrBadgeView` still places it, offsets it and casts its shadow.

```xml
<smr:SmrBadgeView IsBadgeVisible="{Binding Badge.IsVisible}">
    <smr:SmrBadgeView.BadgeTemplate>
        <DataTemplate>
            <Ellipse Fill="Red" WidthRequest="10" HeightRequest="10" />
        </DataTemplate>
    </smr:SmrBadgeView.BadgeTemplate>
    <Button Text="Feed" />
</smr:SmrBadgeView>
```

A dot has no text to fall silent, so `IsBadgeVisible` is what shows and hides it, and a counter's
`IsVisible` is what to bind there. The label's own properties -- `Text`, `Fill`, the font and the
rest -- describe the label, and leave a templated badge alone. It is a template rather than a
view so that one style can give every badge in an application the same look.

The template's root must be a view, and `SmrBadgeView` places it. Its `HorizontalOptions`,
`VerticalOptions`, `Margin`, `Shadow` and `IsVisible` are set from `Placement`, `Offset`,
`BadgeShadow` and `IsBadgeVisible`, its `ZIndex` keeps it over what it marks, and whatever the
template says for them is overwritten. A template that wants them for itself wraps its content in a
layout and sets them there.

Pressing the built-in badge presses what it marks. A templated badge takes presses as its template
says, and on Windows a view with a background can keep a press for itself, leaving the corner
under it dead. A template that should let presses through sets `InputTransparent="True"`
on its root.

`SmrBadgeView` is a layout, but the views in it are its own: what it marks and, over it, the badge.
Adding a view to its `Children`, taking one away, or giving it a `BindableLayout.ItemsSource` leaves
it as it was and throws an `InvalidOperationException`; the view to mark goes in `Content`, which is
what XAML sets between the tags.

A type of your own can derive from `SmrBadgeView`. Set properties in its constructor to change the
defaults, set `BadgeTemplate` there to change the look, or override `CreateDefaultBadge()` to
change the look while leaving `BadgeTemplate` free for whoever uses your type.

What it marks sits one level down, as in a `Grid` holding a view and a badge by hand, and costs about
the same: on an Android emulator, a page of fifty was laid out within a few milliseconds of the same
page written by hand.

### SmrTapBehavior

Runs a different command depending on how many times a view was tapped.

![One tap opens the inbox; five taps open the debug room, and the inbox count stays where it was](assets/taps.gif)

```xml
xmlns:smr="https://sumirecraft.startbits.com"

<Image Source="logo.png">
    <Image.Behaviors>
        <smr:SmrTapBehavior>
            <smr:SmrTap Count="1" Command="{Binding OpenInboxCommand}" />
            <smr:SmrTap Count="5" Match="AtLeast" Command="{Binding OpenDebugRoomCommand}" />
        </smr:SmrTapBehavior>
    </Image.Behaviors>
</Image>
```

A burst of taps is read as a whole, once, when the tapping stops. Five taps open the debug room
without the inbox opening on the way there, and carrying on past five does not open it a second
time. Two or three taps open neither, because the inbox line asks for exactly one, and to someone
who taps twice out of habit the image looks dead. `Match="AtLeast"` on the inbox line opens the
inbox for anything short of five instead, and five still open the debug room. `Interval` is how long
a burst waits for another tap before it is read, in milliseconds, and defaults to 300; zero or less
is taken as 300 too.

`Count` is the number of taps a line is interested in, one by default, and `Match` is `Exactly`
(the default) or `AtLeast`. Where several lines match, the one asking for the most taps wins; where
an exact line and an at-least line ask for the same number, the exact one wins. A burst that
matches nothing does nothing.

The winning line is the only one asked. If its command's `CanExecute` says no, the burst does
nothing. It is not handed down to a line asking for fewer taps: with a line for at least one tap
and a line for exactly five, five taps whose command cannot run do not run the other one instead.
A view that wants a fallback says so with a command that decides for itself.

A burst being counted is finished, and the winning command run, even if the behavior is taken off
the view or the view leaves its page before the tapping stops. That is no different from any other
control whose work outlives its page; a command that must not run by then checks for that itself.

An exception thrown by a command is neither caught nor reported here. Like any exception thrown on
the main thread with nothing to catch it, it can end the application, so a command catches its
own and reports them to the sink, as [Exceptions](#exceptions) shows.

**If you only want to know that a view was tapped, use MAUI's own `TapGestureRecognizer`.** Counting
taps means waiting to find out whether more are coming, and there is no reason to pay for that wait
where there is nothing to count.

One line asking for `AtLeast` one tap is the exception worth knowing about. It answers a whole run
of taps once, when the run ends, which is what a view that must not be acted on twice wants.

**Not on a `Button`.** The behavior is meant for views that do not answer taps themselves -- a
label, an image, a border. A button, or anything else that answers taps on its own, is not
supported: what happens when both count the same taps is up to the platform, and may change with
.NET MAUI. With .NET MAUI 10, a button's own `Command` stopped running on Android, both ran on
Windows, and on iOS and Mac Catalyst the button's `Command` ran and the behavior's did not.

One behavior can be put on several views, so it is safe to write in a `Style`, which attaches the
same instance to every view the style is applied to. Each view counts its own taps, and a line's bindings
resolve against the view that was tapped, so `CommandParameter="{Binding .}"` hands over that
view's item. A `BindingContext` set on the behavior itself is used for every view instead.

### SmrFieldLayout

Wraps the one view that takes an input, and puts a title above it or beside it and its error below,
laying the three out itself.

![Two required fields, Name and Email, each with a red mark after its title, and Email with its error below it](assets/fields.png)

The red marks and the titles' size, colour and indent are the sample application's own: a style for
the mark and a style for the class `SmrFieldTitle`, written as shown below. Without them the mark
looks like the title, and the title, 14 in the text's own colour, starts at the field's edge.

```xml
xmlns:smr="https://sumirecraft.startbits.com"

<smr:SmrFieldLayout Title="Name" ErrorText="{Binding NameError}">
    <Entry Text="{Binding Name}" />
</smr:SmrFieldLayout>
```

The field reads no validation of its own. The error is whatever text `ErrorText` is given -- by your
view model, a validation library, or anything else -- and `HasError` says whether there is one, for
a trigger on the content to follow, as *Colouring the input on an error* below shows.

The title and the error take the height of their text, and the content whatever is left, so a field
given a height of its own grows its content, an `Editor` say. A missing title leaves no line behind,
unless `ReserveTitleSpace="True"` keeps a line for it, so that a field without a title lines up
with a titled one beside it. A missing error keeps its line by default, so that an error coming and
going does not push what lies below the field up and down; `ReserveErrorSpace="False"` lets the
field close up instead. A field with `ReserveErrorSpace="False"` also suits a value that is only
shown, a `Label` under a title, which never has an error to keep a line for.

**Required.** `IsRequired="True"` puts a mark after the title, `*` unless `RequiredMark` says
otherwise. The mark follows the title as it is, so one that wants a space before it says so:
`RequiredMark=" *"`, or `RequiredMark="&#x2009;*"` for a thin space in XAML. A span takes no
margin, so a space is how the two are set apart. The mark only shows: whether something was
entered is still yours to check, and to report through `ErrorText`.

```xml
<smr:SmrFieldLayout Title="Name" IsRequired="True" RequiredMarkDescription="required">
    <Entry Text="{Binding Name}" />
</smr:SmrFieldLayout>

<smr:SmrFieldLayout Title="Email" IsRequired="True" RequiredMark=" (required)">
    <Entry Text="{Binding Email}" />
</smr:SmrFieldLayout>
```

The mark looks like the title by default. It is a `Span` after the title's text, so that it stays
right after the last word of a title that wraps, and a span takes no style class in .NET MAUI; its
look is a style for `Span` under the key `SmrFieldRequiredMark` instead, in App.xaml or a page's
resources, found the way a dynamic resource is:

```xml
<Style x:Key="SmrFieldRequiredMark" TargetType="Span">
    <Setter Property="TextColor" Value="#B3261E" />
    <Setter Property="FontAttributes" Value="Bold" />
</Style>
```

A screen reader reads the title as drawn, mark and all, and most read `*` as "star" or "asterisk".
`RequiredMarkDescription` gives the words to read in its place, in your application's language:
with `"required"`, the field above is read as "Name required".

**Restyling.** The title and the error are labels with the style classes `SmrFieldTitle` and
`SmrFieldError`. A style for either class in App.xaml restyles every field, and one in a page's
resources restyles that page's fields:

```xml
<Style TargetType="Label" Class="SmrFieldError">
    <Setter Property="TextColor" Value="DarkOrange" />
</Style>
```

What such a style leaves unset keeps the field's own default: a font size of 14 for the title and 12
for the error, and Material 3's error red, `#B3261E` in the light theme and `#F2B8B5` in the dark.
A colour in your style may be written plainly or with `{AppThemeBinding}`. A page's style for a
class hides App.xaml's for that class whole, as any style in .NET MAUI does, so what only App.xaml
set falls back to the field's default on that page. A style for every `Label`, like the one in the
Styles.xaml a new project starts with, still reaches both labels; where it and the field's defaults
set the same thing, the field's defaults win.

A long title or error wraps onto as many lines as it needs, as any `Label` does, and the field grows
to hold them, or, given a height of its own, gives its content less room. The line kept for a
missing error is one, so an error of two lines still moves what lies below the field. To cut either
short instead, set `LineBreakMode` or `MaxLines` in the style for its class:

```xml
<Style TargetType="Label" Class="SmrFieldError">
    <Setter Property="LineBreakMode" Value="TailTruncation" />
</Style>
```

A title cut short at its end loses the required mark along with its last words.

An application that stays in the light theme gets the light theme's red as long as .NET MAUI knows
it: set `UserAppTheme = AppTheme.Light` in your `App`. Or write the colour plainly in a
`SmrFieldError` style, which then holds in either theme.

The names are the field's to change: `TitleStyleClass`, `ErrorStyleClass` and
`RequiredMarkStyleKey` hold them, and a type of your own derived from `SmrFieldLayout` can set them
in its constructor, so that your styles name your own classes (see
[Wrapping a widget](#wrapping-a-widget-in-a-type-of-your-own)). An implicit style for
`SmrFieldLayout` that sets them reaches fields of that type alone, not those of a type derived from
it, unless it says `ApplyToDerivedTypes="True"`.

**Colouring the input on an error.** The field colours its error and nothing else: what it holds may
be an `Entry`, an `SmrEntry` or another library's control, and how that looks is that control's own
style to say. The style looks up at the field, with a trigger on its `HasError`:

```xml
<!-- In your style for every Entry -->
<Style.Triggers>
    <DataTrigger TargetType="Entry"
                 Binding="{Binding HasError, Source={RelativeSource AncestorType={x:Type smr:SmrFieldLayout}}, x:DataType=smr:SmrFieldLayout}"
                 Value="True">
        <Setter Property="TextColor" Value="{AppThemeBinding Light=#B3261E, Dark=#F2B8B5}" />
    </DataTrigger>
</Style.Triggers>
```

The entry's own colour comes back when the error goes. In a style for every `Entry`, the trigger
reaches `SmrEntry` too, and a border that has no `BorderColor` follows the text's colour; where your
style for `SmrEntry` gives a `BorderColor`, give that style the same trigger, setting `BorderColor`. A
picker or another library's control takes a trigger like it in a style of its own. A field with its
input built in can turn the colours itself instead, as
[Wrapping a widget](#wrapping-a-widget-in-a-type-of-your-own) shows.

A screen reader reads the title, the content and the error in the order they are drawn, and does
not stop on the blank line kept for an error. The field writes nothing on the content, so a name or
a hint you give it stays yours. An error that appears is read when it is reached, not announced the
moment it appears.

`SmrFieldLayout` is a layout holding the title, the content and the error itself, with no control
template, so what it holds sits one level down, as in a `VerticalStackLayout` holding a title, an
input and an error by hand. Its look is the labels' own styles, with nothing put in its resources;
only a field whose class names change once it is on a page is given one style there, which lets
.NET MAUI take the old class's style off. A title or an error that shows nothing and keeps no line
is not in it at all.

The views in it are its own. Adding a view to its `Children`, taking one away, or giving it a
`BindableLayout.ItemsSource` leaves it as it was and throws an `InvalidOperationException`; the view
that takes the input goes in `Content`, which is what XAML sets between the tags.

**The title beside the input.** `TitlePlacement="Start"` puts the title beside the content, at its
start edge -- on the right in a right-to-left layout -- and the error under the content alone. The
title's column is as wide as the title unless `TitleWidth` says how wide; fields whose titles differ
in length line up only with one width for all of them, which one style for the field gives every
field on a page:

```xml
<ContentPage.Resources>
    <Style TargetType="smr:SmrFieldLayout">
        <Setter Property="TitlePlacement" Value="Start" />
        <Setter Property="TitleWidth" Value="120" />
    </Style>
</ContentPage.Resources>
```

A title too long for its column wraps; without a `TitleWidth`, it takes whatever width it needs, and
the input gets what is left. Beside the content, the title's text sits level with a one-line input,
and the space between the two is the end of the title's `Margin`, 8 by default. A field without a
title that sets `ReserveTitleSpace` keeps the column, so that its input lines up with the others.

A style for the `SmrFieldTitle` class reaches a title beside the content too, and wins over its look
there as it does above: a `Margin` written for a title above -- room below it -- puts that room
below a title beside the content as well, and takes the space at its end away. Fields whose titles
go beside give them a class of their own, in the same style that places them, and style that class:

```xml
<Style TargetType="smr:SmrFieldLayout">
    <Setter Property="TitlePlacement" Value="Start" />
    <Setter Property="TitleWidth" Value="120" />
    <Setter Property="TitleStyleClass" Value="AppFieldTitleBeside" />
</Style>

<!-- At the top of the input's line rather than level with its text, as beside an Editor -->
<Style TargetType="Label" Class="AppFieldTitleBeside">
    <Setter Property="Margin" Value="0,0,12,0" />
    <Setter Property="VerticalTextAlignment" Value="Start" />
</Style>
```

**Placing the lines in some other way.** A type of your own derived from `SmrFieldLayout` places the
title, the content and the error as you like by overriding `CreateLayoutManager`, reaching the
labels through the protected `TitleLabel` and `ErrorLabel`. Each label is in `Children` only while
it shows, so a layout manager places what is in `Children`. This one puts the title in a column 120
wide, and the content and the error under each other beside it -- what `TitlePlacement` does
already, written out here only to show the mechanism -- leaving out the field's `Padding` and views
that are not visible for brevity:

```csharp
using Microsoft.Maui.Layouts;

public class AbcSideField : SmrFieldLayout
{
    protected override ILayoutManager CreateLayoutManager() => new TitleBeside(this);

    private sealed class TitleBeside(AbcSideField field) : LayoutManager(field)
    {
        private const double TitleWidth = 120;

        public override Size Measure(double widthConstraint, double heightConstraint)
        {
            double title = 0, width = 0, height = 0;
            foreach (var child in field)
            {
                if (child == field.TitleLabel)
                {
                    title = child.Measure(TitleWidth, double.PositiveInfinity).Height;
                }
                else
                {
                    var size = child.Measure(widthConstraint - TitleWidth, double.PositiveInfinity);
                    width = Math.Max(width, size.Width);
                    height += size.Height;
                }
            }

            return new Size(TitleWidth + width, Math.Max(title, height));
        }

        public override Size ArrangeChildren(Rect bounds)
        {
            var y = bounds.Top;
            foreach (var child in field)
            {
                var height = child.DesiredSize.Height;
                if (child == field.TitleLabel)
                {
                    child.Arrange(new Rect(bounds.Left, bounds.Top, TitleWidth, height));
                }
                else
                {
                    child.Arrange(new Rect(bounds.Left + TitleWidth, y, bounds.Width - TitleWidth, height));
                    y += height;
                }
            }

            return bounds.Size;
        }
    }
}
```

### SmrDateTimeInput

Attached properties that bind a date picker and a time picker to a `DateTimeInput`, a value whose
date and time are entered separately and can each be empty. `SmrDatePicker` and `SmrTimePicker`
take it in a property of their own, `DateTimeInput`, and start empty:

```xml
<smr:SmrDatePicker DateTimeInput="{Binding Start}" />
<smr:SmrTimePicker DateTimeInput="{Binding Start}" />
```

That property is the attached one under a shorter name, which .NET MAUI's own pickers take too. It
announces a change under the attached property's name, `Date` or `Time`, so bind to it from the
view model as above; a binding that reads `DateTimeInput` off the picker is not told of a new input.

```xml
<DatePicker smr:SmrDateTimeInput.Date="{Binding Start}" />
<TimePicker smr:SmrDateTimeInput.Time="{Binding Start}" />
```

```csharp
using SumireCraft.DateTimes;

public DateTimeInput Start { get; set; } = new();   // raise PropertyChanged if you replace it later

// Later, when saving:
if (Start.IsComplete)
{
    DateTime start = Start.DateAndTime!.Value;
}
```

The date picker takes the input's date and the time picker its time, and each leaves the other
part alone. Bound to one input and placed wherever the page wants them, the two take a date and a
time. The pickers stay .NET MAUI's own: `Format`, `MinimumDate`, `TextColor`, your styles for them
and everything else are as they were.

An input without a date or a time is shown empty. A `DatePicker` or `TimePicker` given no input is
not joined to one, and shows what it shows by itself: a `DatePicker` shows today. `SmrDatePicker`
and `SmrTimePicker` show nothing until given an input.

**The input.** `DateTimeInput` holds a `DateOnly?` and a `TimeOnly?` and nothing else.
`DateAsDateOnly`, `DateAsDateTime`, `TimeAsTimeOnly`, `TimeAsTimeSpan` and `TimeAsDateTime` read and
write one part through the type a control wants; `DateAndTime` reads and writes both, and
`IsComplete` says whether both were entered. It converts to `DateTime?` by itself, and
`someDateTime.ToDateTimeInput()` makes one. It lives in the `SumireCraft.Core` package, which
depends on no UI framework, so a view model's project can use it without .NET MAUI.

An input raises no change notification. A picker shows what its input held when it was given, and
what is picked afterwards; to show other values, give the picker another input -- from a property
that does notify:

```csharp
Start = new DateTimeInput(DateTime.Now);   // raises PropertyChanged for Start
```

**A view model without an input.** A joined picker always has an input. One bound to a property
that is null makes an empty input and, as the binding is two-way by default, writes it back, so the
view model can read what was entered.

**What the platform's pickers do.** A `DatePicker`'s own `Date` and the input's date are one value,
and so are a `TimePicker`'s own `Time` and the input's time, so what is shown and what the input
holds never differ:

- A `DatePicker` shows nothing outside `MinimumDate` and `MaximumDate`, 1900 to 2100 by default,
  and moves a date outside them to the nearest end. The input takes the date shown. To keep such a
  date, widen the range: `MinimumDate="1000-01-01"`.
- On Windows, the `TimePicker` of .NET MAUI 10.0.20 cannot show an empty time. It shows midnight,
  and the input takes that, so on Windows a time is never empty once a time picker has shown it,
  and `IsComplete` is true as soon as there is a date. This is .NET MAUI's own `TimePicker` on
  Windows, with or without this library. Its current source hands Windows the empty time instead;
  which release that starts with has not been checked, and 10.0.20 is the only one tried here.
  On Android an empty time stays empty, as an empty date does on both. iOS and Mac Catalyst have
  not been tried yet.

**A picker from another library.** Tell `DateTarget` or `TimeTarget` which of the picker's
bindable properties holds its date or its time, handed over with `x:Static`. A style for the
picker's type says it once for every page:

```xml
<Style TargetType="vendor:VendorDatePicker">
  <Setter Property="smr:SmrDateTimeInput.DateTarget"
          Value="{x:Static vendor:VendorDatePicker.SelectedDateProperty}" />
</Style>
<Style TargetType="vendor:VendorTimePicker">
  <Setter Property="smr:SmrDateTimeInput.TimeTarget"
          Value="{x:Static vendor:VendorTimePicker.SelectedTimeProperty}" />
</Style>
```

```xml
<vendor:VendorDatePicker smr:SmrDateTimeInput.Date="{Binding Start}" />
<vendor:VendorTimePicker smr:SmrDateTimeInput.Time="{Binding Start}" />
```

The property's type picks how the part is held: a date as `DateTime?` or `DateOnly?`, a time as
`TimeSpan?`, `TimeOnly?` or `DateTime?`. A property that cannot be empty, a plain `DateTime` among
them, cannot show an empty input, and the picker is left alone. A property holds one part: one given
as both `DateTarget` and `TimeTarget` holds the date alone, and the input's time is left as it is.

### SmrEntry, SmrEditor, SmrPicker, SmrDatePicker and SmrTimePicker

.NET MAUI's `Entry`, `Editor`, `Picker`, `DatePicker` and `TimePicker`, each with three properties
more that draw its box, alike on every platform.

![An Entry as Android draws it, an SmrEntry on a violet line, one in a rounded box, and an SmrPicker in the same box](assets/inputs.png)

```xml
<smr:SmrEntry Text="{Binding Name}" BorderThickness="0,0,0,1" />
<smr:SmrEntry Text="{Binding Name}" BorderThickness="1" CornerRadius="4" />
```

| Property | Default | What it does |
| --- | --- | --- |
| `BorderThickness` | `null` | Each side's thickness. `0,0,0,1` is a line under the text. |
| `CornerRadius` | `null` | Each corner's radius. |
| `BorderColor` | `null` | The border's colour. `null` takes the text's, `TextColor`, and with no `TextColor` the platform's own text colour. |

Until `BorderThickness` or `CornerRadius` is given, an input is drawn in the platform's own box, as
.NET MAUI draws it. Given either, the box is the library's: one thick all round unless
`BorderThickness` says otherwise, with square corners unless `CornerRadius` does. A background colour
fills the same shape. Clearing both gives the platform's box back. Laid out right to left, the
thickness given for the left is at the right, the side the text starts from, as a `Margin` or a
`Padding` is. The corners move to the other side on Windows and stay where they are elsewhere, as
.NET MAUI's own `Border` does: a `CornerRadius` of `8,0,0,0` rounds the top right on Windows and the
top left on the other platforms. Everything else is the input it derives from, and a style you wrote
for every `Entry` -- the Styles.xaml of a new project has one for each of the five -- reaches
`SmrEntry` too.

Room you make inside an input through its handler's mapper, for an icon say, is kept under a
border: the padding you give it on Android and Windows, and on iOS and Mac Catalyst the view you put
at a side of the text field, its `LeftView` or `RightView`, shown when its `LeftViewMode` or
`RightViewMode` says. Give that view a frame, as `new UIView(new CGRect(0, 0, 24, 16))` does: one
sized by Auto Layout constraints is not handled under a border, and may not show, or show out of
place. While a border runs down that side, the text field's `LeftView` or `RightView` is a view of
the library's holding yours, so keep a reference to yours rather than reading it back, and to change
the view or when it shows, set the view and its mode again together. A view set there afterwards is
not taken in at once: until the border changes, the input changes size, or editing begins or ends,
it sits at the field's edge, under the border.

On Android, padding you give the native view, an `EditText`, is kept as you gave it, whether in the
mapper or at any time after, and whatever border the input has then. Android counts it from the
input's edge, so the border lies within it, and one thinner than the border runs the text onto the
border; on Windows, `Padding` counts from inside the border. Each side is taken by itself: at a left
or a right you leave alone, the library keeps the text off the border by the border's thickness. It
knows your padding by its differing from what the side had, so one you give that is the same goes on
following the border.

On iOS and Mac Catalyst the clear button that `ClearButtonVisibility` asks for sits at the side the
text ends at, where UIKit shows it only while no view of yours is shown there. While it shows, that
side is the text field's own again: its `RightView` is yours, or nothing, and the clear button keeps
the text off the border. UIKit places the clear button itself, a few points in from the edge, so a
border thicker than about five points at that side runs under it. Text your code sets while the
input is being edited is seen at the next letter typed: until then the clear button may not show,
or the text may run onto the border.

A style says it once for every page, and a visual state changes it while the input has the focus:

```xml
<Style TargetType="smr:SmrEntry">
  <Setter Property="BorderThickness" Value="0,0,0,1" />
  <Setter Property="VisualStateManager.VisualStateGroups">
    <VisualStateGroupList>
      <VisualStateGroup x:Name="CommonStates">
        <VisualState x:Name="Normal" />
        <VisualState x:Name="Disabled">
          <VisualState.Setters>
            <Setter Property="TextColor" Value="{StaticResource Gray300}" />
          </VisualState.Setters>
        </VisualState>
        <VisualState x:Name="Focused">
          <VisualState.Setters>
            <Setter Property="BorderThickness" Value="0,0,0,2" />
          </VisualState.Setters>
        </VisualState>
      </VisualStateGroup>
    </VisualStateGroupList>
  </Setter>
</Style>
```

A style for `SmrEntry` goes on top of your style for every `Entry`: what it leaves unset, the font
and the height of the Styles.xaml of a new project among them, still comes from there. The visual
states are one value, though, so a style that gives them replaces the groups your style for every
`Entry` gave, and says again whatever of them it keeps, such as `Disabled`. Each of the five
declares the three properties itself, so a style for `SmrEntry` sets an entry's, and `SmrPicker`
takes a style of its own.

A type of your own derived from `SmrEntry` (see
[Wrapping a widget](#wrapping-a-widget-in-a-type-of-your-own)) still gets your style for every
`Entry`. An implicit style for `SmrEntry` reaches it only with `ApplyToDerivedTypes="True"`, as
.NET MAUI has it for any derived type. The other four are alike.

To put a title above an input and an error below it, place it in a
[`SmrFieldLayout`](#smrfieldlayout).

An `SmrEditor` has its border around the whole box, however many lines of text it holds. On Mac
Catalyst, where .NET MAUI shows the system's date picker, a compact pill whose look is the system's
own, `SmrDatePicker` and `SmrTimePicker` keep that look.

Each platform's input is a native control with a box of its own, and nothing in .NET MAUI takes
that box away, so this is one of the few places the library reaches the platform: on Android the
border takes the place of the Material line under the text, on iOS and Mac Catalyst a text field's
box is taken away and a layer drawn over it, and on Windows the control's own border is set, in
every state the control has.

### SmrChooserField

A field that shows a value and is pressed to choose another. What opens is yours: a page, a popup, a
picker from another library. Where the platform's own list will do, use a `Picker` or an `SmrPicker`.

```xml
<smr:SmrChooserField Text="{Binding City}"
                     Placeholder="Choose a city"
                     BorderThickness="0,0,0,1"
                     Command="{Binding ChooseCityCommand}" />
```

It needs `UseSumireCraft()` in `MauiProgram.cs` ([Usage](#usage)): without that call .NET MAUI throws
as the page opens.

| Property | Default | What it does |
| --- | --- | --- |
| `Text` | `null` | What stands for the value chosen. The field only shows it, and never changes it. |
| `Placeholder` | `null` | Shown while there is no `Text`, and read by a screen reader then. |
| `Command`, `CommandParameter` | `null` | Runs when the field is pressed. While it cannot run, the field is disabled, as a `Button` is. |
| `BorderThickness`, `CornerRadius`, `BorderColor` | `null` | The border, given as an [`SmrEntry`](#smrentry-smreditor-smrpicker-smrdatepicker-and-smrtimepicker)'s is. `null` for the first two is no border. |
| `Padding` | `null` | The room between the border and the text. `null` keeps the text in line with that of an `SmrEntry` with the same border. |
| `Accessories` | none | Small pictures after the text, such as a triangle or a clear mark ([below](#smraccessory)). |
| `LeadingAccessory` | `null` | One picture before the text, only looked at ([below](#a-picture-before-the-text)). |
| `TextColor`, `PlaceholderColor` | `null` | `null` is the platform's own colour. |
| `FontFamily`, `FontSize`, `FontAttributes`, `FontAutoScalingEnabled` | as an `Entry`'s | The font. |

- **It has no border until you give it one.** An `SmrEntry` with none given is drawn in the
  platform's own box; there is no such box for a field like this, so give both a border where they
  stand side by side. A background colour fills the border's shape.
- **It holds no list.** A value that is no longer in your list is shown like any other.
- **It is one line high.** Longer text ends in an ellipsis.
- **It is a button to a screen reader and to the keyboard**, `Command` or none.
- **A press shows in the platform's own way**, faintly over the field. On Windows it does not show
  over a background you gave.
- **Your styles for `Entry` and `Button` do not reach it**, since it derives from neither. Write one
  for `SmrChooserField`, the font included.

A field that always opens the same screen can be a type of your own, which overrides `OnClicked`:

```csharp
public class AbcCityField : SmrChooserField
{
    protected override async void OnClicked()
    {
        try
        {
            await Navigation.PushAsync(new CitiesPage(city => Text = city));
        }
        catch (Exception exception)
        {
            SumireCraftExceptions.Report(exception, ExceptionOrigin.Command, nameof(AbcCityField));
        }
    }
}
```

Nothing awaits an `async void` method, so an exception that leaves it can stop the application; the
`catch` sends it to your [exception handlers](#exceptions) instead. `Command` runs in
`base.OnClicked()`, so a field that does not call it leaves `Command` alone.

#### SmrAccessory

A small picture in an `SmrChooserField`, after its text when written inside it. With a `Command` it is a
button of its own, to a finger, the keyboard and a screen reader; with none it is only looked at: a
press on it is the field's, and a screen reader is not told of it. Two come ready made, the triangle
and the clear mark. Here the triangle shows until something is chosen, and then the mark in its place:

```xml
<smr:SmrChooserField Text="{Binding City}"
                     Placeholder="Choose a city"
                     Command="{Binding ChooseCityCommand}">
    <smr:SmrClearAccessory Command="{Binding ClearCityCommand}" />
    <smr:SmrDropDownAccessory Visibility="WhileEmpty" />
</smr:SmrChooserField>
```

| Property | Default | What it does |
| --- | --- | --- |
| `Glyph` | `null` | The picture, as text: a character, or a glyph of an icon font named in `FontFamily`. An image file cannot be used yet. |
| `FontFamily`, `FontSize`, `Color` | the field's | `Color` is the field's `TextColor`, so it turns red with the text when an error does that. |
| `Visibility` | `Always` | `WhileEmpty` and `WhileFilled` go by whether the field has a `Text`. `Never` takes it off one field among many that share a type or a style. |
| `Command`, `CommandParameter` | `null` | Runs when it is pressed. While it cannot run, the accessory is dimmed and a press on it does nothing. |
| `Width` | as wide as it needs | `Padding` included. Without one, an accessory that can be pressed is no narrower than 44. |
| `Padding` | `8,0` | The room round the picture, where a press is the accessory's. |
| `Margin` | `0` | The room outside that, where a press is the field's. |

- **They stand in the order you write them**, the last outermost, and at the left in a field laid out
  right to left. They lie against the border, in place of the field's own `Padding` at that end.
- **They never make the field higher.** One too large for it is cut.
- **A disabled field shows none** but the one [before the text](#a-picture-before-the-text).
- **Say what one is for.** A screen reader reads `SemanticProperties.Description`, so give one to
  every accessory with a command.

The two that come ready made are accessories with defaults of their own, which you can change as you
would any property:

| | Picture | Shown | To a screen reader |
| --- | --- | --- | --- |
| `SmrDropDownAccessory` | ▼, smaller than the text | `Always` | nothing: the field is a button already |
| `SmrClearAccessory` | ×, larger than the text | `WhileFilled` | a button called "Clear" |

Both are 44 wide, so neither moves as they take turns, until a large text makes the × wider. Without
`WhileEmpty` the ▼ stays, and a × written before it stands next to it. In another language, give the
clear mark your own word once, in a style:

```xml
<Style TargetType="smr:SmrClearAccessory">
    <Setter Property="SemanticProperties.Description" Value="Effacer" />
</Style>
```

**The clear mark clears nothing by itself**, not even the text, because the field does not know what
the text stands for. Its `Command` clears your value, or, in a field of your own, `OnClearClicked`
does. In the `AbcCityField` above the text is the value:

```csharp
public class AbcCityField : SmrChooserField
{
    public AbcCityField() => Accessories.Add(new SmrClearAccessory());

    protected override void OnClearClicked() => Text = null;
}
```

A style for `SmrAccessory` reaches these two, and types of your own, when it says
`ApplyToDerivedTypes="True"`.

##### A picture before the text

`LeadingAccessory` takes one `SmrAccessory`, which says what the field is for:

```xml
<smr:SmrChooserField Text="{Binding City}"
                     Placeholder="Choose a city"
                     Command="{Binding ChooseCityCommand}">
    <smr:SmrChooserField.LeadingAccessory>
        <smr:SmrAccessory Glyph="&#xF3C5;" FontFamily="FontAwesomeSolid" Width="36" />
    </smr:SmrChooserField.LeadingAccessory>
    <smr:SmrDropDownAccessory />
</smr:SmrChooserField>
```

- **It is only looked at.** A press on it is the field's, and neither the keyboard nor a screen reader
  stops on it. Giving it a `Command`, or an `SmrClearAccessory` in its place, throws an
  `InvalidOperationException`: one to press goes after the text.
- **A disabled field keeps it**: in the `TextColor` you give the field then, or dimmed where the
  picture has a `Color` of its own or neither has one.
- **Give it a `Width`** where fields stand one above another: pictures differ in width, and the text
  starts where the picture's room ends.
- **A style cannot give it**, because every field the style reaches would be given the same one, and an
  accessory belongs to one field. A field of your own makes one in its constructor:
  `LeadingAccessory = new SmrAccessory { ... }`. A style for `SmrAccessory` reaches it as it does the
  others.

### Wrapping a widget in a type of your own

No public widget is sealed. Derive `AbcTapBehavior` from `SmrTapBehavior` and `AbcTap` from
`SmrTap`, use only your own types in your pages, and replacing this library one day is one change
per type rather than one per page. The sample's
[`Wrapping/`](samples/SumireCraft.Maui.Sample/Wrapping) folder shows how.

A field can bring its input along, so that a page names neither `SmrFieldLayout` nor the entry
inside:

```csharp
public class AbcEntryField : SmrFieldLayout
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(AbcEntryField), defaultBindingMode: BindingMode.TwoWay);

    public AbcEntryField()
    {
        TitleStyleClass = "AbcEntryFieldTitle";
        ErrorStyleClass = "AbcEntryFieldError";
        RequiredMarkStyleKey = "AbcEntryFieldRequiredMark";

        var entry = new Entry();
        entry.SetBinding(Entry.TextProperty, static (AbcEntryField field) => field.Text,
            BindingMode.TwoWay, source: this);
        Content = entry;
    }

    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
}
```

```xml
<abc:AbcEntryField Title="Email" Text="{Binding Email}" ErrorText="{Binding EmailError}" />

<!-- In App.xaml -->
<Style TargetType="Label" Class="AbcEntryFieldTitle">
    <Setter Property="FontAttributes" Value="Bold" />
</Style>
```

The field's layout and look come along with it; only the class names and the mark's key your styles
reach are yours. So a style for the class `SmrFieldTitle` does not reach it, its title having
another class. Nor does an implicit style for `SmrFieldLayout`, since it reaches a derived type only
with `ApplyToDerivedTypes="True"`, as [SmrFieldLayout](#smrfieldlayout) says.

Everything public on `SmrFieldLayout` -- `Title`, `IsRequired`, `Content` and the rest -- is public
on `AbcEntryField` too, so a page can still write it, and replacing the library one day means
writing again whatever of it your pages use. The entry is the field's, not the page's: what a page is to set
on it, `Placeholder` or `Keyboard` say, is one more property on the field, passed on the way `Text`
is. `AutomationId` is no exception; written on the field, it names the field, not the entry.

Such a field knows its entry, so it can turn the entry's colours on an error itself, and take the
colour from a style. With an `SmrEntry` inside, add to the type above:

```csharp
public static readonly BindableProperty ErrorColorProperty = BindableProperty.Create(
    nameof(ErrorColor), typeof(Color), typeof(AbcEntryField), defaultValueCreator: static _ => Colors.Red);

public Color ErrorColor
{
    get => (Color)GetValue(ErrorColorProperty);
    set => SetValue(ErrorColorProperty, value);
}
```

```csharp
// In the constructor, where entry is a new SmrEntry given a BorderThickness, here or in a style
entry.Triggers.Add(new DataTrigger(typeof(SmrEntry))
{
    Binding = BindingBase.Create(static (AbcEntryField field) => field.HasError, source: this),
    Value = true,
    Setters =
    {
        new Setter
        {
            Property = Entry.TextColorProperty,
            Value = BindingBase.Create(static (AbcEntryField field) => field.ErrorColor, source: this),
        },
        new Setter
        {
            Property = SmrEntry.BorderColorProperty,
            Value = BindingBase.Create(static (AbcEntryField field) => field.ErrorColor, source: this),
        },
    },
});
ErrorLabel.SetBinding(Label.TextColorProperty, static (AbcEntryField field) => field.ErrorColor, source: this);
```

```xml
<!-- In Styles.xaml or App.xaml -->
<Style TargetType="abc:AbcEntryField">
    <Setter Property="ErrorColor" Value="{AppThemeBinding Light=#B3261E, Dark=#F2B8B5}" />
</Style>
```

One colour then goes to the error, the entry's text and its border, whatever `BorderColor` the entry
was given, and the entry's own colours come back when the error goes. It wins over a trigger in your
style for every `Entry`, and the error's text takes it too, rather than the colour of a style for its
class.

## Exceptions

.NET MAUI catches nothing on an application's behalf. SumireCraft gives it one place to send the
exceptions it catches, and a net for the ones it does not.

`UseSumireCraftCore()` registers an `IExceptionSink`. What the sink does with a report is up to the
handlers the application registers, and every handler sees every report, in the order it was
registered:

```csharp
using SumireCraft.Exceptions;

builder.Services.AddSingleton<IExceptionHandler, LoggingExceptionHandler>();
builder.Services.AddSingleton<IExceptionHandler, AlertExceptionHandler>();   // your own
```

Register `LoggingExceptionHandler` first, so a failure is on record whatever the handlers after it
do. On record means in whatever your logger writes to, and .NET MAUI's template gives the logger
somewhere to write only in a Debug build with a debugger attached (`AddDebug()` inside
`#if DEBUG`). Anywhere else it logs nowhere until you add a provider of your own -- a file, or your
crash reporter's.

A handler that throws does not stop the ones behind it, and its failure never reaches the code that
reported: reporting a problem cannot become a second one. Nor is that failure reported anywhere, so
a handler that throws shows only in what it failed to do. A handler runs on whichever thread
reported, which may not be the main thread, so one that touches the user interface marshals first.

Inject the sink and report what you catch:

```csharp
private async Task SaveAsync()
{
    try
    {
        await _repository.SaveAsync(_cancellation.Token);
    }
    catch (OperationCanceledException) when (_cancellation.IsCancellationRequested)
    {
        // Cancelled on purpose. Nothing failed.
    }
    catch (Exception exception)
    {
        _sink.Report(new ExceptionReport(exception, ExceptionOrigin.Command, nameof(SaveAsync)));
    }
}
```

The filter on the first `catch` asks about the token, not the exception. A timeout throws an
`OperationCanceledException` too, finds the token untouched, and is reported like any other
failure; a `catch` that swallows every cancellation makes timeouts disappear without a trace.

`ExceptionOrigin` tells a handler what was going on. `Command` means somebody asked for something
and is waiting for an answer, `Background` means nobody is, and `Unhandled` means nothing caught
it. That is usually what a handler decides on: an alert is right for a failed command and wrong for
a failed background sync.

Code that cannot have the sink injected -- a static helper, an event handler on a view nothing
built through the container -- reports to the same sink through `SumireCraftExceptions`:

```csharp
SumireCraftExceptions.Report(exception, ExceptionOrigin.Background, nameof(Refresh));
```

No handler that shows anything to the user ships with the library, because no two applications
agree on what an alert should say. The sample's
[`AlertExceptionHandler`](samples/SumireCraft.Maui.Sample/Exceptions/AlertExceptionHandler.cs) is one
to start from, and says why it does each thing it does.

SumireCraft ships no aspect, weaver or source generator to write the `try`/`catch` around every
command for you; each asks something of the application's build that a library should not decide.

### The safety net

The safety net is off until you turn it on:

```csharp
builder.UseSumireCraft(options => options.InstallSafetyNet = true);
```

It listens to `AppDomain.UnhandledException`, `TaskScheduler.UnobservedTaskException` and, on
Windows, the WinUI application's own event, and reports what it hears as `Unhandled`. It only
records: it never marks an exception handled, and it never keeps alive an application that was
about to die. It is off by default all the same, because those events belong to the whole process.
What it hears goes to your handlers like any other report, so with no handler registered it
records nothing.

On Android with .NET 10, an exception that escapes on the UI thread reaches
`AppDomain.UnhandledException` too, once Android has given up on it, with the exception as it was
thrown. So you need not subscribe to `AndroidEnvironment.UnhandledExceptionRaiser`, as Xamarin
applications did, for the net to hear it. A subscription carried over that sets `e.Handled = true`
swallows the exception there: the application keeps running, `AppDomain.UnhandledException` is
never raised, and the net reports nothing, so report to the sink from it yourself if you keep it.

It hears only what those events carry, so not every failure is caught. A crash in native code, or
the operating system stopping the application, ends it without raising any of them, and nothing is
reported.

`UnobservedTaskException` is raised only when the garbage collector finalizes a failed task whose
exception nobody observed, by awaiting it or otherwise. That can be long after the failure, or
never, if the process ends first. A task started and not awaited is better given a `try`/`catch`
of its own that reports to the sink.

Leave it off when a crash reporter such as Sentry already owns those events. The sink still has a
part to play there: what you catch reaches the crash reporter through it, wherever you caught it.
If the reporter already turns error logs into events, as Sentry.Maui does by default,
`LoggingExceptionHandler` is all it takes; a handler that forwards each report to it as well sends
everything twice.

## Busy gate

`IBusyGate` answers one question: is anything in flight? The usual reason to ask is to keep a
second tap on a button from starting the same work twice.

`AsyncRelayCommand` in CommunityToolkit.Mvvm already keeps one command from running twice. The gate
answers a wider question, once for the whole application: work started by a button, a
pull-to-refresh or a networking layer is visible to every page that asks.

```csharp
using SumireCraft.Gates;

private async Task RefreshAsync()
{
    if (_gate.IsBusy)
    {
        return;
    }

    using (_gate.Enter(this))
    {
        await LoadAsync();
    }
}
```

The gate never blocks anyone; what to do with the answer is the caller's decision.
`UseSumireCraftCore()` registers one gate for the whole application, so work started in a
networking layer is visible to the page as well -- and so this button also does nothing while
unrelated work is in flight elsewhere. If only the command's own run should hold it back,
`AsyncRelayCommand` alone is enough; reach for the gate when the wider answer is the one you want,
and give work that should not hold everything else back a gate of its own, as below. Owners are
held weakly, so one that is collected without leaving stops counting and keeps nothing alive.

`BusyChanged` says only that something changed; ask `IsBusy` for the answer. Two changes can reach a
handler in either order, so a handler that kept track of them one by one could end up wrong, while
the property never is. The event is raised on whichever thread caused the change, so a handler that
touches the user interface marshals first and asks once it is there:

```csharp
_gate.BusyChanged += OnBusyChanged;

private void OnBusyChanged(object? sender, EventArgs e) =>
    MainThread.BeginInvokeOnMainThread(() => IsRefreshing = _gate.IsBusy);
```

The gate lives as long as the application and, like any event, keeps its handlers alive. A page or
view model that subscribes unsubscribes when it is done.

A gate that never goes idle -- usually an exit that was never reached -- leaves every button that
asks it dead. Give it a timeout and a `BusyWatchdog` clears it, then reports a
`BusyTimeoutException` as `Background`, so the rescue does not hide the bug:

```csharp
builder.UseSumireCraft(options => options.BusyTimeout = TimeSpan.FromSeconds(30));
```

The watchdog measures the gate as a whole. Work that keeps it busy for longer than that on purpose,
an upload say, belongs in a gate of its own.

A second gate is a `BusyGate` of your own, registered under a key so that it stays apart from the
application's gate. Give it a watchdog with a timeout that suits its work, or none:

```csharp
using SumireCraft.Exceptions;
using SumireCraft.Gates;

builder.Services.AddKeyedSingleton<IBusyGate>("uploads", (services, _) =>
{
    var gate = new BusyGate();

    // Nothing else holds the watchdog: the gate keeps it alive through BusyChanged, for as long
    // as the gate itself lives.
    _ = new BusyWatchdog(gate, TimeSpan.FromMinutes(10), services.GetRequiredService<IExceptionSink>());

    return gate;
});
```

Code that works with uploads asks for that gate by its key, and everything else keeps getting the
application's gate:

```csharp
public sealed class UploadViewModel([FromKeyedServices("uploads")] IBusyGate uploads)
{
    // ...
}
```

`UseSumireCraft()` registers the application's gate without a key, so the two can be registered in
either order.

The sample's BusyGate page shows all of this at work: a second tap ignored, two commands that hold
each other back through the application's gate, an upload in a gate of its own, and a gate left
busy on purpose, cleared by the watchdog ten seconds later.

## ObserveHandler

A page that subscribes to something that lives longer than it does -- a service, a static event, a
message hub -- is held by it after it closes, together with everything on it, and nothing says so.
`ObserveHandler`, in `SumireCraft.Maui.Lifetime`, calls back when a page or a view is connected to
the platform and when it is disconnected, which .NET MAUI does to a page as it closes:

```csharp
using SumireCraft.Maui.Lifetime;

public OrderPage(OrderService orders)
{
    InitializeComponent();
    this.ObserveHandler(
        onConnected: () => orders.Changed += OnOrdersChanged,
        onDisconnected: () => orders.Changed -= OnOrdersChanged);
}
```

A page popped from a `Shell` or dismissed as a modal is disconnected, and so is every view on it,
so a control of your own can take and give back what it needs the same way. Whether a page closed
another way is disconnected is .NET MAUI's to decide; where it matters, look. The callbacks
alternate, connected first; a page that already has a handler when you call it is connected at
once, and one given a handler again, such as a page kept and pushed again, is connected again.

- **Connected means alive, not shown.** A page under another pushed on a `Shell`, or on a flyout
  item that is not shown, stays connected. What should stop while a page is hidden belongs in
  `Appearing` and `Disappearing`, and whether a connect comes before or after `Appearing` is the
  platform's.
- **A view taken out of a layout while its page stays is not disconnected.** Disconnect it, and
  whatever is inside it, with .NET MAUI's `view.DisconnectHandlers()`. Nothing is disconnected on
  its own where `HandlerProperties.DisconnectPolicy` is `Manual`.
- **Do not touch `PlatformView` in `onDisconnected`.** It may already be gone, depending on the
  platform and on how the page closed; let go of what your own code took.
- **An exception in a callback is let out**, as from any event handler, on the UI thread where the
  page is opening or closing. A callback that can fail catches for itself.

Observing subscribes to the element's own events alone, so it keeps nothing alive and there is
nothing to unsubscribe. The sample's ObserveHandler page counts the pages open on a long-lived
service, in and out.

## Building blocks

Smaller pieces the features above are built from, published because they are useful on their own.

- `WeakReferenceList<T>`, in `SumireCraft.Lifetime`, tracks objects without keeping them
  alive. Entries for collected objects stay until `Purge()`, so nothing changes behind your back.
- `TapSequence`, in `SumireCraft.Taps`, holds the rules `SmrTapBehavior` reads a burst by,
  with no views or gestures. It is given a list of `ITapTrigger` -- the lines, which `SmrTap`
  implements -- and an interval in milliseconds. Call `Tap()` for each tap, and once the tapping
  stops `Triggered` hands back the trigger that won, on the clock's thread rather than the one
  that tapped. Dispose it to drop a burst in progress and stop the clock. `TapMatch`, which C#
  code setting `SmrTap.Match` needs, is in the same namespace.
- `InheritBindingContextFrom()`, an extension method in `SumireCraft.Maui`, keeps a bindable
  object's binding context in step with a view's. .NET MAUI does not pass a view's binding context
  to a behavior or to anything a behavior holds, so a `{Binding}` there resolves to nothing without
  it.

  It returns an `IDisposable`, a link that keeps following until it is disposed, and the view
  holds on to the follower until then. Dispose it when the behavior detaches:

  ```csharp
  using SumireCraft.Maui;

  private IDisposable? _context;

  protected override void OnAttachedTo(View bindable)
  {
      base.OnAttachedTo(bindable);
      _context = this.InheritBindingContextFrom(bindable);
  }

  protected override void OnDetachingFrom(View bindable)
  {
      _context?.Dispose();
      _context = null;
      base.OnDetachingFrom(bindable);
  }
  ```

  A behavior that can be on several views at once, as one in a `Style` is, needs one link per
  view; a single field like this one is overwritten by the second view.

## Supported versions

| Package | Built for | .NET MAUI |
| --- | --- | --- |
| 1.x | .NET 10 | 10.0.20 or later |

NuGet lets a .NET 11 application install 1.x too, because a newer .NET can use a package built for
an older one, but it has not been tried there yet.

- **The version is the library's own.** It follows [Semantic Versioning](https://semver.org/) and
  does not line up with .NET or .NET MAUI: 1.1 is not built for any particular .NET MAUI 10.0.x.
  A fix comes in a patch release, a new feature in a minor one.
- **The major version goes up for breaking changes, and only for them.** Dropping a .NET is one.
- **A new .NET joins the one before it.** Support for a new .NET comes in a minor release, and
  the same package keeps the .NET before it at least until Microsoft's
  [support for that .NET MAUI](https://dotnet.microsoft.com/platform/support/policy/maui) ends,
  and possibly longer. That support is shorter than the .NET it runs on: a .NET MAUI version's
  support ends six months or so after the next one ships, even on a long-term support .NET.
- **Core is released only when it changes.** The packages take their numbers from one sequence:
  Controls takes every one, Core only those of releases that change it. So Core can skip numbers
  (1.0.1, then 1.0.3), Controls is never behind it, and each Controls release asks for the Core
  it was built with or later, up to the next major version of Controls: Controls 1.x takes
  Core 1.x only. Referencing a newer Core than that directly gets a warning (NU1608) from NuGet.
  `SumireCraft.Core` is numbered the same way as `SumireCraft.Maui.Core`, on its own, and bounded
  the same way: Controls 1.x takes `SumireCraft.Core` 1.x only. Since 2.0.0
  `SumireCraft.Maui.Core` depends on it too, and takes the one it was built with or later, up to
  the next major version of `SumireCraft.Maui.Core`; so a new major version of `SumireCraft.Core`
  comes with a release of `SumireCraft.Maui.Core`, whether or not that one changed.
- **The .NET MAUI version is a minimum.** A minor release may raise it, and the
  [changelog](CHANGELOG.md) says so in that release's entry.
- **Fixes go to the latest release only.** An earlier major version is not patched, so taking a
  fix can mean taking a new major version's breaking changes with it.

In short: an application that stays on .NET 10 can take the latest release, and so its fixes, at
least until Microsoft's support for .NET MAUI 10 ends, which comes some months after .NET 11 ships
and well before .NET 10's own long-term support runs out. After that, a fix may come only in a
release that needs a newer .NET.

### Moving from 1.x

What 2.0.0 takes away, and what to write in its place.

- **The XAML namespace is `https://sumirecraft.startbits.com`**, the documentation site, in place of
  `https://github.com/startbits/SumireCraft.Maui`, which reaches nothing any more. Replace the old
  one wherever you wrote it as a XAML namespace; nothing else changes for this, and the
  `clr-namespace` form stays as it is. Search your whole project for the old URI, C# included, since
  XAML given to `LoadFromXaml` has it too, rather than count on the build to find every place:
  - XAML inflated at run time, which is what .NET MAUI 10 does in a Debug build unless told
    otherwise, builds with the old URI and throws only once the page opens.
  - Compiled XAML stops the build, but the message may not name the URI: from .NET MAUI 10.0.20's
    source generator it is `MAUIG1001`, "The given key ... was not present in the dictionary", at
    the first line of the page.
- **`SmrField` is gone**, obsolete since 1.2.0, and [SmrFieldLayout](#smrfieldlayout) takes its
  place with the same properties, defaults and styles. Change the element's name, `smr:SmrField` to
  `smr:SmrFieldLayout`, and the base class of a type of your own derived from `SmrField`. Your styles
  for the labels' classes and the mark's key stay as they are; wherever your XAML names the field's
  type itself -- a style's `TargetType`, an `x:DataType`, an `{x:Type smr:SmrField}` -- name the new
  one. A `ControlTemplate` of your own does not come along, since a layout takes none: one that put
  the title beside the input becomes `TitlePlacement`, and one that placed the lines in some other
  way becomes a type of your own that overrides `CreateLayoutManager`. Nor does a style for
  `ContentView` with `ApplyToDerivedTypes` reach the new field, which is not one, and nothing says
  so: a margin such a style gave your fields goes in a style for `SmrFieldLayout`. Search your XAML
  for `SmrField` rather than count on the build to find every place.
- **`SmrTemplatedView` is gone**, with nothing in its place: no widget of the library is built on it
  any more. A style written for it, `TargetType="smr:SmrTemplatedView"`, goes with it, and what it
  set goes in a style for each of your own types, and in one for `SmrFieldLayout`, since such a
  style with `ApplyToDerivedTypes` reached every `SmrField` too.
  - A type of your own derived from it that draws a box around its content can derive from .NET
    MAUI's `Border`, one view rather than three. Your style for every `Border` does not reach a
    derived type without `ApplyToDerivedTypes="True"`.
  - A type that needs a control template derives from `ContentView` and sets it in one of two
    places. In the type's constructor, it wins over every style, so no style can replace it. In an
    implicit style for the type in App.xaml, a page's style can replace it, but a page's implicit
    style for the type takes the place of the whole of App.xaml's: one that only sets a margin takes
    the template away without a word, unless it is `BasedOn` the style in App.xaml.
- **`SmrBadgeView` is a layout**, as `SmrFieldLayout` is, so that what it marks sits one level down
  rather than three. The XAML you write for it and the properties of the badge stay the same, but it
  is no longer a `ContentView`:
  - A style for `ContentView` with `ApplyToDerivedTypes="True"` no longer reaches it, and nothing
    says so. Put what such a style gave your badge views, a margin say, in a style for
    `SmrBadgeView`. A style for `Layout` with `ApplyToDerivedTypes="True"` reaches it now, as it does
    every layout.
  - It takes no `ControlTemplate`. To change the badge's look, use `BadgeTemplate`, or override
    `CreateDefaultBadge()` in a type of your own ([SmrBadgeView](#smrbadgeview)).
  - Code that takes it as a `ContentView` changes too. The compiler finds an assignment to one, but
    not a view tested or cast at run time: `view is ContentView` turns false without a word, and
    `(ContentView)view` throws. Nor does it find `ContentView.ContentProperty` set on a badge view,
    which throws too: write `SmrBadgeView.ContentProperty`. Search your code for `ContentView`.
  - What it marks is placed as it would be without a badge, which moves the badge in three cases. A
    `Margin` on what is marked no longer comes between it and its badge. A view given a
    `MaximumWidthRequest` or a `MaximumHeightRequest` alone grows up to it rather than staying the
    size of what is in it. And when what is marked is hidden with an `IsVisible` of its own, the badge
    hangs from the corner of the room the badge view has, as with nothing inside, rather than from
    where the hidden view would have been. Set `IsVisible` on the `SmrBadgeView` to hide both.
- **On Android, padding you give an input's native view is left as it is.** 1.x added the border's
  thickness at the left and the right to padding given in a handler's mapper, and took away padding
  given later. An `SmrEntry` given 40 pixels at the left in the mapper, under a border 8 pixels thick
  there, now starts its text 40 in rather than 48: add the thickness yourself, in pixels as the
  padding is, to keep the text where it was. Padding given in the mapper to an input with a line under
  its text alone stays as it was.
- **What needs no .NET MAUI moved to `SumireCraft.Core`, and its namespaces lost their `Maui`.**
  `SumireCraft.Maui.Core` brings that package in, so an application changes no package reference,
  only the names it writes. In C#, replace these in every `using`:

  | 1.x | 2.0.0 |
  | --- | --- |
  | `SumireCraft.Maui.Badges` | `SumireCraft.Badges` |
  | `SumireCraft.Maui.Exceptions` | `SumireCraft.Exceptions` |
  | `SumireCraft.Maui.Gates` | `SumireCraft.Gates` |
  | `SumireCraft.Maui.Taps` | `SumireCraft.Taps` |
  | `SumireCraft.Maui.Lifetime` | `SumireCraft.Lifetime` for `WeakReferenceList<T>`; the same as before for `ObserveHandler` |

  The compiler finds every one you miss. Two things it does not find:
  - A `clr-namespace` in XAML names the assembly as well, and that changed for all but
    `LoggingExceptionHandler` and `SumireCraftExceptions`:
    `clr-namespace:SumireCraft.Maui.Badges;assembly=SumireCraft.Maui.Core` becomes
    `clr-namespace:SumireCraft.Badges;assembly=SumireCraft.Core`. XAML inflated at run time fails
    only once the page opens.
  - `LoggingExceptionHandler` logs under its full name, so its category is now
    `SumireCraft.Exceptions.LoggingExceptionHandler`. A log filter written for `SumireCraft.Maui`,
    or for the old name, no longer reaches it: write `SumireCraft`, or the new name.

  A library built against 1.x that uses one of these types has to be built again.

### Where it has been run

| Platform | Run on |
| --- | --- |
| Android | An emulator (Android 16, API 36) |
| iOS | An iPhone simulator (iOS 27.2) |
| Mac Catalyst | A Mac (macOS 27.2) |
| Windows | A Windows 11 PC |

Nothing has been run on a phone or a tablet.

## Feedback

Every report is welcome, however it is put: a bug, a surprise, a page of this README that left you
guessing, or just "this was annoying". You do not need to know how to fix it -- what happened to
you is what helps. Open an issue, and thank you for taking the time. A security problem is the
one exception: report it privately, as the [security policy](SECURITY.md) says.

SumireCraft.Maui is kept by one person, so a fix can take a while to arrive. Every report is read.

## License

[MIT](LICENSE). What changed in each version is in the [changelog](CHANGELOG.md).
