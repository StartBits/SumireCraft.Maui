namespace SumireCraft.Maui.Controls;

// What the library's five inputs and SmrChooserField say about their border, read alike whichever it is.
internal interface IBorderedInput
{
    Thickness? BorderThickness { get; }

    CornerRadius? CornerRadius { get; }

    Color? BorderColor { get; }
}
