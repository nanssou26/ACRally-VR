using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ACRallyVR.Ui
{
    /// <summary>
    /// Logo original « ACR VR » dessiné par le programme (aucune image du jeu) :
    /// bandes obliques rouge / blanc façon livrée rallye + lettres italiques grasses.
    /// </summary>
    static class LogoPainter
    {
        /// <summary>Dessine le logo ; (x, y) = coin haut-gauche, h = hauteur du logo (hors sous-titre).</summary>
        public static void Draw(Graphics g, float x, float y, float h, string subtitle)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var s = h / 80f;                          // dessin prévu pour 80 px de haut

            DrawStripe(g, x, y + 8 * s, 14 * s, 64 * s, Theme.Accent);
            DrawStripe(g, x + 18 * s, y + 8 * s, 6 * s, 64 * s, Theme.Text);
            DrawStripe(g, x + 28 * s, y + 8 * s, 14 * s, 64 * s, Theme.Accent);

            var textX = x + 72 * s;
            using (var big = Theme.Heavy(58 * s))
            using (var white = new SolidBrush(Theme.Text))
            using (var red = new SolidBrush(Theme.Accent))
            {
                var fmt = StringFormat.GenericTypographic;
                g.DrawString("ACR", big, white, textX, y, fmt);
                var w = g.MeasureString("ACR", big, PointF.Empty, fmt).Width;
                g.DrawString("VR", big, red, textX + w + 14 * s, y, fmt);
                var w2 = g.MeasureString("VR", big, PointF.Empty, fmt).Width;

                using (var pen = new Pen(Theme.Accent, 3 * s))
                    g.DrawLine(pen, textX + 4 * s, y + 72 * s, textX + w + 14 * s + w2, y + 72 * s);

                if (!string.IsNullOrEmpty(subtitle))
                    using (var sub = Theme.Ui(11f))
                    using (var dim = new SolidBrush(Color.FromArgb(220, Theme.Text)))
                        g.DrawString(subtitle, sub, dim, textX + 4 * s, y + 80 * s);
            }
        }

        public static void DrawStripe(Graphics g, float x, float y, float w, float h, Color c)
        {
            var slant = h * 0.35f;
            using (var b = new SolidBrush(c))
                g.FillPolygon(b, new[]
                {
                    new PointF(x + slant, y), new PointF(x + slant + w, y),
                    new PointF(x + w, y + h), new PointF(x, y + h)
                });
        }

        /// <summary>Icône de fenêtre : les trois bandes + « VR ».</summary>
        public static Icon MakeIcon()
        {
            using (var bmp = new Bitmap(64, 64))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Theme.Background);
                    DrawStripe(g, 2, 7, 8, 50, Theme.Accent);
                    DrawStripe(g, 12, 7, 3, 50, Theme.Text);
                    DrawStripe(g, 17, 7, 8, 50, Theme.Accent);
                    using (var f = Theme.Heavy(24))
                    using (var w = new SolidBrush(Theme.Text))
                        g.DrawString("VR", f, w, 31, 18, StringFormat.GenericTypographic);
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        public static GraphicsPath Rounded(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            var d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    /// <summary>Encadré sombre aux coins arrondis, avec un petit trait rouge en haut.</summary>
    sealed class CardPanel : Panel
    {
        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Card;
            Padding = new Padding(18, 16, 18, 14);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Theme.Background);
            var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = LogoPainter.Rounded(r, 12))
            using (var fill = new SolidBrush(Theme.Card))
            using (var pen = new Pen(Theme.CardBorder))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            using (var accent = new SolidBrush(Theme.Accent))
                g.FillRectangle(accent, 18, 0, 36, 3);
        }
    }
}
