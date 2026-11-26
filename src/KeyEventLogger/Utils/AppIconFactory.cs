using System.Drawing.Drawing2D;

namespace KeyEventLogger.Utils;

/// <summary>
/// Uygulama penceresi için çalışma zamanında vektörel klavye ikonu üretir.
/// </summary>
public static class AppIconFactory
{
    public static Icon CreateApplicationIcon()
    {
        using var bmp = new Bitmap(64, 64);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var bgBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using var bgPath = CreateRoundedRect(new Rectangle(2, 2, 60, 60), 12);
            g.FillPath(bgBrush, bgPath);

            using var borderPen = new Pen(Color.FromArgb(56, 189, 248), 2.5f);
            g.DrawPath(borderPen, bgPath);

            // Stylized keyboard keys
            using var keyBrush = new SolidBrush(Color.FromArgb(226, 232, 240));
            using var accentBrush = new SolidBrush(Color.FromArgb(16, 185, 129));

            int[] row1X = { 12, 24, 36, 48 };
            foreach (int x in row1X)
            {
                g.FillRectangle(keyBrush, x - 4, 18, 9, 9);
            }

            int[] row2X = { 15, 27, 39 };
            foreach (int x in row2X)
            {
                g.FillRectangle(keyBrush, x - 4, 30, 9, 9);
            }

            // Spacebar highlighted in emerald green
            g.FillRectangle(accentBrush, 16, 43, 32, 8);
        }

        IntPtr hIcon = bmp.GetHicon();
        return Icon.FromHandle(hIcon);
    }

    private static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
