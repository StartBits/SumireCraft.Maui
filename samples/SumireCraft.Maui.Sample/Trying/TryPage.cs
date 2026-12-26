using System.Diagnostics;
using System.Globalization;
using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: the candidates one under the other, and a button that times thirty
/// of each.
/// </summary>
public sealed class TryPage : ContentPage
{
    private const int Count = 30;

    private const int Rounds = 30;

    private static readonly string[] Shapes = ["C button", "A label", "SmrEntry", "SmrPicker", "Label", "Button"];

    private readonly Label _said = new() { Text = "nothing yet", AutomationId = "Said" };

    private readonly Label _times = new() { AutomationId = "Times", FontSize = 12 };

    private int _presses;

    /// <summary>
    /// Builds the page.
    /// </summary>
    public TryPage()
    {
        Title = "Press field";
        BackgroundColor = Colors.White;

        var field = new ButtonBackedField { AutomationId = "CEmpty", Placeholder = "Choose a customer", BorderThickness = new(0, 0, 0, 1) };
        field.Command = new Command(() =>
        {
            Say("C pressed");
            field.Text = field.Text is null ? "A value that is in no list" : null;
        });

        var label = new LabelBackedField { AutomationId = "AText", Text = "Label: chosen", BorderThickness = new(0, 0, 0, 1) };
        label.Pressed += (_, _) => Say("A pressed");

        var time = new Button { Text = "Time thirty of each", AutomationId = "Time" };
        time.Clicked += async (_, _) => await TimeAsync();

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 24,
                Spacing = 14,
                Children =
                {
                    new SmrEntry { Text = "SmrEntry, for comparison", BorderThickness = new Thickness(0, 0, 0, 1), TextColor = Colors.Black, FontSize = 14 },
                    field,
                    new ButtonBackedField { AutomationId = "CRound", Text = "C: chosen", CornerRadius = 8, Command = new Command(() => Say("C round pressed")) },
                    new ButtonBackedField { Text = "C: a text far too long for the width of the field, to see where it goes when it does not fit", CornerRadius = 8 },
                    new ButtonBackedField { Text = "C: disabled", CornerRadius = 8, IsEnabled = false },
                    label,
                    new LabelBackedField { Text = "Label: rounded", CornerRadius = 8 },
                    _said,
                    time,
                    _times,
                },
            },
        };
    }

    private static View Create(string shape, int i) => shape switch
    {
        "C button" => new ButtonBackedField { Text = $"Value {i}" },
        "A label" => new LabelBackedField { Text = $"Value {i}" },
        "SmrEntry" => new SmrEntry { Text = $"Value {i}", BorderThickness = new Thickness(1) },
        "SmrPicker" => new SmrPicker { ItemsSource = new[] { $"Value {i}" }, SelectedIndex = 0, BorderThickness = new Thickness(1) },
        "Label" => new Label { Text = $"Value {i}" },
        _ => new Button { Text = $"Value {i}" },
    };

    private void Say(string what) => _said.Text = $"{what} ({++_presses})";

    private async Task TimeAsync()
    {
        var times = Shapes.ToDictionary(shape => shape, _ => new List<double>());
        var random = new Random(7);
        for (var round = 0; round <= Rounds; round++)
        {
            foreach (var shape in Shapes.OrderBy(_ => random.Next()).ToArray())
            {
                var took = await OpenAsync(shape);

                // The first of each warms the code up.
                if (round > 0)
                {
                    times[shape].Add(took);
                }
            }

            _times.Text = $"round {round} of {Rounds}";
        }

        _times.Text = "done\n" + string.Join('\n', Shapes.Select(shape =>
        {
            var sorted = times[shape].Order().ToArray();
            return string.Create(CultureInfo.InvariantCulture, $"{shape}: median {sorted[sorted.Length / 2]:F1} ms, quarter to three quarters {sorted[sorted.Length / 4]:F1}-{sorted[sorted.Length * 3 / 4]:F1}");
        }));
    }

    private async Task<double> OpenAsync(string shape)
    {
        var start = Stopwatch.GetTimestamp();
        var laidOut = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var last = 0L;
        var sized = 0;
        var stack = new VerticalStackLayout { Spacing = 8 };
        for (var i = 1; i <= Count; i++)
        {
            var view = Create(shape, i);
            view.SizeChanged += (_, _) =>
            {
                last = Stopwatch.GetTimestamp();
                if (++sized == Count)
                {
                    laidOut.TrySetResult();
                }
            };
            stack.Add(view);
        }

        await Navigation.PushAsync(new ContentPage { Content = new ScrollView { Content = stack } }, animated: false);
        await laidOut.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await Task.Delay(60);
        await Navigation.PopAsync(animated: false);
        await Task.Delay(40);
        return Stopwatch.GetElapsedTime(start, last).TotalMilliseconds;
    }
}
