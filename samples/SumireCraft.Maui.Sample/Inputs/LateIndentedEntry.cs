using Microsoft.Maui.Handlers;
using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.Sample.Inputs;

/// <summary>
/// An entry whose text the application moves in as far as <see cref="IndentedEntry"/>'s, from the
/// entry itself once its handler has changed rather than through a mapper.
/// </summary>
public class LateIndentedEntry : SmrEntry
{
    /// <inheritdoc/>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

#if ANDROID || IOS || MACCATALYST || WINDOWS
        if (Handler is IEntryHandler handler)
        {
            IndentedEntry.MakeRoom(handler);
        }
#endif
    }
}
