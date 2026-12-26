using Microsoft.Maui.Layouts;
using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// How the field places what it holds: one under another, the content taking whatever height is
// left. No platform is loaded here, so a label measures nothing; views that measure a size of their
// own stand in where a size matters. What a real screen makes of it is the UI tests'.
public class SmrFieldLayoutArrangeTests
{
    [Fact]
    public void TheField_MeasuresItsContentAndItsPadding()
    {
        var field = new SmrFieldLayout { ReserveErrorSpace = false, Padding = new Thickness(1, 2, 3, 4), Content = new SizedView(100, 40) };

        var size = Measure(field, double.PositiveInfinity, double.PositiveInfinity);

        Assert.Equal(new Size(104, 46), size);
    }

    [Fact]
    public void TheContent_TakesWhatHeightIsLeft()
    {
        var content = new SizedView(100, 40);
        var field = new SmrFieldLayout { ReserveErrorSpace = false, Padding = new Thickness(1, 2, 3, 4), Content = content };

        Measure(field, 200, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 200, 100));

        Assert.Equal(new Rect(1, 2, 196, 94), content.Frame);
    }

    [Fact]
    public void TheLines_GoOneUnderAnother()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);

        var size = Measure(field, 200, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 200, 100));

        Assert.Equal(new Size(100, 70), size);
        Assert.Equal(new Rect(0, 0, 200, 10), field.TitleLabel.Frame);
        Assert.Equal(new Rect(0, 10, 200, 70), content.Frame);
        Assert.Equal(new Rect(0, 80, 200, 20), field.ErrorLabel.Frame);
    }

    [Fact]
    public void TheContent_IsMeasuredInWhatHeightTheLinesLeave()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);

        Measure(field, 200, 100);

        Assert.Equal(new Size(200, 70), content.Constraint);
    }

    // A style of the application's own may hide a label, through its class, after it has been
    // measured and kept the size it was measured at.
    [Fact]
    public void ALineHidden_TakesNoRoom()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);
        Measure(field, 200, double.PositiveInfinity);
        field.TitleLabel.IsVisible = false;

        var size = Measure(field, 200, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 200, 100));

        Assert.Equal(new Size(100, 60), size);
        Assert.Equal(new Rect(0, 0, 200, 80), content.Frame);
        Assert.Equal(new Rect(0, 80, 200, 20), field.ErrorLabel.Frame);
    }

    [Fact]
    public void ContentNotVisible_TakesNoRoom()
    {
        var field = new SmrFieldLayout { ReserveErrorSpace = false, Content = new SizedView(100, 40) { IsVisible = false } };

        var size = Measure(field, double.PositiveInfinity, double.PositiveInfinity);

        Assert.Equal(Size.Zero, size);
    }

    // With the title beside the content, the title takes a column as wide as it asks for, the
    // content the rest of the width, and the error the line below the content alone.
    [Fact]
    public void ATitleAtTheStart_GoesBesideTheContent()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);
        field.TitlePlacement = FieldTitlePlacement.Start;

        var size = Measure(field, 200, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 200, 100));

        Assert.Equal(new Size(130, 60), size);
        Assert.Equal(new Rect(0, 0, 30, 80), field.TitleLabel.Frame);
        Assert.Equal(new Rect(30, 0, 170, 80), content.Frame);
        Assert.Equal(new Rect(30, 80, 170, 20), field.ErrorLabel.Frame);
    }

    [Fact]
    public void TitleWidth_SetsTheTitlesColumn()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);
        field.TitlePlacement = FieldTitlePlacement.Start;
        field.TitleWidth = 120;

        var size = Measure(field, 300, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 300, 60));

        Assert.Equal(new Size(220, 60), size);
        Assert.Equal(new Rect(0, 0, 120, 40), field.TitleLabel.Frame);
        Assert.Equal(new Rect(120, 0, 180, 40), content.Frame);
        Assert.Equal(new Rect(120, 40, 180, 20), field.ErrorLabel.Frame);
    }

    [Fact]
    public void TitleWidth_IsWhatTheTitleIsMeasuredIn()
    {
        var field = FieldOfSizedLines(new SizedView(100, 40));
        var title = (SizedHandler)field.TitleLabel.Handler!;
        field.TitlePlacement = FieldTitlePlacement.Start;
        field.TitleWidth = 120;

        Measure(field, 300, double.PositiveInfinity);

        Assert.Equal(120, title.Constraint.Width);
    }

    [Fact]
    public void TheContentBesideTheTitle_IsMeasuredInWhatIsLeft()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);
        field.TitlePlacement = FieldTitlePlacement.Start;
        field.TitleWidth = 120;

        Measure(field, 300, 100);

        Assert.Equal(new Size(180, 80), content.Constraint);
    }

    // A title wrapped onto several lines in a narrow column is taller than an entry beside it.
    [Fact]
    public void ATitleTallerThanTheContent_SetsTheHeightBesideIt()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content, titleHeight: 60);
        field.TitlePlacement = FieldTitlePlacement.Start;

        var size = Measure(field, 200, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 200, 80));

        Assert.Equal(new Size(130, 80), size);
        Assert.Equal(new Rect(30, 0, 170, 60), content.Frame);
        Assert.Equal(new Rect(30, 60, 170, 20), field.ErrorLabel.Frame);
    }

    [Fact]
    public void NoTitleAtTheStart_LeavesNoColumnForIt()
    {
        var content = new SizedView(100, 40);
        var field = new SmrFieldLayout { TitlePlacement = FieldTitlePlacement.Start, TitleWidth = 120, ReserveErrorSpace = false, Content = content };

        var size = Measure(field, 300, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 300, 40));

        Assert.Equal(new Size(100, 40), size);
        Assert.Equal(new Rect(0, 0, 300, 40), content.Frame);
    }

    // So that a field without a title lines up with titled ones above and below it.
    [Fact]
    public void NoTitleAtTheStartWithReservedSpace_KeepsItsColumn()
    {
        var content = new SizedView(100, 40);
        var field = new SmrFieldLayout
        {
            TitlePlacement = FieldTitlePlacement.Start,
            TitleWidth = 120,
            ReserveTitleSpace = true,
            ReserveErrorSpace = false,
            Content = content,
        };

        Measure(field, 300, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 300, 40));

        Assert.Equal(new Rect(120, 0, 180, 40), content.Frame);
    }

    [Fact]
    public void ATitleAtTheStart_KeepsInsideThePadding()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);
        field.TitlePlacement = FieldTitlePlacement.Start;
        field.TitleWidth = 120;
        field.Padding = new Thickness(1, 2, 3, 4);

        var size = Measure(field, 300, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 300, 66));

        Assert.Equal(new Size(224, 66), size);
        Assert.Equal(new Rect(1, 2, 120, 40), field.TitleLabel.Frame);
        Assert.Equal(new Rect(121, 2, 176, 40), content.Frame);
        Assert.Equal(new Rect(121, 42, 176, 20), field.ErrorLabel.Frame);
    }

    [Fact]
    public void ATitleAtTheStartHidden_TakesNoRoom()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);
        field.TitlePlacement = FieldTitlePlacement.Start;
        field.TitleWidth = 120;
        field.TitleLabel.IsVisible = false;

        Measure(field, 300, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 300, 60));

        Assert.Equal(new Rect(0, 0, 300, 40), content.Frame);
        Assert.Equal(new Rect(0, 40, 300, 20), field.ErrorLabel.Frame);
    }

    // A column that wide could not be laid out, so the title takes the width it asks for.
    [Fact]
    public void AnInfiniteTitleWidth_IsReadAsUnset()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);
        field.TitlePlacement = FieldTitlePlacement.Start;
        field.TitleWidth = double.PositiveInfinity;

        var size = Measure(field, 200, double.PositiveInfinity);

        Assert.Equal(new Size(130, 60), size);
    }

    // Above the content the title takes the whole width, whatever its column would be beside it.
    [Fact]
    public void TitleWidth_LeavesATitleOnTopAlone()
    {
        var content = new SizedView(100, 40);
        var field = FieldOfSizedLines(content);
        field.TitleWidth = 120;

        Measure(field, 200, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 200, 100));

        Assert.Equal(new Rect(0, 0, 200, 10), field.TitleLabel.Frame);
    }

    // The way out for an application that wants the lines placed otherwise: a type of its own whose
    // layout manager places the labels it reaches through the protected properties.
    [Fact]
    public void ALayoutManagerOfADerivedType_PlacesTheLines()
    {
        var content = new SizedView(100, 40);
        var field = new AbcSideField { Title = "Name", ReserveErrorSpace = false, Content = content };

        var size = Measure(field, 300, double.PositiveInfinity);
        Arrange(field, new Rect(0, 0, 300, 40));

        Assert.Equal(new Size(220, 40), size);
        Assert.Equal(new Rect(120, 0, 180, 40), content.Frame);
        Assert.Equal(0, field.PlacedTitle.X);
        Assert.Equal(120, field.PlacedTitle.Width);
    }

    private static Size Measure(SmrFieldLayout field, double width, double height) =>
        ((ICrossPlatformLayout)field).CrossPlatformMeasure(width, height);

    private static void Arrange(SmrFieldLayout field, Rect bounds) =>
        ((ICrossPlatformLayout)field).CrossPlatformArrange(bounds);

    // A view that asks for the same size whatever it is offered, and remembers what it was offered.
    private sealed class SizedView(double width, double height) : View
    {
        public Size Constraint { get; private set; }

        protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
        {
            Constraint = new Size(widthConstraint, heightConstraint);
            return new Size(width, height);
        }
    }

    // A titled field with an error, whose labels measure 30 by 10 and 50 by 20, as a platform would
    // measure their text, and have no margins to keep the numbers plain.
    // A title taller than that stands for one wrapped onto several lines.
    private static ExposedFieldLayout FieldOfSizedLines(View content, double titleHeight = 10)
    {
        var field = new ExposedFieldLayout { Title = "Name", ErrorText = "Required", Content = content };
        field.TitleLabel.Handler = new SizedHandler(30, titleHeight);
        field.ErrorLabel.Handler = new SizedHandler(50, 20);
        field.TitleLabel.Margin = field.ErrorLabel.Margin = Thickness.Zero;
        return field;
    }

    // A handler that measures its view at a set size and draws nothing, standing in for a platform's,
    // and remembers the width it was offered.
    private sealed class SizedHandler(double width, double height) : IViewHandler
    {
        public Size Constraint { get; private set; }

        public bool HasContainer { get; set; }

        public object? ContainerView => null;

        public object? PlatformView => null;

        public IView? VirtualView { get; private set; }

        IElement? IElementHandler.VirtualView => VirtualView;

        public IMauiContext? MauiContext => null;

        public Size GetDesiredSize(double widthConstraint, double heightConstraint)
        {
            Constraint = new Size(widthConstraint, heightConstraint);
            return new Size(width, height);
        }

        public void PlatformArrange(Rect frame)
        {
        }

        public void SetMauiContext(IMauiContext mauiContext)
        {
        }

        public void SetVirtualView(IElement view) => VirtualView = (IView)view;

        public void UpdateValue(string property)
        {
        }

        public void Invoke(string command, object? args = null)
        {
        }

        public void DisconnectHandler() => VirtualView = null;
    }

    // The README's example, as it is written there but for the property the test reads.
    private sealed class AbcSideField : SmrFieldLayout
    {
        public Rect PlacedTitle => TitleLabel.Frame;

        protected override ILayoutManager CreateLayoutManager() => new TitleBeside(this);

        private sealed class TitleBeside(AbcSideField field) : LayoutManager(field)
        {
            private const double TitleWidth = 120;

            public override Size Measure(double widthConstraint, double heightConstraint)
            {
                double title = 0, width = 0, height = 0;
                foreach (var child in field)
                {
                    if (child == field.TitleLabel)
                    {
                        title = child.Measure(TitleWidth, double.PositiveInfinity).Height;
                    }
                    else
                    {
                        var size = child.Measure(widthConstraint - TitleWidth, double.PositiveInfinity);
                        width = Math.Max(width, size.Width);
                        height += size.Height;
                    }
                }

                return new Size(TitleWidth + width, Math.Max(title, height));
            }

            public override Size ArrangeChildren(Rect bounds)
            {
                var y = bounds.Top;
                foreach (var child in field)
                {
                    var height = child.DesiredSize.Height;
                    if (child == field.TitleLabel)
                    {
                        child.Arrange(new Rect(bounds.Left, bounds.Top, TitleWidth, height));
                    }
                    else
                    {
                        child.Arrange(new Rect(bounds.Left + TitleWidth, y, bounds.Width - TitleWidth, height));
                        y += height;
                    }
                }

                return bounds.Size;
            }
        }
    }
}
