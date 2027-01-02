using System.Runtime.CompilerServices;
using System.Windows.Input;
using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Choosers;

// Which accessories a field shows, what each looks like and what pressing one does, worked out with no
// platform underneath. Where they are drawn, and that each is a button there, is the UI tests'.
[Collection(XamlLoadingCollection.Name)]
public class SmrAccessoryTests
{
    // The size a platform gives text that has none.
    private const double PlatformSize = 14;

    // Which of them show.

    [Theory]
    [InlineData(AccessoryVisibility.Always, true, true)]
    [InlineData(AccessoryVisibility.WhileEmpty, true, false)]
    [InlineData(AccessoryVisibility.WhileFilled, false, true)]
    [InlineData(AccessoryVisibility.Never, false, false)]
    public void AnAccessory_ShowsWhenItsVisibilitySays(AccessoryVisibility visibility, bool empty, bool filled)
    {
        var field = new SmrChooserField { Placeholder = "Choose a city", Accessories = { new SmrAccessory { Glyph = "v", Visibility = visibility } } };
        Assert.Equal(empty, Shown(field).Count == 1);

        field.Text = "Tokyo";
        Assert.Equal(filled, Shown(field).Count == 1);
    }

    [Fact]
    public void AnAccessory_ShowsAlwaysUnlessToldOtherwise()
    {
        Assert.Equal(AccessoryVisibility.Always, new SmrAccessory().Visibility);
    }

    [Fact]
    public void ADisabledField_ShowsNone()
    {
        var field = new SmrChooserField { Text = "Tokyo", Accessories = { new SmrAccessory { Glyph = "v" }, new SmrClearAccessory() } };
        Assert.Equal(2, Shown(field).Count);

        field.IsEnabled = false;
        Assert.Empty(Shown(field));
    }

    [Fact]
    public void TheAccessories_AreShownInTheOrderGiven()
    {
        var field = new SmrChooserField { Accessories = { new SmrAccessory { Glyph = "a" }, new SmrAccessory { Glyph = "b" } } };
        field.Accessories.Insert(0, new SmrAccessory { Glyph = "c" });

        Assert.Equal(["c", "a", "b"], Shown(field).Select(look => look.Glyph));
    }

    // The number stays an accessory's own, so that the keyboard's place is not handed to another as one
    // before it goes.
    [Fact]
    public void AnAccessorysNumber_StaysItsOwnWhileOthersComeAndGo()
    {
        var clear = new SmrClearAccessory();
        var arrow = new SmrAccessory { Glyph = "v" };
        var field = new SmrChooserField { Text = "Tokyo", Accessories = { clear, arrow } };
        var number = Shown(field)[1].Number;

        field.Text = null;

        Assert.Equal(number, Assert.Single(Shown(field)).Number);
    }

    // What each looks like: the field's own, where it says nothing.

    [Fact]
    public void AnAccessoryGivenNothing_TakesTheFieldsFontAndColour()
    {
        var field = new SmrChooserField
        {
            TextColor = Colors.Navy,
            FontFamily = "OpenSansRegular",
            FontSize = 20,
            FontAttributes = FontAttributes.Bold,
            FontAutoScalingEnabled = false,
            Accessories = { new SmrAccessory { Glyph = "v" } },
        };

        var look = Assert.Single(Shown(field));

        Assert.Equal(Colors.Navy, look.Color);
        Assert.Equal("OpenSansRegular", look.Font.Family);
        Assert.Equal(20, look.Font.Size);
        Assert.Equal(FontWeight.Regular, look.Font.Weight);
        Assert.False(look.Font.AutoScalingEnabled);
    }

    [Fact]
    public void AnAccessoryGivenItsOwn_KeepsIt()
    {
        var field = new SmrChooserField
        {
            TextColor = Colors.Navy,
            FontFamily = "OpenSansRegular",
            FontSize = 20,
            Accessories = { new SmrAccessory { Glyph = "v", Color = Colors.Gray, FontFamily = "Icons", FontSize = 12 } },
        };

        var look = Assert.Single(Shown(field));

        Assert.Equal(Colors.Gray, look.Color);
        Assert.Equal("Icons", look.Font.Family);
        Assert.Equal(12, look.Font.Size);
    }

