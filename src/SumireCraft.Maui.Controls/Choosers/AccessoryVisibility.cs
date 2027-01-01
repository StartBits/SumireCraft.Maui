namespace SumireCraft.Maui.Controls;

/// <summary>
/// When a <see cref="SmrAccessory"/> shows, by whether its field has a
/// <see cref="SmrChooserField.Text"/>.
/// </summary>
public enum AccessoryVisibility
{
    /// <summary>
    /// Whether there is text or not.
    /// </summary>
    Always,

    /// <summary>
    /// While there is no text, whether the field shows a placeholder or not.
    /// </summary>
    WhileEmpty,

    /// <summary>
    /// While there is text.
    /// </summary>
    WhileFilled,

    /// <summary>
    /// Never: for one field among many that are given the accessory by a type or a style they share.
    /// </summary>
    Never,
}
