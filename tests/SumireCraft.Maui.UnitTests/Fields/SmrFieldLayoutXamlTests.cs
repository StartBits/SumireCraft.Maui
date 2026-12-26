using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// The field written the way an application writes it in XAML, with styles that use
// {AppThemeBinding}, which has no public way to be made in code.
[Collection(XamlLoadingCollection.Name)]
public class SmrFieldLayoutXamlTests
{
    // What is written between the field's tags is its content, as with SmrField, so that moving from
    // one to the other is a change of element name.
    [Fact]
    public void WhatIsWrittenInsideTheField_IsItsContent()
    {
        const string Xaml = """
            <Grid xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                  xmlns:smr="https://github.com/startbits/SumireCraft.Maui">
              <smr:SmrFieldLayout Title="Name" ErrorText="Required">
                <Entry />
              </smr:SmrFieldLayout>
            </Grid>
            """;
        var page = new Grid().LoadFromXaml(Xaml);
        var field = Assert.IsType<SmrFieldLayout>(Assert.Single(page.Children));

        var entry = Assert.IsType<Entry>(field.Content);
        Assert.Equal(3, field.Children.Count);
        Assert.Same(entry, field.Children[1]);
    }

    // The way an application lines up the titles of a form: one implicit style for the field.
    [Fact]
    public void AStyleForTheFieldWrittenInXaml_PutsTheTitleBesideTheContent()
    {
        const string Xaml = """
            <VerticalStackLayout xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                                 xmlns:smr="https://github.com/startbits/SumireCraft.Maui">
              <VerticalStackLayout.Resources>
                <Style TargetType="smr:SmrFieldLayout">
                  <Setter Property="TitlePlacement" Value="Start" />
                  <Setter Property="TitleWidth" Value="120" />
                </Style>
              </VerticalStackLayout.Resources>
              <smr:SmrFieldLayout Title="Name">
                <Entry />
              </smr:SmrFieldLayout>
            </VerticalStackLayout>
            """;
        var page = new VerticalStackLayout().LoadFromXaml(Xaml);
        var field = Assert.IsType<SmrFieldLayout>(Assert.Single(page.Children));

        Assert.Equal(FieldTitlePlacement.Start, field.TitlePlacement);
        Assert.Equal(120d, field.TitleWidth);
    }

    // The implicit style for every label in the Styles.xaml that `dotnet new maui` writes.
    [Fact]
    public void TheTemplatesStyleForEveryLabel_LeavesTheErrorRed()
    {
        const string Xaml = """
            <Grid xmlns="http://schemas.microsoft.com/dotnet/2021/maui">
              <Grid.Resources>
                <Style TargetType="Label">
                  <Setter Property="TextColor" Value="{AppThemeBinding Light=Black, Dark=White}" />
                  <Setter Property="FontFamily" Value="OpenSansRegular" />
                </Style>
              </Grid.Resources>
            </Grid>
            """;
        var page = new Grid().LoadFromXaml(Xaml);
        var field = new ExposedFieldLayout { ErrorText = "Required" };
        var other = new Label();

        page.Add(field);
        page.Add(other);

        Assert.Equal(Colors.Black, other.TextColor);
        Assert.Equal(Color.FromArgb("#B3261E"), field.ErrorLabel.TextColor);
        Assert.Equal("OpenSansRegular", field.ErrorLabel.FontFamily);
    }

    // A required field and the style for its mark, the way an application writes them: a mark with a
    // space before it keeps the space.
    [Fact]
    public void ARequiredFieldWrittenInXaml_TakesTheMarksStyle()
    {
        const string Xaml = """
            <Grid xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                  xmlns:smr="https://github.com/startbits/SumireCraft.Maui">
              <Grid.Resources>
                <Style x:Key="SmrFieldRequiredMark" TargetType="Span"
                       xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml">
                  <Setter Property="TextColor" Value="Red" />
                  <Setter Property="FontAttributes" Value="Bold" />
                </Style>
              </Grid.Resources>
              <smr:SmrFieldLayout Title="Name" IsRequired="True" RequiredMark=" (required)" />
            </Grid>
            """;
        var page = new Grid().LoadFromXaml(Xaml);
        var field = Assert.IsType<SmrFieldLayout>(Assert.Single(page.Children));

        var title = Assert.IsType<Label>(field.Children[0]);
        var spans = title.FormattedText.Spans;
        Assert.Equal(["Name", " (required)"], spans.Select(span => span.Text));
        Assert.Equal(Colors.Red, spans[1].TextColor);
        Assert.Equal(FontAttributes.Bold, spans[1].FontAttributes);
    }
}
