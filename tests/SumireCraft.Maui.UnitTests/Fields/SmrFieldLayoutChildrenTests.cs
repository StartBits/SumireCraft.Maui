using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// The field is a layout, so its Children are public, but the views in it are its own: the title, the
// content and the error. A view put in or taken out from outside is put back as it was, and the
// application is told where the view goes instead, rather than left with a field that has quietly
// stopped showing what it should.
public class SmrFieldLayoutChildrenTests
{
    [Fact]
    public void AViewAdded_IsRefusedAndTakenOutAgain()
    {
        var (field, before) = AField();
        var label = new Label();

        var thrown = Assert.Throws<InvalidOperationException>(() => field.Children.Add(label));

        Assert.Equal(before, field.Children);
        Assert.Null(label.Parent);
        Assert.Contains(nameof(SmrFieldLayout.Content), thrown.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AViewInserted_IsRefusedAndTakenOutAgain()
    {
        var (field, before) = AField();
        var label = new Label();

        Assert.Throws<InvalidOperationException>(() => field.Children.Insert(1, label));

        Assert.Equal(before, field.Children);
        Assert.Null(label.Parent);
    }

    [Fact]
    public void AViewTakenOut_IsRefusedAndPutBack()
    {
        var (field, before) = AField();

        Assert.Throws<InvalidOperationException>(() => field.Children.RemoveAt(1));

        Assert.Equal(before, field.Children);
        Assert.Same(field, field.Content!.Parent);
    }

    [Fact]
    public void ALabelTakenOut_IsRefusedAndPutBack()
    {
        var (field, before) = AField();

        Assert.Throws<InvalidOperationException>(() => field.Children.Remove(field.TitleLabel));

        Assert.Equal(before, field.Children);
    }

    [Fact]
    public void AViewReplaced_IsRefusedAndPutBack()
    {
        var (field, before) = AField();
        var label = new Label();

        Assert.Throws<InvalidOperationException>(() => field.Children[1] = label);

        Assert.Equal(before, field.Children);
        Assert.Null(label.Parent);
    }

    [Fact]
    public void ChildrenCleared_AreRefusedAndPutBack()
    {
        var (field, before) = AField();

        Assert.Throws<InvalidOperationException>(field.Children.Clear);

        Assert.Equal(before, field.Children);
        Assert.Same(field, field.Content!.Parent);
    }

    // What is put back is what the field shows, so the field goes on following its properties.
    [Fact]
    public void AFieldPutBack_GoesOnShowingWhatItIsGiven()
    {
        var (field, _) = AField();
        Assert.Throws<InvalidOperationException>(field.Children.Clear);

        field.Title = null;
        field.ErrorText = "Required";

        Assert.Equal<IView>([field.Content!, field.ErrorLabel], field.Children);
        Assert.Equal("Required", field.ErrorLabel.Text);
    }

    // A field given a BindableLayout's items would have its own views cleared away for them.
    [Fact]
    public void ItemsGivenToTheField_AreRefused()
    {
        var (field, before) = AField();

        Assert.Throws<InvalidOperationException>(() => BindableLayout.SetItemsSource(field, Items));

        Assert.Equal(before, field.Children);
    }

    // A type derived from the field is refused the same way: the views are the field's to place.
    [Fact]
    public void ADerivedTypeAddingAView_IsRefusedToo()
    {
        Assert.Throws<InvalidOperationException>(() => new FieldAddingALabel());
    }

    private static readonly string[] Items = ["One", "Two"];

    private static (ExposedFieldLayout Field, List<IView> Before) AField()
    {
        var field = new ExposedFieldLayout { Title = "Name", Content = new Entry() };
        return (field, field.Children.ToList());
    }

    private sealed class FieldAddingALabel : SmrFieldLayout
    {
        public FieldAddingALabel()
        {
            Title = "Name";
            Add(new Label { Text = "Help" });
        }
    }
}
