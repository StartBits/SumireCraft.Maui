namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: a picture inside a <see cref="ButtonBackedField"/>, at its end.
/// </summary>
/// <param name="source">
/// The picture. A <see cref="FontImageSource"/> covers both a glyph of an icon font and a plain
/// character such as a triangle.
/// </param>
/// <param name="description">What a screen reader calls it; nothing for one that is only looked at.</param>
/// <param name="pressed">
/// What pressing it does; nothing for one that is only looked at, where a press is the field's own.
/// </param>
public sealed class FieldIcon(ImageSource source, string? description = null, Action? pressed = null)
{
    /// <summary>The room each picture takes, in device-independent units.</summary>
    public const double Room = 40;

    /// <summary>Gets the picture.</summary>
    public ImageSource Source { get; } = source;

    /// <summary>Gets what a screen reader calls it.</summary>
    public string? Description { get; } = description;

    /// <summary>Gets what pressing it does.</summary>
    public Action? Pressed { get; } = pressed;
}
