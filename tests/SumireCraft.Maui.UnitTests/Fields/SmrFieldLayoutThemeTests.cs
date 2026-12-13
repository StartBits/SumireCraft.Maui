using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// The error's colour follows the application's theme. Choosing one takes an Application, which
// makes itself current for the whole process, hence the collection that runs on its own.
[Collection(ApplicationCollection.Name)]
public sealed class SmrFieldLayoutThemeTests : IDisposable
{
    private static readonly Color LightError = Color.FromArgb("#B3261E");
    private static readonly Color DarkError = Color.FromArgb("#F2B8B5");

    public void Dispose() => Application.Current = null;

    [Fact]
    public void TheErrorInTheDarkTheme_IsMaterialsDarkErrorRed()
    {
        var application = new Application { UserAppTheme = AppTheme.Dark };
        var field = OnAPage(application, new ExposedFieldLayout { ErrorText = "Required" });

        Assert.Equal(DarkError, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void TheErrorInTheLightTheme_IsMaterialsErrorRed()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        var field = OnAPage(application, new ExposedFieldLayout { ErrorText = "Required" });

        Assert.Equal(LightError, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void TheThemeChanging_ChangesTheErrorColour()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        var field = OnAPage(application, new ExposedFieldLayout { ErrorText = "Required" });

        application.UserAppTheme = AppTheme.Dark;

        Assert.Equal(DarkError, field.ErrorLabel.TextColor);
    }

    // Every field's error takes its look from one style, so each must follow the theme for itself.
    [Fact]
    public void TheThemeChanging_ChangesEveryFieldsErrorColour()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        var first = new ExposedFieldLayout { ErrorText = "Required" };
        var second = new ExposedFieldLayout { ErrorText = "Too long" };
        var page = new ContentPage { Content = new VerticalStackLayout { first, second } };
        page.Parent = application;

        application.UserAppTheme = AppTheme.Dark;

        Assert.Equal(DarkError, first.ErrorLabel.TextColor);
        Assert.Equal(DarkError, second.ErrorLabel.TextColor);
    }

    // An error that appears after the theme changed is in the theme's colour too: a label that shows
    // nothing is not in the field.
    [Fact]
    public void AnErrorAppearingAfterTheThemeChanged_IsInTheThemesColour()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        var field = OnAPage(application, new ExposedFieldLayout { ReserveErrorSpace = false });

        application.UserAppTheme = AppTheme.Dark;
        field.ErrorText = "Required";

        Assert.Equal(DarkError, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void AStyleForTheErrorClassInTheDarkTheme_ReplacesTheDefaultColor()
    {
        var application = new Application { UserAppTheme = AppTheme.Dark };
        application.Resources.Add(ErrorClass("SmrFieldError", Colors.Teal));
        var field = OnAPage(application, new ExposedFieldLayout { ErrorText = "Required" });

        Assert.Equal(Colors.Teal, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void TheThemeChanging_KeepsTheApplicationsErrorClass()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        application.Resources.Add(ErrorClass("AppFieldError", Colors.Teal));
        var field = OnAPage(application, new ExposedFieldLayout { ErrorText = "Required", ErrorStyleClass = "AppFieldError" });

        application.UserAppTheme = AppTheme.Dark;

        Assert.Equal(Colors.Teal, field.ErrorLabel.TextColor);
        Assert.Equal(["AppFieldError"], field.ErrorLabel.StyleClass);
    }

    // The mark's style is found the way a dynamic resource is, as far out as App.xaml.
    [Fact]
    public void AStyleUnderTheMarksKeyInTheApplication_ReachesTheMark()
    {
        var application = new Application();
        application.Resources.Add("SmrFieldRequiredMark", new Style(typeof(Span))
        {
            Setters = { new Setter { Property = Span.TextColorProperty, Value = Colors.Red } },
        });
        var field = OnAPage(application, new ExposedFieldLayout { Title = "Name", IsRequired = true });

        Assert.Equal(Colors.Red, field.TitleLabel.FormattedText.Spans[1].TextColor);
    }

    // Written in XAML, the way an application writes a colour for each theme.
    [Fact]
    public void AnErrorStyleThatFollowsTheTheme_ReplacesTheDefaultInBoth()
    {
        const string Xaml = """
            <Grid xmlns="http://schemas.microsoft.com/dotnet/2021/maui">
              <Grid.Resources>
                <Style TargetType="Label" Class="SmrFieldError">
                  <Setter Property="TextColor" Value="{AppThemeBinding Light=Teal, Dark=Purple}" />
                </Style>
              </Grid.Resources>
            </Grid>
            """;
        var application = new Application { UserAppTheme = AppTheme.Light };
        var grid = new Grid().LoadFromXaml(Xaml);
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        grid.Add(field);
        var page = new ContentPage { Content = grid };
        page.Parent = application;

        Assert.Equal(Colors.Teal, field.ErrorLabel.TextColor);

        application.UserAppTheme = AppTheme.Dark;

        Assert.Equal(Colors.Purple, field.ErrorLabel.TextColor);
    }

    private static ExposedFieldLayout OnAPage(Application application, ExposedFieldLayout field)
    {
        var page = new ContentPage { Content = field };
        page.Parent = application;
        return field;
    }

    private static Style ErrorClass(string name, Color color) => new(typeof(Label))
    {
        Class = name,
        Setters = { new Setter { Property = Label.TextColorProperty, Value = color } },
    };
}
