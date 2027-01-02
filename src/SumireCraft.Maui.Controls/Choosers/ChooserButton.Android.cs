using Android.Content;
using Android.Graphics;
using Android.Views;
using AndroidX.AppCompat.Widget;
using AndroidX.Core.View;
using Microsoft.Maui.Platform;
using ARect = Android.Graphics.Rect;
using Paint = Android.Graphics.Paint;
using Point = Microsoft.Maui.Graphics.Point;
using Rect = Microsoft.Maui.Graphics.Rect;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// The button a <see cref="SmrChooserField"/> is on Android, which draws the field's accessories itself,
/// so that the field stays one native view.
/// </summary>
/// <remarks>
/// A button here holds no views, so what a view would do for an accessory is done for it: it is drawn,
/// its presses are told apart from the field's, and <see cref="ChooserButtonAccessories"/> shows it to a
/// screen reader and the keyboard.
/// </remarks>
internal sealed class ChooserButton : AppCompatButton
{
    // How much is left of the colour of a dimmed accessory, as in Material.
    private const float Dimmed = 0.38f;

    private readonly Paint _highlight = new() { AntiAlias = true };

    private IReadOnlyList<DrawnAccessory> _accessories = [];

    // The one before the text. It is drawn and nothing more: its presses are the field's.
    private DrawnAccessory? _leading;

    private Thickness _border;

    private bool _rightToLeft;

    // Made with the first accessory that can be pressed: a field without one is a plain button.
    private ChooserButtonAccessories? _screenReader;

    // The accessory under the finger that went down on it.
    private int? _down;

