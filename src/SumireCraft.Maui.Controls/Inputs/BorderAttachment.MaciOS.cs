using CoreAnimation;
using Foundation;
using Microsoft.Maui.Graphics.Platform;
using Microsoft.Maui.Platform;
using UIKit;
using RectF = Microsoft.Maui.Graphics.RectF;

namespace SumireCraft.Maui.Controls;

// iOS draws an Entry and the three pickers as a UITextField, with a rounded box of its own, and an
// Editor as a UITextView, with none. Mac Catalyst does the same but for the date and time pickers,
// which .NET MAUI draws there as a UIDatePicker, a compact pill whose look is the system's: those two
// are left alone on Mac Catalyst. The border is a layer of the library's own over the view, and a
// text field's box is taken away while it is there. Rounded corners clip the view, background
// included, to its outline. Both are put back in place whenever the view's layer changes its bounds:
// .NET MAUI tells the input its new size before it gives the platform view its new frame, and a text
// view scrolls its layers with its text by moving its bounds.
internal sealed partial class BorderAttachment
{
    private CAShapeLayer? _border;

    // The outline the view is clipped to while a corner is rounded.
    private CAShapeLayer? _clip;

    // How far the text keeps from a border down a side, past the border itself: about what the text
    // field's own box kept it from its edge.
    private const double SideGap = 8;

    // The box the text field had before its border was drawn, given back when it no longer is.
    private UITextBorderStyle? _originalBorder;

    // What the application has at the text field's sides, given back with its box: what the field
    // held before, or what the application put there since.
    private (UIView? Left, UITextFieldViewMode LeftMode, UIView? Right, UITextFieldViewMode RightMode) _applicationSides;

    // The room kept at each side while a border runs down it, holding the application's view there
    // while that is shown.
    private UIView? _leftRoom;
    private UIView? _rightRoom;

    // Whether the side after the text is left to UIKit's clear button now, rather than kept as a room.
    private bool _clearButtonsTurn;

    // Watches the bounds of the view's layer, to keep the border in place.
    private IDisposable? _bounds;

    partial void Apply(object platformView, BorderLook look)
    {
        if (platformView is not UIView view || view is UIDatePicker)
        {
            return;
        }

        if (view is UITextField field)
        {
            if (_originalBorder is null)
            {
                _originalBorder = field.BorderStyle;
                field.BorderStyle = UITextBorderStyle.None;
                field.EditingDidBegin += OnEditingChanged;
                field.EditingDidEnd += OnEditingChanged;
                field.EditingChanged += OnTextChanged;
            }

            KeepTextOffTheSides(field, look.Thickness);
        }

        if (_border is null || !ReferenceEquals(_border.SuperLayer, view.Layer))
        {
            _border?.RemoveFromSuperLayer();
            _bounds?.Dispose();
            _border = new CAShapeLayer { FillRule = CAShapeLayer.FillRuleEvenOdd };
            view.Layer.AddSublayer(_border);
            _bounds = view.Layer.AddObserver("bounds", NSKeyValueObservingOptions.New, _ => Place(view));
        }

        var color = look.Color?.ToPlatform() ?? TextColor(view) ?? UIColor.Label;
        _border.FillColor = color.CGColor;
        Place(view);
    }

    partial void Redraw(object platformView, BorderLook look)
    {
        if (platformView is UIView view)
        {
            if (view is UITextField field && _originalBorder is not null)
            {
                KeepTextOffTheSides(field, look.Thickness);
            }

            Place(view);
        }
    }

    partial void Restore(object platformView)
    {
        _bounds?.Dispose();
        _bounds = null;
        _border?.RemoveFromSuperLayer();
        _border = null;

        if (platformView is UIView view && _clip is not null && ReferenceEquals(view.Layer.Mask, _clip))
        {
            view.Layer.Mask = null;
        }

        _clip = null;

        if (platformView is UITextField field && _originalBorder is { } border)
        {
            field.EditingDidBegin -= OnEditingChanged;
            field.EditingDidEnd -= OnEditingChanged;
            field.EditingChanged -= OnTextChanged;
            field.BorderStyle = border;
            TakeTheApplicationsSides(field);
            (field.LeftView, field.LeftViewMode, field.RightView, field.RightViewMode) = _applicationSides;
        }

        _originalBorder = null;
        _applicationSides = default;
        _leftRoom = null;
        _rightRoom = null;
        _clearButtonsTurn = false;
    }

