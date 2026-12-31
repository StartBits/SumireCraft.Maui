using CoreAnimation;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Graphics.Platform;
using UIKit;
using RectF = Microsoft.Maui.Graphics.RectF;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// The button a <see cref="SmrChooserField"/> is on iOS and Mac Catalyst: a line of text at its start,
/// and a border of the library's.
/// </summary>
/// <remarks>
/// It holds nothing of the field's but what it draws. A native object that held the field would keep
/// both alive for good.
/// </remarks>
internal sealed class ChooserButton : UIButton
{
    // How much of the text is left while the button is pressed, as a button of the system's own type
    // has it. This type fades nothing by itself.
    private const float Pressed = 0.2f;

    private readonly CAShapeLayer _border = new() { FillRule = CAShapeLayer.FillRuleEvenOdd };

    // The outline the button is clipped to while a corner is rounded.
    private CAShapeLayer? _clip;

    private BorderLook _look;

    private UIColor _color = UIColor.Label;

    // What is kept free of text at each side, the border included.
    private Thickness _room;

    /// <summary>
    /// Makes a button that shows nothing yet.
    /// </summary>
    public ChooserButton(CGRect frame)
        : base(frame)
    {
        HorizontalAlignment = UIControlContentHorizontalAlignment.Leading;
        TitleLabel.LineBreakMode = UILineBreakMode.TailTruncation;
        Layer.AddSublayer(_border);
    }

    /// <inheritdoc/>
    public override bool Highlighted
    {
        get => base.Highlighted;
        set
        {
            base.Highlighted = value;
            TitleLabel.Alpha = value ? Pressed : 1;
        }
    }

    /// <inheritdoc/>
    public override CGSize IntrinsicContentSize => SizeThatFits(new CGSize(nfloat.MaxValue, nfloat.MaxValue));

    /// <summary>
    /// Shows the text given in the colour given, pressed, disabled or neither.
    /// </summary>
    public void ShowText(string text, UIColor color)
    {
        SetTitle(text, UIControlState.Normal);
        SetTitleColor(color, UIControlState.Normal);
        SetTitleColor(color, UIControlState.Highlighted);
        SetTitleColor(color, UIControlState.Disabled);
    }

    /// <summary>
    /// Shows the text in the font given.
    /// </summary>
    public void ShowFont(UIFont font)
    {
        TitleLabel.Font = font;
        SetNeedsLayout();
    }

    /// <summary>
    /// Draws the border given in the colour given, and keeps the room given free of text. Both are
    /// given as they lie on the screen, whichever way the field is laid out.
    /// </summary>
    public void ShowBox(BorderLook look, UIColor color, Thickness room)
    {
        _look = look;
        _color = color;
        _room = room;
        SetNeedsLayout();
    }

    /// <inheritdoc/>
    public override CGRect ContentRectForBounds(CGRect rect) => new(
        rect.X + _room.Left,
        rect.Y + _room.Top,
        Math.Max(0, rect.Width - _room.HorizontalThickness),
        Math.Max(0, rect.Height - _room.VerticalThickness));

    /// <inheritdoc/>
    public override CGSize SizeThatFits(CGSize size)
    {
        var font = TitleLabel.Font;
        using var text = new NSString(CurrentTitle ?? string.Empty);
        var width = Math.Ceiling(text.GetSizeUsingAttributes(new UIStringAttributes { Font = font }).Width) + _room.HorizontalThickness;

        // One line high, whether there is anything to show or not.
        return new CGSize(Math.Min(width, size.Width), Math.Ceiling(font.LineHeight) + _room.VerticalThickness);
    }

    /// <inheritdoc/>
    public override void LayoutSubviews()
    {
        base.LayoutSubviews();

        var bounds = Bounds;
        var local = new RectF(0, 0, (float)bounds.Width, (float)bounds.Height);

        CATransaction.Begin();
        CATransaction.DisableActions = true;

        _border.Frame = bounds;
        _border.Path = BorderGeometry.Ring(local, _look, 1).AsCGPath();

        // A layer's colour does not follow the theme, as a view's does.
        _border.FillColor = _color.GetResolvedColor(TraitCollection).CGColor;

        if (_look.CornerRadius != default)
        {
            _clip ??= new CAShapeLayer();
            _clip.Frame = bounds;
            _clip.Path = BorderGeometry.Fill(local, _look, 1).AsCGPath();
            Layer.Mask = _clip;
        }
        else if (_clip is not null)
        {
            Layer.Mask = null;
            _clip = null;
        }

        CATransaction.Commit();
    }
}
