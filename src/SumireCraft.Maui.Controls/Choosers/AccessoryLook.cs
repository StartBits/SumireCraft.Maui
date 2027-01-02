using Font = Microsoft.Maui.Font;

namespace SumireCraft.Maui.Controls;

// What a platform is told of an accessory that shows: all it needs to draw it, and nothing that holds
// the accessory or its field, which a native object would keep alive for good. Two that are equal are
// drawn alike, so a platform is told only of what changed.
internal sealed record AccessoryLook(
    int Number,
    string Glyph,
    Font Font,
    Color? Color,
    Thickness Margin,
    Thickness Padding,
    double Width,
    bool IsPressable,
    bool CanRun,
    string? Description,
    string? AutomationId)
{
    // The least width of one that can be pressed, unless it was given another: what Apple asks for of
    // anything a finger presses.
    public const double PressableWidth = 44;

    // Whether its picture is paler than its colour: its command cannot run, or the field says so.
    public bool IsDimmed { get; init; } = !CanRun;

    // How wide it is, given how wide the platform finds its picture to be.
    public double WidthWith(double picture) =>
        Width >= 0 ? Width : Math.Max(picture + Padding.HorizontalThickness, IsPressable ? PressableWidth : 0);

    public AccessoryBox BoxWith(double picture) => new(WidthWith(picture), Margin, Padding);
}
