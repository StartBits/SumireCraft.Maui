using CoreGraphics;
using Foundation;
using Microsoft.Maui.Platform;
using UIKit;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// An accessory of a <see cref="SmrChooserField"/> on iOS and Mac Catalyst, a button beside the
/// field's.
/// </summary>
/// <remarks>
/// It tells the <see cref="ChooserButton"/> it is in of a press, and finds that through UIKit: a field
/// that held it there would keep both alive for good.
/// </remarks>
internal sealed class AccessoryButton : UIButton
{
    // How much is left of one that is pressed, as of the field's text, and of a dimmed one.
    private const float Pressed = 0.2f;
    private const float Dimmed = 0.38f;

    private CGSize _picture;

    private CGPoint _middle;

    private bool _canRun;

    // Whether only a screen reader still has it.
    private bool _showsNothing;

    /// <summary>
    /// Makes an accessory that shows nothing yet.
    /// </summary>
    public AccessoryButton(int number)
        : base(CGRect.Empty)
    {
        Number = number;

        // UIKit lets a view draw past its edges, and a picture can be higher than its field.
        ClipsToBounds = true;
        TitleLabel.LineBreakMode = UILineBreakMode.Clip;
        TouchUpInside += OnTouchUpInside;
    }

    /// <summary>
    /// Gets which of the field's accessories this is.
    /// </summary>
    public int Number { get; }

    /// <inheritdoc/>
    public override bool CanBecomeFocused => !_showsNothing && base.CanBecomeFocused;

    /// <inheritdoc/>
    public override bool Highlighted
    {
        get => base.Highlighted;
        set
        {
            base.Highlighted = value;
            TitleLabel.Alpha = value && _canRun ? Pressed : 1;
        }
    }

    /// <summary>
    /// Shows the accessory given in the font given. Says how wide its picture is.
    /// </summary>
    public double Show(AccessoryLook look, UIFont font)
    {
        _canRun = look.CanRun;
        _showsNothing = false;

        // Of one that is only looked at, the touches are the field's.
        UserInteractionEnabled = look.IsPressable;
        IsAccessibilityElement = look.IsPressable;
        AccessibilityElementsHidden = !look.IsPressable;
        Alpha = look.IsDimmed ? Dimmed : 1;

        TitleLabel.Font = font;
        SetTitle(look.Glyph, UIControlState.Normal);
        SetTitleColor(look.Color?.ToPlatform() ?? UIColor.Label, UIControlState.Normal);
        using var text = new NSString(look.Glyph);
        var size = text.GetSizeUsingAttributes(new UIStringAttributes { Font = font });
        _picture = new CGSize(Math.Ceiling(size.Width), Math.Ceiling(size.Height));

        // Left enabled while its command cannot run, so that the keyboard does not go from it to the field.
        AccessibilityLabel = look.Description;
        AccessibilityIdentifier = look.AutomationId;
        AccessibilityTraits = look.CanRun ? UIAccessibilityTrait.Button : UIAccessibilityTrait.Button | UIAccessibilityTrait.NotEnabled;
        SetNeedsLayout();

        return _picture.Width;
    }

    /// <summary>
    /// Leaves the accessory to a screen reader alone, as one that cannot be pressed, until it is shown again.
    /// </summary>
    public void ShowNothing()
    {
        // It still takes a press, and does nothing with it: the reader's would go on to the field.
        _canRun = false;
        _showsNothing = true;
        SetTitle(string.Empty, UIControlState.Normal);
        AccessibilityTraits = UIAccessibilityTrait.Button | UIAccessibilityTrait.NotEnabled;
    }

    // Called when a screen reader leaves the accessory.
    /// <inheritdoc/>
    public override void AccessibilityElementDidLoseFocus()
    {
        base.AccessibilityElementDidLoseFocus();
        (Superview as ChooserButton)?.SendReaderLeft(this);
    }

    /// <summary>
    /// Places the accessory where the field says, with the middle of its picture there.
    /// </summary>
    public void Place(CGRect frame, CGPoint middle)
    {
        Frame = frame;
        _middle = middle;
        SetNeedsLayout();
    }

    // All of the picture, in a width given that leaves it less room too.
    /// <inheritdoc/>
    public override CGRect TitleRectForContentRect(CGRect rect) =>
        new(_middle.X - (_picture.Width / 2), _middle.Y - (_picture.Height / 2), _picture.Width, _picture.Height);

    private static void OnTouchUpInside(object? sender, EventArgs e)
    {
        if (sender is AccessoryButton { _canRun: true, Superview: ChooserButton field } accessory)
        {
            field.SendAccessoryClicked(accessory.Number);
        }
    }
}
