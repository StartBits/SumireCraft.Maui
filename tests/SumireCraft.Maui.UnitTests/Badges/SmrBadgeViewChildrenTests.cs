using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Badges;

// The badge view is a layout, so its Children are public, but the views in it are its own: what it
// marks and the badge. A view put in or taken out from outside is put back as it was, and the
// application is told where the view goes instead, rather than left with a badge that has quietly
// stopped being one.
public class SmrBadgeViewChildrenTests
{
    private static readonly string[] Items = ["One", "Two"];

    [Fact]
    public void AViewAdded_IsRefusedAndTakenOutAgain()
    {
        var (badge, before) = ABadge();
        var label = new Label();

        var thrown = Assert.Throws<InvalidOperationException>(() => badge.Children.Add(label));

        Assert.Equal(before, badge.Children);
        Assert.Null(label.Parent);
        Assert.Contains(nameof(SmrBadgeView.Content), thrown.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(SmrBadgeView.BadgeTemplate), thrown.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AViewInserted_IsRefusedAndTakenOutAgain()
    {
        var (badge, before) = ABadge();
        var label = new Label();

        Assert.Throws<InvalidOperationException>(() => badge.Children.Insert(1, label));

        Assert.Equal(before, badge.Children);
        Assert.Null(label.Parent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void AViewTakenOut_IsRefusedAndPutBack(int index)
    {
        var (badge, before) = ABadge();

        Assert.Throws<InvalidOperationException>(() => badge.Children.RemoveAt(index));

        Assert.Equal(before, badge.Children);
        Assert.Same(badge, ((View)before[index]).Parent);
    }

    [Fact]
    public void AViewReplaced_IsRefusedAndPutBack()
    {
        var (badge, before) = ABadge();
        var label = new Label();

        Assert.Throws<InvalidOperationException>(() => badge.Children[0] = label);

        Assert.Equal(before, badge.Children);
        Assert.Null(label.Parent);
    }

    [Fact]
    public void ChildrenCleared_AreRefusedAndPutBack()
    {
        var (badge, before) = ABadge();

        Assert.Throws<InvalidOperationException>(badge.Children.Clear);

        Assert.Equal(before, badge.Children);
        Assert.Same(badge, badge.Content!.Parent);
    }

    // What is put back is what the badge view holds, so it goes on following its properties.
    [Fact]
    public void ABadgePutBack_GoesOnShowingWhatItIsGiven()
    {
        var (badge, _) = ABadge();
        Assert.Throws<InvalidOperationException>(badge.Children.Clear);
        var button = new Button();
        var dot = new BoxView();

        badge.Content = button;
        badge.BadgeTemplate = new DataTemplate(() => dot);

        Assert.Equal<IView>([button, dot], badge.Children);
    }

    // A badge view given a BindableLayout's items would have its own views cleared away for them.
    [Fact]
    public void ItemsGivenToTheBadgeView_AreRefused()
    {
        var (badge, before) = ABadge();

        Assert.Throws<InvalidOperationException>(() => BindableLayout.SetItemsSource(badge, Items));

        Assert.Equal(before, badge.Children);
    }

    [Fact]
    public void ADerivedTypeAddingAView_IsRefusedToo()
    {
        Assert.Throws<InvalidOperationException>(() => new BadgeAddingALabel());
    }

    private static (SmrBadgeView Badge, List<IView> Before) ABadge()
    {
        var badge = new SmrBadgeView { Text = "7", Content = new Button() };
        Assert.Equal(2, badge.Children.Count);

        return (badge, badge.Children.ToList());
    }

    private sealed class BadgeAddingALabel : SmrBadgeView
    {
        public BadgeAddingALabel()
        {
            Add(new Label { Text = "Help" });
        }
    }
}