    [Fact]
    public void WithNoSizeAnywhere_AnAccessoryIsAsLargeAsThePlatformsText()
    {
        var field = new SmrChooserField { Accessories = { new SmrAccessory { Glyph = "v" } } };

        Assert.Equal(PlatformSize, Assert.Single(Shown(field)).Font.Size);
    }

    // The sign for it is drawn smaller than a letter, in any font.
    [Fact]
    public void AClearMarkGivenNoSize_IsHalfAsLargeAgainAsTheText()
    {
        var field = new SmrChooserField { Text = "Tokyo", FontSize = 20, Accessories = { new SmrClearAccessory() } };
        Assert.Equal(30, Assert.Single(Shown(field)).Font.Size);

        ((SmrClearAccessory)field.Accessories[0]).FontSize = 12;
        Assert.Equal(12, Assert.Single(Shown(field)).Font.Size);
    }

    // The colour of a placeholder is the placeholder's alone.
    [Fact]
    public void UnderAPlaceholder_AnAccessoryHasTheTextsColour()
    {
        var field = new SmrChooserField
        {
            Placeholder = "Choose a city",
            TextColor = Colors.Navy,
            PlaceholderColor = Colors.Gray,
            Accessories = { new SmrAccessory { Glyph = "v" } },
        };

        Assert.Equal(Colors.Navy, Assert.Single(Shown(field)).Color);
    }

    // How wide each is.

    [Theory]
    [InlineData(false, 10, 26)]
    [InlineData(true, 10, 44)]
    [InlineData(true, 40, 56)]
    public void WithNoWidthGiven_ItIsThePicturesAndThePadding(bool pressable, double picture, double expected)
    {
        var accessory = new SmrAccessory { Glyph = "v", Command = pressable ? new Command(() => { }) : null };
        var field = new SmrChooserField { Accessories = { accessory } };

        Assert.Equal(expected, Assert.Single(Shown(field)).WidthWith(picture));
    }

    [Fact]
    public void AWidthGiven_IsTheWidth()
    {
        var field = new SmrChooserField { Accessories = { new SmrAccessory { Glyph = "v", Width = 20, Command = new Command(() => { }) } } };

        Assert.Equal(20, Assert.Single(Shown(field)).WidthWith(40));
    }

    [Fact]
    public void ANumberThatIsNone_IsPassedOver()
    {
        var accessory = new SmrAccessory { Width = 20, Padding = new Thickness(4) };

        accessory.Width = double.NaN;
        accessory.Padding = new Thickness(-1);

        Assert.Equal(20, accessory.Width);
        Assert.Equal(new Thickness(4), accessory.Padding);
    }

    // Pressing one.

    [Fact]
    public void APressOnAnAccessory_RunsItsCommandAndNotTheFields()
    {
        List<object?> ran = [];
        var field = new SmrChooserField
        {
            Command = new Command(() => ran.Add("field")),
            Accessories = { new SmrAccessory { Glyph = "v", Command = new Command<string>(ran.Add), CommandParameter = "accessory" } },
        };
        var look = Assert.Single(Shown(field));
        Assert.True(look.IsPressable);

        field.SendAccessoryClicked(look.Number);

        Assert.Equal(["accessory"], ran);
    }

    [Fact]
    public void AnAccessoryWithNoCommand_IsOnlyLookedAt()
    {
        var field = new SmrChooserField { Accessories = { new SmrAccessory { Glyph = "v" } } };

        Assert.False(Assert.Single(Shown(field)).IsPressable);
    }

