namespace SumireCraft.Maui.Controls;

/// <summary>
/// Works out the padding of an input whose border lies over it, as Android's does: the room the
/// platform keeps, moved in by the border at its sides, and the application's own padding as the
/// application gave it.
/// </summary>
/// <remarks>
/// Nothing says who set a padding, so each side is compared with what it was left at: one that
/// differs is the application's from then on, and is never written over again. One the application
/// gave just as it was left cannot be told apart, and goes on following the border. Each side is told
/// apart by itself, as an application that makes room at one hands the others back as it read them.
/// </remarks>
internal sealed class InputPadding
{
    private Sides _platform;

    // What each side was left at last, and whether it has turned out to be the application's.
    private Sides _last;
    private (bool Left, bool Top, bool Right, bool Bottom) _given;

    /// <param name="platform">The padding the platform gives the input by itself.</param>
    public InputPadding(Sides platform)
    {
        _platform = platform;
        _last = platform;
    }

    /// <summary>
    /// The padding to give the input now.
    /// </summary>
    /// <param name="now">The padding the input has.</param>
    /// <param name="borderLeft">The border's thickness at the left, none while there is no border.</param>
    /// <param name="borderRight">The border's thickness at the right.</param>
    /// <returns>The padding each side is to have, which the caller sets on the input.</returns>
    public Sides Next(Sides now, int borderLeft, int borderRight)
    {
        _given = (
            _given.Left || now.Left != _last.Left,
            _given.Top || now.Top != _last.Top,
            _given.Right || now.Right != _last.Right,
            _given.Bottom || now.Bottom != _last.Bottom);

        _last = new Sides(
            _given.Left ? now.Left : _platform.Left + borderLeft,
            _given.Top ? now.Top : _platform.Top,
            _given.Right ? now.Right : _platform.Right + borderRight,
            _given.Bottom ? now.Bottom : _platform.Bottom);

        return _last;
    }

    /// <summary>
    /// Exchanges what is known of the left and the right, for an input laid out right to left whose
    /// padding is counted from the text's start from now on, or no longer is.
    /// </summary>
    public void Turn()
    {
        _platform = Turned(_platform);
        _last = Turned(_last);
        _given = (_given.Right, _given.Top, _given.Left, _given.Bottom);
    }

    private static Sides Turned(Sides sides) => new(sides.Right, sides.Top, sides.Left, sides.Bottom);
}
