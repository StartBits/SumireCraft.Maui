namespace SumireCraft.Maui.Sample.Trying;

/// <summary>
/// Trying only, on try/press-field: when a <see cref="FieldAccessory"/> shows, named the way .NET MAUI's
/// own <see cref="ClearButtonVisibility"/> is.
/// </summary>
public enum FieldAccessoryVisibility
{
    /// <summary>Whether there is text or not.</summary>
    Always,

    /// <summary>While there is no text, as the triangle of a picker with nothing chosen.</summary>
    WhileEmpty,

    /// <summary>While there is text, as the clear mark.</summary>
    WhileFilled,
}
