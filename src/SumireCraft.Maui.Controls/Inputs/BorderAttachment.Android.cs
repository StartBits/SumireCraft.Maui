using Android.Graphics.Drawables;
using Android.Widget;
using Microsoft.Maui.Platform;

namespace SumireCraft.Maui.Controls;

// Android draws every input here -- Entry, Editor and the three pickers -- as an EditText standing on
// the Material line, its background. The border is drawn here as a background of the library's own:
// the application's background colour, if it gave one, in the input's outline, and the border over
// it. .NET MAUI leaves a background that is not its own alone, until the application sets a
// background of its own; then it puts back its own over the Material line, and the border is drawn
// again once it has.
internal sealed partial class BorderAttachment
{
    // The background the input had before its border was drawn, given back when it no longer is.
    private Drawable? _original;

    // The background drawn here last, to tell it from one .NET MAUI put in since.
    private Drawable? _drawn;

    // Tells the padding the application gave the input, which is left alone, from the room the
    // Material background keeps between the input's edge and its text.
    private InputPadding? _padding;

    // Whether that padding is counted from the text's start and end, as the application gave it with
    // SetPaddingRelative, rather than from the left and the right.
    private bool _fromTheStart;

    partial void Apply(object platformView, BorderLook look)
    {
        if (platformView is not EditText edit || edit.Context is not { } context)
        {
            return;
        }

        var current = edit.Background;
        if (!ReferenceEquals(current, _drawn))
        {
            _original ??= current;
        }

        // Android draws the sides where it is told, so a border laid out right to left is told so. The
        // left of the one it is given as is the text's start.
        var given = look;
        look = look.LaidOut(((IVisualElementController)_view).EffectiveFlowDirection);
        _padding ??= new InputPadding(RoomOf(context, current));
        var sides = edit.IsPaddingRelative ? given.Thickness : look.Thickness;
        var padding = NextPadding(edit, _padding, Pixels(context, sides.Left), Pixels(context, sides.Right));
        var color = look.Color?.ToPlatform() ?? new Android.Graphics.Color(edit.CurrentTextColor);
        var drawn = new BorderDrawable(FillOf(current), look, color, context.ToPixels(1));

        // The border is drawn inside the input, over the room that kept the text off its edge: a
        // border down a side takes that room by its thickness, and the text moves in by as much. A
        // line under the text, as thin as the Material line, lies where that line did, in room of its
        // own below the text; a thick border at the top or the bottom is left to come nearer the text.
        // A side the application gave a padding of its own keeps that as it is, border and all.
        edit.Background = drawn;
        SetPadding(edit, padding);
        _drawn = drawn;
    }

    partial void Redraw(object platformView, BorderLook look)
    {
        // .NET MAUI puts its own background back as it maps the application's, which it does after
        // this has heard of the change: draw the border once it has, as the border is by then, which
        // a change heard in the meantime may have moved on from the one handed here.
        _view.Dispatcher.Dispatch(() =>
        {
            if (ReferenceEquals(_platformView, platformView))
            {
                Apply(platformView, Look);
            }
        });
    }

    partial void Restore(object platformView)
    {
        if (platformView is EditText edit)
        {
            // Read before the background goes back, which brings the Material background's own padding.
            Sides? padding = _padding is { } known ? NextPadding(edit, known, 0, 0) : null;

            if (ReferenceEquals(edit.Background, _drawn))
            {
                edit.Background = _original;

                // The background given back may be older than the application's now: have .NET MAUI
                // make it again from what the input says. Not when the input is being taken apart, as
                // it is when its page closes: its handler has let go of the platform view by then,
                // and throws when asked to map anything onto it.
                if (_view.Handler is { } handler && ReferenceEquals(handler.PlatformView, platformView))
                {
                    handler.UpdateValue(nameof(IView.Background));
                }
            }

            // The Material background brings its own padding back with it, over one the application
            // gave the input, and .NET MAUI keeps the padding as it is when it puts a background of
            // its own in, the border's room included. So the padding is set whoever's background the
            // input has.
            if (padding is { } sides)
            {
                SetPadding(edit, sides);
            }
        }

        _original = null;
        _drawn = null;
        _padding = null;
        _fromTheStart = false;
    }

    // The application's background, which comes first in the layers .NET MAUI draws an input with
    // over the Material line (an internal type, known here only as layers), or is held by the
    // background drawn here. Nothing when the input has the Material line alone.
    private static Drawable? FillOf(Drawable? background) => background switch
    {
        BorderDrawable drawn => drawn.Fill,
        LayerDrawable { NumberOfLayers: > 0 } layers => layers.GetDrawable(0),
        _ => null,
    };

    // The padding to give the input under a border this thick at each side, counted the way the
    // application counts its own.
    private Sides NextPadding(EditText edit, InputPadding padding, int borderLeft, int borderRight)
    {
        if (edit.IsPaddingRelative != _fromTheStart)
        {
            _fromTheStart = edit.IsPaddingRelative;
            if (edit.LayoutDirection == Android.Views.LayoutDirection.Rtl)
            {
                padding.Turn();
            }
        }

        var now = _fromTheStart
            ? new Sides(edit.PaddingStart, edit.PaddingTop, edit.PaddingEnd, edit.PaddingBottom)
            : new Sides(edit.PaddingLeft, edit.PaddingTop, edit.PaddingRight, edit.PaddingBottom);

        return padding.Next(now, borderLeft, borderRight);
    }

    // Padding given from the text's start is given back that way, for Android to move across when the
    // input turns out to lie in a layout laid out right to left, or is turned round later.
    private void SetPadding(EditText edit, Sides padding)
    {
        if (_fromTheStart)
        {
            edit.SetPaddingRelative(padding.Left, padding.Top, padding.Right, padding.Bottom);
        }
        else
        {
            edit.SetPadding(padding.Left, padding.Top, padding.Right, padding.Bottom);
        }
    }

    // The room the platform keeps for the text, which is what an input's padding is until someone sets
    // another. .NET MAUI's background, over the Material line, says the Material line's (.NET MAUI
    // 10.0.20). A background that keeps none, or none at all where the application took it away, says
    // nothing, and the input's padding may be the application's already: a new input is asked instead.
    private static Sides RoomOf(Android.Content.Context context, Drawable? background)
    {
        using var room = new Android.Graphics.Rect();
        if (background?.GetPadding(room) == true)
        {
            return new Sides(room.Left, room.Top, room.Right, room.Bottom);
        }

        using var plain = new AndroidX.AppCompat.Widget.AppCompatEditText(context);

        return new Sides(plain.PaddingLeft, plain.PaddingTop, plain.PaddingRight, plain.PaddingBottom);
    }

    private static int Pixels(Android.Content.Context context, double units) => (int)Math.Round(context.ToPixels(units));
}
