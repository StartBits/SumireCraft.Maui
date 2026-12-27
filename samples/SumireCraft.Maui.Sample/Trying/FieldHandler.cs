#if ANDROID
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Util;
using Android.Views;
using AndroidX.Core.View;
using AndroidX.Core.View.Accessibility;
using AndroidX.CustomView.Widget;
using Google.Android.Material.Button;
using Microsoft.Maui.Platform;
using Color = Android.Graphics.Color;
using Paint = Android.Graphics.Paint;
using Rect = Android.Graphics.Rect;
#elif WINDOWS
using Microsoft.Maui.Platform;
using Microsoft.UI.Xaml;
using WAutomationProperties = Microsoft.UI.Xaml.Automation.AutomationProperties;
using Microsoft.UI.Xaml.Automation.Peers;
using WBorder = Microsoft.UI.Xaml.Controls.Border;
using WButton = Microsoft.UI.Xaml.Controls.Button;
using WColumn = Microsoft.UI.Xaml.Controls.ColumnDefinition;
using WFontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using WGrid = Microsoft.UI.Xaml.Controls.Grid;
using WImage = Microsoft.UI.Xaml.Controls.Image;
using WTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
#elif IOS || MACCATALYST
using CoreAnimation;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Platform;
using UIKit;
#endif
using Microsoft.Maui.Handlers;

namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: .NET MAUI's button handler, with the field's icons in it. On Android
/// the button draws them itself, so that the field stays one native view; on Windows, where a button
/// holds a tree of its own as it is, and on iOS and Mac Catalyst, they are small buttons inside it.
/// </summary>
public partial class FieldHandler() : ButtonHandler(FieldMapper)
{
    /// <summary>The name to update when the icons that show may have changed.</summary>
    public const string Icons = "Icons";

    private static readonly PropertyMapper<ButtonBackedField, FieldHandler> FieldMapper = new(Mapper)
    {
        [Icons] = MapIcons,
    };

    private static void MapIcons(FieldHandler handler, ButtonBackedField field)
    {
#if WINDOWS
        ((FieldButton)handler.PlatformView).ShowIcons();
#elif IOS || MACCATALYST
        ((FieldButton)handler.PlatformView).ShowIcons(handler.MauiContext!);
        handler.UpdateValue(nameof(IPadding.Padding));
#elif ANDROID
        ((FieldButton)handler.PlatformView).MeasurePictures();
        handler.UpdateValue(nameof(IPadding.Padding));
#endif
    }

#if WINDOWS
    /// <inheritdoc/>
    protected override WButton CreatePlatformView() => new FieldButton((ButtonBackedField)VirtualView, MauiContext!);

    // Partial, because WinUI is handed this type.
    private sealed partial class FieldButton : MauiButton
    {
        private readonly ButtonBackedField _field;

        private readonly IMauiContext _mauiContext;

        private readonly WGrid _content = new();

        private readonly WTextBlock _text = new()
        {
            VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis,
        };

        private readonly Dictionary<FieldAccessory, FrameworkElement> _shown = [];

        public FieldButton(ButtonBackedField field, IMauiContext mauiContext)
        {
            _field = field;
            _mauiContext = mauiContext;
            _content.ColumnDefinitions.Add(new WColumn { Width = Microsoft.UI.Xaml.GridLength.Auto });
            _content.ColumnDefinitions.Add(new WColumn { Width = new(1, Microsoft.UI.Xaml.GridUnitType.Star) });
            _content.ColumnDefinitions.Add(new WColumn { Width = Microsoft.UI.Xaml.GridLength.Auto });
            _content.ColumnDefinitions.Add(new WColumn { Width = Microsoft.UI.Xaml.GridLength.Auto });

            // .NET MAUI looks for the first TextBlock in the content, and puts the text there.
            WGrid.SetColumn(_text, 1);
            _content.Children.Add(_text);
            Content = _content;
            HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;
            VerticalContentAlignment = Microsoft.UI.Xaml.VerticalAlignment.Stretch;
        }

