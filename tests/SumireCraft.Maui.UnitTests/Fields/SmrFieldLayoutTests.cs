using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// What a field that lays itself out shows of its title and its error, how an application restyles
// them, and what it tells a screen reader. It promises what SmrField promises, with the same names,
// so that moving from one to the other is a change of element name. Where the lines then land on a
// screen is the UI tests'.
public class SmrFieldLayoutTests
{
    private static readonly Color LightError = Color.FromArgb("#B3261E");

    // The error a field reports is whatever text it is given; it reads no validation of its own.

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("Required", true)]
    public void HasError_FollowsTheErrorText(string? error, bool expected)
    {
        var field = new SmrFieldLayout { ErrorText = error };

        Assert.Equal(expected, field.HasError);
    }

    [Fact]
    public void AnErrorAppearing_SaysSoThroughHasError()
    {
        var field = new SmrFieldLayout();
        var changed = new List<string?>();
        field.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        field.ErrorText = "Required";

        Assert.Contains(nameof(SmrFieldLayout.HasError), changed);
    }

    [Fact]
    public void ReserveErrorSpace_IsOnByDefault()
    {
        Assert.True(new SmrFieldLayout().ReserveErrorSpace);
    }

    // The field holds the title, the content and the error itself, in the order they are drawn and
    // read, and nothing it does not show.

    [Fact]
    public void TheField_HoldsTitleContentAndErrorInThatOrder()
    {
        var entry = new Entry();
        var field = new ExposedFieldLayout { Title = "Name", ErrorText = "Required", Content = entry };

        Assert.Equal<IView>([field.TitleLabel, entry, field.ErrorLabel], field.Children);
    }

    [Fact]
    public void TheContent_IsHeldByTheFieldItself()
    {
        var entry = new Entry();
        var field = new SmrFieldLayout { Title = "Name", Content = entry };

        Assert.Equal(["SmrFieldLayout", "Entry"], VisualTree.PathTo(field, entry));
        Assert.Same(field, entry.Parent);
    }

    [Fact]
    public void TheTitleAndTheError_AreHeldByTheFieldItself()
    {
        var field = new ExposedFieldLayout { Title = "Name", ErrorText = "Required", Content = new Entry() };

        Assert.Equal(["ExposedFieldLayout", "Label"], VisualTree.PathTo(field, field.TitleLabel));
        Assert.Equal(["ExposedFieldLayout", "Label"], VisualTree.PathTo(field, field.ErrorLabel));
    }

    [Fact]
    public void AFieldWithNothingToShow_HoldsNothing()
    {
        var field = new SmrFieldLayout { ReserveErrorSpace = false };

        Assert.Empty(field.Children);
    }

    [Fact]
    public void ContentGiven_GoesBetweenTheTitleAndTheError()
    {
        var field = new ExposedFieldLayout { Title = "Name" };
        var entry = new Entry();

        field.Content = entry;

        Assert.Equal<IView>([field.TitleLabel, entry, field.ErrorLabel], field.Children);
    }

    [Fact]
    public void ContentGivenWithoutATitle_GoesFirst()
    {
        var field = new ExposedFieldLayout();
        var entry = new Entry();

        field.Content = entry;

        Assert.Equal<IView>([entry, field.ErrorLabel], field.Children);
    }

    [Fact]
    public void ContentReplaced_TakesThePlaceOfTheOld()
    {
        var old = new Entry();
        var entry = new Entry();
        var field = new ExposedFieldLayout { Title = "Name", Content = old };

        field.Content = entry;

        Assert.Equal<IView>([field.TitleLabel, entry, field.ErrorLabel], field.Children);
        Assert.Null(old.Parent);
    }

    [Fact]
    public void ContentTakenAway_LeavesTheTitleAndTheError()
    {
        var field = new ExposedFieldLayout { Title = "Name", Content = new Entry() };

        field.Content = null;

        Assert.Equal<IView>([field.TitleLabel, field.ErrorLabel], field.Children);
    }

    // A title or an error coming and going leaves the content where it is in the field, so that an
    // entry being typed in is never taken out and put back.
    [Fact]
    public void TheTitleAndTheErrorComingAndGoing_NeverTakeTheContentOut()
    {
        var entry = new Entry();
        var field = new ExposedFieldLayout { ReserveErrorSpace = false, Content = entry };
        var parents = new List<Element?>();
        entry.ParentChanged += (_, _) => parents.Add(entry.Parent);

        field.Title = "Name";
        field.ErrorText = "Required";
        field.Title = null;
        field.ErrorText = null;

        Assert.Empty(parents);
        Assert.Equal<IView>([entry], field.Children);
    }

    [Fact]
    public void TheTitle_IsShown()
    {
        var field = new ExposedFieldLayout { Title = "Name" };

        Assert.True(field.Shows(field.TitleLabel));
        Assert.Equal("Name", field.TitleLabel.Text);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void NoTitle_LeavesNoLineForIt(string? title)
    {
        var field = new ExposedFieldLayout { Title = title };

        Assert.False(field.Shows(field.TitleLabel));
    }

    [Fact]
    public void ATitleTakenAway_LeavesNoLineForIt()
    {
        var field = new ExposedFieldLayout { Title = "Name" };

        field.Title = null;

        Assert.False(field.Shows(field.TitleLabel));
    }

    // A field with no title can keep a line for one, so that it lines up with a titled field beside
    // it. Off by default: a form with no titles wants no space above its inputs.

    [Fact]
    public void ReserveTitleSpace_IsOffByDefault()
    {
        Assert.False(new SmrFieldLayout().ReserveTitleSpace);
    }

    [Fact]
    public void NoTitleWithReservedSpace_KeepsALineForIt()
    {
        var field = new ExposedFieldLayout { ReserveTitleSpace = true };

        Assert.True(field.Shows(field.TitleLabel));
        Assert.Equal(" ", field.TitleLabel.Text);
    }

    [Fact]
    public void ATitleWithReservedSpace_IsShown()
    {
        var field = new ExposedFieldLayout { ReserveTitleSpace = true, Title = "Name" };

        Assert.True(field.Shows(field.TitleLabel));
        Assert.Equal("Name", field.TitleLabel.Text);
    }

    [Fact]
    public void ATitleCleared_GoesBackToTheReservedLine()
    {
        var field = new ExposedFieldLayout { ReserveTitleSpace = true, Title = "Name" };

        field.Title = null;

        Assert.True(field.Shows(field.TitleLabel));
        Assert.Equal(" ", field.TitleLabel.Text);
    }

    [Fact]
    public void TheBlankLineKeptForATitle_IsNotReadOut()
    {
        var field = new ExposedFieldLayout { ReserveTitleSpace = true };

        Assert.False(AutomationProperties.GetIsInAccessibleTree(field.TitleLabel));
    }

    [Fact]
    public void ATitle_IsReadOut()
    {
        var field = new ExposedFieldLayout { ReserveTitleSpace = true, Title = "Name" };

        Assert.True(AutomationProperties.GetIsInAccessibleTree(field.TitleLabel));
    }

    [Fact]
    public void ATitleChanged_IsShown()
    {
        var field = new ExposedFieldLayout { Title = "Name" };

        field.Title = "Full name";

        Assert.Equal("Full name", field.TitleLabel.Text);
    }

    [Fact]
    public void TheError_IsShown()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };

        Assert.True(field.Shows(field.ErrorLabel));
        Assert.Equal("Required", field.ErrorLabel.Text);
    }

    // With no error, the line stays by default, so that an error coming and going does not push what
    // lies below the field up and down. A blank line, not an empty one: an empty label measures no
    // height at all.

    [Fact]
    public void NoError_KeepsALineForIt()
    {
        var field = new ExposedFieldLayout();

        Assert.True(field.Shows(field.ErrorLabel));
        Assert.Equal(" ", field.ErrorLabel.Text);
    }

    [Fact]
    public void NoErrorWithoutReservedSpace_LeavesNoLineForIt()
    {
        var field = new ExposedFieldLayout { ReserveErrorSpace = false };

        Assert.False(field.Shows(field.ErrorLabel));
    }

    [Fact]
    public void AnErrorWithoutReservedSpace_IsShown()
    {
        var field = new ExposedFieldLayout { ReserveErrorSpace = false, ErrorText = "Required" };

        Assert.True(field.Shows(field.ErrorLabel));
        Assert.Equal("Required", field.ErrorLabel.Text);
    }

    [Fact]
    public void AnErrorClearedWithoutReservedSpace_LeavesNoLineForIt()
    {
        var field = new ExposedFieldLayout { ReserveErrorSpace = false, ErrorText = "Required" };

        field.ErrorText = null;

        Assert.False(field.Shows(field.ErrorLabel));
    }

    [Fact]
    public void AnErrorCleared_GoesBackToTheReservedLine()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };

        field.ErrorText = null;

        Assert.Equal(" ", field.ErrorLabel.Text);
    }

    // The look of the title and the error is the application's to change through two style classes,
    // the same two SmrField has: one style in App.xaml reaches every field of either kind, and one in a
    // page's resources reaches the fields on that page.

    [Fact]
    public void TheLabels_CarryTheStyleClassesAnApplicationStyles()
    {
        var field = new ExposedFieldLayout();

        Assert.Equal(["SmrFieldTitle"], field.TitleLabel.StyleClass);
        Assert.Equal(["SmrFieldError"], field.ErrorLabel.StyleClass);
    }

    // What the field's own look gives the labels before an application says anything. It is each
    // label's own style rather than anything put in the field's resources, which cost every field a
    // dictionary of its own.

    [Fact]
    public void TheTitleByDefault_IsSetApartFromTheContent()
    {
        var field = new ExposedFieldLayout { Title = "Name" };
        _ = new Grid { field };

        Assert.Equal(14d, field.TitleLabel.FontSize);
        Assert.Equal(new Thickness(0, 0, 0, 4), field.TitleLabel.Margin);
    }

    [Fact]
    public void TheErrorByDefault_IsSmallerAndSetApartFromTheContent()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        _ = new Grid { field };

        Assert.Equal(12d, field.ErrorLabel.FontSize);
        Assert.Equal(new Thickness(0, 4, 0, 0), field.ErrorLabel.Margin);
    }

    [Fact]
    public void TheErrorByDefault_IsMaterialsErrorRed()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        _ = new Grid { field };

        Assert.Equal(LightError, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void TheDefaultLook_PutsNothingInTheFieldsResources()
    {
        var field = new SmrFieldLayout { Title = "Name", ErrorText = "Required", IsRequired = true };

        Assert.Empty(field.Resources);
    }

    [Fact]
    public void AStyleForTheErrorClass_ReplacesTheDefaultColor()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        _ = new Grid { Resources = new ResourceDictionary { ErrorStyle(Label.TextColorProperty, Colors.Teal) }, Children = { field } };

        Assert.Equal(Colors.Teal, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void AStyleForTheErrorClassOnThePage_WinsOverOneFurtherOut()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        var page = new Grid { Resources = new ResourceDictionary { ErrorStyle(Label.TextColorProperty, Colors.Purple) }, Children = { field } };
        _ = new Grid { Resources = new ResourceDictionary { ErrorStyle(Label.TextColorProperty, Colors.Teal) }, Children = { page } };

        Assert.Equal(Colors.Purple, field.ErrorLabel.TextColor);
    }

    // Styles in .NET MAUI do not combine by property: the nearer style for a class hides the further
    // one whole, so what only the further one set falls back to the field's default.
    [Fact]
    public void AStyleForTheErrorClassOnThePage_HidesTheOneFurtherOutWhole()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        var page = new Grid { Resources = new ResourceDictionary { ErrorStyle(Label.TextColorProperty, Colors.Purple) }, Children = { field } };
        _ = new Grid { Resources = new ResourceDictionary { ErrorStyle(Label.FontSizeProperty, 20d) }, Children = { page } };

        Assert.Equal(Colors.Purple, field.ErrorLabel.TextColor);
        Assert.Equal(12d, field.ErrorLabel.FontSize);
    }

    [Fact]
    public void AStyleForTheErrorClassThatSaysNothingOfColor_KeepsTheDefaultColor()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        _ = new Grid { Resources = new ResourceDictionary { ErrorStyle(Label.FontSizeProperty, 20d) }, Children = { field } };

        Assert.Equal(LightError, field.ErrorLabel.TextColor);
        Assert.Equal(20d, field.ErrorLabel.FontSize);
        Assert.Equal(new Thickness(0, 4, 0, 0), field.ErrorLabel.Margin);
    }

    [Fact]
    public void AStyleForTheTitleClass_ReachesTheTitle()
    {
        var style = new Style(typeof(Label)) { Class = "SmrFieldTitle", Setters = { new Setter { Property = Label.FontSizeProperty, Value = 20d } } };
        var field = new ExposedFieldLayout { Title = "Name" };
        _ = new Grid { Resources = new ResourceDictionary { style }, Children = { field } };

        Assert.Equal(20d, field.TitleLabel.FontSize);
    }

    // A label the field does not show is not in the field, so a style reaches it once it shows.
    [Fact]
    public void AStyleForTheErrorClass_ReachesAnErrorThatAppearsLater()
    {
        var field = new ExposedFieldLayout { ReserveErrorSpace = false };
        _ = new Grid { Resources = new ResourceDictionary { ErrorStyle(Label.TextColorProperty, Colors.Teal) }, Children = { field } };

        field.ErrorText = "Required";

        Assert.Equal(Colors.Teal, field.ErrorLabel.TextColor);
    }

    [Fact]
    public void AnImplicitStyleForEveryLabel_StillReachesTheTitleAndTheError()
    {
        var style = new Style(typeof(Label)) { Setters = { new Setter { Property = Label.FontFamilyProperty, Value = "AppFont" } } };
        var field = new ExposedFieldLayout { Title = "Name", ErrorText = "Required" };
        _ = new Grid { Resources = new ResourceDictionary { style }, Children = { field } };

        Assert.Equal("AppFont", field.TitleLabel.FontFamily);
        Assert.Equal("AppFont", field.ErrorLabel.FontFamily);
        Assert.Equal(14d, field.TitleLabel.FontSize);
        Assert.Equal(LightError, field.ErrorLabel.TextColor);
    }

    // A screen reader reads the title, the content and the error in the order they are drawn. The
    // field writes nothing on the content: a name or a hint the application gave it, by binding or
    // otherwise, stays its own, and Android's Entry is not given a description, which TalkBack does
    // not handle well there.

    [Fact]
    public void TheContent_IsLeftAsTheApplicationMadeIt()
    {
        var entry = new Entry();
        _ = new SmrFieldLayout { Title = "Name", ErrorText = "Required", Content = entry };

        Assert.False(entry.IsSet(SemanticProperties.DescriptionProperty));
        Assert.False(entry.IsSet(SemanticProperties.HintProperty));
    }

    // The blank line kept for an error is there for its height alone, and a screen reader is not to
    // stop on it.

    [Fact]
    public void TheBlankLineKeptForAnError_IsNotReadOut()
    {
        var field = new ExposedFieldLayout();

        Assert.False(AutomationProperties.GetIsInAccessibleTree(field.ErrorLabel));
    }

    [Fact]
    public void AnError_IsReadOut()
    {
        var field = new ExposedFieldLayout();

        field.ErrorText = "Required";

        Assert.True(AutomationProperties.GetIsInAccessibleTree(field.ErrorLabel));
    }

    [Fact]
    public void AnErrorCleared_IsNotReadOutAgain()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required" };

        field.ErrorText = null;

        Assert.False(AutomationProperties.GetIsInAccessibleTree(field.ErrorLabel));
    }

    private static Style ErrorStyle(BindableProperty property, object value) => new(typeof(Label))
    {
        Class = "SmrFieldError",
        Setters = { new Setter { Property = property, Value = value } },
    };
}
