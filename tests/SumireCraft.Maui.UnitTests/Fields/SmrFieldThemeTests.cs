using System.Runtime.CompilerServices;
using SumireCraft.Maui.Controls;

// SmrField is SumireCraft's own, obsolete for applications but tested until 2.0 removes it. Nothing
// else this file uses is obsolete, so the pragma hides no one else's warning.
#pragma warning disable CS0618

namespace SumireCraft.Maui.UnitTests.Fields;

// The error's colour follows the application's theme. Choosing one takes an Application, which
// makes itself current for the whole process, hence the collection that runs on its own.
[Collection(ApplicationCollection.Name)]
public sealed class SmrFieldThemeTests : IDisposable
{
    public void Dispose() => Application.Current = null;

    [Fact]
    public void TheErrorInTheDarkTheme_IsMaterialsDarkErrorRed()
    {
        var application = new Application { UserAppTheme = AppTheme.Dark };
        var field = new SmrField { ErrorText = "Required" };
        var page = new ContentPage { Content = field };
        page.Parent = application;

        Assert.Equal(Color.FromArgb("#F2B8B5"), Error(field).TextColor);
    }

    [Fact]
    public void TheErrorInTheLightTheme_IsMaterialsErrorRed()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        var field = new SmrField { ErrorText = "Required" };
        var page = new ContentPage { Content = field };
        page.Parent = application;

        Assert.Equal(Color.FromArgb("#B3261E"), Error(field).TextColor);
    }

    [Fact]
    public void TheThemeChanging_ChangesTheErrorColour()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        var field = new SmrField { ErrorText = "Required" };
        var page = new ContentPage { Content = field };
        page.Parent = application;

        application.UserAppTheme = AppTheme.Dark;

        Assert.Equal(Color.FromArgb("#F2B8B5"), Error(field).TextColor);
    }

    [Fact]
    public void AStyleForTheErrorClassInTheDarkTheme_ReplacesTheDefaultColor()
    {
        var application = new Application { UserAppTheme = AppTheme.Dark };
        application.Resources.Add(new Style(typeof(Label))
        {
            Class = "SmrFieldError",
            Setters = { new Setter { Property = Label.TextColorProperty, Value = Colors.Teal } },
        });
        var field = new SmrField { ErrorText = "Required" };
        var page = new ContentPage { Content = field };
        page.Parent = application;

        Assert.Equal(Colors.Teal, Error(field).TextColor);
    }

    [Fact]
    public void TheThemeChanging_KeepsTheApplicationsErrorClass()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        application.Resources.Add(new Style(typeof(Label))
        {
            Class = "AppFieldError",
            Setters = { new Setter { Property = Label.TextColorProperty, Value = Colors.Teal } },
        });
        var field = new SmrField { ErrorText = "Required", ErrorStyleClass = "AppFieldError" };
        var page = new ContentPage { Content = field };
        page.Parent = application;

        application.UserAppTheme = AppTheme.Dark;

        Assert.Equal(Colors.Teal, Error(field).TextColor);
        Assert.DoesNotContain("SmrFieldError", Error(field).StyleClass);
    }

    // The default template's root gives its labels no classes until the field tells it which, so a
    // theme that changes before then is remembered rather than shown.
    [Fact]
    public void TheThemeChangingBeforeTheClassesAreTold_IsShownWithThem()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };
        var layout = new FieldLayout();

        application.UserAppTheme = AppTheme.Dark;

        Assert.False(HasClasses(layout.ErrorLabel));

        layout.UseClasses(null, null);

        Assert.Contains(FieldLayout.ErrorDarkClass, layout.ErrorLabel.StyleClass);
        Assert.DoesNotContain(FieldLayout.ErrorLightClass, layout.ErrorLabel.StyleClass);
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
        var field = new SmrField { Title = "Name", IsRequired = true };
        var page = new ContentPage { Content = field };
        page.Parent = application;

        var root = Assert.IsType<Grid>(Assert.Single(((IVisualTreeElement)field).GetVisualChildren()), exactMatch: false);
        Assert.Equal(Colors.Red, ((Label)root.Children[0]).FormattedText.Spans[1].TextColor);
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
        var field = new SmrField { ErrorText = "Required" };
        grid.Add(field);
        var page = new ContentPage { Content = grid };
        page.Parent = application;

        Assert.Equal(Colors.Teal, Error(field).TextColor);

        application.UserAppTheme = AppTheme.Dark;

        Assert.Equal(Colors.Purple, Error(field).TextColor);
    }

    // What listens for the theme changing is the default template's root, for as long as the
    // application lives. Listening must keep neither it nor the field alive once the page holding
    // them has gone. The root is watched as well as the field: a child holds its parent weakly in
    // .NET MAUI, so a root kept alive would not keep the field alive with it.
    [Fact]
    public void ListeningForTheTheme_LetsAFieldAndItsTemplateGo()
    {
        var application = new Application { UserAppTheme = AppTheme.Light };

        var (field, root) = FieldOnAPageThatWentAway(application);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Assert.False(field.IsAlive, "The field was kept alive after its page went away.");
        Assert.False(root.IsAlive, "The field's template was kept alive after its page went away.");
        GC.KeepAlive(application);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (WeakReference Field, WeakReference Root) FieldOnAPageThatWentAway(Application application)
    {
        var field = new SmrField { ErrorText = "Required" };
        var page = new ContentPage { Content = field };
        page.Parent = application;
        page.Parent = null;

        return (new WeakReference(field), new WeakReference(Assert.Single(((IVisualTreeElement)field).GetVisualChildren())));
    }

    private static bool HasClasses(Label label) => label.StyleClass is { Count: > 0 };

    private static Label Error(SmrField field)
    {
        var root = Assert.IsType<Grid>(Assert.Single(((IVisualTreeElement)field).GetVisualChildren()), exactMatch: false);
        return (Label)root.Children[2];
    }
}
