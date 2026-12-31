#if ANDROID
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
#endif

namespace SumireCraft.Maui.Sample.Inputs;

/// <summary>
/// An <see cref="IndentedEntry"/> whose text the application moves in, on Android, from its start
/// rather than its left: from the right, laid out right to left.
/// </summary>
public class StartIndentedEntry : IndentedEntry
{
#if ANDROID
    /// <inheritdoc/>
    protected override void OnMapped(IEntryHandler handler)
    {
        var edit = handler.PlatformView;
        if (edit.Context is { } context)
        {
            edit.SetPaddingRelative((int)Math.Round(context.ToPixels(Indent)), edit.PaddingTop, edit.PaddingEnd, edit.PaddingBottom);
        }
    }
#endif
}
