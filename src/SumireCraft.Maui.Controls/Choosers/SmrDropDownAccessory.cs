namespace SumireCraft.Maui.Controls;

/// <summary>
/// A triangle at the end of a <see cref="SmrChooserField"/>, which says that pressing the field opens
/// something to choose from.
/// </summary>
/// <remarks>
/// <para>
/// It is part of the field to press and nothing of its own to a screen reader, which is told already
/// that the field is a button. It is three quarters of the size of the field's text, and 44 wide, as a
/// <see cref="SmrClearAccessory"/> is beside text that is not large. Each of these is a default, which a
/// style replaces as it does any other.
/// </para>
/// <para>
/// It shows always, a clear mark written before it standing next to it. With a
/// <see cref="SmrAccessory.Visibility"/> of <see cref="AccessoryVisibility.WhileEmpty"/> it gives the
/// mark its place instead once there is something to clear.
/// </para>
/// </remarks>
/// <example>
/// <code lang="xml"><![CDATA[
/// <smr:SmrChooserField Text="{Binding City}" Placeholder="Choose a city">
///     <smr:SmrClearAccessory Command="{Binding ClearCityCommand}" />
///     <smr:SmrDropDownAccessory Visibility="WhileEmpty" />
/// </smr:SmrChooserField>
/// ]]></code>
/// </example>
public class SmrDropDownAccessory : SmrAccessory
{
    /// <inheritdoc/>
    internal override string? OwnGlyph => "\u25BC";

    // The sign is drawn larger than a letter of the same size.
    /// <inheritdoc/>
    internal override double OwnScale => 0.75;

    /// <inheritdoc/>
    internal override double OwnWidth => AccessoryLook.PressableWidth;
}
