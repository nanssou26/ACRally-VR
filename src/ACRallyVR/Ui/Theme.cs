using System.Drawing;

namespace ACRallyVR.Ui
{
    /// <summary>Couleurs de l'interface : fond noir, rouge « rallye », blanc.</summary>
    static class Theme
    {
        public static readonly Color Background = Color.FromArgb(14, 14, 16);
        public static readonly Color Card = Color.FromArgb(28, 28, 32);
        public static readonly Color CardBorder = Color.FromArgb(48, 48, 54);
        public static readonly Color Text = Color.FromArgb(240, 240, 242);
        public static readonly Color TextDim = Color.FromArgb(150, 150, 158);
        public static readonly Color Accent = Color.FromArgb(225, 6, 0);         // rouge rallye
        public static readonly Color AccentHover = Color.FromArgb(255, 40, 30);
        public static readonly Color Disabled = Color.FromArgb(60, 60, 66);
        public static readonly Color Ok = Color.FromArgb(60, 200, 110);
        public static readonly Color Warn = Color.FromArgb(255, 170, 40);
        public static readonly Color Error = Color.FromArgb(255, 80, 80);
        public static readonly Color Info = Color.FromArgb(120, 180, 255);

        public static Font Ui(float size, FontStyle style = FontStyle.Regular) => new Font("Segoe UI", size, style);

        /// <summary>Police très grasse pour le logo (Windows 10/11), sinon Arial Black.</summary>
        public static Font Heavy(float size, FontStyle style = FontStyle.Italic)
        {
            var f = new Font("Segoe UI Black", size, style, GraphicsUnit.Pixel);
            return f.Name == "Segoe UI Black" ? f : new Font("Arial Black", size, style, GraphicsUnit.Pixel);
        }
    }
}
