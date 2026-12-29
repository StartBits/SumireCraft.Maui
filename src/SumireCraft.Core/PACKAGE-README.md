# SumireCraft.Core

What the SumireCraft packages share that depends on no UI framework.

- **DateTimeInput** -- a date and a time that are entered separately and can each be empty.
- **Exception reporting** -- `IExceptionSink`, one place to send every exception you catch, and the
  handlers of your own it passes them to.
- **Busy gate** -- `IBusyGate`: is anything in flight, anywhere in the app? `BusyWatchdog` clears a
  gate left busy for too long, and reports it.
- **BadgeCounter** -- turns a count into what a badge says: nothing at zero, `99+` past 99.
- **TapSequence** -- counts a burst of taps, and tells once it ends which trigger it meant.
- **WeakReferenceList** -- tracks objects without keeping them alive.

.NET 10 · trimming and Native AOT compatible · MIT

## Getting started

```csharp
using SumireCraft.DateTimes;

var start = new DateTimeInput { DateAsDateOnly = new DateOnly(2026, 11, 8) };

bool complete = start.IsComplete;   // false: no time yet
DateTime? saved = start;            // 2026-11-08 00:00:00
```

Nothing here registers itself. In a .NET MAUI application, `UseSumireCraftCore()` in
[SumireCraft.Maui.Core](https://www.nuget.org/packages/SumireCraft.Maui.Core) registers the gate and
the sink; anywhere else, register the ones you use:

```csharp
using SumireCraft.Exceptions;
using SumireCraft.Gates;

services.AddSingleton<IBusyGate, BusyGate>();
services.AddSingleton<IExceptionSink, ExceptionSink>();
services.AddSingleton<IExceptionHandler, MyExceptionHandler>();   // your own
```

## Documentation

- [README on GitHub](https://github.com/startbits/SumireCraft.Maui#readme)
- [Changelog](https://github.com/startbits/SumireCraft.Maui/blob/main/CHANGELOG.md)
- [Issues](https://github.com/startbits/SumireCraft.Maui/issues)
- [Security policy](https://github.com/startbits/SumireCraft.Maui/blob/main/SECURITY.md) -- a
  security problem is reported privately, not in an issue
