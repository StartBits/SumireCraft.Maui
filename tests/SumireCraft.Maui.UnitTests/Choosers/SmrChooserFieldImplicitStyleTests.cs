using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Choosers;

// .NET MAUI gives a view its application's styles as the view is made, before the field's own
// constructor has run.
[Collection(ApplicationCollection.Name)]
public sealed class SmrChooserFieldImplicitStyleTests : IDisposable
{
    public void Dispose() => Application.Current = null;

    [Fact]
    public void AStyleThatDisablesEveryField_ReachesOneAsItIsMade()
    {
        _ = new Application
        {
            Resources =
            {
                new Style(typeof(SmrChooserField))
                {
                    Setters = { new Setter { Property = VisualElement.IsEnabledProperty, Value = false } },
                },
            },
        };

        var field = new SmrChooserField { Accessories = { new SmrClearAccessory() } };

        Assert.False(field.IsEnabled);
        Assert.Single(field.Accessories);
    }
}
