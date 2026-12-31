using OpenQA.Selenium.Appium;

namespace SumireCraft.Maui.UITests;

/// <summary>
/// How much of a colour a picture of an element holds, for the tests that ask what was drawn in it.
/// </summary>
internal static class Ink
{
    /// <summary>
    /// How much of the colour given a pixel on a white page holds, from nothing to all of it.
    /// </summary>
    /// <remarks>
    /// What the pixel takes away from white points the same way as what the colour does, and its
    /// length is the share; black text and a grey placeholder point elsewhere, and count nothing.
    /// Next to nothing counts nothing too, where which way it points means little.
    /// </remarks>
    public static Func<(byte, byte, byte), double> Share(int red, int green, int blue)
    {
        double[] colour = [255 - red, 255 - green, 255 - blue];
        var colourLength = Math.Sqrt((colour[0] * colour[0]) + (colour[1] * colour[1]) + (colour[2] * colour[2]));

        return c =>
        {
            double[] pixel = [255 - c.Item1, 255 - c.Item2, 255 - c.Item3];
            var pixelLength = Math.Sqrt((pixel[0] * pixel[0]) + (pixel[1] * pixel[1]) + (pixel[2] * pixel[2]));
            if (pixelLength < colourLength / 20)
            {
                return 0;
            }

            var dot = (colour[0] * pixel[0]) + (colour[1] * pixel[1]) + (colour[2] * pixel[2]);
            return dot / (colourLength * pixelLength) >= 0.98 ? pixelLength / colourLength : 0;
        };
    }

    /// <summary>
    /// How much of a line of the colour given the lowest band of it in the bottom third of the
    /// element holds, down a column through its middle, in rows of the colour itself.
    /// </summary>
    /// <remarks>
    /// On a screen of one pixel to the point, as a GitHub-hosted Mac's is, Mac Catalyst draws a line
    /// one point thick across 0.77 of a pixel, often over two rows, each too pale to count as the
    /// line by itself: orange there reads as (255, 209, 186) and (255, 223, 208), 0.5 of a line
    /// between them. The sum still says that a line is there, and a line twice as thick holds more:
    /// 1.56 there against 0.63. It does not say how thick a line is in points, since what a screen
    /// shows of a blend is not in proportion to it.
    /// </remarks>
    public static double OfLine(AppiumElement element, int red, int green, int blue)
    {
        var picture = Png.Read(element.GetScreenshot().AsByteArray);
        var share = Share(red, green, blue);
        var x = picture.Width / 2;
        var y = picture.Height - 1;
        var top = picture.Height * 2 / 3;

        while (y > top && share(picture.ColourAt(x, y)) == 0)
        {
            y--;
        }

        var ink = 0.0;
        while (y >= 0 && share(picture.ColourAt(x, y)) is var held and > 0)
        {
            ink += held;
            y--;
        }

        return ink;
    }

    /// <summary>
    /// How much of the colour given the upper two thirds of the element hold, in pixels of the colour
    /// itself: the text of a one-line input, without a line under it.
    /// </summary>
    public static double OfText(AppiumElement element, int red, int green, int blue)
    {
        var picture = Png.Read(element.GetScreenshot().AsByteArray);
        var share = Share(red, green, blue);

        var ink = 0.0;
        for (var y = 0; y < picture.Height * 2 / 3; y++)
        {
            for (var x = 0; x < picture.Width; x++)
            {
                ink += share(picture.ColourAt(x, y));
            }
        }

        return ink;
    }

    /// <summary>
    /// How many pixels in from the left, or from the right, the text starts, across the middle of an
    /// input: past the edge of the platform's box or the border, if there is one, and the light room
    /// inside it.
    /// </summary>
    /// <remarks>
    /// Mac Catalyst draws its grey box a pixel inside the element's frame (macOS 27.2), so light
    /// pixels in front of an edge that begins within EdgeSlack are taken as part of it; an input with
    /// no edge there keeps its text's start from the frame's own.
    /// </remarks>
    public static int TextStart(Png picture, bool fromTheRight = false)
    {
        const int EdgeSlack = 4;

        bool IsLight(int x, int y)
        {
            var (red, green, blue) = picture.ColourAt(fromTheRight ? picture.Width - 1 - x : x, y);
            return red > 230 && green > 230 && blue > 230;
        }

        var start = int.MaxValue;
        for (var y = picture.Height / 3; y < picture.Height * 2 / 3; y++)
        {
            var x = 0;
            while (x < EdgeSlack && x < picture.Width && IsLight(x, y))
            {
                x++;
            }

            if (x == EdgeSlack || x == picture.Width)
            {
                x = 0;
            }

            while (x < picture.Width && !IsLight(x, y))
            {
                x++;
            }

            while (x < picture.Width && IsLight(x, y))
            {
                x++;
            }

            start = Math.Min(start, x);
        }

        return start;
    }
}