    /// <summary>
    /// Makes a button with no style, and so without the look of one.
    /// </summary>
    public ChooserButton(Context context)
        : base(context, null, 0)
    {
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
    public double LeadingRoom => _leading is null ? 0 : AccessoryRow.RoomOf([_leading.Box]);

    /// <summary>
    /// Gets the accessories that can be pressed.
    /// </summary>
    public IEnumerable<AccessoryLook> Pressable => _accessories.Select(accessory => accessory.Look).Where(look => look.IsPressable);

    /// <summary>
    /// Shows the accessories given in place of those shown. Says whether it is the first time there is
    /// one to press.
    /// </summary>
    public bool ShowAccessories(IReadOnlyList<DrawnAccessory> accessories, DrawnAccessory? leading, Android.Graphics.Color highlight)
    {
        _accessories = accessories;
        _leading = leading;
        _highlight.Color = highlight;

        var first = _screenReader is null && Pressable.Any();
        if (first)
        {
            _screenReader = new ChooserButtonAccessories(this);
            ViewCompat.SetAccessibilityDelegate(this, _screenReader);
        }

        _screenReader?.LetGoOfWhatIsGone();
        _screenReader?.InvalidateRoot();
        Invalidate();

        return first;
    }

    /// <summary>
    /// Places the accessories inside the border given, which is given as it lies on the screen.
    /// </summary>
    public void PlaceInside(Thickness border, bool rightToLeft)
    {
        _border = border;
        _rightToLeft = rightToLeft;
        Invalidate();
    }

    /// <summary>
    /// Presses an accessory, unless its command cannot run.
    /// </summary>
    public void Press(AccessoryLook accessory)
    {
        if (accessory.CanRun)
        {
            PlaySoundEffect(SoundEffects.Click);
            AccessoryClicked?.Invoke(accessory.Number);
        }
    }

    /// <summary>
    /// Finds the accessory that can be pressed at a place, in pixels.
    /// </summary>
    public AccessoryLook? PressableAt(float x, float y)
    {
        var places = Places();
        for (var i = 0; i < places.Count; i++)
        {
            if (_accessories[i].Look.IsPressable && InPixels(places[i].Bounds).Contains((int)x, (int)y))
            {
                return _accessories[i].Look;
            }
        }

        return null;
    }

    /// <summary>
    /// Gets where the accessory with a number is pressed, in pixels, or nowhere once it is gone.
    /// </summary>
    public ARect BoundsOf(int number)
    {
        var places = Places();
        for (var i = 0; i < places.Count; i++)
        {
            if (_accessories[i].Look.Number == number)
            {
                return InPixels(places[i].Bounds);
            }
        }

        return new ARect(0, 0, 1, 1);
    }

    /// <inheritdoc/>
    public override void Draw(Canvas canvas)
    {
        base.Draw(canvas);

        var places = Places();
        for (var i = 0; i < places.Count; i++)
        {
            var number = _accessories[i].Look.Number;
            Draw(canvas, _accessories[i], places[i], isHighlighted: number == _down || number == _screenReader?.Focused);
        }

        if (_leading is not null)
        {
            Draw(canvas, _leading, AccessoryRow.PlaceLeading(_leading.Box, Inside(), _rightToLeft), isHighlighted: false);
        }
    }

    /// <inheritdoc/>
    public override bool DispatchTouchEvent(MotionEvent? e)
    {
        // Here rather than where a button hears a touch, so that one on an accessory reaches nothing
        // of the field's: not its ripple, and not a gesture the application gave it.
        if (e is null || _accessories.Count == 0)
        {
            return base.DispatchTouchEvent(e);
        }

        if (e.ActionMasked == MotionEventActions.Down)
        {
            _down = PressableAt(e.GetX(), e.GetY())?.Number;
            Invalidate();
        }

        if (_down is not { } down)
        {
            return base.DispatchTouchEvent(e);
        }

        if (e.ActionMasked is MotionEventActions.Up or MotionEventActions.Cancel)
        {
            _down = null;
            Invalidate();

            if (e.ActionMasked == MotionEventActions.Up && PressableAt(e.GetX(), e.GetY()) is { } accessory && accessory.Number == down)
            {
                Press(accessory);
            }
        }

        return true;
    }

    /// <inheritdoc/>
    public override bool DispatchKeyEvent(KeyEvent? e)
    {
        // The keyboard comes to the field itself first and to its accessories after it. Left alone, the
        // helper goes straight to the first accessory, and takes Enter while none has the focus.
        if (e is null || _screenReader is not { } accessories)
        {
            return base.DispatchKeyEvent(e);
        }

        var rightToLeft = LayoutDirection == Android.Views.LayoutDirection.Rtl;
        var (onwards, back) = rightToLeft ? (Keycode.DpadLeft, Keycode.DpadRight) : (Keycode.DpadRight, Keycode.DpadLeft);
        if (accessories.Focused is null)
        {
            var goesIn = e.KeyCode == onwards || (e.KeyCode == Keycode.Tab && !e.IsShiftPressed);
            return (goesIn && accessories.DispatchKeyEvent(e)) || base.DispatchKeyEvent(e);
        }

        // The helper presses an accessory with Enter alone, and a button is pressed with these too: left to
        // it, they would press the field.
        if (e.KeyCode is Keycode.Space or Keycode.NumpadEnter)
        {
            if (e.Action == KeyEventActions.Down && e.RepeatCount == 0)
            {
                accessories.PressFocused();
            }

            return true;
        }

        if (accessories.DispatchKeyEvent(e))
        {
            return true;
        }

        // Back from the first accessory is the field itself, not the view before it.
        var goesBack = e.KeyCode == back || (e.KeyCode == Keycode.Tab && e.IsShiftPressed);
        return (goesBack && accessories.Focused is null) || base.DispatchKeyEvent(e);
    }

    /// <inheritdoc/>
    protected override bool DispatchHoverEvent(MotionEvent? e) =>
        (e is not null && _screenReader?.DispatchHoverEvent(e) == true) || base.DispatchHoverEvent(e);

    /// <inheritdoc/>
    protected override void OnFocusChanged(bool gainFocus, FocusSearchDirection direction, ARect? previouslyFocusedRect)
    {
        base.OnFocusChanged(gainFocus, direction, previouslyFocusedRect);

        // Coming backwards, the last accessory is what stands before the next view.
        if (!gainFocus || direction == FocusSearchDirection.Backward)
        {
            _screenReader?.OnFocusChanged(gainFocus, (int)direction, previouslyFocusedRect);
        }
    }

    private void Draw(Canvas canvas, DrawnAccessory accessory, (Rect Bounds, Point Middle) place, bool isHighlighted)
    {
        var (look, paint, _) = accessory;
        var (x, y) = (Context.ToPixels(place.Middle.X), Context.ToPixels(place.Middle.Y));

        // .NET MAUI's layouts let what is in them draw past its edges, so what is too large is cut here.
        using var bounds = InPixels(place.Bounds);
        canvas.Save();
        canvas.ClipRect(bounds);

        if (isHighlighted)
        {
            canvas.DrawCircle(x, y, Math.Min(bounds.Width(), bounds.Height()) / 2f, _highlight);
        }

        // In the middle of what is drawn rather than of the font's line, which sets a sign too low.
        using var drawn = new ARect();
        paint.GetTextBounds(look.Glyph, 0, look.Glyph.Length, drawn);
        var alpha = paint.Alpha;
        paint.Alpha = look.IsDimmed ? (int)(alpha * Dimmed) : alpha;
        canvas.DrawText(look.Glyph, x - drawn.ExactCenterX(), y - drawn.ExactCenterY(), paint);
        paint.Alpha = alpha;
        canvas.Restore();
    }

    private IReadOnlyList<(Rect Bounds, Point Middle)> Places() =>
        _accessories.Count == 0 ? [] : AccessoryRow.Place([.. _accessories.Select(accessory => accessory.Box)], Inside(), _rightToLeft);

    // The room inside the border.
    private Rect Inside() => new(
        _border.Left,
        _border.Top,
        Math.Max(0, Context.FromPixels(Width) - _border.HorizontalThickness),
        Math.Max(0, Context.FromPixels(Height) - _border.VerticalThickness));

    private ARect InPixels(Rect bounds) => new(
        (int)Context.ToPixels(bounds.Left),
        (int)Context.ToPixels(bounds.Top),
        (int)Context.ToPixels(bounds.Right),
        (int)Context.ToPixels(bounds.Bottom));
}
