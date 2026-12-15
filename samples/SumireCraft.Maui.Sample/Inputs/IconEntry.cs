using Microsoft.Maui.Handlers;
using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.Sample.Inputs;

/// <summary>
/// An entry with views of the application's own at the sides of its text on iOS and Mac Catalyst,
/// put there through the entry handler's mapper as an icon would be: a blue mark before the text,
/// always shown, and a green one after it, shown while the entry is being edited. A border keeps
/// both inside it. Android and Windows show an icon in an input otherwise, and this one shows none
/// there.
/// </summary>
public class IconEntry : SmrEntry
{
    /// <summary>
    /// Adds the mapping to every entry's handler. It puts the marks into entries of this type alone.
    /// </summary>
    public static void AddMapping() =>
        EntryHandler.Mapper.AppendToMapping(nameof(IconEntry), (handler, entry) =>
        {
#if IOS || MACCATALYST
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

#if IOS || MACCATALYST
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