        public void ShowIcons()
        {
            var icons = _field.VisibleAccessories;
            foreach (var (icon, element) in _shown.Where(pair => !icons.Contains(pair.Key)).ToArray())
            {
                // An icon that goes while it holds the focus, as the clear mark does once pressed,
                // hands it to the field; WinUI would pick some other control.
                if (element is WButton { FocusState: not FocusState.Unfocused } focused)
                {
                    Focus(focused.FocusState);
                }

                _content.Children.Remove(element);
                _shown.Remove(icon);
            }

            foreach (var icon in icons.Where(icon => !_shown.ContainsKey(icon)))
            {
                var element = Create(icon);
                WGrid.SetColumn(element, icon == _field.LeadingAccessory ? 0 : 2 + _field.IdOf(icon));
                _shown[icon] = element;

                // The keyboard goes through them in this order.
                _content.Children.Insert(1 + icons.IndexOf(icon), element);
            }

            // The leading accessory's own padding keeps the text off it.
            _text.Margin = new(_field.ShownLeading is null ? 8 : 0, 10, 8, 10);
            foreach (var element in _shown.Values)
            {
                element.Opacity = _field.IsEnabled ? 1 : 0.38;
            }
        }

        protected override AutomationPeer OnCreateAutomationPeer() => new FieldButtonAutomationPeer(this);

        private FrameworkElement Create(FieldAccessory icon)
        {
            var picture = Draw(icon);
            if (icon.Pressed is not { } pressed)
            {
                return new WBorder { Child = picture, Width = icon.Width, Margin = icon.Margin.ToPlatform(), Padding = icon.Padding.ToPlatform() };
            }

            var button = new WButton
            {
                Content = picture,
                Width = icon.Width,
                MinWidth = double.IsNaN(icon.Width) ? FieldAccessory.PressableWidth : 0,
                Margin = icon.Margin.ToPlatform(),
                Padding = icon.Padding.ToPlatform(),
                BorderThickness = new(0),
                HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch,
                VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Stretch,
            };
            NativeLook.GiveSubtleEffect(button);
            WAutomationProperties.SetName(button, icon.Description ?? string.Empty);
            button.Click += (_, _) => pressed();
            return button;
        }

        // A glyph is drawn as text, which stays sharp at any scale; .NET MAUI would make a bitmap of it.
        private FrameworkElement Draw(FieldAccessory icon)
        {
            FrameworkElement picture;
            if (icon.Source is FontImageSource glyph)
            {
                var font = Microsoft.Maui.Font.OfSize(glyph.FontFamily, glyph.Size);
                var text = new WFontIcon
                {
                    Glyph = glyph.Glyph,
                    FontSize = glyph.Size,
                    FontFamily = _mauiContext.Services.GetRequiredService<IFontManager>().GetFontFamily(font),
                };
                if (glyph.Color is { } color)
                {
                    text.Foreground = color.ToPlatform();
                }

                picture = text;
            }
            else
            {
                var image = new WImage { Stretch = Microsoft.UI.Xaml.Media.Stretch.None };
                _ = LoadAsync(icon, image);
                picture = image;
            }

            picture.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Center;
            picture.VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center;
            WAutomationProperties.SetAccessibilityView(picture, AccessibilityView.Raw);
            return picture;
        }

        private async Task LoadAsync(FieldAccessory icon, WImage picture)
        {
            var result = await icon.Source.GetPlatformImageAsync(_mauiContext);
            picture.Source = result?.Value;
        }
    }

    // .NET MAUI's own hides everything inside a button from a screen reader. This one hides all but the
    // icons that can be pressed. Partial, because WinUI is handed this type.
    private sealed partial class FieldButtonAutomationPeer(WButton owner) : ButtonAutomationPeer(owner)
    {
        protected override IList<AutomationPeer> GetChildrenCore() =>
            [.. (base.GetChildrenCore() ?? []).Where(peer => peer is ButtonAutomationPeer)];

        protected override AutomationPeer? GetLabeledByCore() =>
            base.GetChildrenCore()?.FirstOrDefault(peer => peer is TextBlockAutomationPeer);
    }
#elif IOS || MACCATALYST
    /// <summary>
    /// Gets false: .NET MAUI puts its buttons in a container to size them round an image, and without one
    /// the field is one native view.
    /// </summary>
    public override bool NeedsContainer => false;

    /// <inheritdoc/>
    protected override UIButton CreatePlatformView() => new FieldButton((ButtonBackedField)VirtualView);

