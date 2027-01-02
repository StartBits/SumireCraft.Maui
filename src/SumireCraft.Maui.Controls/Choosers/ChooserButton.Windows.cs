using Microsoft.Maui.Platform;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using AutomationProperties = Microsoft.UI.Xaml.Automation.AutomationProperties;
using RectangleGeometry = Microsoft.UI.Xaml.Media.RectangleGeometry;
using SolidColorBrush = Microsoft.UI.Xaml.Media.SolidColorBrush;
using Thickness = Microsoft.Maui.Thickness;
using VirtualKey = Windows.System.VirtualKey;
using WinBorder = Microsoft.UI.Xaml.Controls.Border;
using WinButton = Microsoft.UI.Xaml.Controls.Button;
using WinHorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment;
using WinSize = Windows.Foundation.Size;
using WinStyle = Microsoft.UI.Xaml.Style;
using WinThickness = Microsoft.UI.Xaml.Thickness;
using WinVerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// The button a <see cref="SmrChooserField"/> is on Windows: .NET MAUI's, with a line of text in it and
/// the field's accessories round that.
/// </summary>
/// <remarks>
/// WinUI lays a button's content out itself, so an accessory that can be pressed is a button inside the
/// button. Partial, as the types below are, because WinUI is handed it (CsWinRT).
/// </remarks>
internal sealed partial class ChooserButton : MauiButton
{
    // A button that is bare until the pointer is over it, in the colours of the one that clears a
    // TextBox: a style, for it to follow the theme the field is shown in.
    private static WinStyle? _accessoryStyle;

    // How much is left of the colour of a dimmed accessory.
    private const double Dimmed = 0.38;

    private readonly ContentRow _row;

    private readonly Dictionary<int, FrameworkElement> _shown = [];

    /// <summary>
    /// Makes a button that shows the text given.
    /// </summary>
    public ChooserButton(TextBlock text)
    {
        _row = new ContentRow(text);
        Content = _row;
        Padding = default;
        HorizontalContentAlignment = WinHorizontalAlignment.Stretch;
        VerticalContentAlignment = WinVerticalAlignment.Stretch;
    }

    /// <summary>
    /// Raised with an accessory's number when it is pressed.
    /// </summary>
    public event Action<int>? AccessoryClicked;

    /// <summary>
    /// Gives the text the room round it, whose right the accessories take while there are any, and whose
    /// left the one before the text.
    /// </summary>
    public void GiveRoom(Thickness room) => _row.GiveRoom(room);

    /// <summary>
    /// Shows the accessories given in place of those shown.
    /// </summary>
    public void ShowAccessories(IReadOnlyList<AccessoryLook> looks, AccessoryLook? leading, IFontManager fonts)
    {
        // The keyboard may be on an accessory that goes, as a clear mark does once pressed. It stays on
        // the accessory while that is still to be had, and comes to the field otherwise: WinUI would
        // pick some other control.
        var (focused, state) = FocusedAccessory();

        _shown.Clear();
        _row.ShowAccessories(
            leading is null ? null : Create(leading, fonts),
            [.. looks.Select(look => _shown[look.Number] = Create(look, fonts))]);

        if (focused is not { } number)
        {
            return;
        }

        if (_shown.TryGetValue(number, out var element) && ButtonIn(element) is { } button)
        {
            // Also where it cannot be pressed, as while its command runs: from the field, the next Enter
            // would open what that opens.
            button.AllowFocusWhenDisabled = true;
            if (button.Focus(state))
            {
                return;
            }
        }

        Focus(state);
    }

    /// <inheritdoc/>
    protected override AutomationPeer OnCreateAutomationPeer() => new ChooserButtonAutomationPeer(this);

    private (int? Number, FocusState State) FocusedAccessory()
    {
        foreach (var (number, element) in _shown)
        {
            if (ButtonIn(element) is { FocusState: not FocusState.Unfocused } button)
            {
                return (number, button.FocusState);
            }
        }

        return (null, FocusState.Unfocused);
    }

    private static WinButton? ButtonIn(FrameworkElement element) => (element as WinBorder)?.Child as WinButton;