    // An application view shown only while the field is being edited, or only while it is not, comes
    // and goes with the editing, and the room at its side with it.
    private void OnEditingChanged(object? sender, EventArgs e)
    {
        if (sender is UITextField field && ReferenceEquals(field, _platformView) && _originalBorder is not null)
        {
            KeepTextOffTheSides(field, Look.Thickness);
        }
    }

    // The clear button comes when the first letter is typed and goes with the last, or when it is
    // pressed, and the side after the text is handed over with it. Text the application sets while
    // the field is being edited is seen at the next letter typed: UIKit says nothing of it.
    private void OnTextChanged(object? sender, EventArgs e)
    {
        if (sender is UITextField field && ReferenceEquals(field, _platformView) && _originalBorder is not null
            && ClearButtonsTurn(field, field.IsEditing) != _clearButtonsTurn)
        {
            KeepTextOffTheSides(field, Look.Thickness);
        }
    }

    // Taking the text field's box away also takes away the room it kept between its edge and the
    // text, which a line under the text does not miss but a border down a side does: the text would
    // run onto it. A view at each such side keeps the text off by the border and a gap; where the
    // application put a view of its own at that side -- an icon, through a handler's mapper -- the
    // room holds it, past the border, shown when the application asked for it to be, and the text
    // keeps off by the border and that view, as on Android it keeps off by the border and the
    // application's padding. UIKit shows the left view at the side the text starts from, which is
    // the right of a field laid out right to left, and the thickness given for the left is that
    // side's too (BorderLook.LaidOut).
    //
    // UIKit shows no clear button while a right view is shown, and the clear button sits at the same
    // side. So while the clear button would be shown, that side is the application's again, as it
    // would be with no border there, and the clear button keeps the text off the border instead.
    private void KeepTextOffTheSides(UITextField field, Thickness thickness)
    {
        TakeTheApplicationsSides(field);
        var rightToLeft = (((IVisualElementController)_view).EffectiveFlowDirection & EffectiveFlowDirection.RightToLeft) != 0;
        var editing = field.IsEditing;
        _clearButtonsTurn = ClearButtonsTurn(field, editing);

        if (thickness.Left > 0)
        {
            _leftRoom ??= [];
            Fit(_leftRoom, _applicationSides.Left, Shows(_applicationSides.LeftMode, editing), thickness.Left, borderAtTheLeft: !rightToLeft);
            field.LeftView = _leftRoom;
            field.LeftViewMode = UITextFieldViewMode.Always;
        }
        else
        {
            (field.LeftView, field.LeftViewMode) = (_applicationSides.Left, _applicationSides.LeftMode);
        }

        if (thickness.Right > 0 && !_clearButtonsTurn)
        {
            _rightRoom ??= [];
            Fit(_rightRoom, _applicationSides.Right, Shows(_applicationSides.RightMode, editing), thickness.Right, borderAtTheLeft: rightToLeft);
            field.RightView = _rightRoom;
            field.RightViewMode = UITextFieldViewMode.Always;
        }
        else
        {
            (field.RightView, field.RightViewMode) = (_applicationSides.Right, _applicationSides.RightMode);
        }

        // The field lays its sides out again only when told, and a room may have changed its size.
        field.SetNeedsLayout();
    }

    // What sits at a side now and is not the room kept here is the application's: what the field held
    // before its border was drawn, or what the application put there since, through a handler's
    // mapper, say. A view put there while a room was shown is seen the next time the border is drawn,
    // the field changes its size or its editing begins or ends; until then it is drawn where UIKit
    // puts it, at the field's edge. A mode set alone while a room is shown is not seen: the room's
    // own mode, Always, cannot be told from one the application set, so a view and its mode are set
    // again together (the README says so).
    private void TakeTheApplicationsSides(UITextField field)
    {
        if (_leftRoom is null || !ReferenceEquals(field.LeftView, _leftRoom))
        {
            (_applicationSides.Left, _applicationSides.LeftMode) = (field.LeftView, field.LeftViewMode);
        }

        if (_rightRoom is null || !ReferenceEquals(field.RightView, _rightRoom))
        {
            (_applicationSides.Right, _applicationSides.RightMode) = (field.RightView, field.RightViewMode);
        }
    }

