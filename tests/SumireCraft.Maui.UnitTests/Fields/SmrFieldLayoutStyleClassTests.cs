using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// The names of the style classes an application styles the title and the error through are the
// application's to change, so that a type of its own derived from SmrFieldLayout leaves no Smr name in
// its styles.
public class SmrFieldLayoutStyleClassTests
{
    private static readonly Color LightError = Color.FromArgb("#B3261E");

    [Fact]
    public void TheClassNames_AreSmrFieldTitleAndSmrFieldErrorByDefault()
    {
        var field = new SmrFieldLayout();

        Assert.Equal("SmrFieldTitle", field.TitleStyleClass);
        Assert.Equal("SmrFieldError", field.ErrorStyleClass);
    }

    [Fact]
    public void AClassNameOfTheApplicationsOwn_TakesThePlaceOfTheDefaultOne()
    {
        var field = new ExposedFieldLayout { TitleStyleClass = "AppFieldTitle", ErrorStyleClass = "AppFieldError" };

        Assert.Equal(["AppFieldTitle"], field.TitleLabel.StyleClass);
        Assert.Equal(["AppFieldError"], field.ErrorLabel.StyleClass);
    }

    [Fact]
    public void AStyleForTheApplicationsTitleClass_ReachesTheTitle()
    {
        var field = new ExposedFieldLayout { Title = "Name", TitleStyleClass = "AppFieldTitle" };
        _ = new Grid { Resources = new ResourceDictionary { Style("AppFieldTitle", Label.FontSizeProperty, 20d) }, Children = { field } };

        Assert.Equal(20d, field.TitleLabel.FontSize);
    }

    [Fact]
    public void AStyleForTheDefaultTitleClass_NoLongerReachesATitleWithAClassOfItsOwn()
    {
        var field = new ExposedFieldLayout { Title = "Name", TitleStyleClass = "AppFieldTitle" };
        _ = new Grid { Resources = new ResourceDictionary { Style("SmrFieldTitle", Label.FontSizeProperty, 20d) }, Children = { field } };

        Assert.Equal(14d, field.TitleLabel.FontSize);
    }

    [Fact]
    public void AStyleForTheApplicationsErrorClass_ReplacesTheDefaultColor()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required", ErrorStyleClass = "AppFieldError" };
        _ = new Grid { Resources = new ResourceDictionary { Style("AppFieldError", Label.TextColorProperty, Colors.Teal) }, Children = { field } };

