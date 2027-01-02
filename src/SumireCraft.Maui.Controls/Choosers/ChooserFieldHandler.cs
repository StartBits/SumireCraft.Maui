using Microsoft.Maui.Handlers;
#if ANDROID || IOS || MACCATALYST || WINDOWS
using PlatformButton = SumireCraft.Maui.Controls.ChooserButton;
#else
using PlatformButton = object;
#endif

namespace SumireCraft.Maui.Controls;

/// <summary>
/// Shows a <see cref="SmrChooserField"/> as one native view, the platform's button.
/// </summary>
/// <remarks>
/// <para>
/// This is one of the few places the library reaches the platform (Platform-specific code in
/// CLAUDE.md). A field made of .NET MAUI's own views would be two of them at least, since a Label takes
/// no border on every platform, and to a screen reader and the keyboard it would not be a button. A
/// type derived from .NET MAUI's Button would carry properties whose names the border needs, with
/// other types: a CornerRadius that is one int.
/// </para>
/// <para>
/// Nor does it derive from .NET MAUI's ButtonHandler, which on Android puts a background of its own in
/// each time the button is laid out, once the application gave it one, and with it takes the border
/// away (.NET MAUI 10.0.20). Mapped from ViewHandler's mapper rather than a button's, the field is also
/// left alone by what an application adds to ButtonHandler.Mapper for its buttons.
/// </para>
/// </remarks>
internal sealed partial class ChooserFieldHandler : ViewHandler<SmrChooserField, PlatformButton>
{
    private static readonly PropertyMapper<SmrChooserField, ChooserFieldHandler> FieldMapper = new(ViewMapper)
    {
        [nameof(SmrChooserField.Text)] = static (handler, _) => handler.Show(text: true, accessories: true),
        [nameof(SmrChooserField.Placeholder)] = static (handler, _) => handler.Show(text: true),
        [nameof(SmrChooserField.PlaceholderColor)] = static (handler, _) => handler.Show(text: true),
        [nameof(SmrChooserField.FontFamily)] = static (handler, _) => handler.Show(font: true, accessories: true),
        [nameof(SmrChooserField.FontSize)] = static (handler, _) => handler.Show(font: true, accessories: true),
        [nameof(SmrChooserField.FontAttributes)] = static (handler, _) => handler.Show(font: true),
        [nameof(SmrChooserField.FontAutoScalingEnabled)] = static (handler, _) => handler.Show(font: true, accessories: true),
        [nameof(SmrChooserField.BorderThickness)] = static (handler, _) => handler.Show(box: true),
        [nameof(SmrChooserField.CornerRadius)] = static (handler, _) => handler.Show(box: true),
        [nameof(SmrChooserField.BorderColor)] = static (handler, _) => handler.Show(box: true),
        [nameof(SmrChooserField.Padding)] = static (handler, _) => handler.Show(box: true),

        // The box too, for one that does not show yet: Apple's platforms make ready for the first
        // accessory before it shows.
        [nameof(SmrChooserField.Accessories)] = static (handler, _) => handler.Show(accessories: true, box: true),

        // A border with no colour of its own takes the text's, and so does an accessory.
        [nameof(SmrChooserField.TextColor)] = static (handler, _) => handler.Show(text: true, accessories: true, box: true),

        // .NET MAUI's own would put a plain background in place of the one drawn here.
        [nameof(IView.Background)] = static (handler, _) => handler.Show(fill: true, box: true),

        // The platform's own colours differ while the field is disabled.
        [nameof(IView.IsEnabled)] = static (handler, field) =>
        {
            MapIsEnabled(handler, field);
            handler.Show(text: true, accessories: true, box: true);
        },

        // On Apple's platforms the button of a field that has accessories, or had, steps back, and what it
        // was given to be read is handed on as it is laid out.
        [nameof(IView.Semantics)] = static (handler, field) =>
        {
            MapSemantics(handler, field);
            handler.Show(box: true);
        },

        // The border's sides, the padding's and the accessories turn with it.
        [nameof(IView.FlowDirection)] = static (handler, field) =>
        {
            MapFlowDirection(handler, field);
            handler.Show(box: true);
        },
    };

