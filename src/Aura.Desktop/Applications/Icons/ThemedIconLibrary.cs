using System;
using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Media;

namespace Aura.Desktop.Applications.Icons;

public static class ThemedIconLibrary
{
    private static readonly ConcurrentDictionary<string, ImageSource>
        Cache = new(StringComparer.OrdinalIgnoreCase);

    public static ImageSource GetIcon(string key)
    {
        return Cache.GetOrAdd(key, CreateIcon);
    }

    private static ImageSource CreateIcon(string key)
    {
        var group = new DrawingGroup();

        using (var dc = group.Open())
        {
            switch (key)
            {
                case "finder":
                    Background(dc, "#85C9FF", "#1874DB");
                    Fill(dc, "#CDEBFF",
                        "M 64,8 L 100,8 Q 120,8 120,28 " +
                        "L 120,100 Q 120,120 100,120 L 64,120 Z");
                    Line(dc, "#183D64", 4,
                        "M 65,29 L 55,70 L 69,70 L 65,97");
                    Line(dc, "#183D64", 4,
                        "M 33,80 Q 64,107 95,80");
                    Line(dc, "#183D64", 5,
                        "M 37,43 L 37,54 M 91,43 L 91,54");
                    break;

                case "terminal":
                    Background(dc, "#424750", "#171A20");
                    dc.DrawRoundedRectangle(
                        Brush("#111318"), null,
                        new Rect(18, 23, 92, 82), 9, 9);
                    Line(dc, "#FFFFFF", 6,
                        "M 34,43 L 54,62 L 34,81");
                    Line(dc, "#FFFFFF", 5,
                        "M 65,82 L 91,82");
                    break;

                case "calculator":
                    Background(dc, "#575C65", "#22252B");
                    dc.DrawRoundedRectangle(
                        Brush("#171A1F"), null,
                        new Rect(23, 17, 82, 29), 5, 5);

                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < 4; col++)
                        {
                            dc.DrawRoundedRectangle(
                                Brush(col == 3
                                    ? "#FF9F28"
                                    : "#8B9099"),
                                null,
                                new Rect(
                                    23 + col * 21,
                                    53 + row * 19,
                                    16, 15),
                                4, 4);
                        }
                    }
                    break;

                case "settings":
                    Background(dc, "#C4C9D0", "#747C88");

                    for (int i = 0; i < 12; i++)
                    {
                        dc.PushTransform(
                            new RotateTransform(i * 30, 64, 64));

                        dc.DrawRoundedRectangle(
                            Brush("#F0F2F5"), null,
                            new Rect(57, 18, 14, 24), 3, 3);

                        dc.Pop();
                    }

                    dc.DrawEllipse(
                        Brush("#E1E4E9"), null,
                        new Point(64, 64), 34, 34);

                    dc.DrawEllipse(
                        Brush("#606975"), null,
                        new Point(64, 64), 17, 17);
                    break;

                case "activity-monitor":
                    Background(dc, "#343D40", "#101719");

                    for (int i = 24; i <= 104; i += 16)
                    {
                        Line(dc, "#244B36", 1,
                            $"M {i},24 L {i},104");

                        Line(dc, "#244B36", 1,
                            $"M 24,{i} L 104,{i}");
                    }

                    Line(dc, "#56EF87", 4,
                        "M 19,70 L 35,70 L 45,47 L 56,90 " +
                        "L 69,30 L 80,75 L 94,56 L 109,56");
                    break;

                case "textedit":
                    Background(dc, "#FFFFFF", "#C8D9EC");
                    dc.DrawRoundedRectangle(
                        Brush("#FFFFFF"), null,
                        new Rect(27, 18, 74, 92), 6, 6);

                    for (int i = 0; i < 6; i++)
                    {
                        Line(dc, "#A6B5C7", 2,
                            $"M 38,{35 + i * 11} " +
                            $"L 90,{35 + i * 11}");
                    }

                    Line(dc, "#287BE0", 8,
                        "M 63,94 L 104,35");
                    break;

                case "photos":
                    Background(dc, "#FFFFFF", "#E3E6ED");

                    string[] colors =
                    {
                        "#FF453A", "#FF9F0A", "#FFD60A",
                        "#32D74B", "#64D2FF", "#0A84FF",
                        "#BF5AF2", "#FF375F"
                    };

                    for (int i = 0; i < colors.Length; i++)
                    {
                        dc.PushTransform(
                            new RotateTransform(i * 45, 64, 64));

                        dc.DrawEllipse(
                            Brush(colors[i]), null,
                            new Point(64, 39), 13, 25);

                        dc.Pop();
                    }
                    break;

                case "mail":
                    Background(dc, "#75C9FF", "#1675E4");

                    dc.DrawRoundedRectangle(
                        Brush("#FFFFFF"), null,
                        new Rect(20, 34, 88, 60), 8, 8);

                    Line(dc, "#559BE5", 4,
                        "M 22,38 L 64,69 L 106,38");

                    Line(dc, "#559BE5", 3,
                        "M 22,91 L 50,65 M 106,91 L 78,65");
                    break;

                case "calendar":
                    Background(dc, "#FFFFFF", "#E2E5EA");

                    dc.DrawRoundedRectangle(
                        Brush("#F04444"), null,
                        new Rect(15, 15, 98, 31), 8, 8);

                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < 4; col++)
                        {
                            dc.DrawRoundedRectangle(
                                Brush(row == 1 && col == 2
                                    ? "#F04444"
                                    : "#A5ADB8"),
                                null,
                                new Rect(
                                    28 + col * 20,
                                    56 + row * 17,
                                    12, 12),
                                3, 3);
                        }
                    }
                    break;

                case "camera":
                    Background(dc, "#A7AFBA", "#525B68");

                    dc.DrawRoundedRectangle(
                        Brush("#292E36"), null,
                        new Rect(17, 34, 94, 64), 10, 10);

                    dc.DrawEllipse(
                        Brush("#15181E"), null,
                        new Point(64, 65), 27, 27);

                    dc.DrawEllipse(
                        Brush("#476C98"), null,
                        new Point(64, 65), 18, 18);

                    dc.DrawEllipse(
                        Brush("#87C5F5"), null,
                        new Point(58, 59), 7, 7);
                    break;

                case "app-store":
                    Background(dc, "#69C8FF", "#1478E8");
                    Line(dc, "#FFFFFF", 9,
                        "M 39,91 L 79,30 M 49,30 L 89,91 " +
                        "M 28,72 L 100,72");
                    break;

                case "clock":
                    Background(dc, "#454A53", "#15181D");

                    dc.DrawEllipse(
                        Brush("#FFFFFF"), null,
                        new Point(64, 64), 44, 44);

                    Line(dc, "#252830", 5,
                        "M 64,32 L 64,64 L 86,77");

                    dc.DrawEllipse(
                        Brush("#F04444"), null,
                        new Point(64, 64), 4, 4);
                    break;

                case "paint":
                    Background(dc, "#FFFFFF", "#D6DDE8");

                    dc.DrawEllipse(
                        Brush("#E5C49B"), null,
                        new Point(64, 64), 40, 34);

                    string[] paintColors =
                    {
                        "#FF453A", "#FFD60A",
                        "#32D74B", "#0A84FF"
                    };

                    for (int i = 0; i < 4; i++)
                    {
                        dc.DrawEllipse(
                            Brush(paintColors[i]), null,
                            new Point(35 + i * 19, 51),
                            8, 8);
                    }

                    Line(dc, "#72543D", 7,
                        "M 62,93 L 102,28");
                    break;

                case "screenshot":
                    Background(dc, "#78C7EF", "#327BAE");
                    Line(dc, "#FFFFFF", 5,
                        "M 24,49 L 24,24 L 49,24 " +
                        "M 79,24 L 104,24 L 104,49 " +
                        "M 104,79 L 104,104 L 79,104 " +
                        "M 49,104 L 24,104 L 24,79");
                    break;

                case "characters":
                    Background(dc, "#C3B4F5", "#6D52B8");
                    Line(dc, "#FFFFFF", 7,
                        "M 32,94 L 58,30 L 84,94 " +
                        "M 43,70 L 73,70");
                    break;

                default:
                    Background(dc, "#A5B2C5", "#55677F");

                    dc.DrawRoundedRectangle(
                        Brush("#FFFFFF"), null,
                        new Rect(33, 33, 62, 62), 13, 13);
                    break;
            }
        }

        group.Freeze();

        var image = new DrawingImage(group);
        image.Freeze();

        return image;
    }

    private static void Background(
        DrawingContext dc,
        string top,
        string bottom)
    {
        var gradient = new LinearGradientBrush(
            ColorFrom(top),
            ColorFrom(bottom),
            new Point(0, 0),
            new Point(0, 1));

        dc.DrawRoundedRectangle(
            gradient, null,
            new Rect(8, 8, 112, 112), 26, 26);
    }

    private static void Fill(
        DrawingContext dc,
        string color,
        string geometry)
    {
        dc.DrawGeometry(
            Brush(color), null,
            Geometry.Parse(geometry));
    }

    private static void Line(
        DrawingContext dc,
        string color,
        double thickness,
        string geometry)
    {
        var pen = new Pen(Brush(color), thickness)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };

        dc.DrawGeometry(
            null, pen,
            Geometry.Parse(geometry));
    }

    private static SolidColorBrush Brush(string color)
    {
        return new SolidColorBrush(ColorFrom(color));
    }

    private static Color ColorFrom(string color)
    {
        return (Color)ColorConverter.ConvertFromString(color);
    }
}