    [Fact]
    public void ACommandThatCannotRun_LeavesTheAccessoryShownAndDeaf()
    {
        var command = new StrongCommand { Allowed = false };
        var field = new SmrChooserField { Accessories = { new SmrAccessory { Glyph = "v", Command = command } } };
        var look = Assert.Single(Shown(field));

        Assert.True(look.IsPressable);
        Assert.False(look.CanRun);
        Assert.True(look.IsDimmed);
        Assert.True(field.IsEnabled);

        field.SendAccessoryClicked(look.Number);
        Assert.Equal(0, command.Runs);

        command.Allow(true);
        Assert.True(Assert.Single(Shown(field)).CanRun);
    }

    // A press can arrive late, for an accessory that has gone.
    [Fact]
    public void APressOnWhatNoLongerShows_DoesNothing()
    {
        var runs = 0;
        var field = new SmrChooserField
        {
            Text = "Tokyo",
            Accessories = { new SmrAccessory { Glyph = "v", Visibility = AccessoryVisibility.WhileFilled, Command = new Command(() => runs++) } },
        };
        var number = Assert.Single(Shown(field)).Number;

        field.Text = null;
        field.SendAccessoryClicked(number);
        field.Text = "Tokyo";
        field.IsEnabled = false;
        field.SendAccessoryClicked(number);

        Assert.Equal(0, runs);
    }

    // The clear mark.

    [Fact]
    public void AClearMark_ShowsWhileThereIsTextAndIsPressed()
    {
        var field = new SmrChooserField { Accessories = { new SmrClearAccessory() } };
        Assert.Empty(Shown(field));

        field.Text = "Tokyo";
        var look = Assert.Single(Shown(field));

        Assert.Equal("\u00D7", look.Glyph);
        Assert.True(look.IsPressable);
        Assert.Equal("Clear", look.Description);
    }

    [Fact]
    public void AClearMark_HasTheFieldClearItsValue()
    {
        var field = new ClearingField { Text = "Tokyo", Accessories = { new SmrClearAccessory() } };

        field.SendAccessoryClicked(Assert.Single(Shown(field)).Number);

        Assert.Equal(1, field.Cleared);
        Assert.Equal(0, field.Opened);
    }

    // What the value is, only the application knows.
    [Fact]
    public void AClearMark_LeavesTheTextToTheApplication()
    {
        var field = new SmrChooserField { Text = "Tokyo", Accessories = { new SmrClearAccessory() } };

        field.SendAccessoryClicked(Assert.Single(Shown(field)).Number);

        Assert.Equal("Tokyo", field.Text);
    }

    [Fact]
    public void AClearMarkWithACommand_RunsThatInPlaceOfTheFields()
    {
        var runs = 0;
        var field = new ClearingField { Text = "Tokyo", Accessories = { new SmrClearAccessory { Command = new Command(() => runs++) } } };

        field.SendAccessoryClicked(Assert.Single(Shown(field)).Number);

        Assert.Equal(1, runs);
        Assert.Equal(0, field.Cleared);
    }

    // The triangle.

    [Fact]
    public void ATriangle_IsAlwaysThereAndPartOfTheField()
    {
        var field = new SmrChooserField { FontSize = 20, Accessories = { new SmrDropDownAccessory() } };

        var look = Assert.Single(Shown(field));
        Assert.Equal("\u25BC", look.Glyph);
        Assert.Equal(15, look.Font.Size);
        Assert.False(look.IsPressable);

        field.Text = "Tokyo";
        Assert.Equal(look, Assert.Single(Shown(field)));
    }

    // Neither says how wide it is, and each platform finds its own width for either picture.
    [Fact]
    public void ATriangleAndAClearMarkThatTakeTurns_AreAsWideAsEachOther()
    {
        var field = new SmrChooserField
        {
            Accessories = { new SmrClearAccessory(), new SmrDropDownAccessory { Visibility = AccessoryVisibility.WhileEmpty } },
        };
        var triangle = Assert.Single(Shown(field));

        field.Text = "Tokyo";
        var mark = Assert.Single(Shown(field));

        Assert.NotEqual(triangle.Glyph, mark.Glyph);
        Assert.Equal(mark.WidthWith(13), triangle.WidthWith(11));
    }

