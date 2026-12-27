namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: draws the border on the native view of each candidate.
/// </summary>
internal static class NativeLook
{
    /// <summary>Draws the border of candidate C, whose native view is a button.</summary>
    public static void OnButton(View view, Thickness thickness, double radius)
    {
#if ANDROID
        if (view.Handler?.PlatformView is Google.Android.Material.Button.MaterialButton button)
        {
            button.SetAllCaps(false);
            button.Gravity = Android.Views.GravityFlags.Start | Android.Views.GravityFlags.CenterVertical;

            // Gravity alone puts Latin text at the left of a field laid out right to left.
            button.TextAlignment = Android.Views.TextAlignment.ViewStart;
            button.InsetTop = 0;
            button.InsetBottom = 0;
            button.SetMinWidth(0);
            button.SetMinimumWidth(0);
            button.SetMaxLines(1);
            button.Ellipsize = Android.Text.TextUtils.TruncateAt.End;
            button.StateListAnimator = null;

            // A ripple round the border gives the press its effect back, and its mask keeps the ripple
            // and the focus inside the corners.
            var density = button.Resources!.DisplayMetrics!.Density;
            var mask = new Android.Graphics.Drawables.GradientDrawable();
            mask.SetColor(Android.Graphics.Color.White);
            mask.SetCornerRadius((float)radius * density);
            button.Background = new Android.Graphics.Drawables.RippleDrawable(
                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Argb(0x1F, 0, 0, 0)),
                new BorderDrawable(thickness, radius, density, view.IsEnabled ? 0xFF : 0x61),
                mask);
        }
#elif WINDOWS
        if (view.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.Button button)
        {
            var line = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Black);
            foreach (var state in new[] { string.Empty, "PointerOver", "Pressed" })
            {
                button.Resources["ButtonBorderBrush" + state] = line;
            }

            button.Resources["ButtonBorderBrushDisabled"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Black) { Opacity = 0.38 };
            GiveSubtleEffect(button);
            button.BorderBrush = line;
            button.BorderThickness = new(thickness.Left, thickness.Top, thickness.Right, thickness.Bottom);
            button.CornerRadius = new(radius);
        }
#elif IOS || MACCATALYST
        (view.Handler?.PlatformView as FieldHandler.FieldButton)?.SetBorder(thickness, radius, view.IsEnabled);
#endif
    }

#if WINDOWS
    /// <summary>
    /// Leaves a button bare until the pointer is over it or presses it, with the brushes WinUI keeps for
    /// buttons that have no background.
    /// </summary>
    public static void GiveSubtleEffect(Microsoft.UI.Xaml.Controls.Button button)
    {
        var resources = Microsoft.UI.Xaml.Application.Current.Resources;
        button.Resources["ButtonBackground"] = resources["SubtleFillColorTransparentBrush"];
        button.Resources["ButtonBackgroundPointerOver"] = resources["SubtleFillColorSecondaryBrush"];
        button.Resources["ButtonBackgroundPressed"] = resources["SubtleFillColorTertiaryBrush"];
        button.Resources["ButtonBackgroundDisabled"] = resources["SubtleFillColorTransparentBrush"];
        button.Background = (Microsoft.UI.Xaml.Media.Brush)resources["SubtleFillColorTransparentBrush"];
    }
#endif

    /// <summary>Draws the border of candidate A, where its native view can hold one.</summary>
    public static void OnLabel(View view, Thickness thickness, double radius)
    {
#if ANDROID
        if (view.Handler?.PlatformView is Android.Widget.TextView text)
        {
            text.Background = new BorderDrawable(thickness, radius, text.Resources!.DisplayMetrics!.Density);
        }
#endif
    }

#if ANDROID
    private sealed class BorderDrawable(Thickness thickness, double radius, float density, int alpha = 0xFF) : Android.Graphics.Drawables.Drawable
    {
        private readonly Android.Graphics.Paint _paint = new() { AntiAlias = true, Color = Android.Graphics.Color.Argb(alpha, 0, 0, 0) };

        public override int Opacity => (int)Android.Graphics.Format.Translucent;

        public override void Draw(Android.Graphics.Canvas canvas)
        {
            using var outer = new Android.Graphics.RectF(Bounds);
            using var inner = new Android.Graphics.RectF(
                outer.Left + ((float)thickness.Left * density),
                outer.Top + ((float)thickness.Top * density),
                outer.Right - ((float)thickness.Right * density),
                outer.Bottom - ((float)thickness.Bottom * density));
            var corner = (float)radius * density;
            var within = Math.Max(0, corner - ((float)thickness.Left * density));
            canvas.DrawDoubleRoundRect(outer, corner, corner, inner, within, within, _paint);
        }

        public override void SetAlpha(int alpha)
        {
        }

        public override void SetColorFilter(Android.Graphics.ColorFilter? colorFilter)
        {
        }
    }
#endif
}
