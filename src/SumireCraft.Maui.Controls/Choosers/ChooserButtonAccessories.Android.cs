using Android.OS;
using AndroidX.Core.View.Accessibility;
using AndroidX.CustomView.Widget;

namespace SumireCraft.Maui.Controls;

/// <summary>
/// Shows each accessory of a <see cref="ChooserButton"/> that can be pressed to a screen reader and the
/// keyboard as a button of its own, although there is no view there.
/// </summary>
internal sealed class ChooserButtonAccessories(ChooserButton button) : ExploreByTouchHelper(button)
{
    /// <summary>
    /// Gets the number of the accessory the keyboard is on, or nothing while it is on the field itself.
    /// </summary>
    public int? Focused => Find(KeyboardFocusedVirtualViewId)?.Number;

    /// <summary>
    /// Takes the keyboard off an accessory that has gone, as a clear mark does once pressed: it would
    /// have it again as it came back.
    /// </summary>
    public void LetGoOfWhatIsGone()
    {
        if (KeyboardFocusedVirtualViewId >= 0 && Focused is null)
        {
            ClearKeyboardFocusForVirtualView(KeyboardFocusedVirtualViewId);
        }
    }

    /// <summary>
    /// Presses the accessory the keyboard is on.
    /// </summary>
    public void PressFocused()
    {
        if (Find(KeyboardFocusedVirtualViewId) is { } accessory)
        {
            button.Press(accessory);
        }
    }

    /// <inheritdoc/>
    protected override void OnVirtualViewKeyboardFocusChanged(int virtualViewId, bool hasFocus)
    {
        base.OnVirtualViewKeyboardFocusChanged(virtualViewId, hasFocus);
        button.Invalidate();
    }

    /// <inheritdoc/>
    protected override int GetVirtualViewAt(float x, float y) => button.PressableAt(x, y)?.Number ?? HostId;

    /// <inheritdoc/>
    protected override void GetVisibleVirtualViews(IList<Java.Lang.Integer>? virtualViewIds)
    {
        foreach (var accessory in button.Pressable)
        {
            virtualViewIds?.Add(Java.Lang.Integer.ValueOf(accessory.Number));
        }
    }

    /// <inheritdoc/>
    protected override void OnPopulateNodeForVirtualView(int virtualViewId, AccessibilityNodeInfoCompat? node)
    {
        if (node is null)
        {
            return;
        }

        // One that has gone since is asked about all the same, and the helper throws unless it is given
        // a name and a size.
        var accessory = Find(virtualViewId);
        node.ContentDescription = accessory?.Description ?? string.Empty;
        node.ClassName = "android.widget.Button";
        node.Enabled = accessory?.CanRun == true;
        node.Clickable = true;
        node.Focusable = true;
        node.AddAction(AccessibilityNodeInfoCompat.AccessibilityActionCompat.ActionClick);

        using var bounds = button.BoundsOf(virtualViewId);
        SetBoundsInScreenFromBoundsInParent(node, bounds);

        // As .NET MAUI gives a view's, for a test to find it by.
        if (!string.IsNullOrWhiteSpace(accessory?.AutomationId))
        {
            node.ViewIdResourceName = $"{button.Context!.PackageName}:id/{accessory.AutomationId}";
        }
    }

    /// <inheritdoc/>
    protected override bool OnPerformActionForVirtualView(int virtualViewId, int action, Bundle? arguments)
    {
        if (action != AccessibilityNodeInfoCompat.ActionClick || Find(virtualViewId) is not { CanRun: true } accessory)
        {
            return false;
        }

        button.Press(accessory);

        return true;
    }

    private AccessoryLook? Find(int number) => button.Pressable.FirstOrDefault(accessory => accessory.Number == number);
}
