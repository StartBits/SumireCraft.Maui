using System.ComponentModel;

namespace SumireCraft.Maui.Sample.Pages;

/// <summary>
/// A trial, on a try/ branch only: displays drawn with .NET MAUI's own views, each opening a plain
/// picker kept out of sight under it.
/// </summary>
public partial class DisplayFieldPage : ContentPage
{
    // How long a picker is left open before the page closes it again, so that a UI test that only
    // looks at it leaves nothing open for the tests after it.
    private static readonly TimeSpan OpenFor = TimeSpan.FromSeconds(8);

    public DisplayFieldPage()
    {
        InitializeComponent();

        HiddenPicker.ItemsSource = new[] { "Violet", "Pansy", "Viola" };

        HiddenDatePicker.PropertyChanged += OnPickerChanged;
        HiddenTimePicker.PropertyChanged += OnPickerChanged;
        HiddenPicker.PropertyChanged += OnPickerChanged;
    }

    private void OnShowPickersToggled(object? sender, ToggledEventArgs e)
    {
        var opacity = e.Value ? 0.4 : 0;
        HiddenDatePicker.Opacity = opacity;
        HiddenTimePicker.Opacity = opacity;
        HiddenPicker.Opacity = opacity;
    }

#if IOS || MACCATALYST
    // On iOS and Mac Catalyst the date and the time open a popover of the sample's own instead of
    // the hidden picker: Mac Catalyst's cannot be opened through IsOpen.
    private void OnDateDisplayTapped(object? sender, TappedEventArgs e) =>
        OpenPopover(DateDisplay, DateStatus, UIKit.UIDatePickerMode.Date, UIKit.UIDatePickerStyle.Inline, "d");

    private void OnTimeDisplayTapped(object? sender, TappedEventArgs e) =>
        OpenPopover(TimeDisplay, TimeStatus, UIKit.UIDatePickerMode.Time, UIKit.UIDatePickerStyle.Wheels, "t");

    private void OnTimeInlineDisplayTapped(object? sender, TappedEventArgs e) =>
        OpenPopover(TimeInlineDisplay, TimeInlineStatus, UIKit.UIDatePickerMode.Time, UIKit.UIDatePickerStyle.Inline, "t");

    private DatePopover? popover;

    private async void OpenPopover(Label display, Label status, UIKit.UIDatePickerMode mode, UIKit.UIDatePickerStyle style, string format)
    {
        try
        {
            if (popover is { Result.IsCompleted: false })
            {
                status.Text = "already open";
                return;
            }

            var opened = DatePopover.Open(display, mode, style, DateTime.Now);
            popover = opened;
            status.Text = $"open: {opened.Description}";

            // Closed by the page after a while, unless the person closed it first.
            var finished = await Task.WhenAny(opened.Result, Task.Delay(OpenFor));
            if (finished != opened.Result)
            {
                opened.Close();
            }

            var chosen = await opened.Result;
            if (chosen is { } value)
            {
                display.Text = value.ToString(format);
            }

            status.Text = $"closed, chosen={chosen?.ToString(format) ?? "nothing"}; {opened.Description}";
        }
        catch (Exception exception)
        {
            status.Text = $"failed: {exception.GetType().Name}: {exception.Message}";
        }
    }
#else
    private void OnDateDisplayTapped(object? sender, TappedEventArgs e) => Open(HiddenDatePicker, DateStatus);

    private void OnTimeDisplayTapped(object? sender, TappedEventArgs e) => Open(HiddenTimePicker, TimeStatus);

    private void OnTimeInlineDisplayTapped(object? sender, TappedEventArgs e) => Open(HiddenTimePicker, TimeInlineStatus);
#endif

    private void OnItemDisplayTapped(object? sender, TappedEventArgs e) => Open(HiddenPicker, ItemStatus);

    private async void Open(View picker, Label status)
    {
        try
        {
            SetOpen(picker, true);
            status.Text = $"open asked, IsOpen={IsOpen(picker)}";

            await Task.Delay(OpenFor);

            SetOpen(picker, false);
            status.Text = $"closed by the page, IsOpen={IsOpen(picker)}";
        }
        catch (Exception exception)
        {
            status.Text = $"failed: {exception.GetType().Name}: {exception.Message}";
        }
    }

    private void OnPickerChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (sender)
        {
            case DatePicker date when e.PropertyName == nameof(DatePicker.Date):
                DateDisplay.Text = date.Date?.ToString("d") ?? "no date";
                break;
            case TimePicker time when e.PropertyName == nameof(TimePicker.Time):
                TimeDisplay.Text = time.Time?.ToString(@"hh\:mm") ?? "no time";
                break;
            case Picker item when e.PropertyName == nameof(Picker.SelectedIndex):
                ItemDisplay.Text = item.SelectedItem as string ?? "nothing";
                break;
        }
    }

    private static void SetOpen(View picker, bool open)
    {
        switch (picker)
        {
            case DatePicker date:
                date.IsOpen = open;
                break;
            case TimePicker time:
                time.IsOpen = open;
                break;
            case Picker item:
                item.IsOpen = open;
                break;
        }
    }

    private static bool IsOpen(View picker) => picker switch
    {
        DatePicker date => date.IsOpen,
        TimePicker time => time.IsOpen,
        Picker item => item.IsOpen,
        _ => false,
    };
}