    private WinBorder Create(AccessoryLook look, IFontManager fonts)
    {
        var picture = new FontIcon
        {
            Glyph = look.Glyph,
            FontFamily = fonts.GetFontFamily(look.Font),
            FontSize = fonts.GetFontSize(look.Font),
            IsTextScaleFactorEnabled = look.Font.AutoScalingEnabled,
            HorizontalAlignment = WinHorizontalAlignment.Center,
            VerticalAlignment = WinVerticalAlignment.Center,
            Margin = Inset(look),
        };
        AutomationProperties.SetAccessibilityView(picture, AccessibilityView.Raw);
        if (look.Color is { } color)
        {
            picture.Foreground = color.ToPlatform();

            // Given no colour, it has that of the button it is in, which is dim already while the field is
            // disabled. One that can be pressed is dimmed by the style below.
            if (look.IsDimmed && !look.IsPressable)
            {
                picture.Opacity = Dimmed;
            }
        }

        // As wide as its picture where that is wider than the least it may be.
        var place = new WinBorder { Margin = look.Margin.ToPlatform(), MinWidth = look.WidthWith(0) };
        if (look.Width >= 0)
        {
            place.Width = look.Width;
        }

        if (!look.IsPressable)
        {
            place.Child = picture;

            return place;
        }

        var button = new WinButton
        {
            Style = AccessoryStyle(),
            Content = picture,
            IsEnabled = look.CanRun,
        };
        if (look.Description is { } description)
        {
            AutomationProperties.SetName(button, description);
        }

        if (look.AutomationId is { } automationId)
        {
            AutomationProperties.SetAutomationId(button, automationId);
        }

        button.Click += (_, _) => AccessoryClicked?.Invoke(look.Number);

        // What a press on it is made of goes no further: a disabled button lets all of it through to the
        // field, and any button lets the tap through, to gestures the application gave the field.
        place.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        place.Child = button;
        place.PointerPressed += static (_, e) => e.Handled = true;
        place.Tapped += static (_, e) => e.Handled = true;
        place.DoubleTapped += static (_, e) => e.Handled = true;
        place.KeyDown += static (_, e) => e.Handled |= Presses(e.Key);
        place.KeyUp += static (_, e) => e.Handled |= Presses(e.Key);

        return place;
    }

    private static bool Presses(VirtualKey key) => key is VirtualKey.Enter or VirtualKey.Space;

    // The padding, or where the width is given only what moves the picture off the middle: the rest would
    // cut the picture where the width leaves it less room than that.
    private static WinThickness Inset(AccessoryLook look)
    {
        var padding = look.Padding;

        return look.Width < 0
            ? padding.ToPlatform()
            : new WinThickness(
                Math.Max(0, padding.Left - padding.Right),
                Math.Max(0, padding.Top - padding.Bottom),
                Math.Max(0, padding.Right - padding.Left),
                Math.Max(0, padding.Bottom - padding.Top));
    }

    private static WinStyle AccessoryStyle() => _accessoryStyle ??= (WinStyle)XamlReader.Load(
        """
        <Style
            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
            TargetType="Button">
            <Setter Property="Background" Value="Transparent" />
            <Setter Property="Foreground" Value="{ThemeResource TextFillColorPrimaryBrush}" />
            <Setter Property="Padding" Value="0" />
            <Setter Property="BorderThickness" Value="0" />
            <Setter Property="CornerRadius" Value="{ThemeResource ControlCornerRadius}" />
            <Setter Property="HorizontalAlignment" Value="Stretch" />
            <Setter Property="VerticalAlignment" Value="Stretch" />
            <Setter Property="UseSystemFocusVisuals" Value="True" />
            <Setter Property="FocusVisualMargin" Value="0" />
            <Setter Property="Template">
                <Setter.Value>
                    <ControlTemplate TargetType="Button">
                        <ContentPresenter
                            x:Name="ContentPresenter"
                            Background="{TemplateBinding Background}"
                            CornerRadius="{TemplateBinding CornerRadius}"
                            Content="{TemplateBinding Content}"
                            Foreground="{TemplateBinding Foreground}"
                            HorizontalContentAlignment="Stretch"
                            VerticalContentAlignment="Stretch">
                            <VisualStateManager.VisualStateGroups>
                                <VisualStateGroup x:Name="CommonStates">
                                    <VisualState x:Name="Normal" />
                                    <VisualState x:Name="PointerOver">
                                        <VisualState.Setters>
                                            <Setter Target="ContentPresenter.Background" Value="{ThemeResource TextControlButtonBackgroundPointerOver}" />
                                            <Setter Target="ContentPresenter.Foreground" Value="{ThemeResource TextControlButtonForegroundPointerOver}" />
                                        </VisualState.Setters>
                                    </VisualState>
                                    <VisualState x:Name="Pressed">
                                        <VisualState.Setters>
                                            <Setter Target="ContentPresenter.Background" Value="{ThemeResource TextControlButtonBackgroundPressed}" />
                                            <Setter Target="ContentPresenter.Foreground" Value="{ThemeResource TextControlButtonForegroundPressed}" />
                                        </VisualState.Setters>
                                    </VisualState>
                                    <VisualState x:Name="Disabled">
                                        <VisualState.Setters>
                                            <Setter Target="ContentPresenter.Opacity" Value="0.38" />
                                        </VisualState.Setters>
                                    </VisualState>
                                </VisualStateGroup>
                            </VisualStateManager.VisualStateGroups>
                        </ContentPresenter>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
        """);