    // Accessories come and go.

    [Fact]
    public void AnAccessoryTakenOut_ShowsNoMoreAndLetsGoOfTheField()
    {
        var accessory = new SmrAccessory { Glyph = "v" };
        var field = new SmrChooserField { Accessories = { accessory } };

        field.Accessories.Remove(accessory);
        Assert.Empty(Shown(field));
        Assert.Null(accessory.Parent);

        // And may go into another.
        var other = new SmrChooserField { Accessories = { accessory } };
        Assert.Same(other, accessory.Parent);

        other.Accessories.Clear();
        Assert.Null(accessory.Parent);
    }

    [Fact]
    public void AnAccessoryReplaced_LetsGoOfTheField()
    {
        var accessory = new SmrAccessory { Glyph = "a" };
        var field = new SmrChooserField { Accessories = { accessory } };

        field.Accessories[0] = new SmrAccessory { Glyph = "b" };

        Assert.Null(accessory.Parent);
        Assert.Equal("b", Assert.Single(Shown(field)).Glyph);
    }

    [Fact]
    public void AnAccessoryOfOneField_IsRefusedByAnother()
    {
        var accessory = new SmrAccessory { Glyph = "v" };
        var field = new SmrChooserField { Accessories = { accessory } };
        var other = new SmrChooserField();

        Assert.Throws<InvalidOperationException>(() => other.Accessories.Add(accessory));
        Assert.Throws<InvalidOperationException>(() => field.Accessories.Add(accessory));
        Assert.Throws<ArgumentNullException>(() => field.Accessories.Add(null!));

        Assert.Same(field, accessory.Parent);
        Assert.Empty(other.Accessories);
        Assert.Single(field.Accessories);
    }

    // The one before the text, which is only looked at.

    [Fact]
    public void TheLeadingAccessory_IsShownApartFromTheOthersInTheFieldsColour()
    {
        var field = new SmrChooserField
        {
            TextColor = Colors.Navy,
            LeadingAccessory = new SmrAccessory { Glyph = "p" },
            Accessories = { new SmrAccessory { Glyph = "v" } },
        };

        var look = Leading(field);

        Assert.NotNull(look);
        Assert.Equal("p", look.Glyph);
        Assert.Equal(Colors.Navy, look.Color);
        Assert.Equal(PlatformSize, look.Font.Size);
        Assert.False(look.IsPressable);
        Assert.Equal("v", Assert.Single(Shown(field)).Glyph);
    }

    [Fact]
    public void AFieldWithNoLeadingAccessory_ShowsNone()
    {
        Assert.Null(Leading(new SmrChooserField { Accessories = { new SmrAccessory { Glyph = "v" } } }));
    }

    [Fact]
    public void TheLeadingAccessory_ShowsWhenItsVisibilitySays()
    {
        var field = new SmrChooserField { LeadingAccessory = new SmrAccessory { Glyph = "p", Visibility = AccessoryVisibility.WhileFilled } };
        Assert.Null(Leading(field));

        field.Text = "Tokyo";
        Assert.NotNull(Leading(field));
    }

    // It says what the field is for, which a disabled field still shows. Following the text it is as pale as
    // that, in the colour the application gives a disabled field's text, and would all but go if it were
    // dimmed as well.
    [Theory]
    [InlineData(false, false, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, true)]
    [InlineData(false, true, false)]
    public void ADisabledField_KeepsItsLeadingAccessoryDimmedUnlessItFollowsTheText(bool ownColour, bool textColour, bool dimmed)
    {
        var field = new SmrChooserField
        {
            TextColor = textColour ? Colors.Silver : null,
            LeadingAccessory = new SmrAccessory { Glyph = "p", Color = ownColour ? Colors.Navy : null },
            Accessories = { new SmrAccessory { Glyph = "v" } },
        };
        Assert.False(Leading(field)!.IsDimmed);

        field.IsEnabled = false;

        Assert.Equal(dimmed, Leading(field)!.IsDimmed);
        Assert.Empty(Shown(field));
    }

