using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ACRallyVR.Ui
{
    /// <summary>Gros bouton rouge arrondi, avec survol et état désactivé.</summary>
    sealed class AccentButton : Control
    {
        bool hover, down;

        public AccentButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            Font = Theme.Ui(15f, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnSizeChanged(EventArgs e)
        {
            using (var p = LogoPainter.Rounded(new RectangleF(0, 0, Width, Height), Height / 2f))
                Region = new Region(p);
            base.OnSizeChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var r = new RectangleF(0, 0, Width, Height);

            Color top, bottom;
            if (!Enabled) { top = Theme.Disabled; bottom = Theme.Disabled; }
            else if (down) { top = Theme.Accent; bottom = Color.FromArgb(170, 0, 0); }
            else if (hover) { top = Theme.AccentHover; bottom = Theme.Accent; }
            else { top = Theme.Accent; bottom = Color.FromArgb(185, 0, 0); }

            using (var brush = new LinearGradientBrush(r, top, bottom, LinearGradientMode.Vertical))
                g.FillRectangle(brush, r);

            // Texte + petit triangle « lecture »
            var text = Text ?? "";
            var size = g.MeasureString(text, Font);
            var tri = Height * 0.28f;
            var total = tri + 14 + size.Width;
            var x = (Width - total) / 2f;
            var cy = Height / 2f;
            using (var fg = new SolidBrush(Enabled ? ForeColor : Theme.TextDim))
            {
                g.FillPolygon(fg, new[]
                {
                    new PointF(x, cy - tri / 2), new PointF(x + tri * 0.9f, cy), new PointF(x, cy + tri / 2)
                });
                g.DrawString(text, Font, fg, x + tri + 14, cy - size.Height / 2f);
            }
        }
    }
}
