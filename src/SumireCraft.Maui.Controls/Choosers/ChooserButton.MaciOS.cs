using CoreAnimation;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Graphics.Platform;
using UIKit;
using RectF = Microsoft.Maui.Graphics.RectF;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// The button a <see cref="SmrChooserField"/> is on iOS and Mac Catalyst: a line of text at its start,
/// the field's accessories round it, and a border of the library's.
/// </summary>
/// <remarks>
/// It holds nothing of the field's but what it draws. A native object that held the field would keep
/// both alive for good.
/// </remarks>
internal sealed class ChooserButton : UIButton, IUIAccessibilityContainer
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

    private bool _rightToLeft;

    private List<(AccessoryButton Button, AccessoryBox Box, bool IsPressable)> _accessories = [];

    // The one before the text. It is drawn and nothing more: the field beside or under it has its
    // touches, and neither the keyboard nor a screen reader stops on it.
    private (AccessoryButton Button, AccessoryBox Box)? _leading;

    // What the keyboard stops on for the field itself once it has an accessory. UIKit stops on nothing
    // inside a view that takes the focus, so the field gives it up to this, which stands beside the
    // accessories.
    private UIButton? _focus;

    // What a screen reader is given for the field itself once it has an accessory. It stays the same one,
    // as the accessories' buttons do: a reader loses its place when what it is on is replaced.
    private UIAccessibilityElement? _field;

    // What a screen reader has been given in the button's place.
    private NSObject[] _offered = [];

    // An accessory that no longer shows and that a screen reader is still on. Taken away under it, the
    // reader would go on from the top of the window, and on Mac Catalyst it goes nowhere it is told to.
    // So this one stays, with nothing to see or to press, until the reader has left it.
    private AccessoryButton? _leaving;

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

    /// <summary>
    /// Raised with an accessory's number when it is pressed.
    /// </summary>
    public event Action<int>? AccessoryClicked;

    /// <summary>
    /// Gets how much of the width the accessories after the text take.
    /// </summary>
    public double AccessoryRoom => AccessoryRow.RoomOf([.. _accessories.Select(accessory => accessory.Box)]);

    /// <summary>
    /// Gets how much of the width the accessory before the text takes.
    /// </summary>
    public double LeadingRoom => _leading is { } leading ? AccessoryRow.RoomOf([leading.Box]) : 0;

    /// <inheritdoc/>
    public override bool CanBecomeFocused => _focus is null && base.CanBecomeFocused;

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
        SetNeedsLayout();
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
    /// Shows the accessories given in place of those shown, each in the font it is given.
    /// </summary>
    public void ShowAccessories(IReadOnlyList<AccessoryLook> looks, AccessoryLook? leading, Func<AccessoryLook, UIFont> fontFor)
    {
        ShowLeading(leading, fontFor);

        var before = _accessories.ToDictionary(accessory => accessory.Button.Number, accessory => accessory.Button);
        if (_leaving is not null)
        {
            before[_leaving.Number] = _leaving;
            _leaving = null;
        }

        _accessories = [];
        foreach (var look in looks)
        {
            if (!before.Remove(look.Number, out var button))
            {
                button = new AccessoryButton(look.Number);
                AddSubview(button);
            }

            _accessories.Add((button, look.BoxWith(button.Show(look, fontFor(look))), look.IsPressable));
        }

        foreach (var gone in before.Values)
        {
            // A clear mark goes once it is pressed: the keyboard comes from it to the field.
            var focused = gone.Focused;
            if (UIAccessibility.FocusedElement(null) == gone)
            {
                gone.ShowNothing();
                _leaving = gone;
            }
            else
            {
                gone.RemoveFromSuperview();
            }

            if (focused && _focus is not null)
            {
                UIFocusSystem.Create(this)?.RequestFocusUpdate(_focus);
            }
        }

        SetNeedsLayout();
    }

    /// <summary>
    /// Called by an accessory when it is pressed.
    /// </summary>
    public void SendAccessoryClicked(int number) => AccessoryClicked?.Invoke(number);

    /// <summary>
    /// Called by an accessory when a screen reader has left it.
    /// </summary>
    public void SendReaderLeft(AccessoryButton accessory)
    {
        if (accessory == _leaving)
        {
            _leaving = null;
            accessory.RemoveFromSuperview();
            SetNeedsLayout();
        }
    }

    /// <inheritdoc/>
    public override UIView? HitTest(CGPoint point, UIEvent? uievent)
    {
        // A touch on what stands in for the field is one on the field.
        var hit = base.HitTest(point, uievent);

        return hit is not null && hit == _focus ? this : hit;
    }

    /// <summary>
    /// Draws the border given in the colour given, and keeps the room given free of text. Both are
    /// given as they lie on the screen, whichever way the field is laid out. The accessories are not,
    /// and are turned here. <paramref name="hasAccessories"/> is true as well while the field has some
    /// and none of them shows.
    /// </summary>
    public void ShowBox(BorderLook look, UIColor color, Thickness room, bool rightToLeft, bool hasAccessories)
    {
        // Before the first of them shows: a field that gave the focus up while it had it would leave it
        // nowhere, and the next Tab would start again from the top of the window. Asking UIKit to move it
        // over then did not help, so that is still what happens to a field given its first accessory
        // while it has the focus.
        if (hasAccessories && _focus is null)
        {
            _focus = new UIButton(UIButtonType.Custom) { IsAccessibilityElement = false };
            _focus.TouchUpInside += OnFocusPressed;
            InsertSubview(_focus, 0);
        }

        _look = look;
        _color = color;
        _room = room;
        _rightToLeft = rightToLeft;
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

        PlaceAccessories();
        LeaveKeysToWhatHasTheFocus();
        DescribeToScreenReaders();
    }

    private static void OnFocusPressed(object? sender, EventArgs e) =>
        (((UIView?)sender)?.Superview as ChooserButton)?.SendActionForControlEvents(UIControlEvent.TouchUpInside);

    // UIKit has every button listen for the key that presses it through recognizers of its own, and they
    // hear the key for whatever is inside the button as well. The field never has the focus once it gave
    // it up, so a key it hears was meant for what does, and would press both. Only what listens for keys
    // and for no touch is stopped.
    private void LeaveKeysToWhatHasTheFocus()
    {
        if (_focus is null)
        {
            return;
        }

        foreach (var recognizer in GestureRecognizers ?? [])
        {
            if (recognizer.AllowedTouchTypes.Length == 0 && recognizer.AllowedPressTypes.Length > 0)
            {
                recognizer.Enabled = false;
            }
        }
    }

    private void ShowLeading(AccessoryLook? look, Func<AccessoryLook, UIFont> fontFor)
    {
        if (look is null)
        {
            _leading?.Button.RemoveFromSuperview();
            _leading = null;

            return;
        }

        var button = _leading?.Button;
        if (button is null)
        {
            button = new AccessoryButton(look.Number);
            AddSubview(button);
        }

        _leading = (button, look.BoxWith(button.Show(look, fontFor(look))));
    }

    private void PlaceAccessories()
    {
        var border = _look.Thickness;
        var inside = new Rect(
            border.Left,
            border.Top,
            Math.Max(0, Bounds.Width - border.HorizontalThickness),
            Math.Max(0, Bounds.Height - border.VerticalThickness));
        var places = AccessoryRow.Place([.. _accessories.Select(accessory => accessory.Box)], inside, _rightToLeft);
        for (var i = 0; i < places.Count; i++)
        {
            Place(_accessories[i].Button, places[i]);
        }

        if (_leading is { } leading)
        {
            Place(leading.Button, AccessoryRow.PlaceLeading(leading.Box, inside, _rightToLeft));
        }

        if (_focus is not null)
        {
            // Beside the accessories and not under them, with the ring round the whole field.
            _focus.Enabled = Enabled;
            _focus.Frame = BesideAccessories();
            using var outline = UIBezierPath.FromPath(
                BorderGeometry.Fill(new RectF(0, 0, (float)Bounds.Width, (float)Bounds.Height), _look, 1).AsCGPath());
            outline.ApplyTransform(CGAffineTransform.MakeTranslation(-_focus.Frame.X, 0));
            _focus.FocusEffect = UIFocusHaloEffect.Create(outline);
        }
    }

    private static void Place(AccessoryButton button, (Rect Bounds, Point Middle) place)
    {
        var (bounds, middle) = place;
        button.Place(
            new CGRect(bounds.X, bounds.Y, bounds.Width, bounds.Height),
            new CGPoint(middle.X - bounds.X, middle.Y - bounds.Y));
    }

    // The field but for the end its accessories take.
    private CGRect BesideAccessories()
    {
        var taken = _accessories.Count == 0 ? 0 : AccessoryRoom + (_rightToLeft ? _look.Thickness.Left : _look.Thickness.Right);

        return new CGRect(_rightToLeft ? taken : 0, 0, Math.Max(0, Bounds.Width - taken), Bounds.Height);
    }

    // The field from its start to the first accessory that can be pressed: one that cannot is part of it.
    private CGRect UpTo(AccessoryButton[] pressable)
    {
        if (pressable.Length == 0)
        {
            return new CGRect(0, 0, Bounds.Width, Bounds.Height);
        }

        var start = _rightToLeft ? pressable.Max(button => (double)button.Frame.Right) : 0;
        var end = _rightToLeft ? Bounds.Width : pressable.Min(button => (double)button.Frame.X);

        return new CGRect(start, 0, Math.Max(0, end - start), Bounds.Height);
    }

    // UIKit takes a button for one element, and hides what is inside it. With an accessory the button
    // steps back, and offers the field and each of those that can be pressed in its place: from the
    // start, as the focus is given up, and not once the first of them shows, when a reader may be on it.
    private void DescribeToScreenReaders()
    {
        NSObject[] offered = [];
        if (_focus is not null)
        {
            _field ??= new UIAccessibilityElement(this);
            _field.AccessibilityTraits = (ulong)(Enabled ? UIAccessibilityTrait.Button : UIAccessibilityTrait.Button | UIAccessibilityTrait.NotEnabled);
            _field.AccessibilityLabel = AccessibilityLabel ?? CurrentTitle;
            _field.AccessibilityHint = AccessibilityHint;
            _field.AccessibilityIdentifier = AccessibilityIdentifier;
            var pressable = _accessories.Where(accessory => accessory.IsPressable).Select(accessory => accessory.Button).ToArray();
            _field.AccessibilityFrameInContainerSpace = UpTo(pressable);
            offered = _leaving is null ? [_field, .. pressable] : [_field, .. pressable, _leaving];
        }

        if (offered.SequenceEqual(_offered))
        {
            return;
        }

        var changed = _offered.Length > 0;
        _offered = offered;
        IsAccessibilityElement = offered.Length == 0;
        this.SetAccessibilityElements(offered.Length == 0 ? null : NSArray.FromNSObjects(offered));
        if (changed)
        {
            // A reader goes by what it was given before until it is told, and on Mac Catalyst went to an
            // accessory that was gone, and from there to the top of the window.
            UIAccessibility.PostNotification(UIAccessibilityPostNotification.LayoutChanged, null);
        }
    }
}