    // A command there would never run, and saying nothing would leave its author to wonder why.
    [Fact]
    public void AnAccessoryThatCanBePressed_IsRefusedBeforeTheText()
    {
        var picture = new SmrAccessory { Glyph = "p" };
        var field = new SmrChooserField { LeadingAccessory = picture };

        Assert.Throws<InvalidOperationException>(() => field.LeadingAccessory = new SmrAccessory { Glyph = "q", Command = new Command(() => { }) });
        Assert.Throws<InvalidOperationException>(() => field.LeadingAccessory = new SmrClearAccessory());
        Assert.Throws<InvalidOperationException>(() => picture.Command = new Command(() => { }));

        Assert.Same(picture, field.LeadingAccessory);
        Assert.Null(picture.Command);
    }

    [Fact]
    public void ACommandBoundBeforeTheText_IsRefusedAsItArrives()
    {
        var picture = new SmrAccessory { Glyph = "p" };
        picture.SetBinding(SmrAccessory.CommandProperty, static (Model model) => model.Clear);
        var field = new SmrChooserField { LeadingAccessory = picture };

        Assert.Throws<InvalidOperationException>(() => field.BindingContext = new Model(new Command(() => { })));
    }

    // In a field that is bound already the command arrives with the accessory, and is refused before the
    // field has taken it: the field is then as it was, and takes another.
    [Fact]
    public void ACommandBoundBeforeTheTextOfABoundField_IsRefusedWithTheFieldAsItWas()
    {
        var picture = new SmrAccessory { Glyph = "p" };
        picture.SetBinding(SmrAccessory.CommandProperty, static (Model model) => model.Clear);
        var field = new SmrChooserField { BindingContext = new Model(new Command(() => { })) };

        Assert.Throws<InvalidOperationException>(() => field.LeadingAccessory = picture);
        Assert.Null(field.LeadingAccessory);
        Assert.Null(picture.Parent);

        var other = new SmrAccessory { Glyph = "q" };
        field.LeadingAccessory = other;
        Assert.Same(other, field.LeadingAccessory);
    }

    [Fact]
    public void AnAccessoryInAFieldAlready_IsRefusedBeforeTheText()
    {
        var accessory = new SmrAccessory { Glyph = "v" };
        var picture = new SmrAccessory { Glyph = "p" };
        var field = new SmrChooserField { LeadingAccessory = picture, Accessories = { accessory } };
        var other = new SmrChooserField();

        Assert.Throws<InvalidOperationException>(() => field.LeadingAccessory = accessory);
        Assert.Throws<InvalidOperationException>(() => other.LeadingAccessory = picture);
        Assert.Throws<InvalidOperationException>(() => other.Accessories.Add(picture));

        // Given again to the field it is in, it stays.
        field.LeadingAccessory = picture;
        Assert.Same(picture, field.LeadingAccessory);
        Assert.Same(field, picture.Parent);
        Assert.Null(other.LeadingAccessory);
    }

    [Fact]
    public void TheLeadingAccessoryReplacedOrTakenOut_LetsGoOfTheField()
    {
        var first = new SmrAccessory { Glyph = "p" };
        var second = new SmrAccessory { Glyph = "q" };
        var field = new SmrChooserField { LeadingAccessory = first };

        field.LeadingAccessory = second;
        Assert.Null(first.Parent);
        Assert.Equal("q", Leading(field)!.Glyph);

        // And may be pressed again, elsewhere.
        first.Command = new Command(() => { });

        field.LeadingAccessory = null;
        Assert.Null(second.Parent);
        Assert.Null(Leading(field));
    }