    // The text, the accessories after it, the last outermost, and the one before it. They are as high as
    // the field and never make it higher, as on the other platforms. WinUI turns the row round in a field
    // laid out right to left.
    private sealed partial class ContentRow : Panel
    {
        private readonly TextBlock _text;

        private IReadOnlyList<FrameworkElement> _accessories = [];

        private FrameworkElement? _leading;

        private Thickness _room;

        public ContentRow(TextBlock text)
        {
            _text = text;
            Children.Add(text);
        }

        public void GiveRoom(Thickness room)
        {
            _room = room;
            InvalidateMeasure();
        }

        // The keyboard goes through them in the order they are given.
        public void ShowAccessories(FrameworkElement? leading, IReadOnlyList<FrameworkElement> accessories)
        {
            while (Children.Count > 1)
            {
                Children.RemoveAt(1);
            }

            _leading = leading;
            _accessories = accessories;
            if (leading is not null)
            {
                Children.Add(leading);
            }

            foreach (var accessory in accessories)
            {
                Children.Add(accessory);
            }
        }

        protected override WinSize MeasureOverride(WinSize availableSize)
        {
            foreach (var picture in Children.Skip(1))
            {
                picture.Measure(new WinSize(double.PositiveInfinity, double.PositiveInfinity));
            }

            var taken = BeforeText + AfterText;
            _text.Measure(new WinSize(Math.Max(0, availableSize.Width - taken), double.PositiveInfinity));

            return new WinSize(
                Math.Min(availableSize.Width, _text.DesiredSize.Width + taken),
                Math.Min(availableSize.Height, _text.DesiredSize.Height + _room.VerticalThickness));
        }

        protected override WinSize ArrangeOverride(WinSize finalSize)
        {
            var right = finalSize.Width;
            var isCut = false;
            foreach (var accessory in _accessories.Reverse())
            {
                right -= accessory.DesiredSize.Width;
                Place(accessory, right);
            }

            if (_leading is not null)
            {
                Place(_leading, 0);
            }

            Clip = isCut ? new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, 0, finalSize.Width, finalSize.Height) } : null;

            var height = _text.DesiredSize.Height;
            var above = Math.Max(0, (finalSize.Height - _room.VerticalThickness - height) / 2);
            var textWidth = Math.Max(0, finalSize.Width - BeforeText - AfterText);
            _text.Arrange(new Windows.Foundation.Rect(BeforeText, _room.Top + above, textWidth, height));

            return finalSize;

            // One higher than the field keeps its middle on the field's, and is cut above and below.
            void Place(FrameworkElement picture, double left)
            {
                var high = Math.Max(finalSize.Height, picture.DesiredSize.Height);
                picture.Arrange(new Windows.Foundation.Rect(Math.Max(0, left), (finalSize.Height - high) / 2, picture.DesiredSize.Width, high));
                isCut |= high > finalSize.Height;
            }
        }

        // The width that is not the text's, once what is there has been measured.
        private double BeforeText => _leading?.DesiredSize.Width ?? _room.Left;

        private double AfterText => _accessories.Count > 0 ? _accessories.Sum(accessory => accessory.DesiredSize.Width) : _room.Right;
    }

    // .NET MAUI's own hides all that is in a button from a screen reader. This one hides all but the
    // accessories that can be pressed.
    private sealed partial class ChooserButtonAutomationPeer(ChooserButton owner) : ButtonAutomationPeer(owner)
    {
        protected override IList<AutomationPeer> GetChildrenCore() =>
            [.. (base.GetChildrenCore() ?? []).Where(peer => peer is ButtonAutomationPeer)];

        protected override AutomationPeer? GetLabeledByCore() =>
            base.GetChildrenCore()?.FirstOrDefault(peer => peer is TextBlockAutomationPeer);
    }
}
