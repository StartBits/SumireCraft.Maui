using CoreAnimation;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Graphics.Platform;
using ObjCRuntime;
using UIKit;
using RectF = Microsoft.Maui.Graphics.RectF;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// What a <see cref="SmrChooserField"/> is on iOS and Mac Catalyst: a plain view that holds the field's
/// button and, beside it rather than inside it, a button for each accessory, and draws the border.
/// </summary>
/// <remarks>
/// <para>
/// Beside it, because UIKit takes a button for one thing: it hides what is inside one from a screen
/// reader, lets the keyboard stop on nothing in there, and has the key that presses what is inside press
/// the button as well.
/// </para>
/// <para>
/// It holds nothing of the field's but what it draws. A native object that held the field would keep
/// both alive for good.
/// </para>
/// </remarks>
internal sealed class ChooserButton : UIView
{
    private readonly FieldButton _field = new();

    private readonly CAShapeLayer _border = new() { FillRule = CAShapeLayer.FillRuleEvenOdd };

    // The outline the field is clipped to while a corner is rounded.
    private CAShapeLayer? _clip;

    private BorderLook _look;

    private UIColor _color = UIColor.Label;

    private bool _rightToLeft;

    private List<(AccessoryButton Button, AccessoryBox Box)> _accessories = [];

    // The one before the text, which is drawn and nothing more.
    private (AccessoryButton Button, AccessoryBox Box)? _leading;

    // An accessory that no longer shows and that a screen reader is still on. It stays, with nothing to
    // see or to press, until the reader has left it.
    private AccessoryButton? _leaving;

    // The accessories a screen reader can stop on, and whether it has yet to be told that they, or the one
    // kept for it, are no longer what they were.
    private List<AccessoryButton> _offered = [];
    private bool _untold;

    /// <summary>
    /// Makes a field that shows nothing yet.
    /// </summary>
    public ChooserButton(CGRect frame)
        : base(frame)
    {
        AddSubview(_field);
        Layer.AddSublayer(_border);
        _field.TouchUpInside += OnFieldPressed;
    }

    /// <summary>
    /// Raised when the field is pressed.
    /// </summary>
    public event Action? Clicked;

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

    // What .NET MAUI gives the field to be found and read by is its button's: the view itself is nothing
    // to a screen reader. It still answers to all of it, and comes before the button: a UI test that looks
    // for the field gets the whole of it, and not only as far as a screen reader is given.

    /// <inheritdoc/>
    public override bool IsAccessibilityElement
    {
        get => false;
        set => _field.IsAccessibilityElement = value;
    }

    /// <inheritdoc/>
    public override string? AccessibilityLabel
    {
        get => _field.AccessibilityLabel;
        set => _field.Spoken = value;
    }

    /// <inheritdoc/>
    public override string? AccessibilityHint
    {
        get => _field.AccessibilityHint;
        set => _field.AccessibilityHint = value;
    }

    /// <inheritdoc/>
    public override UIAccessibilityTrait AccessibilityTraits
    {
        get => _field.AccessibilityTraits;
        set => _field.AccessibilityTraits = value;
    }

    /// <inheritdoc/>
    public override string? AccessibilityIdentifier
    {
        get => _field.AccessibilityIdentifier;
        set => _field.AccessibilityIdentifier = value;
    }

    // What goes through the screen one thing at a time, and says when it has left one.
    private static bool IsBeingRead => UIAccessibility.IsVoiceOverRunning || UIAccessibility.IsSwitchControlRunning;

    /// <inheritdoc/>
    public override CGSize IntrinsicContentSize => SizeThatFits(new CGSize(nfloat.MaxValue, nfloat.MaxValue));

    /// <summary>
    /// Shows the text given in the colour given, pressed, disabled or neither.
    /// </summary>
    public void ShowText(string text, UIColor color)
    {
        _field.SetTitle(text, UIControlState.Normal);
        _field.SetTitleColor(color, UIControlState.Normal);
        _field.SetTitleColor(color, UIControlState.Highlighted);
        _field.SetTitleColor(color, UIControlState.Disabled);
        SetNeedsLayout();
    }