    [Fact]
    public void TheLeadingAccessory_ReachesThePlatformAsItComesChangesAndGoes()
    {
        var (field, handler) = OnScreen(new SmrAccessory { Glyph = "v" });
        var picture = new SmrAccessory { Glyph = "p" };
        var measures = 0;
        field.MeasureInvalidated += (_, _) => measures++;

        Action[] changes = [() => field.LeadingAccessory = picture, () => picture.Glyph = "q", () => field.LeadingAccessory = null];
        foreach (var change in changes)
        {
            handler.Updated.Clear();
            measures = 0;
            change();
            Assert.Contains(nameof(SmrChooserField.Accessories), handler.Updated);
            Assert.True(measures > 0);
        }
    }

    [Fact]
    public void TheLeadingAccessory_IsWrittenInXamlWithStylesAndBindings()
    {
        const string Xaml = """
            <VerticalStackLayout
                xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                xmlns:smr="https://sumirecraft.startbits.com">
                <VerticalStackLayout.Resources>
                    <Style TargetType="smr:SmrAccessory">
                        <Setter Property="Color" Value="Gray" />
                    </Style>
                </VerticalStackLayout.Resources>
                <smr:SmrChooserField>
                    <smr:SmrChooserField.LeadingAccessory>
                        <smr:SmrAccessory Glyph="{Binding}" />
                    </smr:SmrChooserField.LeadingAccessory>
                    <smr:SmrDropDownAccessory />
                </smr:SmrChooserField>
            </VerticalStackLayout>
            """;
        var layout = new VerticalStackLayout().LoadFromXaml(Xaml);
        var field = (SmrChooserField)layout[0];

        layout.BindingContext = "p";

        Assert.Equal("p", Leading(field)!.Glyph);
        Assert.Equal(Colors.Gray, Leading(field)!.Color);
        Assert.IsType<SmrDropDownAccessory>(Assert.Single(field.Accessories));
    }

    // The platform hears of every change while the field is on the screen: it is asked to show the
    // accessories again, and the field is measured again where its size may be another.

    public static TheoryData<string, object, bool> Changes => new()
    {
        { nameof(SmrAccessory.Glyph), "w", true },
        { nameof(SmrAccessory.FontFamily), "Icons", true },
        { nameof(SmrAccessory.FontSize), 20d, true },
        { nameof(SmrAccessory.Margin), new Thickness(4), true },
        { nameof(SmrAccessory.Padding), new Thickness(4), true },
        { nameof(SmrAccessory.Width), 20d, true },
        { nameof(SmrAccessory.Visibility), AccessoryVisibility.Never, true },
        { nameof(SmrAccessory.Command), new Command(() => { }), true },
        { nameof(SmrAccessory.CommandParameter), "city", false },
        { nameof(SmrAccessory.Color), Colors.Red, false },
    };

    [Theory]
    [MemberData(nameof(Changes), DisableDiscoveryEnumeration = true)]
    public void AChangeToAnAccessory_ReachesThePlatform(string property, object value, bool measured)
    {
        var (field, handler) = OnScreen(new SmrAccessory { Glyph = "v" });
        var measures = 0;
        field.MeasureInvalidated += (_, _) => measures++;

        typeof(SmrAccessory).GetProperty(property)!.SetValue(field.Accessories[0], value);

        Assert.Equal([nameof(SmrChooserField.Accessories)], handler.Updated);
        Assert.Equal(measured, measures > 0);
    }

    [Fact]
    public void WhatAScreenReaderIsTold_ReachesThePlatformToo()
    {
        var (field, handler) = OnScreen(new SmrClearAccessory());
        field.Text = "Tokyo";
        handler.Updated.Clear();

        SemanticProperties.SetDescription(field.Accessories[0], "Take the city out");

        Assert.Equal([nameof(SmrChooserField.Accessories)], handler.Updated);
        Assert.Equal("Take the city out", Assert.Single(Shown(field)).Description);
    }

    [Fact]
    public void AnAccessoryPutInOrTakenOut_ReachesThePlatform()
    {
        var (field, handler) = OnScreen(new SmrAccessory { Glyph = "v" });
        var measures = 0;
        field.MeasureInvalidated += (_, _) => measures++;

        field.Accessories.Add(new SmrAccessory { Glyph = "w" });
        Assert.Equal([nameof(SmrChooserField.Accessories)], handler.Updated.Distinct());
        Assert.True(measures > 0);

        handler.Updated.Clear();
        measures = 0;
        field.Accessories.Clear();
        Assert.Equal([nameof(SmrChooserField.Accessories)], handler.Updated.Distinct());
        Assert.True(measures > 0);
    }