    // What the platform shows of the accessories after the text, and of the one before it.
    private IReadOnlyList<AccessoryLook> _accessories = [];
    private AccessoryLook? _leading;

    // Whether the properties are being mapped for the first time, all of them one after another.
    private bool _connecting;

    public ChooserFieldHandler()
        : base(FieldMapper)
    {
    }

    /// <inheritdoc/>
    public override void SetVirtualView(IView view)
    {
        // Each part is shown once at the end rather than once for every property it is made of.
        _connecting = true;
        base.SetVirtualView(view);
        _connecting = false;
        Show(font: true, text: true, fill: true, accessories: true, box: true);
    }

#if !(ANDROID || IOS || MACCATALYST || WINDOWS)
    // Plain net10.0 has no platform, and so no button.
    /// <inheritdoc/>
    protected override PlatformButton CreatePlatformView() => new();
#endif

    /// <inheritdoc/>
    protected override void ConnectHandler(PlatformButton platformView)
    {
        base.ConnectHandler(platformView);
        ConnectButton(platformView);

        // The application raises this through a weak event manager, so listening to it keeps
        // nothing alive.
        if (Application.Current is { } application)
        {
            application.RequestedThemeChanged += OnThemeChanged;
        }
    }

    /// <inheritdoc/>
    protected override void DisconnectHandler(PlatformButton platformView)
    {
        if (Application.Current is { } application)
        {
            application.RequestedThemeChanged -= OnThemeChanged;
        }

        DisconnectButton(platformView);
        base.DisconnectHandler(platformView);
    }

    // The platform's own colours are those of the theme they were read in: read again in the new one,
    // once the platform has taken it on. By then the field may be gone, and its handler with nothing to
    // show it on.
    private void OnThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        // Gone already when another who heard of the theme first closed the page: whoever was listening
        // as the event was raised is still called. VirtualView would throw then; the interface's is null.
        if (((IElementHandler)this).VirtualView is not SmrChooserField field)
        {
            return;
        }

        field.Dispatcher.Dispatch(() =>
        {
            if (((IElementHandler)this).PlatformView is not null)
            {
                ShowAccessories();
                Show(text: true, box: true);
            }
        });
    }

    private void Show(bool font = false, bool text = false, bool fill = false, bool accessories = false, bool box = false)
    {
        if (_connecting)
        {
            return;
        }

        if (font)
        {
            ShowFont();
        }

        if (text)
        {
            ShowText();
        }

        if (fill)
        {
            ShowFill();
        }

        if (accessories && TakeAccessories())
        {
            ShowAccessories();
            box = true;
        }

        if (box)
        {
            ShowBox();
        }
    }

    // Looks at what the field's accessories are now. Says whether that is another than the platform shows.
    private bool TakeAccessories()
    {
        var size = 0.0;
        GetDefaultFontSize(MauiContext!.Services.GetRequiredService<IFontManager>(), ref size);
        var now = VirtualView.ShownAccessories(size);
        var leading = VirtualView.ShownLeadingAccessory(size);
        if (now.SequenceEqual(_accessories) && leading == _leading)
        {
            return false;
        }

        _accessories = now;
        _leading = leading;

        return true;
    }

    // Each of these is implemented by a platform's part of this type where the platform needs it, and
    // left out on plain net10.0, where there is no platform: C# allows that only in a partial method's
    // original form, which takes no accessibility modifier.

    // Has the button tell the field when it is pressed.
    partial void ConnectButton(PlatformButton button);

    // Undoes what ConnectButton did.
    partial void DisconnectButton(PlatformButton button);

    // Gives the button the field's font.
    partial void ShowFont();

    // Shows the text or the placeholder, in its colour.
    partial void ShowText();

    // Fills the button with the field's background, where that is apart from its border.
    partial void ShowFill();

    // Gets the size the platform gives a field's text that has none.
    static partial void GetDefaultFontSize(IFontManager fonts, ref double size);

    // Shows the accessories there are now, in place of those shown before. ShowBox comes after it, and
    // keeps the text off them.
    partial void ShowAccessories();

    // Draws the border, and keeps the text off it and the accessories inside it.
    partial void ShowBox();
}
