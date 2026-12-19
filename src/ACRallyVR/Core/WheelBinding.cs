using System;

namespace ACRallyVR.Core
{
    /// <summary>
    /// Bouton d'un volant / d'une manette choisi pour recentrer la vue VR.
    /// Enregistré sous la forme « appareil|bouton|nom » (ex. « 0|12|Simagic Alpha »).
    /// </summary>
    public sealed class WheelBinding
    {
        public int Device { get; set; }     // numéro Windows de l'appareil (0 à 15)
        public int Button { get; set; }     // 1 à 32, comme dans le panneau « Contrôleurs de jeu »
        public string Name { get; set; }    // nom de l'appareil, pour le retrouver si son numéro change

        public string Serialize() => Device + "|" + Button + "|" + (Name ?? "").Replace("|", "/");

        public static WheelBinding Parse(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            var parts = text.Split(new[] { '|' }, 3);
            if (parts.Length < 2 || !int.TryParse(parts[0], out var d) || !int.TryParse(parts[1], out var b)) return null;
            if (d < 0 || d > 15 || b < 1 || b > 32) return null;
            return new WheelBinding { Device = d, Button = b, Name = parts.Length > 2 ? parts[2] : "" };
        }

        /// <summary>
        /// Premier bouton qui vient d'être enfoncé (absent de « avant », présent dans « après »),
        /// numéroté à partir de 1 ; 0 si aucun.
        /// </summary>
        public static int NewlyPressed(uint before, uint after)
        {
            var pressed = after & ~before;
            for (var i = 0; i < 32; i++)
                if ((pressed & (1u << i)) != 0) return i + 1;
            return 0;
        }

        public static bool IsDown(uint buttons, int button) =>
            button >= 1 && button <= 32 && (buttons & (1u << (button - 1))) != 0;
    }
}
