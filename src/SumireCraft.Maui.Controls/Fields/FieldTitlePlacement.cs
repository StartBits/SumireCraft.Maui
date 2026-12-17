namespace SumireCraft.Maui.Controls;

/// <summary>
/// Where a <see cref="SmrFieldLayout"/> puts its title: above its content, or beside it.
/// </summary>
/// <remarks>
/// Start rather than left, so that a layout mirrored for a right-to-left language puts the title
/// where the reader begins.
/// </remarks>
public enum FieldTitlePlacement
{
    /// <summary>
    /// Above the content, with the error below it. The default.
    /// </summary>
    Top,

    /// <summary>
    /// Beside the content, at its start edge: the left in a left-to-right layout, the right in a
    /// right-to-left one. The error goes below the content, under it alone.
    /// </summary>
    Start,
}
