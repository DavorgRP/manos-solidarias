using System.Drawing;
using System.Drawing.Drawing2D;
namespace ManosSolidarias
{
    public static class IdentidadVisual
    {
        public static void Corazon(Graphics g, Rectangle zona, Color color)
        {
            GraphicsState estado = g.Save();
            g.TranslateTransform(zona.X, zona.Y);
            g.ScaleTransform(zona.Width / 100f, zona.Height / 100f);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath forma = new GraphicsPath())
            using (SolidBrush brocha = new SolidBrush(color))
            {
                forma.StartFigure();
                forma.AddBezier(50, 89, 35, 76, 5, 53, 5, 30);
                forma.AddBezier(5, 30, 5, 4, 37, 0, 50, 23);
                forma.AddBezier(50, 23, 63, 0, 95, 4, 95, 30);
                forma.AddBezier(95, 30, 95, 53, 65, 76, 50, 89);
                forma.CloseFigure();
                g.FillPath(brocha, forma);
            }
            g.Restore(estado);
        }
    }
}