    // Sizes a room for a border of the thickness given and what the application has at that side:
    // the border and its view, at the side away from the border, while the view is shown; the border
    // and a gap while it is not. A room is laid out by its frames, which UIKit does not mirror, so
    // the side the border is at is told. A view with no size of its own takes no room, and the gap is
    // kept in its place: one sized by Auto Layout constraints has none before it is first laid out,
    // and a frame set here may be overridden by its constraints after (the README says to give it a
    // frame).
    private static void Fit(UIView room, UIView? own, bool shown, double thickness, bool borderAtTheLeft)
    {
        var size = SizeOf(own);
        if (own is null || !shown || size.Width <= 0)
        {
            if (own is not null && ReferenceEquals(own.Superview, room))
            {
                own.RemoveFromSuperview();
            }

            room.Frame = new CoreGraphics.CGRect(0, 0, thickness + SideGap, 1);
            return;
        }

        if (!ReferenceEquals(own.Superview, room))
        {
            room.AddSubview(own);
        }

        own.Frame = new CoreGraphics.CGRect(borderAtTheLeft ? thickness : 0, 0, size.Width, size.Height);
        room.Frame = new CoreGraphics.CGRect(0, 0, thickness + size.Width, size.Height);
    }

    // The size of the application's view: its frame, or, when it was given none, the size it says
    // fits it. Only a frame is promised in the README; the rest is a fallback, not measured.
    private static CoreGraphics.CGSize SizeOf(UIView? own)
    {
        if (own is null)
        {
            return CoreGraphics.CGSize.Empty;
        }

        var size = own.Frame.Size;
        return size.Width > 0 && size.Height > 0 ? size : own.SizeThatFits(CoreGraphics.CGSize.Empty);
    }

    // Whether UIKit would show a side view in the mode given, as the field is now.
    private static bool Shows(UITextFieldViewMode mode, bool editing) => mode switch
    {
        UITextFieldViewMode.Always => true,
        UITextFieldViewMode.WhileEditing => editing,
        UITextFieldViewMode.UnlessEditing => !editing,
        _ => false,
    };

    // Whether UIKit would show the clear button, as the field is now: it shows one only over text,
    // and never while the application's view at that side is shown.
    private bool ClearButtonsTurn(UITextField field, bool editing) =>
        !string.IsNullOrEmpty(field.Text)
        && Shows(field.ClearButtonMode, editing)
        && !(_applicationSides.Right is not null && Shows(_applicationSides.RightMode, editing));

    private static UIColor? TextColor(UIView view) => view switch
    {
        UITextField field => field.TextColor,
        UITextView text => text.TextColor,
        _ => null,
    };

    private static bool IsRounded(CornerRadius radius) =>
        radius.TopLeft > 0 || radius.TopRight > 0 || radius.BottomLeft > 0 || radius.BottomRight > 0;

    // Over what the view shows: its bounds, which for a text view that has scrolled start where its
    // content is scrolled to. The paths are drawn from the layer's own corner.
    private void Place(UIView view)
    {
        if (_border is null)
        {
            return;
        }

        var bounds = view.Bounds;
        var local = new RectF(0, 0, (float)bounds.Width, (float)bounds.Height);

        // UIKit draws a layer's path where it is told, so a border laid out right to left is told so.
        var look = Look.LaidOut(((IVisualElementController)_view).EffectiveFlowDirection);

        CATransaction.Begin();
        CATransaction.DisableActions = true;

        _border.Frame = bounds;
        _border.Path = BorderGeometry.Ring(local, look, 1).AsCGPath();

        if (IsRounded(look.CornerRadius))
        {
            _clip ??= new CAShapeLayer();
            _clip.Frame = bounds;
            _clip.Path = BorderGeometry.Fill(local, look, 1).AsCGPath();
            view.Layer.Mask = _clip;
        }
        else if (_clip is not null)
        {
            if (ReferenceEquals(view.Layer.Mask, _clip))
            {
                view.Layer.Mask = null;
            }

            _clip = null;
        }

        CATransaction.Commit();
    }
}