    [Fact]
    public void ACommandThatChangesItsMind_ReachesThePlatform()
    {
        var command = new StrongCommand();
        var (_, handler) = OnScreen(new SmrAccessory { Glyph = "v", Command = command });

        command.Allow(false);

        Assert.Equal([nameof(SmrChooserField.Accessories)], handler.Updated);
    }

    // They go as the field is disabled, and a field as wide as what it holds is then narrower.
    [Fact]
    public void AFieldWithAccessories_IsMeasuredAgainAsItIsDisabled()
    {
        var field = new SmrChooserField { Accessories = { new SmrAccessory { Glyph = "v" } } };
        var measures = 0;
        field.MeasureInvalidated += (_, _) => measures++;

        field.IsEnabled = false;

        Assert.True(measures > 0);
    }

    // A command lives in a view model, which can outlive the page by far.
    [Fact]
    public void ACommandThatOutlivesTheField_KeepsNeitherItNorTheAccessoryAlive()
    {
        var command = new StrongCommand();
        var (field, accessory) = Abandon(command);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Assert.False(field.IsAlive);
        Assert.False(accessory.IsAlive);
    }

    // In XAML, in styles and with bindings.

    [Fact]
    public void Accessories_AreWrittenInsideTheField()
    {
        const string Xaml = """
            <smr:SmrChooserField
                xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                xmlns:smr="https://sumirecraft.startbits.com">
                <smr:SmrAccessory
                    Glyph="v"
                    FontFamily="Icons"
                    FontSize="12"
                    Color="Gray"
                    Margin="0,0,4,0"
                    Padding="4,0"
                    Width="44"
                    Visibility="WhileEmpty"
                    CommandParameter="city"
                    SemanticProperties.Description="Open" />
                <smr:SmrClearAccessory />
                <smr:SmrDropDownAccessory />
            </smr:SmrChooserField>
            """;

        var field = new SmrChooserField().LoadFromXaml(Xaml);

        var accessory = field.Accessories[0];
        Assert.Equal("v", accessory.Glyph);
        Assert.Equal("Icons", accessory.FontFamily);
        Assert.Equal(12, accessory.FontSize);
        Assert.Equal(Colors.Gray, accessory.Color);
        Assert.Equal(new Thickness(0, 0, 4, 0), accessory.Margin);
        Assert.Equal(new Thickness(4, 0), accessory.Padding);
        Assert.Equal(44, accessory.Width);
        Assert.Equal(AccessoryVisibility.WhileEmpty, accessory.Visibility);
        Assert.Equal("city", accessory.CommandParameter);
        Assert.Equal("Open", Shown(field)[0].Description);
        Assert.IsType<SmrClearAccessory>(field.Accessories[1]);
        Assert.IsType<SmrDropDownAccessory>(field.Accessories[2]);
    }

