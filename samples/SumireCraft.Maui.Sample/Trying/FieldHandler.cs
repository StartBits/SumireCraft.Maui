#if ANDROID
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using AndroidX.Core.View;
using AndroidX.Core.View.Accessibility;
using AndroidX.CustomView.Widget;
using Google.Android.Material.Button;
using Microsoft.Maui.Platform;
using Color = Android.Graphics.Color;
using Paint = Android.Graphics.Paint;
using Rect = Android.Graphics.Rect;
#endif
using Microsoft.Maui.Handlers;

namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: .NET MAUI's button handler, with a button on Android that draws
/// the field's icons itself, so that the field stays one native view.
/// </summary>
public class FieldHandler : ButtonHandler
{
#if ANDROID
    /// <inheritdoc/>
    protected override MaterialButton CreatePlatformView() => new FieldButton(Context, (ButtonBackedField)VirtualView, MauiContext!);

    private sealed class FieldButton : MauiMaterialButton
    {
        private readonly ButtonBackedField _field;

        private readonly IMauiContext _mauiContext;

        private readonly Dictionary<FieldIcon, Drawable?> _pictures = [];

        private readonly Paint _highlight = new() { AntiAlias = true, Color = Color.Argb(0x1F, 0, 0, 0) };

        private readonly IconsForScreenReaders _screenReader;

        private FieldIcon? _down;

        public FieldButton(Context context, ButtonBackedField field, IMauiContext mauiContext)
            : base(context)
        {
            _field = field;
            _mauiContext = mauiContext;
            _screenReader = new IconsForScreenReaders(this);
            ViewCompat.SetAccessibilityDelegate(this, _screenReader);
        }

        // Before .NET MAUI's own listener sees the touch, so that a press on an icon is not one on the
        // field: no ripple across it, no Pressed, no Clicked.
        public override bool DispatchTouchEvent(MotionEvent? e)
        {
            if (e is null)
            {
                return base.DispatchTouchEvent(e);
            }

            if (e.ActionMasked == MotionEventActions.Down)
            {
                _down = Enabled ? PressableAt(e.GetX(), e.GetY()) : null;
                Invalidate();
            }

            if (_down is not { } icon)
            {
                return base.DispatchTouchEvent(e);
            }

            if (e.ActionMasked is MotionEventActions.Up or MotionEventActions.Cancel)
            {
                _down = null;
                Invalidate();
                if (e.ActionMasked == MotionEventActions.Up && PressableAt(e.GetX(), e.GetY()) == icon)
                {
                    PlaySoundEffect(SoundEffects.Click);
                    icon.Pressed!();
                }
            }

            return true;
        }

        public override void Draw(Canvas canvas)
        {
            base.Draw(canvas);
            foreach (var icon in _field.VisibleIcons)
            {
                using var bounds = BoundsOf(icon);
                if (icon == _down || _screenReader.IsFocused(icon))
                {
                    canvas.DrawCircle(bounds.ExactCenterX(), bounds.ExactCenterY(), Math.Min(bounds.Width(), bounds.Height()) / 2f, _highlight);
                }

                if (PictureOf(icon) is { } picture)
                {
                    var left = bounds.CenterX() - (picture.IntrinsicWidth / 2);
                    var top = bounds.CenterY() - (picture.IntrinsicHeight / 2);
                    picture.SetBounds(left, top, left + picture.IntrinsicWidth, top + picture.IntrinsicHeight);
                    picture.Alpha = Enabled ? 255 : 97;
                    picture.Draw(canvas);
                }
            }
        }

        protected override bool DispatchHoverEvent(MotionEvent? e) =>
            (e is not null && _screenReader.DispatchHoverEvent(e)) || base.DispatchHoverEvent(e);

        public override bool DispatchKeyEvent(KeyEvent? e) =>
            (e is not null && _screenReader.DispatchKeyEvent(e)) || base.DispatchKeyEvent(e);

        protected override void OnFocusChanged(bool gainFocus, FocusSearchDirection direction, Rect? previouslyFocusedRect)
        {
            base.OnFocusChanged(gainFocus, direction, previouslyFocusedRect);
            _screenReader.OnFocusChanged(gainFocus, (int)direction, previouslyFocusedRect);
        }

        // The icons stand at the end of the field, the last of them outermost.
        private Rect BoundsOf(FieldIcon icon)
        {
            var room = (int)Context!.ToPixels(FieldIcon.Room);
            var icons = _field.VisibleIcons;
            var fromEnd = icons.Count - 1 - icons.IndexOf(icon);
            var left = LayoutDirection == Android.Views.LayoutDirection.Rtl ? fromEnd * room : Width - ((fromEnd + 1) * room);
            return new Rect(left, 0, left + room, Height);
        }

        private FieldIcon? PressableAt(float x, float y)
        {
            foreach (var icon in _field.VisibleIcons)
            {
                using var bounds = BoundsOf(icon);
                if (icon.Pressed is not null && bounds.Contains((int)x, (int)y))
                {
                    return icon;
                }
            }

            return null;
        }

        private Drawable? PictureOf(FieldIcon icon)
        {
            if (!_pictures.TryGetValue(icon, out var picture))
            {
                _pictures[icon] = null;
                _ = LoadAsync(icon);
            }

            return picture;
        }

        private async Task LoadAsync(FieldIcon icon)
        {
            var result = await icon.Source.GetPlatformImageAsync(_mauiContext);
            _pictures[icon] = result?.Value;
            Invalidate();
        }

        // Shows each icon that can be pressed as a button of its own to a screen reader and to the
        // keyboard, although there is no view there.
        private sealed class IconsForScreenReaders(FieldButton button) : ExploreByTouchHelper(button)
        {
            public bool IsFocused(FieldIcon icon) => KeyboardFocusedVirtualViewId is var id && id >= 0 && IconOf(id) == icon;

            protected override int GetVirtualViewAt(float x, float y) =>
                button.PressableAt(x, y) is { } icon ? button._field.VisibleIcons.IndexOf(icon) : HostId;

            protected override void GetVisibleVirtualViews(IList<Java.Lang.Integer>? virtualViewIds)
            {
                for (var i = 0; i < button._field.VisibleIcons.Count; i++)
                {
                    if (button._field.VisibleIcons[i].Pressed is not null)
                    {
                        virtualViewIds?.Add(Java.Lang.Integer.ValueOf(i)!);
                    }
                }
            }

            protected override void OnPopulateNodeForVirtualView(int virtualViewId, AccessibilityNodeInfoCompat? node)
            {
                if (node is null)
                {
                    return;
                }

                // An icon that has gone since still needs a name and a size, or the helper throws.
                var icon = IconOf(virtualViewId);
                using var bounds = icon is null ? new Rect(0, 0, 1, 1) : button.BoundsOf(icon);
                node.ContentDescription = icon?.Description ?? string.Empty;
                node.ClassName = "android.widget.Button";
#pragma warning disable CS0618 // The helper asks for these bounds by name.
                node.SetBoundsInParent(bounds);
#pragma warning restore CS0618
                node.AddAction(AccessibilityNodeInfoCompat.AccessibilityActionCompat.ActionClick);
                node.Clickable = true;
                node.Focusable = true;
            }

            protected override bool OnPerformActionForVirtualView(int virtualViewId, int action, Bundle? arguments)
            {
                if (action != AccessibilityNodeInfoCompat.ActionClick || IconOf(virtualViewId)?.Pressed is not { } pressed)
                {
                    return false;
                }

                pressed();
                return true;
            }

            private FieldIcon? IconOf(int id) => button._field.VisibleIcons.ElementAtOrDefault(id);
        }
    }
#endif
}
