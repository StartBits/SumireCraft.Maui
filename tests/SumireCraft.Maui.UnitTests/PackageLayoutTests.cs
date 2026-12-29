using System.Reflection;

namespace SumireCraft.Maui.UnitTests;

// Which of the two Cores holds a public type, and in which namespace. Applications write both, so
// neither changes within a major version. A type that needs no .NET MAUI goes in SumireCraft.Core
// and has no "Maui" in its namespace, whichever of the two it is in; a new public type fails the
// test for its package until it is listed here, which is the moment to ask where it belongs.
public class PackageLayoutTests
{
    private const string SharedCore = "SumireCraft.Core";
    private const string MauiCore = "SumireCraft.Maui.Core";
    private const string Controls = "SumireCraft.Maui.Controls";

    [Fact]
    public void SumireCraftCore_HoldsWhatNeedsNoMaui() =>
        AssertPublicTypes(
            SharedCore,
            "SumireCraft.Badges.BadgeCounter",
            "SumireCraft.DateTimes.DateTimeInput",
            "SumireCraft.DateTimes.DateTimeInputExtensions",
            "SumireCraft.Exceptions.ExceptionOrigin",
            "SumireCraft.Exceptions.ExceptionReport",
            "SumireCraft.Exceptions.ExceptionSink",
            "SumireCraft.Exceptions.IExceptionHandler",
            "SumireCraft.Exceptions.IExceptionSink",
            "SumireCraft.Gates.BusyGate",
            "SumireCraft.Gates.BusyTimeoutException",
            "SumireCraft.Gates.BusyWatchdog",
            "SumireCraft.Gates.IBusyGate",
            "SumireCraft.Lifetime.WeakReferenceList`1",
            "SumireCraft.Taps.ITapTrigger",
            "SumireCraft.Taps.TapMatch",
            "SumireCraft.Taps.TapSequence",
            "SumireCraft.Taps.TapTriggeredEventArgs");

    [Fact]
    public void MauiCore_HoldsWhatPlugsIntoMaui() =>
        AssertPublicTypes(
            MauiCore,
            "SumireCraft.Exceptions.LoggingExceptionHandler",
            "SumireCraft.Exceptions.SumireCraftExceptions",
            "SumireCraft.Maui.AppBuilderExtensions",
            "SumireCraft.Maui.BindingContextExtensions",
            "SumireCraft.Maui.Lifetime.HandlerLifecycleExtensions",
            "SumireCraft.Maui.SumireCraftOptions");

    // An internal type left behind in one of these would keep the namespace alive, and the using of
    // an application moving from 1.x would then be accepted while every type it was for is missing.
    [Theory]
    [InlineData("SumireCraft.Maui.Badges")]
    [InlineData("SumireCraft.Maui.Exceptions")]
    [InlineData("SumireCraft.Maui.Gates")]
    [InlineData("SumireCraft.Maui.Taps")]
    public void TheNamespacesOf1x_AreGone(string name) =>
        Assert.DoesNotContain(
            new[] { SharedCore, MauiCore, Controls }.SelectMany(assembly => Assembly.Load(assembly).GetTypes()),
            type => type.Namespace == name);

    private static void AssertPublicTypes(string assembly, params string[] expected) =>
        Assert.Equal(
            expected.Order(StringComparer.Ordinal),
            Assembly.Load(assembly).GetExportedTypes().Select(type => type.FullName!).Order(StringComparer.Ordinal));
}
