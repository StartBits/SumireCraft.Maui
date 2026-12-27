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
            button.InsetTop = 0;
            button.InsetBottom = 0;
            button.SetMinWidth(0);
            button.SetMinimumWidth(0);
            button.SetMaxLines(1);
            button.Ellipsize = Android.Text.TextUtils.TruncateAt.End;
            button.StateListAnimator = null;
            button.Background = new BorderDrawable(thickness, radius, button.Resources!.DisplayMetrics!.Density);
        }
#elif WINDOWS
        if (view.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.Button button)
        {
            var clear = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            var line = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Black);
            foreach (var state in new[] { string.Empty, "PointerOver", "Pressed", "Disabled" })
            {
                button.Resources["ButtonBackground" + state] = clear;
                button.Resources["ButtonBorderBrush" + state] = line;
            }

            button.Background = clear;
            button.BorderBrush = line;
            button.BorderThickness = new(thickness.Left, thickness.Top, thickness.Right, thickness.Bottom);
            button.CornerRadius = new(radius);
            button.HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Left;
        }
#endif
    }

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
    private sealed class BorderDrawable(Thickness thickness, double radius, float density) : Android.Graphics.Drawables.Drawable
    {
        private readonly Android.Graphics.Paint _paint = new() { AntiAlias = true, Color = Android.Graphics.Color.Black };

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