        Assert.Equal(Colors.Teal, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void AClassNameChangedOnThePage_IsTakenUp()
    {
        var field = new ExposedFieldLayout { Title = "Name", ErrorText = "Required" };
        _ = new Grid
        {
            Resources = new ResourceDictionary { Style("AppFieldTitle", Label.FontSizeProperty, 20d), Style("AppFieldError", Label.TextColorProperty, Colors.Teal) },
            Children = { field },
        };

        field.TitleStyleClass = "AppFieldTitle";
        field.ErrorStyleClass = "AppFieldError";

        Assert.Equal(20d, field.TitleLabel.FontSize);
        Assert.Equal(Colors.Teal, field.ErrorLabel.TextColor);
    }

    // With no class name the labels carry no class at all, and look as they do by default.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void NoClassName_LeavesTheDefaultsAlone(string? name)
    {
        var field = new ExposedFieldLayout { Title = "Name", ErrorText = "Required", TitleStyleClass = name, ErrorStyleClass = name };
        _ = new Grid { field };

        Assert.True(field.TitleLabel.StyleClass is null or { Count: 0 });
        Assert.True(field.ErrorLabel.StyleClass is null or { Count: 0 });
        Assert.Equal(14d, field.TitleLabel.FontSize);
        Assert.Equal(LightError, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void AClassNameTakenAwayBeforeTheFieldIsPlaced_LeavesTheDefaults()
    {
        var field = new ExposedFieldLayout { Title = "Name" };

        field.TitleStyleClass = null;
        _ = new Grid { Resources = new ResourceDictionary { Style("SmrFieldTitle", Label.FontSizeProperty, 20d) }, Children = { field } };

        Assert.Equal(14d, field.TitleLabel.FontSize);
    }

    // .NET MAUI 10 takes a class style off a view only when the view's new classes find a style of
    // their own, so a class taken away, or changed to one nothing styles, would leave the old class's
    // style on a plain Label. The field takes it off, as SmrField does.

    [Fact]
    public void AClassNameTakenAwayOnThePage_LeavesTheDefaults()
    {
        var field = new ExposedFieldLayout { Title = "Name" };
        _ = new Grid { Resources = new ResourceDictionary { Style("SmrFieldTitle", Label.FontSizeProperty, 20d) }, Children = { field } };

        field.TitleStyleClass = null;

        Assert.True(field.TitleLabel.StyleClass is null or { Count: 0 });
        Assert.Equal(14d, field.TitleLabel.FontSize);
    }

    [Fact]
    public void AClassNameChangedOnThePageToOneNothingStyles_LeavesTheDefaults()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        _ = new Grid { Resources = new ResourceDictionary { Style("SmrFieldError", Label.TextColorProperty, Colors.Teal) }, Children = { field } };

        field.ErrorStyleClass = "AppFieldError";

        Assert.Equal(["AppFieldError"], field.ErrorLabel.StyleClass);
        Assert.Equal(LightError, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void AClassNameChangedOnThePageAndBack_IsTakenUpAgain()
    {
        var field = new ExposedFieldLayout { Title = "Name" };
        _ = new Grid { Resources = new ResourceDictionary { Style("SmrFieldTitle", Label.FontSizeProperty, 20d) }, Children = { field } };

        field.TitleStyleClass = null;
        field.TitleStyleClass = "SmrFieldTitle";

        Assert.Equal(20d, field.TitleLabel.FontSize);
    }

    [Fact]
    public void AClassNameTakenAwayAfterTheResourcesWereReplaced_StillLeavesTheDefaults()
    {
        var field = new ExposedFieldLayout { Title = "Name" };
        _ = new Grid { Resources = new ResourceDictionary { Style("SmrFieldTitle", Label.FontSizeProperty, 20d) }, Children = { field } };
        field.TitleStyleClass = null;
        field.Resources = [];
        field.TitleStyleClass = "SmrFieldTitle";

        field.TitleStyleClass = null;

        Assert.Equal(14d, field.TitleLabel.FontSize);
    }

    // Taking the old style off costs the field a dictionary of resources, which a field whose classes
    // are named before it is placed, the way a type of the application's own names them, never needs.
    [Fact]
    public void ClassNamesGivenBeforeTheFieldIsPlaced_PutNothingInItsResources()
    {
        var field = new AppField { Title = "Name", ErrorText = "Required" };
        _ = new Grid { field };

        Assert.Empty(field.Resources);
    }

    // An error that comes and goes does not change which classes the labels carry.
    [Fact]
    public void AnErrorComingAndGoing_KeepsTheApplicationsClass()
    {
        var field = new ExposedFieldLayout { ErrorStyleClass = "AppFieldError", ReserveErrorSpace = false };

        field.ErrorText = "Required";
        field.ErrorText = null;
        field.ErrorText = "Required";

        Assert.Equal(["AppFieldError"], field.ErrorLabel.StyleClass);
    }

    // The way an application names its classes once for every field: a type of its own that sets
    // them, or a style for the field.

    [Fact]
    public void ATypeDerivedFromTheField_CanNameTheClasses()
    {
        var field = new AppField { Title = "Name" };
        _ = new Grid { Resources = new ResourceDictionary { Style("AppFieldTitle", Label.FontSizeProperty, 20d) }, Children = { field } };

        Assert.Equal(20d, field.TitleView.FontSize);
    }

    [Fact]
    public void AStyleForTheField_CanNameTheClasses()
    {
        var fieldStyle = new Style(typeof(SmrFieldLayout)) { Setters = { new Setter { Property = SmrFieldLayout.TitleStyleClassProperty, Value = "AppFieldTitle" } } };
        var field = new SmrFieldLayout { Title = "Name" };
        _ = new Grid { Resources = new ResourceDictionary { fieldStyle, Style("AppFieldTitle", Label.FontSizeProperty, 20d) }, Children = { field } };

        var title = Assert.IsType<Label>(field.Children[0]);
        Assert.Equal(20d, title.FontSize);
    }

    [Fact]
    public void AStyleForTheFieldNamingTheClasses_PutsNothingInItsResources()
    {
        var fieldStyle = new Style(typeof(SmrFieldLayout)) { Setters = { new Setter { Property = SmrFieldLayout.TitleStyleClassProperty, Value = "AppFieldTitle" } } };
        var field = new SmrFieldLayout { Title = "Name" };
        _ = new Grid { Resources = new ResourceDictionary { fieldStyle }, Children = { field } };

        Assert.Equal("AppFieldTitle", field.TitleStyleClass);
        Assert.Empty(field.Resources);
    }

    private static Style Style(string className, BindableProperty property, object value) => new(typeof(Label))
    {
        Class = className,
        Setters = { new Setter { Property = property, Value = value } },
    };

    private sealed class AppField : SmrFieldLayout
    {
        public AppField()
        {
            TitleStyleClass = "AppFieldTitle";
            ErrorStyleClass = "AppFieldError";
        }

        public Label TitleView => TitleLabel;
    }
}