    /// <summary>
    /// Shows the text in the font given.
    /// </summary>
    public void ShowFont(UIFont font)
    {
        _field.TitleLabel.Font = font;
        SetNeedsLayout();
    }

    /// <summary>
    /// Shows the accessories given in place of those shown, each in the font it is given.
    /// </summary>
    public void ShowAccessories(IReadOnlyList<AccessoryLook> looks, AccessoryLook? leading, Func<AccessoryLook, UIFont> fontFor)
    {
        ShowLeading(leading, fontFor);

        var before = _accessories.ToDictionary(accessory => accessory.Button.Number, accessory => accessory.Button);
        var left = _leaving;
        if (left is not null)
        {
            before[left.Number] = left;
            Keep(null);
        }

        _accessories = [];
        List<AccessoryButton> offered = [];
        foreach (var look in looks)
        {
            if (!before.Remove(look.Number, out var button))
            {
                button = new AccessoryButton(look.Number);
                AddSubview(button);
            }

            _accessories.Add((button, look.BoxWith(button.Show(look, fontFor(look)))));
            if (look.IsPressable)
            {
                offered.Add(button);
            }
        }

        foreach (var gone in before.Values)
        {
            // A clear mark goes once it is pressed: the keyboard comes from it to the field. None is kept
            // once the field has left the screen, where nothing would take it away again.
            var focused = gone.Focused;
            if (Window is not null && IsBeingRead && UIAccessibility.FocusedElement(null) == gone)
            {
                gone.ShowNothing();
                Keep(gone);
            }
            else
            {
                gone.RemoveFromSuperview();
            }

            if (focused)
            {
                UIFocusSystem.Create(this)?.RequestFocusUpdate(_field);
            }
        }

        // Of a field not on the screen yet a reader was given nothing.
        _untold |= Window is not null && (_leaving != left || !offered.SequenceEqual(_offered));
        _offered = offered;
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
            Keep(null);
            accessory.RemoveFromSuperview();
            _untold = true;
            SetNeedsLayout();
        }
    }

    /// <summary>
    /// Called by UIKit when a screen reader is turned on or off, while an accessory is kept for it.
    /// </summary>
    [Export("readerChanged:")]
    public void OnReaderChanged(NSNotification _)
    {
        // VoiceOver turned off leaves nothing, and is still said to be where it was.
        if (!IsBeingRead && _leaving is { } accessory)
        {
            SendReaderLeft(accessory);
        }
    }

    /// <inheritdoc/>
    public override void MovedToWindow()
    {
        base.MovedToWindow();

        // A page that closes may take the accessory away without a word of the reader's leaving it.
        if (Window is null && _leaving is { } accessory)
        {
            SendReaderLeft(accessory);
        }
    }

    /// <summary>
    /// Draws the border given in the colour given, and keeps the room given free of text. Both are
    /// given as they lie on the screen, whichever way the field is laid out. The accessories are not,
    /// and are turned here.
    /// </summary>
    public void ShowBox(BorderLook look, UIColor color, Thickness room, bool rightToLeft, bool isEnabled)
    {
        _look = look;
        _color = color;
        _field.Room = room;
        _field.Enabled = isEnabled;
        _rightToLeft = rightToLeft;
        _field.SemanticContentAttribute = rightToLeft ? UISemanticContentAttribute.ForceRightToLeft : UISemanticContentAttribute.ForceLeftToRight;
        SetNeedsLayout();
    }

    /// <inheritdoc/>
    public override CGSize SizeThatFits(CGSize size)
    {
        var font = _field.TitleLabel.Font;
        using var text = new NSString(_field.CurrentTitle ?? string.Empty);
        var width = Math.Ceiling(text.GetSizeUsingAttributes(new UIStringAttributes { Font = font }).Width) + _field.Room.HorizontalThickness;

        // One line high, whether there is anything to show or not.
        return new CGSize(Math.Min(width, size.Width), Math.Ceiling(font.LineHeight) + _field.Room.VerticalThickness);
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

        // Under the accessories from end to end, so that a press on the room round one is the field's.
        _field.Frame = bounds;
        _field.ReadOut = UpToTheFirstPressable();
        using var outline = UIBezierPath.FromPath(BorderGeometry.Fill(local, _look, 1).AsCGPath());
        _field.FocusEffect = UIFocusHaloEffect.Create(outline);

        if (_untold)
        {
            // A reader goes by what it was given before until it is told, and on Mac Catalyst went to an
            // accessory that was gone, and from there to the top of the window.
            _untold = false;
            UIAccessibility.PostNotification(UIAccessibilityPostNotification.LayoutChanged, null);
        }
    }

    private static void OnFieldPressed(object? sender, EventArgs e) => (((UIView?)sender)?.Superview as ChooserButton)?.Clicked?.Invoke();

    // Listens for the reader being turned off only while there is an accessory it would leave behind: .NET
    // holds whoever listens, which would keep the field alive.
    private void Keep(AccessoryButton? accessory)
    {
        var center = NSNotificationCenter.DefaultCenter;
        center.RemoveObserver(this, VoiceOverStatusDidChangeNotification, null);
        center.RemoveObserver(this, SwitchControlStatusDidChangeNotification, null);
        _leaving = accessory;
        if (accessory is not null)
        {
            var changed = new Selector("readerChanged:");
            center.AddObserver(this, changed, VoiceOverStatusDidChangeNotification, null);
            center.AddObserver(this, changed, SwitchControlStatusDidChangeNotification, null);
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
    }

    private static void Place(AccessoryButton button, (Rect Bounds, Point Middle) place)
    {
        var (bounds, middle) = place;
        button.Place(
            new CGRect(bounds.X, bounds.Y, bounds.Width, bounds.Height),
            new CGPoint(middle.X - bounds.X, middle.Y - bounds.Y));
    }

    // The field from its start to the first accessory that can be pressed: one that cannot is part of it.
    // Were it to lie over one that can, a press that assistive technology sends to that one's place would
    // find the field there instead on Mac Catalyst.
    private CGRect UpToTheFirstPressable()
    {
        if (_offered.Count == 0)
        {
            return Bounds;
        }

        var start = _rightToLeft ? _offered.Max(accessory => (double)accessory.Frame.Right) : 0;
        var end = _rightToLeft ? Bounds.Width : _offered.Min(accessory => (double)accessory.Frame.X);

        return new CGRect(start, 0, Math.Max(0, end - start), Bounds.Height);
    }

    // The button the field is pressed by, with its line of text.
    private sealed class FieldButton : UIButton
    {
        // How much of the text is left while the button is pressed, as a button of the system's own type
        // has it. This type fades nothing by itself.
        private const float Pressed = 0.2f;

        public FieldButton()
            : base(CGRect.Empty)
        {
            HorizontalAlignment = UIControlContentHorizontalAlignment.Leading;
            TitleLabel.LineBreakMode = UILineBreakMode.TailTruncation;
        }

        // What is kept free of text at each side, the border included.
        public Thickness Room
        {
            get;
            set
            {
                field = value;
                SetNeedsLayout();
            }
        }

        // What a screen reader says in place of the text, where the application gave that.
        public string? Spoken { get; set; }

        // Where a screen reader finds it.
        public CGRect ReadOut { get; set; }

        public override string? AccessibilityLabel
        {
            get => Spoken ?? CurrentTitle;
            set => Spoken = value;
        }

        public override CGRect AccessibilityFrame
        {
            get => UIAccessibility.ConvertFrameToScreenCoordinates(ReadOut, this);
            set => base.AccessibilityFrame = value;
        }

        public override bool Highlighted
        {
            get => base.Highlighted;
            set
            {
                base.Highlighted = value;
                TitleLabel.Alpha = value ? Pressed : 1;
            }
        }

        public override CGRect ContentRectForBounds(CGRect rect) => new(
            rect.X + Room.Left,
            rect.Y + Room.Top,
            Math.Max(0, rect.Width - Room.HorizontalThickness),
            Math.Max(0, rect.Height - Room.VerticalThickness));

        // UIKit keeps a tap on a button from the gestures of what the button is in. Those of the view it
        // stands for are its own.
        public override bool GestureRecognizerShouldBegin(UIGestureRecognizer gestureRecognizer) =>
            gestureRecognizer.View == Superview || base.GestureRecognizerShouldBegin(gestureRecognizer);
    }
}
