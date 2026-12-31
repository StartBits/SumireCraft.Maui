namespace SumireCraft.Maui.Controls;

/// <summary>
/// The padding at each side of an input, in the platform's pixels.
/// </summary>
/// <param name="Left">The padding at the left, or at the text's start where it is counted from there.</param>
/// <param name="Top">The padding at the top.</param>
/// <param name="Right">The padding at the right, or at the text's end.</param>
/// <param name="Bottom">The padding at the bottom.</param>
internal readonly record struct Sides(int Left, int Top, int Right, int Bottom);
