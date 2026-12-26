using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// Where the title goes, and the look it starts from there. Where the field then places it is in
// SmrFieldLayoutArrangeTests.
public class SmrFieldLayoutPlacementTests
{
    [Fact]
    public void TheTitle_GoesOnTopByDefault()
    {
        var field = new SmrFieldLayout();

        Assert.Equal(FieldTitlePlacement.Top, field.TitlePlacement);
    }

    // As .NET MAUI's WidthRequest says it is unset.
    [Fact]
    public void TitleWidth_IsUnsetByDefault()
    {
        var field = new SmrFieldLayout();

        Assert.Equal(-1d, field.TitleWidth);
    }

    // Beside the content, the space between the two is at the title's end rather than below it, and
    // the title's text sits level with a one-line entry beside it.
    [Fact]
    public void ATitleAtTheStartByDefault_IsSetApartFromTheContentAtItsEnd()
    {
        var field = new ExposedFieldLayout { Title = "Name", TitlePlacement = FieldTitlePlacement.Start };

        Assert.Equal(new Thickness(0, 0, 8, 0), field.TitleLabel.Margin);
        Assert.Equal(TextAlignment.Center, field.TitleLabel.VerticalTextAlignment);
        Assert.Equal(14d, field.TitleLabel.FontSize);
    }

    [Fact]
    public void ATitleMovedBackToTheTop_IsSetApartBelowAgain()
    {
        var field = new ExposedFieldLayout { Title = "Name", TitlePlacement = FieldTitlePlacement.Start };

        field.TitlePlacement = FieldTitlePlacement.Top;

        Assert.Equal(new Thickness(0, 0, 0, 4), field.TitleLabel.Margin);
    }

    // The error stays below the content, set apart from it the same way.
    [Fact]
    public void ATitleAtTheStart_LeavesTheErrorsLookAlone()
    {
        var field = new ExposedFieldLayout { ErrorText = "Required", TitlePlacement = FieldTitlePlacement.Start };

        Assert.Equal(new Thickness(0, 4, 0, 0), field.ErrorLabel.Margin);
        Assert.Equal(12d, field.ErrorLabel.FontSize);
    }

    [Fact]
    public void AStyleForTheTitleClass_StillReachesATitleMovedToTheStart()
    {
        var field = new ExposedFieldLayout { Title = "Name" };
        _ = new Grid { Resources = new ResourceDictionary { TitleStyle(Label.FontSizeProperty, 20d) }, Children = { field } };

        field.TitlePlacement = FieldTitlePlacement.Start;

        Assert.Equal(20d, field.TitleLabel.FontSize);
        Assert.Equal(new Thickness(0, 0, 8, 0), field.TitleLabel.Margin);
    }

    // So that a title beside a tall editor can sit at its top.
    [Fact]
    public void AStyleForTheTitleClass_WinsOverTheLookAtTheStart()
    {
        var field = new ExposedFieldLayout { Title = "Name", TitlePlacement = FieldTitlePlacement.Start };
        _ = new Grid { Resources = new ResourceDictionary { TitleStyle(Label.VerticalTextAlignmentProperty, TextAlignment.Start) }, Children = { field } };

        Assert.Equal(TextAlignment.Start, field.TitleLabel.VerticalTextAlignment);
    }

    // Reading order is drawing order, wherever the title is.
    [Fact]
    public void ATitleAtTheStart_KeepsTitleContentAndErrorInThatOrder()
    {
        var entry = new Entry();
        var field = new ExposedFieldLayout { Title = "Name", ErrorText = "Required", Content = entry, TitlePlacement = FieldTitlePlacement.Start };

        Assert.Equal([field.TitleLabel, entry, field.ErrorLabel], field.Children);
    }

    // So that a platform lays the field out again when it changes.
    [Fact]
    public void ThePlacementChanged_AsksForTheFieldToBeMeasuredAgain()
    {
        var field = new SmrFieldLayout { Title = "Name" };
        var asked = 0;
        field.MeasureInvalidated += (_, _) => asked++;

        field.TitlePlacement = FieldTitlePlacement.Start;

        Assert.True(asked > 0, "The field did not ask to be measured again.");
    }

    [Fact]
    public void TheTitleWidthChanged_AsksForTheFieldToBeMeasuredAgain()
    {
        var field = new SmrFieldLayout { Title = "Name", TitlePlacement = FieldTitlePlacement.Start };
        var asked = 0;
        field.MeasureInvalidated += (_, _) => asked++;

        field.TitleWidth = 120;

        Assert.True(asked > 0, "The field did not ask to be measured again.");
    }

    // One style for the field puts every title on a page in a column of the same width, so that the
    // entries beside them line up.
    [Fact]
    public void AStyleForTheField_PlacesTheTitlesOfEveryField()
    {
        var style = new Style(typeof(SmrFieldLayout))
        {
            Setters =
            {
                new Setter { Property = SmrFieldLayout.TitlePlacementProperty, Value = FieldTitlePlacement.Start },
                new Setter { Property = SmrFieldLayout.TitleWidthProperty, Value = 120d },
            },
        };
        var first = new SmrFieldLayout { Title = "Name" };
        var second = new SmrFieldLayout { Title = "Postal code" };
        _ = new VerticalStackLayout { Resources = new ResourceDictionary { style }, Children = { first, second } };

        Assert.All([first, second], field =>
        {
            Assert.Equal(FieldTitlePlacement.Start, field.TitlePlacement);
            Assert.Equal(120d, field.TitleWidth);
        });
    }

    private static Style TitleStyle(BindableProperty property, object value) => new(typeof(Label))
    {
        Class = "SmrFieldTitle",
        Setters = { new Setter { Property = property, Value = value } },
    };
}
