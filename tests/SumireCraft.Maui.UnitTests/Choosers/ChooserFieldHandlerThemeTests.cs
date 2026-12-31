using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Choosers;

// The handler hears of the application's theme, and an Application makes itself current for the whole
// process, hence the collection that runs on its own.
[Collection(ApplicationCollection.Name)]
public sealed class ChooserFieldHandlerThemeTests : IDisposable
{
    public void Dispose() => Application.Current = null;

    // An application that shows another page as it hears of the theme closes the one the field is on,
    // and the field's handler is still told of the theme after that.
    [Fact]
    public void TheThemeChanging_AsTheFieldGoes_IsPassedOver()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        var handler = new ChooserFieldHandler();
        application.RequestedThemeChanged += CloseTheField;

        using var services = new ServiceCollection().BuildServiceProvider();
        handler.SetMauiContext(new MauiContext(services));
        handler.SetVirtualView(new SmrChooserField());

        application.UserAppTheme = AppTheme.Dark;

        Assert.Null(((IElementHandler)handler).VirtualView);

        void CloseTheField(object? sender, AppThemeChangedEventArgs e) => ((IElementHandler)handler).DisconnectHandler();
    }
}
