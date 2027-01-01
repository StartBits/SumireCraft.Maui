namespace SumireCraft.Maui.Controls;

// Where a field's accessories lie, for the platforms that place them where they are told: in a row at
// the field's end, the last of them outermost, each as high as the room inside the border.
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
            var (width, margin, padding) = boxes[i];
            fromEnd += margin.Right;
            var left = rightToLeft ? inside.Left + fromEnd : inside.Right - fromEnd - width;
            var bounds = new Rect(left, inside.Top + margin.Top, width, Math.Max(0, inside.Height - margin.VerticalThickness));
            fromEnd += width + margin.Left;

            var across = (padding.Left - padding.Right) / 2;
            var down = (padding.Top - padding.Bottom) / 2;
            places[i] = (bounds, new Point(bounds.Center.X + (rightToLeft ? -across : across), bounds.Center.Y + down));
        }

        return places;
    }
}
