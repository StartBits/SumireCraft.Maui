using Paint = Android.Graphics.Paint;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// An accessory as a <see cref="ChooserButton"/> draws it.
/// </summary>
internal sealed record DrawnAccessory(AccessoryLook Look, Paint Paint, AccessoryBox Box);
