using Microsoft.Maui.Platform;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Brush = Microsoft.UI.Xaml.Media.Brush;
using SolidColorBrush = Microsoft.UI.Xaml.Media.SolidColorBrush;
using Thickness = Microsoft.Maui.Thickness;
using WinCornerRadius = Microsoft.UI.Xaml.CornerRadius;
using WinResourceDictionary = Microsoft.UI.Xaml.ResourceDictionary;
using WinStyle = Microsoft.UI.Xaml.Style;
using WinThickness = Microsoft.UI.Xaml.Thickness;

namespace SumireCraft.Maui.Controls;

// On Windows the field is .NET MAUI's button with one TextBlock in it (ChooserButton). WinUI's template
// draws a button's background and border, and swaps their brushes for theme resources as the pointer
// moves over it, it is pressed or disabled. Those resources are given in the button's own resources:
// bare until the pointer is over it, unless the application gave a background, and the border in one
// colour throughout.
internal sealed partial class ChooserFieldHandler
{
    private static readonly string[] FillKeys =
        ["ButtonBackground", "ButtonBackgroundPointerOver", "ButtonBackgroundPressed", "ButtonBackgroundDisabled"];

    private static readonly string[] LineKeys =
        ["ButtonBorderBrush", "ButtonBorderBrushPointerOver", "ButtonBorderBrushPressed", "ButtonBorderBrushDisabled"];

    // The room a TextBox keeps round its text, inside its border: WinUI's TextControlThemePadding, but
    // for the right, whose six are for the clear button.
    private static readonly Thickness EntryPadding = new(10, 5, 10, 6);

    // A placeholder in the platform's own colour, that of a TextBox's: a style, for it to follow the theme
    // the field is shown in.
    private static WinStyle? _placeholderStyle;

    private readonly TextBlock _text = new()
    {
        TextTrimming = TextTrimming.CharacterEllipsis,
        MaxLines = 1,
    };

    // The border's brush while the field gives its colour, whose colour every state's then is.
    private SolidColorBrush? _line;

    /// <inheritdoc/>
    protected override ChooserButton CreatePlatformView()
    {
        var button = new ChooserButton(_text);
        button.Resources.MergedDictionaries.Add(CreateBareLook());

        return button;
    }

    partial void ConnectButton(ChooserButton button)
    {
        button.Click += OnClick;
        button.AccessoryClicked += OnAccessoryClicked;
        button.Tapped += OnTapped;
        button.DoubleTapped += OnDoubleTapped;
    }

    partial void DisconnectButton(ChooserButton button)
    {
        button.Click -= OnClick;
        button.AccessoryClicked -= OnAccessoryClicked;
        button.Tapped -= OnTapped;
        button.DoubleTapped -= OnDoubleTapped;
    }

    static partial void GetDefaultFontSize(IFontManager fonts, ref double size) => size = fonts.DefaultFontSize;

    partial void ShowFont() => _text.UpdateFont(((ITextStyle)VirtualView).Font, Fonts);

    partial void ShowText()
    {
        _text.Text = VirtualView.ShownText;

        // With neither a colour nor a style of its own, the text takes the button's, which has one for
        // each of its states.
        if (VirtualView.ShownColor is { } color)
        {
            _text.Foreground = color.ToPlatform();
        }
        else
        {
            _text.ClearValue(TextBlock.ForegroundProperty);
        }

        _text.Style = VirtualView is { ShowsPlaceholder: true, IsEnabled: true } ? PlaceholderStyle() : null;
    }

    partial void ShowFill()
    {
        var fill = ((IView)VirtualView).Background?.ToPlatform();
        if (SetForEveryState(FillKeys, fill))
        {
            BorderAttachment.ReadThemeAgain(PlatformView);
        }
    }

    partial void ShowAccessories() => PlatformView.ShowAccessories(_accessories, _leading, Fonts);

    partial void ShowBox()
    {
        // WinUI mirrors a control laid out right to left by itself, its border, padding and corners
        // included, so they are handed over as given.
        var look = InputBorder.LookOf(VirtualView) ?? default;
        var (thickness, radius) = (look.Thickness, look.CornerRadius);
        PlatformView.BorderThickness = new WinThickness(thickness.Left, thickness.Top, thickness.Right, thickness.Bottom);
        PlatformView.CornerRadius = new WinCornerRadius(radius.TopLeft, radius.TopRight, radius.BottomRight, radius.BottomLeft);

        PlatformView.GiveRoom(VirtualView.Padding ?? EntryPadding);

        if (look.Color is { } color)
        {
            _line ??= new SolidColorBrush();
            _line.Color = color.ToWindowsColor();
        }
        else
        {
            _line = null;
        }

        if (SetForEveryState(LineKeys, _line))
        {
            BorderAttachment.ReadThemeAgain(PlatformView);
        }
    }

