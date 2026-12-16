using Microsoft.Maui.Handlers;
using SumireCraft.Maui.Controls;
#if ANDROID
using Microsoft.Maui.Platform;
#endif

namespace SumireCraft.Maui.Sample.Inputs;

/// <summary>
/// An entry with marks of the application's own beside its text, put there through the entry
/// handler's mapper as an icon would be, and kept inside a border by the library. A blue mark before
/// the text, always shown, on Android, iOS and Mac Catalyst; on iOS and Mac Catalyst also a green
/// one after it, shown while the entry is being edited, for which Android has no setting of its own.
/// </summary>
/// <remarks>
/// <para>
/// Windows has no place for an icon in its text box: an application there puts the icon beside the
/// entry, outside it, rather than in it.
/// </para>
/// <para>
/// On Android the mark is a compound drawable, where .NET MAUI puts an entry's clear button too. An
/// entry that asks for a clear button loses the mark as it takes the focus, and does not get it back;
/// one that asks for none keeps it (.NET MAUI 10.0.20, an Android 16 emulator). So an entry of this
/// kind asks for a clear button on iOS and Mac Catalyst alone, as the sample's does.
/// </para>
/// </remarks>
public class IconEntry : SmrEntry
{
    /// <summary>
    /// Adds the mapping to every entry's handler. It puts the marks into entries of this type alone.
    /// </summary>
    public static void AddMapping() =>
        EntryHandler.Mapper.AppendToMapping(nameof(IconEntry), (handler, entry) =>
        {
#if ANDROID
            if (entry is IconEntry)
            {
                // A drawable at the start: the left laid out left to right, the right laid out right
                // to left. Android keeps it off the edge by the room the input already keeps its
                // text in by, and a border adds its thickness to that room; six units are kept
                // between the mark and the text.
                var edit = handler.PlatformView;
                edit.SetCompoundDrawablesRelativeWithIntrinsicBounds(Mark(edit.Context!, Android.Graphics.Color.Blue), null, null, null);
                edit.CompoundDrawablePadding = Pixels(edit.Context!, 6);
            }
#elif IOS || MACCATALYST
            if (entry is IconEntry)
            {
                var field = handler.PlatformView;
                field.LeftView = Mark(UIKit.UIColor.Blue);
                field.LeftViewMode = UIKit.UITextFieldViewMode.Always;
                field.RightView = Mark(UIKit.UIColor.FromRGB(0, 128, 0));
                field.RightViewMode = UIKit.UITextFieldViewMode.WhileEditing;
            }
#endif
        });

#if ANDROID
    // A mark twelve units square.
    private static Android.Graphics.Drawables.GradientDrawable Mark(Android.Content.Context context, Android.Graphics.Color colour)
    {
        var mark = new Android.Graphics.Drawables.GradientDrawable();
        mark.SetColor(colour);
        mark.SetSize(Pixels(context, 12), Pixels(context, 12));
        return mark;
    }

    private static int Pixels(Android.Content.Context context, double units) => (int)Math.Round(context.ToPixels(units));
#elif IOS || MACCATALYST
    // A mark twelve points square in the middle of a view twenty-four points wide, which keeps it six
    // points off whatever is at either side.
    private static UIKit.UIView Mark(UIKit.UIColor colour)
    {
        var view = new UIKit.UIView(new CoreGraphics.CGRect(0, 0, 24, 12));
        view.AddSubview(new UIKit.UIView(new CoreGraphics.CGRect(6, 0, 12, 12)) { BackgroundColor = colour });
        return view;
    }
#endif
}
