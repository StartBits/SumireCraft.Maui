using System.Runtime.CompilerServices;
using System.Windows.Input;
using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Choosers;

// What the field shows, when it can be pressed and what a press does, worked out with no platform
// underneath. How a platform draws it, and that it is a button there, is the UI tests'.
[Collection(XamlLoadingCollection.Name)]
public class SmrChooserFieldTests
{
    // What it shows.

    [Fact]
    public void AFieldGivenText_ShowsIt()
    {
        var field = new SmrChooserField { Text = "Tokyo", Placeholder = "Choose a city" };

        Assert.Equal("Tokyo", field.ShownText);
        Assert.False(field.ShowsPlaceholder);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void AFieldWithNoText_ShowsItsPlaceholder(string? text)
    {
        var field = new SmrChooserField { Text = text, Placeholder = "Choose a city" };

        Assert.Equal("Choose a city", field.ShownText);
        Assert.True(field.ShowsPlaceholder);
    }

    [Fact]
    public void AFieldGivenNothing_ShowsNothing()
    {
        var field = new SmrChooserField();

        Assert.Equal(string.Empty, field.ShownText);
        Assert.False(field.ShowsPlaceholder);
    }

    [Fact]
    public void TheTextAndThePlaceholder_EachHaveTheirOwnColour()
    {
        var field = new SmrChooserField { Placeholder = "Choose a city", TextColor = Colors.Navy, PlaceholderColor = Colors.Gray };
        Assert.Equal(Colors.Gray, field.ShownColor);

        field.Text = "Tokyo";
        Assert.Equal(Colors.Navy, field.ShownColor);
    }

    // The platform's own colour for a placeholder, which a text colour does not stand in for.
    [Fact]
    public void APlaceholderGivenNoColour_DoesNotTakeTheTexts()
    {
        var field = new SmrChooserField { Placeholder = "Choose a city", TextColor = Colors.Navy };

        Assert.Null(field.ShownColor);
    }

    [Fact]
    public void TheFont_IsMadeOfItsFourProperties()
    {
        var field = new SmrChooserField
        {
            FontFamily = "OpenSansRegular",
            FontSize = 20,
            FontAttributes = FontAttributes.Bold | FontAttributes.Italic,
            FontAutoScalingEnabled = false,
        };

        var font = ((ITextStyle)field).Font;

        Assert.Equal("OpenSansRegular", font.Family);
        Assert.Equal(20, font.Size);
        Assert.Equal(FontWeight.Bold, font.Weight);
        Assert.Equal(FontSlant.Italic, font.Slant);
        Assert.False(font.AutoScalingEnabled);
    }

    [Fact]
    public void TheFont_GrowsWithTheReadersTextSizeUnlessToldNotTo()
    {
        Assert.True(((ITextStyle)new SmrChooserField()).Font.AutoScalingEnabled);
    }

    // The border: none until asked for, and otherwise the five inputs'.

    [Fact]
    public void AFieldGivenNoBorder_HasNone()
    {
        var field = new SmrChooserField { BorderColor = Colors.Red };

        Assert.Null(InputBorder.LookOf(field));
    }

    [Fact]
    public void AFieldGivenAThickness_HasSquareCorners()
    {
        var field = new SmrChooserField { BorderThickness = new Thickness(0, 0, 0, 1), BorderColor = Colors.Red };

        Assert.Equal(new BorderLook(new Thickness(0, 0, 0, 1), new CornerRadius(0), Colors.Red), InputBorder.LookOf(field));
    }

    [Fact]
    public void AFieldGivenACornerRadiusAlone_HasABorderOneThick()
    {
        var field = new SmrChooserField { CornerRadius = new CornerRadius(8) };

        Assert.Equal(new BorderLook(new Thickness(1), new CornerRadius(8), null), InputBorder.LookOf(field));
    }

    [Theory]
    [InlineData("Tokyo")]
    [InlineData(null)]
    public void ABorderGivenNoColour_TakesTheTextsEvenUnderAPlaceholder(string? text)
    {
        var field = new SmrChooserField
        {
            Text = text,
            Placeholder = "Choose a city",
            BorderThickness = new Thickness(1),
            TextColor = Colors.Navy,
            PlaceholderColor = Colors.Gray,
        };

        Assert.Equal(Colors.Navy, InputBorder.LookOf(field)?.Color);
    }

    [Fact]
    public void AThicknessBelowNothing_IsPassedOver()
    {
        var field = new SmrChooserField { BorderThickness = new Thickness(2) };

        field.BorderThickness = new Thickness(-1);

        Assert.Equal(new Thickness(2), field.BorderThickness);
    }

    // The field draws its border itself, through its handler: what draws the five inputs' would draw
    // a second one on iOS.
    [Fact]
    public void TheBorder_IsNotDrawnByWhatDrawsTheInputs()
    {
        var field = new SmrChooserField { BorderThickness = new Thickness(1) };

        Assert.Null(InputBorder.DrawnLookOf(field));
    }

    [Fact]
    public void ThePadding_IsThePlatformsUntilGiven()
    {
        var field = new SmrChooserField();
        Assert.Null(field.Padding);

        field.Padding = new Thickness(12, 4);
        Assert.Equal(new Thickness(12, 4), field.Padding);
    }

    [Fact]
    public void APaddingBelowNothing_IsPassedOver()
    {
        var field = new SmrChooserField { Padding = new Thickness(12, 4) };

        field.Padding = new Thickness(-1);

        Assert.Equal(new Thickness(12, 4), field.Padding);
    }

    // What changes how large the field is has it measured again; a colour does not.

    public static TheoryData<string, object, bool> Changes => new()
    {
        { nameof(SmrChooserField.Text), "Tokyo", true },
        { nameof(SmrChooserField.Placeholder), "Choose a city", true },
        { nameof(SmrChooserField.FontFamily), "OpenSansRegular", true },
        { nameof(SmrChooserField.FontSize), 20d, true },
        { nameof(SmrChooserField.FontAttributes), FontAttributes.Bold, true },
        { nameof(SmrChooserField.FontAutoScalingEnabled), false, true },
        { nameof(SmrChooserField.BorderThickness), new Thickness(2), true },
        { nameof(SmrChooserField.CornerRadius), new CornerRadius(8), true },
        { nameof(SmrChooserField.Padding), new Thickness(12, 4), true },
        { nameof(SmrChooserField.TextColor), Colors.Red, false },
        { nameof(SmrChooserField.PlaceholderColor), Colors.Red, false },
        { nameof(SmrChooserField.BorderColor), Colors.Red, false },
    };

    [Theory]
    [MemberData(nameof(Changes), DisableDiscoveryEnumeration = true)]
    public void AChangeOfSize_HasTheFieldMeasuredAgain(string property, object value, bool measured)
    {
        var field = new SmrChooserField();
        var measures = 0;
        field.MeasureInvalidated += (_, _) => measures++;

        typeof(SmrChooserField).GetProperty(property)!.SetValue(field, value);

        Assert.Equal(measured, measures > 0);
    }

    // Pressing it.

    [Fact]
    public void APress_RunsTheCommandWithItsParameter()
    {
        var command = new RecordingCommand();
        var field = new SmrChooserField { Command = command, CommandParameter = "city" };

        field.SendClicked();

        Assert.Equal(["city"], command.Executed);
    }

    [Fact]
    public void APressOnAFieldWithNoCommand_DoesNothing()
    {
        var field = new SmrChooserField();

        field.SendClicked();

        Assert.True(field.IsEnabled);
    }

    [Fact]
    public void APressOnADisabledField_DoesNothing()
    {
        var command = new RecordingCommand();
        var field = new OpeningField { Command = command, IsEnabled = false };

        field.SendClicked();

        Assert.Equal(0, field.Opened);
        Assert.Empty(command.Executed);
    }

    [Fact]
    public void ADerivedField_OpensItsOwnScreenInPlaceOfTheCommand()
    {
        var command = new RecordingCommand();
        var field = new OpeningField { Command = command };

        field.SendClicked();

        Assert.Equal(1, field.Opened);
        Assert.Empty(command.Executed);
    }

    // When it can be pressed: as a Button's, its command's CanExecute.

    [Fact]
    public void ACommandThatCannotRun_DisablesTheField()
    {
        var command = new RecordingCommand { Allowed = false };
        var field = new SmrChooserField { Command = command };

        Assert.False(field.IsEnabled);

        command.Allow(true);
        Assert.True(field.IsEnabled);

        command.Allow(false);
        Assert.False(field.IsEnabled);
    }

    [Fact]
    public void ACommandThatCanRun_DoesNotEnableAFieldTheApplicationDisabled()
    {
        var command = new RecordingCommand();
        var field = new SmrChooserField { Command = command, IsEnabled = false };

        command.Allow(true);

        Assert.False(field.IsEnabled);
    }

    [Fact]
    public void ACommandTakenAway_EnablesTheFieldAndIsHeardNoMore()
    {
        var command = new RecordingCommand { Allowed = false };
        var field = new SmrChooserField { Command = command };

        field.Command = null;

        Assert.True(field.IsEnabled);
        Assert.Equal(0, command.Listeners);
    }

    [Fact]
    public void AParameterGivenAfterTheCommand_IsAskedAbout()
    {
        var field = new SmrChooserField { Command = new Command<string>(_ => { }, parameter => parameter == "city") };
        Assert.False(field.IsEnabled);

        field.CommandParameter = "city";
        Assert.True(field.IsEnabled);
    }

    // A command lives in a view model, which can outlive the page by far, and most commands hold
    // whoever listens to them strongly.
    [Fact]
    public void ACommandThatOutlivesTheField_DoesNotKeepItAlive()
    {
        var command = new RecordingCommand();
        var field = Abandon(command);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Assert.False(field.IsAlive);

        command.Allow(false);
        Assert.Equal(0, command.Listeners);
    }

    // The other way round: a command that holds its listeners weakly, as .NET MAUI's own does, must
    // still reach a field that is alive.
    [Fact]
    public void ACommandThatHoldsItsListenersWeakly_StillReachesTheField()
    {
        var allowed = false;
        var command = new Command(() => { }, () => allowed);
        var field = new SmrChooserField { Command = command };

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        allowed = true;
        command.ChangeCanExecute();

        Assert.True(field.IsEnabled);
    }

    // In XAML and in styles.

    [Fact]
    public void EveryProperty_IsWrittenInXaml()
    {
        const string Xaml = """
            <smr:SmrChooserField
                xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                xmlns:smr="https://sumirecraft.startbits.com"
                Text="Tokyo"
                Placeholder="Choose a city"
                TextColor="Navy"
                PlaceholderColor="Gray"
                FontFamily="OpenSansRegular"
                FontSize="20"
                FontAttributes="Bold"
                FontAutoScalingEnabled="False"
                BorderThickness="0,0,0,1"
                CornerRadius="4,4,0,0"
                BorderColor="Red"
                Padding="12,4"
                CommandParameter="city" />
            """;

        var field = new SmrChooserField().LoadFromXaml(Xaml);

        Assert.Equal("Tokyo", field.Text);
        Assert.Equal("Choose a city", field.Placeholder);
        Assert.Equal(Colors.Navy, field.TextColor);
        Assert.Equal(Colors.Gray, field.PlaceholderColor);
        Assert.Equal("OpenSansRegular", field.FontFamily);
        Assert.Equal(20, field.FontSize);
        Assert.Equal(FontAttributes.Bold, field.FontAttributes);
        Assert.False(field.FontAutoScalingEnabled);
        Assert.Equal(new Thickness(0, 0, 0, 1), field.BorderThickness);
        Assert.Equal(new CornerRadius(4, 4, 0, 0), field.CornerRadius);
        Assert.Equal(Colors.Red, field.BorderColor);
        Assert.Equal(new Thickness(12, 4), field.Padding);
        Assert.Equal("city", field.CommandParameter);
    }

    [Fact]
    public void AStyleForTheField_ReachesADerivedOneWhenItSaysSo()
    {
        const string Xaml = """
            <VerticalStackLayout
                xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                xmlns:smr="https://sumirecraft.startbits.com">
                <VerticalStackLayout.Resources>
                    <Style TargetType="smr:SmrChooserField" ApplyToDerivedTypes="True">
                        <Setter Property="BorderThickness" Value="0,0,0,1" />
                        <Setter Property="Padding" Value="0,10" />
                    </Style>
                    <Style TargetType="Button" ApplyToDerivedTypes="True">
                        <Setter Property="TextColor" Value="White" />
                    </Style>
                </VerticalStackLayout.Resources>
            </VerticalStackLayout>
            """;
        var layout = new VerticalStackLayout().LoadFromXaml(Xaml);
        var field = new SmrChooserField();
        var derived = new OpeningField();

        layout.Add(field);
        layout.Add(derived);

        foreach (var each in new[] { field, derived })
        {
            Assert.Equal(new Thickness(0, 0, 0, 1), each.BorderThickness);
            Assert.Equal(new Thickness(0, 10), each.Padding);
            Assert.Null(each.TextColor);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Abandon(ICommand command) => new(new SmrChooserField { Command = command });

    private sealed class OpeningField : SmrChooserField
    {
        public int Opened { get; private set; }

        protected override void OnClicked() => Opened++;
    }

    // Holds its listeners strongly, as an ordinary event does.
    private sealed class RecordingCommand : ICommand
    {
        private EventHandler? _canExecuteChanged;

        public event EventHandler? CanExecuteChanged
        {
            add => _canExecuteChanged += value;
            remove => _canExecuteChanged -= value;
        }

        public bool Allowed { get; set; } = true;

        public List<object?> Executed { get; } = [];

        public int Listeners => _canExecuteChanged?.GetInvocationList().Length ?? 0;

        public void Allow(bool allowed)
        {
            Allowed = allowed;
            _canExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool CanExecute(object? parameter) => Allowed;

        public void Execute(object? parameter) => Executed.Add(parameter);
    }
}
