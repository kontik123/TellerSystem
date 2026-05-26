using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace TellerDisplay;

/// <summary>
/// Panel with rounded corners painted via GDI+ for a WinUI-style card look.
/// </summary>
public class RoundedPanel : Panel
{
    private int _cornerRadius = 18;
    private Color _borderColor = Color.FromArgb(229, 231, 235);
    private int _borderWidth = 1;

    [DefaultValue(18)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set { _cornerRadius = value; Invalidate(); }
    }

    [DefaultValue(typeof(Color), "229, 231, 235")]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [DefaultValue(1)]
    public int BorderWidth
    {
        get => _borderWidth;
        set { _borderWidth = value; Invalidate(); }
    }

    public RoundedPanel()
    {
        SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw,
            true
        );

        BackColor = Color.White;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Repaint the parent background under the corners so they look round.
        if (Parent != null)
        {
            using var parentBrush = new SolidBrush(Parent.BackColor);
            g.FillRectangle(parentBrush, ClientRectangle);
        }

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = BuildRoundedPath(rect, _cornerRadius);

        using (var fill = new SolidBrush(BackColor))
        {
            g.FillPath(fill, path);
        }

        if (_borderWidth > 0)
        {
            using var pen = new Pen(_borderColor, _borderWidth);
            g.DrawPath(pen, path);
        }

        base.OnPaint(e);
    }

    private static GraphicsPath BuildRoundedPath(Rectangle rect, int radius)
    {
        int d = Math.Max(2, radius * 2);
        var path = new GraphicsPath();

        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);

        path.CloseFigure();

        return path;
    }
}
