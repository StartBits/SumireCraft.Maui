using Android.Content.Res;
using Android.Graphics.Drawables;
using Android.Text;
using Android.Util;
using Android.Views;
using Microsoft.Maui.Platform;
using AColor = Android.Graphics.Color;
using Attribute = Android.Resource.Attribute;
using Paint = Android.Graphics.Paint;
using TextAlignment = Android.Views.TextAlignment;

namespace SumireCraft.Maui.Controls;

// On Android the field is a button without the look of one: made with no style, it has no background,
// no capitals and no smallest size, and is still a button to TalkBack. What it has instead is a ripple
// over the application's background and the border, kept inside the border's corners.
internal sealed partial class ChooserFieldHandler
{
    // The room an EditText keeps round its text, in device-independent units, for the text to start
    // where an SmrEntry's does.
    private static readonly Thickness EntryRoom = new(4, 10, 4, 11);

    /// <inheritdoc/>
    public override void PlatformArrange(Rect frame)
    {
        // A TextView lays its text out as it is measured. Measured for as much room as it could have, it
        // would put text laid out right to left where that room ends, so it is measured again for the
        // room it was given, as .NET MAUI does for its own.
        if (frame is { Width: >= 0, Height: >= 0 })
        {
            PlatformView.Measure(Exactly(frame.Width), Exactly(frame.Height));
        }

        base.PlatformArrange(frame);
    }

    /// <inheritdoc/>
    protected override ChooserButton CreatePlatformView()
    {
        var button = new ChooserButton(Context)
        {
            Clickable = true,
            Focusable = true,
            Ellipsize = TextUtils.TruncateAt.End,

            // Gravity alone puts Latin text at the left of a field laid out right to left.
            Gravity = GravityFlags.Start | GravityFlags.CenterVertical,
            TextAlignment = TextAlignment.ViewStart,
        };
        button.SetMaxLines(1);

        return button;
    }

    partial void ConnectButton(ChooserButton button)
    {
        button.Click += OnClick;
        button.AccessoryClicked += OnAccessoryClicked;
    }

    partial void DisconnectButton(ChooserButton button)
    {
        button.Click -= OnClick;
        button.AccessoryClicked -= OnAccessoryClicked;
    }

    static partial void GetDefaultFontSize(IFontManager fonts, ref double size) => size = fonts.DefaultFontSize;

    partial void ShowFont() => PlatformView.UpdateFont(VirtualView, Fonts);

    partial void ShowText()
    {
        PlatformView.Text = VirtualView.ShownText;

        if (VirtualView.ShownColor is { } color)
        {
            PlatformView.SetTextColor(color.ToPlatform());
        }
        else
        {
            PlatformView.SetTextColor(ThemeColors(VirtualView.ShowsPlaceholder ? Attribute.TextColorHint : Attribute.TextColorPrimary));
        }
    }

    // ShowFill is left out here: the background is drawn with the border.

    partial void ShowAccessories()
    {
        var first = PlatformView.ShowAccessories(
            [.. _accessories.Select(Draw)],
            _leading is null ? null : Draw(_leading),
            new AColor(ThemeColors(Attribute.ColorControlHighlight).DefaultColor));

        // .NET MAUI's own accessibility delegate, which carries the field's description, wraps the one
        // that is there when it is made, so it is made again round the accessories'.
        if (first)
        {
            UpdateValue(nameof(IView.Semantics));
        }
    }

    partial void ShowBox()
    {
        var given = InputBorder.LookOf(VirtualView) ?? default;

        // Android draws the sides where it is told, so a border laid out right to left is told so.
        var look = given.LaidOut(((IVisualElementController)VirtualView).EffectiveFlowDirection);
        var density = Context.ToPixels(1);
        var box = new BorderDrawable(((IView)VirtualView).Background.ToDrawable(Context), look, LineColor(given), density);
        var inside = new BorderDrawable(new ColorDrawable(AColor.White), look, AColor.White, density);
        PlatformView.Background = new RippleDrawable(ThemeColors(Attribute.ColorControlHighlight), box, inside);

        // Counted from the text's start and end, for Android to turn with the layout, and given after
        // the background, which can bring a padding of its own.
        var padding = VirtualView.Padding ?? EntryPadding(given.Thickness);
        if (_accessories.Count > 0)
        {
            padding.Right = PlatformView.AccessoryRoom;
        }

        if (_leading is not null)
        {
            padding.Left = PlatformView.LeadingRoom;
        }

        PlatformView.SetPaddingRelative(
            Pixels(given.Thickness.Left + padding.Left),
            Pixels(given.Thickness.Top + padding.Top),
            Pixels(given.Thickness.Right + padding.Right),
            Pixels(given.Thickness.Bottom + padding.Bottom));
        PlatformView.PlaceInside(look.Thickness, ((IVisualElementController)VirtualView).EffectiveFlowDirection.HasFlag(EffectiveFlowDirection.RightToLeft));
    }

    private IFontManager Fonts => MauiContext!.Services.GetRequiredService<IFontManager>();

    private void OnClick(object? sender, EventArgs e) => VirtualView.SendClicked();

    private void OnAccessoryClicked(int number) => VirtualView.SendAccessoryClicked(number);

    private DrawnAccessory Draw(AccessoryLook look)
    {
        var size = Fonts.GetFontSize(look.Font);
        var paint = new Paint
        {
            AntiAlias = true,
            Color = look.Color?.ToPlatform() ?? new AColor(ThemeColors(Attribute.TextColorPrimary).DefaultColor),
            TextSize = TypedValue.ApplyDimension(size.Unit, size.Value, Context.Resources!.DisplayMetrics),
        };
        paint.SetTypeface(Fonts.GetTypeface(look.Font));

        return new DrawnAccessory(look, paint, look.BoxWith(Context.FromPixels(paint.MeasureText(look.Glyph))));
    }

    // An SmrEntry's border down a side moves its text in by as much. One above or below the text lies in
    // the room that is there anyway.
    private static Thickness EntryPadding(Thickness border) => new(
        EntryRoom.Left,
        Math.Max(0, EntryRoom.Top - border.Top),
        EntryRoom.Right,
        Math.Max(0, EntryRoom.Bottom - border.Bottom));

    private AColor LineColor(BorderLook look)
    {
        if (look.Color is { } color)
        {
            return color.ToPlatform();
        }

        var colors = ThemeColors(Attribute.TextColorPrimary);

        return VirtualView.IsEnabled
            ? new AColor(colors.DefaultColor)
            : new AColor(colors.GetColorForState([-Attribute.StateEnabled], new AColor(colors.DefaultColor)));
    }

    // Colours the theme names, each with those of its states.
    private ColorStateList ThemeColors(int attribute)
    {
        var values = Context.ObtainStyledAttributes([attribute]);
        try
        {
            return values.GetColorStateList(0) ?? ColorStateList.ValueOf(AColor.Gray);
        }
        finally
        {
            values.Recycle();
        }
    }

    private int Exactly(double units) => Android.Views.View.MeasureSpec.MakeMeasureSpec((int)Context.ToPixels(units), MeasureSpecMode.Exactly);

    private int Pixels(double units) => (int)Math.Round(Context.ToPixels(units));
}
