namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: candidate A. A Label with a border and a tap gesture, and nothing
/// done about focus or screen readers, to see what comes by itself.
/// </summary>
public class LabelBackedField : Label
{
    /// <summary>
    /// Makes a label that answers a tap.
    /// </summary>
    public LabelBackedField()
    {
        Padding = new Thickness(8, 10);
        TextColor = Colors.Black;
        FontSize = 14;
        FontFamily = "OpenSansRegular";
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => Pressed?.Invoke(this, EventArgs.Empty);
        GestureRecognizers.Add(tap);
        HandlerChanged += (_, _) => NativeLook.OnLabel(this, BorderThickness, CornerRadius);
    }

    /// <summary>Raised when the label is tapped.</summary>
    public event EventHandler? Pressed;

    /// <summary>Gets or sets the border's thickness.</summary>
    public Thickness BorderThickness { get; set; } = new(1);

    /// <summary>Gets or sets the corners' radius.</summary>
    public double CornerRadius { get; set; }
}
