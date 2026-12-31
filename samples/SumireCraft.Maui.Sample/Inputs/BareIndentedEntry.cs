using Microsoft.Maui.Handlers;

namespace SumireCraft.Maui.Sample.Inputs;

/// <summary>
/// An <see cref="IndentedEntry"/> whose Android background the application takes away as well, as is
/// often done to be rid of the line under the text.
/// </summary>
public class BareIndentedEntry : IndentedEntry
{
    /// <inheritdoc/>
    protected override void OnMapped(IEntryHandler handler)
    {
#if ANDROID
        handler.PlatformView.Background = null;
#endif
        base.OnMapped(handler);
    }
}