    /// <summary>The native field.</summary>
    internal sealed class FieldButton : UIButton, IUIAccessibilityContainer
    {
        // Weakly, because an NSObject that holds the field keeps both alive for good.
        private readonly WeakReference<ButtonBackedField> _field;

        private readonly Dictionary<FieldAccessory, UIButton> _shown = [];

        private readonly CAShapeLayer _border = new() { FillRule = CAShapeLayer.FillRuleEvenOdd };

        private Thickness _thickness;

        private double _radius;

        public FieldButton(ButtonBackedField field)
            : base(CGRect.Empty)
        {
            _field = new(field);
            HorizontalAlignment = UIControlContentHorizontalAlignment.Leading;
            TitleLabel.LineBreakMode = UILineBreakMode.TailTruncation;
            Layer.AddSublayer(_border);
        }

        // A button of the system's own type fades its title while it is pressed; this type does nothing.
        public override bool Highlighted
        {
            get => base.Highlighted;
            set
            {
                base.Highlighted = value;
                TitleLabel.Alpha = value ? 0.2f : 1;
            }
        }

        public void SetBorder(Thickness thickness, double radius, bool isEnabled)
        {
            _thickness = thickness;
            _radius = radius;
            _border.FillColor = UIColor.Black.ColorWithAlpha(isEnabled ? 1 : 0.38f).CGColor;
            SetNeedsLayout();
        }

        public void ShowIcons(IMauiContext context)
        {
            if (!_field.TryGetTarget(out var field))
            {
                return;
            }

            var icons = field.VisibleAccessories;
            foreach (var (icon, view) in _shown.Where(pair => !icons.Contains(pair.Key)).ToArray())
            {
                view.RemoveFromSuperview();
                _shown.Remove(icon);
            }

            foreach (var icon in icons)
            {
                if (!_shown.TryGetValue(icon, out var view))
                {
                    _shown[icon] = view = Create(icon, field, context);
                    AddSubview(view);
                }

                view.Alpha = field.IsEnabled ? 1 : 0.38f;
                if (icon.Pressed is not null)
                {
                    // It is a button of its own, which the field being disabled does not disable.
                    view.Enabled = field.IsEnabled;
                }
            }

            SetNeedsLayout();
        }

        // One that had to be loaded says how wide it is only now.
        private void PictureArrived()
        {
            if (_field.TryGetTarget(out var field))
            {
                field.Handler?.UpdateValue(nameof(IPadding.Padding));
                SetNeedsLayout();
            }
        }

        public override void LayoutSubviews()
        {
            base.LayoutSubviews();
            if (!_field.TryGetTarget(out var field))
            {
                return;
            }

            var isRightToLeft = EffectiveUserInterfaceLayoutDirection == UIUserInterfaceLayoutDirection.RightToLeft;
            foreach (var icon in field.VisibleAccessories)
            {
                if (_shown.TryGetValue(icon, out var view))
                {
                    var (bounds, middle) = field.PlaceOf(icon, Bounds.Width, Bounds.Height);
                    view.Frame = bounds;
                    PutPictureAt(view, middle.X - bounds.Center.X, middle.Y - bounds.Center.Y);
                }
            }

            PlaceBorder();
            DescribeToScreenReaders(field, isRightToLeft);
        }

        private static UIButton Create(FieldAccessory icon, ButtonBackedField field, IMauiContext context)
        {
            // Looked at only: a press goes through to the field.
            if (icon.Pressed is not { } pressed)
            {
                var picture = new UIButton(UIButtonType.System) { UserInteractionEnabled = false };
                _ = DrawAsync(picture, icon, context);
                return picture;
            }

            var button = new UIButton(UIButtonType.System)
            {
                AccessibilityLabel = icon.Description,
                AccessibilityIdentifier = $"{field.AutomationId}.{icon.Description}",
            };
            _ = DrawAsync(button, icon, context);
            button.TouchUpInside += (_, _) => pressed();
            return button;
        }

