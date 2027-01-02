using CoreGraphics;
using Microsoft.Maui.Platform;
using UIKit;

namespace SumireCraft.Maui.Controls;

// On iOS and Mac Catalyst the field is a button of the library's own, ChooserButton, which draws the
// border and keeps the text off it.
internal sealed partial class ChooserFieldHandler
{
    // The room kept above and below the text, about what makes a field as high as a text field in its
    // box.
    private const double AboveAndBelow = 7;

    // Where a text field's text starts: in its own box, under a line alone, and inside a border down
    // that side, where the library keeps an SmrEntry's text off it by as much (BorderAttachment).
    private const double InTheBox = 7;
    private const double PastABorder = 8;

    private readonly PressListener _listener = new();

    /// <inheritdoc/>
    protected override ChooserButton CreatePlatformView() => new(CGRect.Empty);

    partial void ConnectButton(ChooserButton button)
    {
        _listener.Handler = new WeakReference<ChooserFieldHandler>(this);
        button.TouchUpInside += _listener.OnTouchUpInside;
        button.AccessoryClicked += _listener.OnAccessoryClicked;
    }

    partial void DisconnectButton(ChooserButton button)
    {
        button.TouchUpInside -= _listener.OnTouchUpInside;
        button.AccessoryClicked -= _listener.OnAccessoryClicked;
    }

    // The size .NET MAUI gives an Entry that has none here, larger than the font manager's own: 17
    // points against 14, seen on iOS with .NET MAUI 10.0.20.
    static partial void GetDefaultFontSize(IFontManager fonts, ref double size) => size = UIFont.LabelFontSize;

    partial void ShowFont() => PlatformView.ShowFont(FontFor(((ITextStyle)VirtualView).Font));

    partial void ShowText()
    {
        var own = VirtualView.ShowsPlaceholder ? UIColor.PlaceholderText : UIColor.Label;
        PlatformView.ShowText(VirtualView.ShownText, VirtualView.ShownColor?.ToPlatform() ?? Now(own));
    }

    partial void ShowFill() => MapBackground(this, VirtualView);

    partial void ShowAccessories() => PlatformView.ShowAccessories(_accessories, _leading, look => FontFor(look.Font));

    partial void ShowBox()
    {
        var given = InputBorder.LookOf(VirtualView);
        var flow = ((IVisualElementController)VirtualView).EffectiveFlowDirection;
        var padding = VirtualView.Padding ?? EntryPadding(given);
        if (_accessories.Count > 0)
        {
            padding.Right = PlatformView.AccessoryRoom;
        }

        if (_leading is not null)
        {
            padding.Left = PlatformView.LeadingRoom;
        }

        var look = given ?? default;
        var room = new Thickness(
            look.Thickness.Left + padding.Left,
            look.Thickness.Top + padding.Top,
            look.Thickness.Right + padding.Right,
            look.Thickness.Bottom + padding.Bottom);

        // UIKit draws a layer's path, and keeps the room round a title, where it is told, so a field laid
        // out right to left is told so.
        PlatformView.ShowBox(
            look.LaidOut(flow),
            look.Color?.ToPlatform() ?? Now(UIColor.Label),
            (look with { Thickness = room }).LaidOut(flow).Thickness,
            flow.HasFlag(EffectiveFlowDirection.RightToLeft),
            VirtualView.HasAccessories);
    }

    private UIFont FontFor(Microsoft.Maui.Font font) =>
        MauiContext!.Services.GetRequiredService<IFontManager>().GetFont(font, UIFont.LabelFontSize);

    private static Thickness EntryPadding(BorderLook? look)
    {
        double Side(double thickness) => look is null ? InTheBox : thickness > 0 ? PastABorder : 0;

        return new Thickness(Side(look?.Thickness.Left ?? 0), AboveAndBelow, Side(look?.Thickness.Right ?? 0), AboveAndBelow);
    }

    // The platform's own colour, or while the field is disabled the one UIKit gives a disabled
    // button's title.
    private UIColor Now(UIColor own) => VirtualView.IsEnabled ? own : UIColor.TertiaryLabel;

    // Hears the button for its handler, and holds the handler weakly: the button is a native object,
    // and one that holds the handler that holds it keeps both alive for good.
    private sealed class PressListener
    {
        public WeakReference<ChooserFieldHandler>? Handler { get; set; }

        public void OnTouchUpInside(object? sender, EventArgs e)
        {
            if (Handler?.TryGetTarget(out var handler) == true)
            {
                handler.VirtualView.SendClicked();
            }
        }

        public void OnAccessoryClicked(int number)
        {
            if (Handler?.TryGetTarget(out var handler) == true)
            {
                handler.VirtualView.SendAccessoryClicked(number);
            }
        }
    }
}