    private IFontManager Fonts => MauiContext!.Services.GetRequiredService<IFontManager>();

    private void OnClick(object sender, RoutedEventArgs e) => VirtualView.SendClicked();

    private void OnAccessoryClicked(int number) => VirtualView.SendAccessoryClicked(number);

    // WinUI hands a button's tap on to what the button is in, whose own tap gesture would run beside the
    // field's command. .NET MAUI stops it for its own buttons, through a member no other handler can
    // override (ViewHandler.PreventGestureBubbling, 10.0.20), and lets it by, as here, for a gesture the
    // button itself was given.
    private void OnTapped(object sender, TappedRoutedEventArgs e) => e.Handled |= !HearsTaps(1);

    private void OnDoubleTapped(object sender, DoubleTappedRoutedEventArgs e) => e.Handled |= !HearsTaps(2);

    private bool HearsTaps(int most) =>
        VirtualView.GestureRecognizers.OfType<TapGestureRecognizer>().Any(tap => tap.NumberOfTapsRequired <= most);

    // Gives the button a brush for all its states, or with none leaves them to the bare look. Says
    // whether that changed anything.
    private bool SetForEveryState(string[] keys, Brush? brush)
    {
        var resources = PlatformView.Resources;
        var changed = false;
        foreach (var key in keys)
        {
            if (brush is null)
            {
                changed |= resources.Remove(key);
            }
            else if (!resources.TryGetValue(key, out var held) || !Equals(held, brush))
            {
                resources[key] = brush;
                changed = true;
            }
        }

        return changed;
    }

    private static WinStyle PlaceholderStyle() => _placeholderStyle ??= (WinStyle)XamlReader.Load(
        """
        <Style xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" TargetType="TextBlock">
            <Setter Property="Foreground" Value="{ThemeResource TextControlPlaceholderForeground}" />
        </Style>
        """);

    // What the button looks like when the field says nothing: WinUI's own colours for a control that is
    // bare until the pointer is over it (SubtleFillColor...) and for text (TextFillColor...). Written
    // out for each theme, because a resource named here would be looked up in the application's theme,
    // which need not be the one the field is shown in. High contrast is given nothing, which
    // leaves the button WinUI's own there, in the colours the reader chose (seen in Windows 11's
    // "Desert"): with no dictionary for it, WinUI would fall back on "Default", the dark theme's white.
    private static WinResourceDictionary CreateBareLook() => (WinResourceDictionary)XamlReader.Load(
        """
        <ResourceDictionary
            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
            <ResourceDictionary.ThemeDictionaries>
                <ResourceDictionary x:Key="Light">
                    <SolidColorBrush x:Key="ButtonBackground" Color="Transparent" />
                    <SolidColorBrush x:Key="ButtonBackgroundPointerOver" Color="#09000000" />
                    <SolidColorBrush x:Key="ButtonBackgroundPressed" Color="#06000000" />
                    <SolidColorBrush x:Key="ButtonBackgroundDisabled" Color="Transparent" />
                    <SolidColorBrush x:Key="ButtonBorderBrush" Color="#E4000000" />
                    <SolidColorBrush x:Key="ButtonBorderBrushPointerOver" Color="#E4000000" />
                    <SolidColorBrush x:Key="ButtonBorderBrushPressed" Color="#E4000000" />
                    <SolidColorBrush x:Key="ButtonBorderBrushDisabled" Color="#5C000000" />
                </ResourceDictionary>
                <ResourceDictionary x:Key="Default">
                    <SolidColorBrush x:Key="ButtonBackground" Color="Transparent" />
                    <SolidColorBrush x:Key="ButtonBackgroundPointerOver" Color="#0FFFFFFF" />
                    <SolidColorBrush x:Key="ButtonBackgroundPressed" Color="#0AFFFFFF" />
                    <SolidColorBrush x:Key="ButtonBackgroundDisabled" Color="Transparent" />
                    <SolidColorBrush x:Key="ButtonBorderBrush" Color="#FFFFFFFF" />
                    <SolidColorBrush x:Key="ButtonBorderBrushPointerOver" Color="#FFFFFFFF" />
                    <SolidColorBrush x:Key="ButtonBorderBrushPressed" Color="#FFFFFFFF" />
                    <SolidColorBrush x:Key="ButtonBorderBrushDisabled" Color="#5DFFFFFF" />
                </ResourceDictionary>
                <ResourceDictionary x:Key="HighContrast" />
            </ResourceDictionary.ThemeDictionaries>
        </ResourceDictionary>
        """);
}