        private static async Task DrawAsync(UIButton button, FieldAccessory icon, IMauiContext context)
        {
            // A glyph is drawn as text, as on Windows, which needs no bitmap.
            if (icon.Source is FontImageSource glyph)
            {
                var font = Microsoft.Maui.Font.OfSize(glyph.FontFamily, glyph.Size);
                button.TitleLabel.Font = context.Services.GetRequiredService<IFontManager>().GetFont(font);
                button.TitleLabel.LineBreakMode = UILineBreakMode.Clip;
                button.SetTitle(glyph.Glyph, UIControlState.Normal);
                using var text = new NSString(glyph.Glyph);
                icon.PictureWidth = Math.Ceiling(text.GetSizeUsingAttributes(new UIStringAttributes { Font = button.TitleLabel.Font }).Width);
                if (glyph.Color is { } color)
                {
                    button.SetTitleColor(color.ToPlatform(), UIControlState.Normal);
                }

                return;
            }

            var result = await icon.Source.GetPlatformImageAsync(context);
            button.SetImage(result?.Value?.ImageWithRenderingMode(UIImageRenderingMode.AlwaysOriginal), UIControlState.Normal);
            icon.PictureWidth = result?.Value?.Size.Width ?? 0;
            (button.Superview as FieldButton)?.PictureArrived();
        }

        // Insets on one side alone push the picture away from the middle by half of them.
        private static void PutPictureAt(UIButton view, double x, double y)
        {
#pragma warning disable CA1422 // .NET MAUI's button uses these insets too; a button without a configuration heeds them.
            view.ContentEdgeInsets = new UIEdgeInsets(
                (nfloat)Math.Max(0, 2 * y),
                (nfloat)Math.Max(0, 2 * x),
                (nfloat)Math.Max(0, -2 * y),
                (nfloat)Math.Max(0, -2 * x));
#pragma warning restore CA1422
        }

        private void PlaceBorder()
        {
            var outer = Bounds;
            var inner = new CGRect(
                outer.X + _thickness.Left,
                outer.Y + _thickness.Top,
                Math.Max(0, outer.Width - _thickness.HorizontalThickness),
                Math.Max(0, outer.Height - _thickness.VerticalThickness));
            var path = UIBezierPath.FromRoundedRect(outer, (nfloat)_radius);
            path.AppendPath(UIBezierPath.FromRoundedRect(inner, (nfloat)Math.Max(0, _radius - _thickness.Left)));
            CATransaction.Begin();
            CATransaction.DisableActions = true;
            _border.Frame = outer;
            _border.Path = path.CGPath;
            CATransaction.Commit();
        }

        // UIKit takes a button for one element and hides what is inside it. With an icon that can be
        // pressed, the button steps back and offers two or three: the field, and each such icon.
        private void DescribeToScreenReaders(ButtonBackedField field, bool isRightToLeft)
        {
            var buttons = field.VisibleAccessories
                .Where(icon => icon.Pressed is not null && _shown.ContainsKey(icon))
                .Select(icon => _shown[icon])
                .ToArray();
            IsAccessibilityElement = buttons.Length == 0;
            if (buttons.Length == 0)
            {
                this.SetAccessibilityElements(null);
                return;
            }

            var (start, end) = (field.LeadingRoom, field.TrailingRoom);
            var itself = new UIAccessibilityElement(this)
            {
                AccessibilityLabel = CurrentTitle,
                AccessibilityIdentifier = field.AutomationId,
                AccessibilityTraits = (ulong)(field.IsEnabled ? UIAccessibilityTrait.Button : UIAccessibilityTrait.Button | UIAccessibilityTrait.NotEnabled),
                AccessibilityFrameInContainerSpace = new CGRect(isRightToLeft ? end : start, 0, Math.Max(0, Bounds.Width - start - end), Bounds.Height),
            };
            this.SetAccessibilityElements(NSArray.FromNSObjects([itself, .. buttons]));
        }
    }
#elif ANDROID
    /// <inheritdoc/>
    protected override MaterialButton CreatePlatformView() => new FieldButton(Context, (ButtonBackedField)VirtualView, MauiContext!);

    private sealed class FieldButton : MauiMaterialButton
    {
        private readonly ButtonBackedField _field;

        private readonly IMauiContext _mauiContext;

        private readonly Dictionary<FieldAccessory, Paint> _glyphs = [];

        private readonly Dictionary<FieldAccessory, Drawable?> _pictures = [];

