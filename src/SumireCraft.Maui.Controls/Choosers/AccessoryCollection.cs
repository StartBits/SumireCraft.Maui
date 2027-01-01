using System.Collections.ObjectModel;

namespace SumireCraft.Maui.Controls;

// A field's accessories. Each becomes the field's logical child, which is how styles, resources and the
// binding context reach it, and keeps its number until it is taken out.
internal sealed class AccessoryCollection(SmrChooserField field) : Collection<SmrAccessory>
{
    private int _next;

    /// <inheritdoc/>
    protected override void InsertItem(int index, SmrAccessory item)
    {
        Take(item);
        base.InsertItem(index, item);
        field.AddLogicalChild(item);
        field.OnAccessoriesChanged(resized: true);
    }

    /// <inheritdoc/>
    protected override void SetItem(int index, SmrAccessory item)
    {
        Take(item);
        var old = this[index];
        base.SetItem(index, item);
        field.RemoveLogicalChild(old);
        field.AddLogicalChild(item);
        field.OnAccessoriesChanged(resized: true);
    }

    /// <inheritdoc/>
    protected override void RemoveItem(int index)
    {
        var old = this[index];
        base.RemoveItem(index);
        field.RemoveLogicalChild(old);
        field.OnAccessoriesChanged(resized: true);
    }

    /// <inheritdoc/>
    protected override void ClearItems()
    {
        var old = this.ToArray();
        base.ClearItems();
        foreach (var item in old)
        {
            field.RemoveLogicalChild(item);
        }

        field.OnAccessoriesChanged(resized: true);
    }

    // One accessory has one field to take its look from and to tell of a press.
    private void Take(SmrAccessory item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Parent is not null)
        {
            throw new InvalidOperationException("The accessory is in a field already. Each field needs an accessory of its own.");
        }

        item.Number = _next++;
    }
}
