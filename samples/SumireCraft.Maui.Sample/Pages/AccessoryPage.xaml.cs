namespace SumireCraft.Maui.Sample.Pages;

public partial class AccessoryPage : ContentPage
{
    private readonly Command _lookUp;

    private readonly Command _find;

    private bool _found;

    private int _said;

    public AccessoryPage()
    {
        InitializeComponent();

        TurnsField.Command = new Command(() =>
        {
            TurnsField.Text = "Kyoto";
            Say("field pressed");
        });
        TurnsClear.Command = new Command(() =>
        {
            TurnsField.Text = null;
            Say("cleared");
        });

        TurnedField.Command = Saying("field pressed");
        TurnedClear.Command = Saying("cleared");
        TurnedSearch.Command = Saying("searched");

        RoomyField.Command = Saying("field pressed");
        RoomyClear.Command = Saying("cleared");

        LeadingField.Command = Saying("field pressed");

        _lookUp = new Command(() => Say("looked up"), () => SearchSwitch.IsToggled);
        SwitchedField.Command = Saying("field pressed");
        SwitchedSearch.Command = _lookUp;

        // As a command that says it cannot run while it is running: the accessory is dimmed under the
        // very key that pressed it.
        _find = new Command(() => Find(found: true, "found"), () => !_found);
        OnceField.Command = new Command(() => Find(found: false, "field pressed"));
        OnceSearch.Command = _find;
    }

    private void Find(bool found, string what)
    {
        _found = found;
        _find.ChangeCanExecute();
        Say(what);
    }

    private Command Saying(string what) => new(() => Say(what));

    private void Say(string what) => SaidLabel.Text = $"{what} ({++_said})";

    private void OnSearchToggled(object? sender, ToggledEventArgs e) => _lookUp.ChangeCanExecute();

    // Raised while the page is still being made too, before the field is there.
    private void OnFieldToggled(object? sender, ToggledEventArgs e) => SwitchedField?.IsEnabled = e.Value;
}