        private readonly Paint _highlight = new() { AntiAlias = true, Color = Color.Argb(0x1F, 0, 0, 0) };

        private readonly IconsForScreenReaders _screenReader;

        private FieldAccessory? _down;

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
            foreach (var icon in _field.VisibleAccessories)
            {
                using var bounds = BoundsOf(icon);
                var (_, middle) = _field.PlaceOf(icon, Context.FromPixels(Width), Context.FromPixels(Height));
                var (x, y) = (Context.ToPixels(middle.X), Context.ToPixels(middle.Y));
                if (icon == _down || _screenReader.IsFocused(icon))
                {
                    canvas.Save();
                    canvas.ClipRect(bounds);
                    canvas.DrawCircle(x, y, Math.Min(bounds.Width(), bounds.Height()) / 2f, _highlight);
                    canvas.Restore();
                }

                if (_glyphs.TryGetValue(icon, out var paint))
                {
                    // Centred on what is drawn rather than on the font's line, which sets a mark too low.
                    var glyph = ((FontImageSource)icon.Source).Glyph;
                    using var drawn = new Rect();
                    paint.GetTextBounds(glyph, 0, glyph.Length, drawn);
                    var alpha = paint.Alpha;
                    paint.Alpha = Enabled ? alpha : alpha * 97 / 255;
                    canvas.DrawText(glyph, x - drawn.ExactCenterX(), y - drawn.ExactCenterY(), paint);
                    paint.Alpha = alpha;
                }
                else if (_pictures.TryGetValue(icon, out var picture) && picture is not null)
                {
                    var left = (int)x - (picture.IntrinsicWidth / 2);
                    var top = (int)y - (picture.IntrinsicHeight / 2);
                    picture.SetBounds(left, top, left + picture.IntrinsicWidth, top + picture.IntrinsicHeight);
                    picture.Alpha = Enabled ? 255 : 97;
                    picture.Draw(canvas);
                }
            }
        }

        // A glyph is drawn as text, as on the other platforms: its width is known at once, and nothing
        // is loaded. Anything else says how wide it is once it has arrived.
        public void MeasurePictures()
        {
            foreach (var icon in _field.VisibleAccessories.Where(icon => !_glyphs.ContainsKey(icon) && !_pictures.ContainsKey(icon)))
            {
                if (icon.Source is not FontImageSource glyph)
                {
                    _pictures[icon] = null;
                    _ = LoadAsync(icon);
                    continue;
                }

                var font = Microsoft.Maui.Font.OfSize(glyph.FontFamily, glyph.Size);
                var paint = new Paint
                {
                    AntiAlias = true,
                    Color = (glyph.Color ?? Colors.Black).ToPlatform(),
                    TextSize = TypedValue.ApplyDimension(ComplexUnitType.Sp, (float)glyph.Size, Resources!.DisplayMetrics),
                };
                paint.SetTypeface(_mauiContext.Services.GetRequiredService<IFontManager>().GetTypeface(font));
                _glyphs[icon] = paint;
                icon.PictureWidth = Context.FromPixels(paint.MeasureText(glyph.Glyph));
            }

            Invalidate();
        }

        protected override bool DispatchHoverEvent(MotionEvent? e) =>
            (e is not null && _screenReader.DispatchHoverEvent(e)) || base.DispatchHoverEvent(e);

        // The keyboard reaches the field itself first and its icons after it. Left alone, the helper goes
        // straight to the first icon, and takes Enter even while no icon holds the focus.
        public override bool DispatchKeyEvent(KeyEvent? e)
        {
            if (e is null)
            {
                return base.DispatchKeyEvent(e);
            }

            _screenReader.LetGoOfGoneIcon();
            var towardsEnd = LayoutDirection == Android.Views.LayoutDirection.Rtl ? Keycode.DpadLeft : Keycode.DpadRight;
            var towardsStart = towardsEnd == Keycode.DpadLeft ? Keycode.DpadRight : Keycode.DpadLeft;
            if (!_screenReader.HoldsFocus)
            {
                var entersIcons = e.KeyCode == towardsEnd || (e.KeyCode == Keycode.Tab && !e.IsShiftPressed);
                return (entersIcons && _screenReader.DispatchKeyEvent(e)) || base.DispatchKeyEvent(e);
            }

            if (_screenReader.DispatchKeyEvent(e))
            {
                return true;
            }

            // Back from the first icon is the field itself, not the view before it.
            var goesBack = e.KeyCode == towardsStart || (e.KeyCode == Keycode.Tab && e.IsShiftPressed);
            if (goesBack && !_screenReader.HoldsFocus)
            {
                return true;
            }

            return base.DispatchKeyEvent(e);
        }

