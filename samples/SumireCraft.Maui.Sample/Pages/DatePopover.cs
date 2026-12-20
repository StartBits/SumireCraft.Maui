#if IOS || MACCATALYST
using CoreGraphics;
using Foundation;
using UIKit;

namespace SumireCraft.Maui.Sample.Pages;

/// <summary>
/// A trial, on a try/ branch only: a UIDatePicker in a popover of the library's own, pointing at a
/// display drawn with .NET MAUI's views. Mac Catalyst's own date and time pickers cannot be opened
/// from outside (IsOpen does nothing there), so this is what a display would open instead. The
/// value comes back once, when the popover closes, whether the person closed it or the page did.
/// </summary>
internal sealed class DatePopover
{
    private readonly UIDatePicker picker;
    private readonly UIViewController controller;
    private readonly PopoverDelegate popoverDelegate;
    private readonly TaskCompletionSource<DateTime?> result = new();
    private readonly DateTime initial;

    private DatePopover(UIDatePickerMode mode, UIDatePickerStyle style, DateTime initial)
    {
        this.initial = DateTime.SpecifyKind(initial, DateTimeKind.Local);

        picker = new UIDatePicker
        {
            Mode = mode,
            PreferredDatePickerStyle = style,
            Date = (NSDate)this.initial,
            TranslatesAutoresizingMaskIntoConstraints = false,
        };

        controller = new UIViewController();
        var root = controller.View!;
        root.AddSubview(picker);
        NSLayoutConstraint.ActivateConstraints(
        [
            picker.TopAnchor.ConstraintEqualTo(root.TopAnchor, 8),
            picker.BottomAnchor.ConstraintEqualTo(root.BottomAnchor, -8),
            picker.LeadingAnchor.ConstraintEqualTo(root.LeadingAnchor, 8),
            picker.TrailingAnchor.ConstraintEqualTo(root.TrailingAnchor, -8),
        ]);

        var fitted = picker.SystemLayoutSizeFittingSize(UIView.UILayoutFittingCompressedSize);
        controller.PreferredContentSize = new CGSize(fitted.Width + 16, fitted.Height + 16);
        controller.ModalPresentationStyle = UIModalPresentationStyle.Popover;

        popoverDelegate = new PopoverDelegate(Finish);
    }

    /// <summary>What the picker looked like when it opened, for the page to report.</summary>
    public string Description =>
        $"mode={picker.Mode}, asked={picker.PreferredDatePickerStyle}, actual={picker.DatePickerStyle}, " +
        $"size={controller.PreferredContentSize.Width:0}x{controller.PreferredContentSize.Height:0}, " +
        $"idiom={UIDevice.CurrentDevice.UserInterfaceIdiom}";

    /// <summary>The value chosen, or null when it was left as it was; set once the popover has closed.</summary>
    public Task<DateTime?> Result => result.Task;

    /// <summary>Opens a popover pointing at <paramref name="anchor"/>.</summary>
    public static DatePopover Open(View anchor, UIDatePickerMode mode, UIDatePickerStyle style, DateTime initial)
    {
        var anchorView = anchor.Handler?.PlatformView as UIView
            ?? throw new InvalidOperationException("The display has no platform view yet.");
        var presenter = Microsoft.Maui.ApplicationModel.Platform.GetCurrentUIViewController()
            ?? throw new InvalidOperationException("There is no view controller to present from.");

        var popover = new DatePopover(mode, style, initial);
        var presentation = popover.controller.PopoverPresentationController!;
        presentation.SourceView = anchorView;
        presentation.SourceRect = anchorView.Bounds;
        presentation.PermittedArrowDirections = UIPopoverArrowDirection.Up | UIPopoverArrowDirection.Down;
        presentation.Delegate = popover.popoverDelegate;

        presenter.PresentViewController(popover.controller, true, null);
        return popover;
    }

    /// <summary>Closes the popover from code, as the page does after a while.</summary>
    public void Close()
    {
        if (result.Task.IsCompleted)
        {
            return;
        }

        // A popover dismissed from code tells its delegate nothing, so the result is set here.
        controller.DismissViewController(true, Finish);
    }

    private void Finish()
    {
        var chosen = ((DateTime)picker.Date).ToLocalTime();
        result.TrySetResult(chosen == initial ? null : chosen);
    }

    private sealed class PopoverDelegate(Action dismissed) : UIPopoverPresentationControllerDelegate
    {
        // A popover even on an iPhone, which would otherwise turn it into a sheet.
        public override UIModalPresentationStyle GetAdaptivePresentationStyle(UIPresentationController forPresentationController) =>
            UIModalPresentationStyle.None;

        public override UIModalPresentationStyle GetAdaptivePresentationStyle(
            UIPresentationController controller, UITraitCollection traitCollection) =>
            UIModalPresentationStyle.None;

        // Told only when the person closed it, by a tap outside.
        public override void DidDismiss(UIPresentationController presentationController) => dismissed();
    }
}
#endif
