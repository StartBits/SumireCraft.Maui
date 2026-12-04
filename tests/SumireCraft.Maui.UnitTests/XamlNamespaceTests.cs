using System.Reflection;
using SumireCraft.Maui.Controls;
using XmlnsPrefixAttribute = Microsoft.Maui.Controls.XmlnsPrefixAttribute;

namespace SumireCraft.Maui.UnitTests;

// The URIs an application writes for the widgets in XAML. Once published one cannot change or go
// without breaking every page that uses it, so these tests pin both down character for character:
// the documentation site's, which the README shows, and GitHub's, which 1.0 and 1.1 showed.
[Collection(XamlLoadingCollection.Name)]
public class XamlNamespaceTests
{
    private const string SiteUri = "https://sumirecraft.startbits.com";
    private const string GitHubUri = "https://github.com/startbits/SumireCraft.Maui";

    [Theory]
    [InlineData(SiteUri)]
    [InlineData(GitHubUri)]
    public void TheUri_ReachesTheWidgetsInXaml(string uri)
    {
        var xaml = $"""
            <ContentView
                xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                xmlns:smr="{uri}">
                <smr:SmrBadgeView Text="3" Placement="TopStart">
                    <Label Text="Inbox">
                        <Label.Behaviors>
                            <smr:SmrTapBehavior>
                                <smr:SmrTap Count="2" />
                            </smr:SmrTapBehavior>
                        </Label.Behaviors>
                    </Label>
                </smr:SmrBadgeView>
            </ContentView>
            """;

        var view = new ContentView().LoadFromXaml(xaml);

        var badge = Assert.IsType<SmrBadgeView>(view.Content);
        Assert.Equal("3", badge.Text);
        Assert.Equal(BadgePlacement.TopStart, badge.Placement);
        var label = Assert.IsType<Label>(badge.Content);
        var behavior = Assert.IsType<SmrTapBehavior>(Assert.Single(label.Behaviors));
        Assert.Equal(2, Assert.Single(behavior.Taps).Count);
    }

    [Fact]
    public void TheSiteUri_SuggestsSmrAsItsPrefix()
    {
        // Not the only prefix on the assembly: .NET MAUI adds its own for the global namespace.
        var prefix = Assert.Single(
            typeof(SmrBadgeView).Assembly.GetCustomAttributes<XmlnsPrefixAttribute>(),
            attribute => attribute.XmlNamespace == SiteUri);

        Assert.Equal("smr", prefix.Prefix);
    }

    [Fact]
    public void TheGitHubUri_SuggestsNoPrefix()
    {
        // With smr on both URIs, Visual Studio offered GitHub's as well as the site's.
        Assert.DoesNotContain(
            typeof(SmrBadgeView).Assembly.GetCustomAttributes<XmlnsPrefixAttribute>(),
            attribute => attribute.XmlNamespace == GitHubUri);
    }
}
