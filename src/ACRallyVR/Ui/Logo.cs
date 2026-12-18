using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ACRallyVR.Ui
{
    /// <summary>
    /// Logo original « ACR VR » dessiné par le programme (aucune image du jeu) :
    /// bandes obliques rouge / blanc façon livrée rallye + lettres italiques grasses.
    /// </summary>
    sealed class LogoControl : Control
    {
        public string Subtitle { get; set; } = "";

        public LogoControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Background;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.Clear(BackColor);

            var h = Height;
            var s = h / 100f;                        // échelle (dessin prévu pour 100 px de haut)
            var x0 = 24 * s;

            // Bandes obliques (rouge, blanc, rouge)
            DrawStripe(g, x0, 18 * s, 14 * s, 64 * s, Theme.Accent);
            DrawStripe(g, x0 + 18 * s, 18 * s, 6 * s, 64 * s, Theme.Text);
            DrawStripe(g, x0 + 28 * s, 18 * s, 14 * s, 64 * s, Theme.Accent);

            // « ACR » blanc + « VR » rouge
            var textX = x0 + 74 * s;
            using (var big = Theme.Heavy(58 * s))
            using (var white = new SolidBrush(Theme.Text))
            using (var red = new SolidBrush(Theme.Accent))
            {
                var fmt = StringFormat.GenericTypographic;
                g.DrawString("ACR", big, white, textX, 10 * s, fmt);
                var w = g.MeasureString("ACR", big, PointF.Empty, fmt).Width;
                g.DrawString("VR", big, red, textX + w + 14 * s, 10 * s, fmt);
                var w2 = g.MeasureString("VR", big, PointF.Empty, fmt).Width;

                // Trait de vitesse sous le texte
                using (var pen = new Pen(Theme.Accent, 3 * s))
                    g.DrawLine(pen, textX + 4 * s, 80 * s, textX + w + 14 * s + w2, 80 * s);

                if (!string.IsNullOrEmpty(Subtitle))
                    using (var sub = Theme.Ui(10f))
                    using (var dim = new SolidBrush(Theme.TextDim))
                        g.DrawString(Subtitle, sub, dim, textX + 4 * s, 84 * s);
            }
        }

        static void DrawStripe(Graphics g, float x, float y, float w, float h, Color c)
        {
            var slant = h * 0.35f;                   // inclinaison vers la droite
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
                    DrawStripe(g, 4, 6, 10, 52, Theme.Accent);
                    DrawStripe(g, 17, 6, 4, 52, Theme.Text);
                    DrawStripe(g, 24, 6, 10, 52, Theme.Accent);
                    using (var f = Theme.Heavy(26))
                    using (var w = new SolidBrush(Theme.Text))
                        g.DrawString("VR", f, w, 30, 16, StringFormat.GenericTypographic);
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }
    }

    /// <summary>Encadré sombre aux coins arrondis.</summary>
    sealed class CardPanel : Panel
    {
        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Card;
            Padding = new Padding(16, 10, 16, 10);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Theme.Background);
            var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Rounded(r, 10))
            using (var fill = new SolidBrush(Theme.Card))
            using (var pen = new Pen(Theme.CardBorder))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
        }

        static GraphicsPath Rounded(RectangleF r, float rad)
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
}