        protected override void OnFocusChanged(bool gainFocus, FocusSearchDirection direction, Rect? previouslyFocusedRect)
        {
            base.OnFocusChanged(gainFocus, direction, previouslyFocusedRect);

            // Coming backwards, the last icon is what comes before the next view; otherwise the field is first.
            if (!gainFocus || direction == FocusSearchDirection.Backward)
            {
                _screenReader.OnFocusChanged(gainFocus, (int)direction, previouslyFocusedRect);
            }
        }

        private Rect BoundsOf(FieldAccessory icon)
        {
            var (bounds, _) = _field.PlaceOf(icon, Context.FromPixels(Width), Context.FromPixels(Height));
            return new Rect((int)Context.ToPixels(bounds.Left), (int)Context.ToPixels(bounds.Top), (int)Context.ToPixels(bounds.Right), (int)Context.ToPixels(bounds.Bottom));
        }

        private FieldAccessory? PressableAt(float x, float y)
        {
            foreach (var icon in _field.VisibleAccessories)
            {
                using var bounds = BoundsOf(icon);
                if (icon.Pressed is not null && bounds.Contains((int)x, (int)y))
                {
                    return icon;
                }
            }

            return null;
        }

        private async Task LoadAsync(FieldAccessory icon)
        {
            var result = await icon.Source.GetPlatformImageAsync(_mauiContext);
            _pictures[icon] = result?.Value;
            icon.PictureWidth = Context.FromPixels(result?.Value?.IntrinsicWidth ?? 0);
            _field.Handler?.UpdateValue(nameof(IPadding.Padding));
            Invalidate();
        }

        // Shows each icon that can be pressed as a button of its own to a screen reader and to the
        // keyboard, although there is no view there.
        private sealed class IconsForScreenReaders(FieldButton button) : ExploreByTouchHelper(button)
        {
            public bool HoldsFocus => IconOf(KeyboardFocusedVirtualViewId) is not null;

            public bool IsFocused(FieldAccessory icon) => IconOf(KeyboardFocusedVirtualViewId) == icon;

            // An icon that went away, as the clear mark does once pressed, must not take the focus
            // back when it returns.
            public void LetGoOfGoneIcon()
            {
                if (KeyboardFocusedVirtualViewId >= 0 && !HoldsFocus)
                {
                    ClearKeyboardFocusForVirtualView(KeyboardFocusedVirtualViewId);
                }
            }

            protected override void OnVirtualViewKeyboardFocusChanged(int virtualViewId, bool hasFocus)
            {
                base.OnVirtualViewKeyboardFocusChanged(virtualViewId, hasFocus);
                button.Invalidate();
            }

            protected override int GetVirtualViewAt(float x, float y) =>
                button.PressableAt(x, y) is { } icon ? button._field.IdOf(icon) : HostId;

            protected override void GetVisibleVirtualViews(IList<Java.Lang.Integer>? virtualViewIds)
            {
                foreach (var icon in button._field.VisibleAccessories.Where(icon => icon.Pressed is not null))
                {
                    virtualViewIds?.Add(Java.Lang.Integer.ValueOf(button._field.IdOf(icon))!);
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
                node.Enabled = button.Enabled;
                node.AddAction(AccessibilityNodeInfoCompat.AccessibilityActionCompat.ActionClick);
                node.Clickable = true;
                node.Focusable = true;
            }

            protected override bool OnPerformActionForVirtualView(int virtualViewId, int action, Bundle? arguments)
            {
                if (!button.Enabled || action != AccessibilityNodeInfoCompat.ActionClick || IconOf(virtualViewId)?.Pressed is not { } pressed)
                {
                    return false;
                }

                pressed();
                return true;
            }

            private FieldAccessory? IconOf(int id) => button._field.VisibleAccessories.Find(icon => button._field.IdOf(icon) == id);
        }
    }
#endif
}
