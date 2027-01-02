namespace SumireCraft.Maui.Controls;

// Where a field's accessories lie, for the platforms that place them where they are told: in a row at
// the field's end, the last of them outermost, and one at its start, each as high as the room inside the
// border.
internal static class AccessoryRow
{
    // How much of the field's width they take, their margins included.
    public static double RoomOf(IReadOnlyList<AccessoryBox> boxes)
    {
        var room = 0.0;
        foreach (var box in boxes)
        {
            room += box.Width + box.Margin.HorizontalThickness;
        }

        return room;
    }

    // Where each is pressed, and where the middle of its picture goes, as they lie on the screen, given
    // the room inside the border as it lies there too.
    public static IReadOnlyList<(Rect Bounds, Point Middle)> Place(IReadOnlyList<AccessoryBox> boxes, Rect inside, bool rightToLeft)
    {
        var places = new (Rect Bounds, Point Middle)[boxes.Count];
        var fromEnd = 0.0;
        for (var i = boxes.Count - 1; i >= 0; i--)
        {
            var (width, margin, _) = boxes[i];
            fromEnd += margin.Right;
            places[i] = Place(boxes[i], rightToLeft ? inside.Left + fromEnd : inside.Right - fromEnd - width, inside, rightToLeft);
            fromEnd += width + margin.Left;
        }

        return places;
    }

    // Where the one before the text lies, at the field's start.
    public static (Rect Bounds, Point Middle) PlaceLeading(AccessoryBox box, Rect inside, bool rightToLeft) =>
        Place(box, rightToLeft ? inside.Right - box.Margin.Left - box.Width : inside.Left + box.Margin.Left, inside, rightToLeft);

    private static (Rect Bounds, Point Middle) Place(AccessoryBox box, double left, Rect inside, bool rightToLeft)
    {
        var (width, margin, padding) = box;
        var bounds = new Rect(left, inside.Top + margin.Top, width, Math.Max(0, inside.Height - margin.VerticalThickness));
        var across = (padding.Left - padding.Right) / 2;
        var down = (padding.Top - padding.Bottom) / 2;

        return (bounds, new Point(bounds.Center.X + (rightToLeft ? -across : across), bounds.Center.Y + down));
    }
}