    // What the triangle and the clear mark have by themselves are defaults, which a style can replace.
    [Fact]
    public void AStyle_ReachesTheAccessoriesADerivedFieldAdds()
    {
        const string Xaml = """
            <VerticalStackLayout
                xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                xmlns:smr="https://sumirecraft.startbits.com">
                <VerticalStackLayout.Resources>
                    <Style TargetType="smr:SmrAccessory" ApplyToDerivedTypes="True">
                        <Setter Property="Color" Value="Gray" />
                    </Style>
                    <Style TargetType="smr:SmrDropDownAccessory">
                        <Setter Property="Glyph" Value="v" />
                        <Setter Property="Width" Value="20" />
                        <Setter Property="Visibility" Value="WhileEmpty" />
                    </Style>
                    <Style TargetType="smr:SmrClearAccessory">
                        <Setter Property="Glyph" Value="x" />
                        <Setter Property="FontSize" Value="12" />
                        <Setter Property="Visibility" Value="Always" />
                        <Setter Property="SemanticProperties.Description" Value="Take it out" />
                    </Style>
                </VerticalStackLayout.Resources>
            </VerticalStackLayout>
            """;
        var layout = new VerticalStackLayout().LoadFromXaml(Xaml);
        var field = new ClearingField();
        field.Accessories.Add(new SmrClearAccessory());
        field.Accessories.Add(new SmrDropDownAccessory());

        layout.Add(field);

        var triangle = Shown(field)[1];
        Assert.Equal("v", triangle.Glyph);
        Assert.Equal(Colors.Gray, triangle.Color);
        Assert.Equal(20, triangle.WidthWith(11));
        Assert.Equal(AccessoryVisibility.WhileEmpty, field.Accessories[1].Visibility);
        var mark = Shown(field)[0];
        Assert.Equal("x", mark.Glyph);
        Assert.Equal(12, mark.Font.Size);
        Assert.Equal("Take it out", mark.Description);
    }

    [Fact]
    public void ABinding_SeesWhatTheFieldIsBoundTo()
    {
        var runs = 0;
        var accessory = new SmrClearAccessory();
        accessory.SetBinding(SmrAccessory.CommandProperty, static (Model model) => model.Clear);
        var field = new SmrChooserField { Text = "Tokyo", Accessories = { accessory } };

        field.BindingContext = new Model(new Command(() => runs++));
        field.SendAccessoryClicked(Assert.Single(Shown(field)).Number);

        Assert.Equal(1, runs);
    }

    private static IReadOnlyList<AccessoryLook> Shown(SmrChooserField field) => field.ShownAccessories(PlatformSize);

    private static AccessoryLook? Leading(SmrChooserField field) => field.ShownLeadingAccessory(PlatformSize);

    private static (SmrChooserField Field, RecordingHandler Handler) OnScreen(SmrAccessory accessory)
    {
        var field = new SmrChooserField { Accessories = { accessory } };
        var handler = new RecordingHandler();
        field.Handler = handler;
        handler.Updated.Clear();

        return (field, handler);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (WeakReference Field, WeakReference Accessory) Abandon(ICommand command)
    {
        var accessory = new SmrAccessory { Glyph = "v", Command = command };
        var field = new SmrChooserField { Accessories = { accessory } };

        return (new WeakReference(field), new WeakReference(accessory));
    }

    internal sealed record Model(ICommand Clear);

    private sealed class ClearingField : SmrChooserField
    {
        public int Opened { get; private set; }

        public int Cleared { get; private set; }

        protected override void OnClicked() => Opened++;

        protected override void OnClearClicked() => Cleared++;
    }

    // Holds its listeners strongly, as an ordinary event does.
    private sealed class StrongCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool Allowed { get; set; } = true;

        public int Runs { get; private set; }

        public void Allow(bool allowed)
        {
            Allowed = allowed;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool CanExecute(object? parameter) => Allowed;

        public void Execute(object? parameter) => Runs++;
    }

    // Writes down what it is asked to show.
    private sealed class RecordingHandler : IViewHandler
    {
        public List<string> Updated { get; } = [];

        public bool HasContainer { get; set; }

        public object? ContainerView => null;

        public IView? VirtualView { get; private set; }

        public object? PlatformView => null;

        public IMauiContext? MauiContext => null;

        IElement? IElementHandler.VirtualView => VirtualView;

        public void SetMauiContext(IMauiContext mauiContext)
        {
        }

        public void SetVirtualView(IElement view) => VirtualView = (IView)view;

        public void UpdateValue(string property) => Updated.Add(property);

        public void Invoke(string command, object? args = null)
        {
        }

        public void DisconnectHandler()
        {
        }

        public Size GetDesiredSize(double widthConstraint, double heightConstraint) => Size.Zero;

        public void PlatformArrange(Rect frame)
        {
        }
    }
}
