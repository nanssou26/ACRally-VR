using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ACRallyVR.Ui
{
    /// <summary>
    /// Grand bandeau du haut : illustration du jeu (lue dans le cache Steam du joueur),
    /// dégradés sombres, logo « ACR VR » et ligne d'état.
    /// </summary>
    sealed class HeroPanel : Control
    {
        Image background, logo;
        string subtitle = "", status = "";
        Color statusColor = Theme.Info;

        public HeroPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Background;
        }

        public Image Background { get => background; set { background = value; Invalidate(); } }
        public string Subtitle { get => subtitle; set { subtitle = value; Invalidate(); } }

        /// <summary>Logo officiel du jeu (cache Steam du joueur). Sans lui : logo « ACR VR » maison.</summary>
        public Image GameLogo { get => logo; set { logo = value; Invalidate(); } }

        public void SetStatus(string text, Color color)
        {
            status = text ?? "";
            statusColor = color;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            var r = ClientRectangle;
            g.Clear(Theme.Background);

            if (background != null) DrawCover(g, background, r);
            else DrawFallback(g, r);

            // Voile sombre à gauche (lisibilité du logo) et fondu vers le fond en bas
            using (var left = new LinearGradientBrush(r, Color.FromArgb(235, Theme.Background), Color.FromArgb(0, Theme.Background), 0f))
            {
                var blend = new ColorBlend
                {
                    Colors = new[] { Color.FromArgb(215, Theme.Background), Color.FromArgb(120, Theme.Background), Color.FromArgb(0, Theme.Background) },
                    Positions = new[] { 0f, 0.45f, 1f }
                };
                left.InterpolationColors = blend;
                g.FillRectangle(left, r);
            }
            var bottomZone = new Rectangle(0, (int)(r.Height * 0.45f), r.Width, r.Height - (int)(r.Height * 0.45f) + 1);
            using (var bottom = new LinearGradientBrush(bottomZone, Color.FromArgb(0, Theme.Background), Theme.Background, 90f))
                g.FillRectangle(bottom, bottomZone);

            // Fine ligne rouge en haut
            using (var accent = new SolidBrush(Theme.Accent))
                g.FillRectangle(accent, 0, 0, r.Width, 3);

            if (logo != null) DrawGameLogo(g, logo, subtitle);
            else LogoPainter.Draw(g, 36, 42, 80, subtitle);

            if (status.Length > 0)
                using (var f = Theme.Ui(11f, FontStyle.Bold))
                using (var b = new SolidBrush(statusColor))
                using (var dot = new SolidBrush(statusColor))
                {
                    var y = r.Height - 58;
                    g.FillEllipse(dot, 40, y + 6, 9, 9);
                    g.DrawString(status, f, b, new RectangleF(56, y, r.Width * 0.5f, 44));
                }
        }

        /// <summary>Logo officiel (au plus 360 × 120) + « VR » rouge en italique très grasse à sa droite.</summary>
        static void DrawGameLogo(Graphics g, Image logo, string subtitle)
        {
            var scale = Math.Min(360f / logo.Width, 120f / logo.Height);
            var w = logo.Width * scale;
            var h = logo.Height * scale;
            float x = 36, y = 30;
            g.DrawImage(logo, x, y, w, h);

            using (var vr = Theme.Heavy(h * 0.62f))
            using (var red = new SolidBrush(Theme.Accent))
            {
                var fmt = StringFormat.GenericTypographic;
                var size = g.MeasureString("VR", vr, PointF.Empty, fmt);
                g.DrawString("VR", vr, red, x + w + 14, y + (h - size.Height) / 2f, fmt);
            }

            if (!string.IsNullOrEmpty(subtitle))
                using (var sub = Theme.Ui(11f))
                using (var b = new SolidBrush(Color.FromArgb(220, Theme.Text)))
                    g.DrawString(subtitle, sub, b, x + 2, y + h + 10);
        }

        /// <summary>
        /// Image recadrée pour remplir la zone (comme « cover » en CSS), calée en bas à droite :
        /// la voiture de la photo reste au-dessus du bouton « Jouer en VR ».
        /// </summary>
        static void DrawCover(Graphics g, Image img, Rectangle r)
        {
            var scale = Math.Max((float)r.Width / img.Width, (float)r.Height / img.Height);
            var w = img.Width * scale;
            var h = img.Height * scale;
            g.DrawImage(img, r.Width - w, r.Height - h, w, h);
        }

        /// <summary>Sans image : dégradé sombre et bandes rallye discrètes.</summary>
        static void DrawFallback(Graphics g, Rectangle r)
        {
            using (var bg = new LinearGradientBrush(r, Color.FromArgb(60, 8, 8), Theme.Background, 160f))
                g.FillRectangle(bg, r);
            for (var i = 0; i < 3; i++)
                LogoPainter.DrawStripe(g, r.Width * 0.55f + i * 70, -20, i == 1 ? 18 : 40, r.Height + 40,
                    Color.FromArgb(i == 1 ? 18 : 28, i == 1 ? Theme.Text : Theme.Accent));
        }
    }
}
