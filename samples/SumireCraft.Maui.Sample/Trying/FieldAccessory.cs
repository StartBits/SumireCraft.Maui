namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: a picture inside a <see cref="ButtonBackedField"/>, before or after its text.
/// </summary>
/// <param name="source">
/// The picture. A <see cref="FontImageSource"/> covers both a glyph of an icon font and a plain
/// character such as a triangle.
/// </param>
/// <param name="description">What a screen reader calls it; nothing for one that is only looked at.</param>
/// <param name="pressed">
/// What pressing it does; nothing for one that is only looked at, where a press is the field's own.
/// </param>
public sealed class FieldAccessory(ImageSource source, string? description = null, Action? pressed = null)
{
    /// <summary>The least width of one that can be pressed, unless <see cref="Width"/> says otherwise.</summary>
    public const double PressableWidth = 44;

    /// <summary>Gets the picture.</summary>
    public ImageSource Source { get; } = source;

    /// <summary>Gets what a screen reader calls it.</summary>
    public string? Description { get; } = description;

    /// <summary>Gets what pressing it does.</summary>
    public Action? Pressed { get; } = pressed;

    /// <summary>
    /// Gets or sets the width, <see cref="Padding"/> included. Left out, it is the picture's own and the
    /// padding, and no less than <see cref="PressableWidth"/> where it can be pressed.
    /// </summary>
    public double Width { get; set; } = double.NaN;

    /// <summary>Gets or sets the room outside it, where a press is the field's own.</summary>
    public Thickness Margin { get; set; }

    /// <summary>Gets or sets the room round the picture, where a press is still on it.</summary>
    public Thickness Padding { get; set; } = new(8, 0);

    /// <summary>Gets or sets when it shows.</summary>
    public FieldAccessoryVisibility Visibility { get; set; }

    /// <summary>Gets or sets how wide the platform found the picture to be.</summary>
    internal double PictureWidth { get; set; }

    /// <summary>Gets the width it takes without its margin.</summary>
    internal double WidthTaken => !double.IsNaN(Width) ? Width : Math.Max(Pressed is null ? 0 : PressableWidth, PictureWidth + Padding.HorizontalThickness);
}
