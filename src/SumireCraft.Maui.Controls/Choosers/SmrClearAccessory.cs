namespace SumireCraft.Maui.Controls;

/// <summary>
/// A mark at the end of a <see cref="SmrChooserField"/> that clears it, shown while there is something
/// to clear.
/// </summary>
/// <remarks>
/// <para>
/// A field shows a text and does not know what it stands for, so clearing it is the application's: a
/// press runs <see cref="SmrAccessory.Command"/>, or with none calls
/// <see cref="SmrChooserField.OnClearClicked"/>, which a derived field overrides to empty its value. Of
/// itself it changes nothing, the text included.
/// </para>
/// <para>
/// It is a multiplication sign, half as large again as the field's text, read by a screen reader as
/// "Clear", and shows <see cref="AccessoryVisibility.WhileFilled"/>. Each of these is a default, which a
/// style replaces as it does any other: an application in another language gives its own
/// <c>SemanticProperties.Description</c>.
/// </para>
/// </remarks>
/// <example>
/// <code lang="xml"><![CDATA[
/// <smr:SmrChooserField Text="{Binding City}" Placeholder="Choose a city">
///     <smr:SmrClearAccessory Command="{Binding ClearCityCommand}" />
/// </smr:SmrChooserField>
/// ]]></code>
/// </example>
public class SmrClearAccessory : SmrAccessory
{
    /// <inheritdoc/>
    internal override string? OwnGlyph => "\u00D7";

    /// <inheritdoc/>
    internal override AccessoryVisibility OwnVisibility => AccessoryVisibility.WhileFilled;

    /// <inheritdoc/>
    internal override string? OwnDescription => "Clear";

    // The sign is drawn smaller than a letter of the same size.
    /// <inheritdoc/>
    internal override double OwnScale => 1.5;

    /// <inheritdoc/>
    internal override bool IsPressable => true;

    /// <inheritdoc/>
    internal override void SendClicked()
    {
        if (Command is null)
        {
            (Parent as SmrChooserField)?.SendClearClicked();
        }
        else
        {
            base.SendClicked();
        }
    }
}
