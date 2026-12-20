using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ACRallyVR.Core
{
    /// <summary>
    /// Lecture / écriture des réglages d'Assetto Corsa Rally qui gênent la VR
    /// (sans accès disque : testable partout).
    ///
    /// PlayerDataSaveSlot.sav (format binaire Unreal « GVAS ») — relevé le 2026-12-18, jeu 0.7 :
    ///  • Luminosité : nombre à virgule de -1 à +1 (menu : -100 à +100), placé 8 octets après
    ///    le nom « LCDGaugeQuality ».
    ///  • Génération d'images : 1 octet (0 = non, 1 = oui), 35 octets avant le texte du
    ///    préréglage graphique (« Custom », « High »…), lui-même 16 octets avant la liste
    ///    « EAlwaysOnScalabilityQuality ».
    /// GameUserSettings.ini : bUseHDRDisplayOutput=True/False, FrameRateLimit=60.000000 (0 = aucune).
    /// </summary>
    public static class GameSettings
    {
        public const string IniSection = "/Script/dmengine.DMGameUserSettings";
        public const string HdrKey = "bUseHDRDisplayOutput";
        /// <summary>Limite d'images/s du jeu (60 par défaut chez l'utilisateur ; 0 = pas de limite).</summary>
        public const string FrameRateLimitKey = "FrameRateLimit";
        public const string NoFrameRateLimit = "0.000000";

        /// <summary>
        /// Réglages d'affichage notés avant la VR et remis après : en VR, UEVR fait calculer une image
        /// double (un œil de chaque côté) et le jeu peut l'enregistrer en quittant (surtout après une
        /// fermeture forcée) → sur écran : trait vertical au milieu et image écrasée (constaté le 2026-12-20).
        /// </summary>
        public static readonly string[] DisplayKeys =
        {
            "ResolutionSizeX", "ResolutionSizeY", "LastUserConfirmedResolutionSizeX", "LastUserConfirmedResolutionSizeY",
            "FullscreenMode", "LastConfirmedFullscreenMode", "PreferredFullscreenMode",
            "DesiredScreenWidth", "DesiredScreenHeight", "LastUserConfirmedDesiredScreenWidth", "LastUserConfirmedDesiredScreenHeight",
            "bUseDynamicResolution",
        };

        static readonly byte[] LcdGaugeName = Encoding.ASCII.GetBytes("LCDGaugeQuality\0");
        static readonly byte[] ScalabilityList = Encoding.ASCII.GetBytes("\x1c\0\0\0EAlwaysOnScalabilityQuality\0");

        // ---------- Luminosité ----------

        /// <summary>Position de la luminosité dans le fichier, ou -1 si introuvable / incohérente.</summary>
        public static int FindBrightness(byte[] save)
        {
            var i = IndexOf(save, LcdGaugeName, 0);
            if (i < 0 || IndexOf(save, LcdGaugeName, i + 1) >= 0) return -1; // absent ou ambigu
            var pos = i + LcdGaugeName.Length + 8;
            if (pos + 4 > save.Length) return -1;
            var v = BitConverter.ToSingle(save, pos);
            return (!float.IsNaN(v) && v >= -1.0001f && v <= 1.0001f) ? pos : -1;
        }

        public static float ReadFloat(byte[] save, int pos) => BitConverter.ToSingle(save, pos);

        public static void WriteFloat(byte[] save, int pos, float value)
        {
            var b = BitConverter.GetBytes(Math.Max(-1f, Math.Min(1f, value)));
            Buffer.BlockCopy(b, 0, save, pos, 4);
        }

        // ---------- Génération d'images ----------

        /// <summary>Position de l'octet « génération d'images », ou -1 si introuvable / incohérent.</summary>
        public static int FindFrameGeneration(byte[] save)
        {
            var list = IndexOf(save, ScalabilityList, 0);
            if (list < 0) return -1;
            var presetEnd = list - 16;                 // fin du texte du préréglage (avec son \0)
            // Le texte est précédé de sa longueur (entier 32 bits) : on la cherche en reculant.
            for (var len = 2; len <= 64; len++)
            {
                var start = presetEnd - len - 4;
                if (start < 40) break;
                if (BitConverter.ToInt32(save, start) != len) continue;
                if (save[presetEnd - 1] != 0 || !IsAsciiWord(save, start + 4, len - 1)) continue;
                var pos = start - 35;
                return save[pos] <= 1 ? pos : -1;
            }
            return -1;
        }

        static bool IsAsciiWord(byte[] b, int start, int count)
        {
            for (var i = start; i < start + count; i++)
                if (b[i] < 0x20 || b[i] > 0x7e) return false;
            return count > 0;
        }

        // ---------- HDR (GameUserSettings.ini) ----------

        /// <summary>Valeur d'une clé dans une section d'un .ini Unreal, ou null.</summary>
        public static string GetIni(string ini, string section, string key)
        {
            string current = null;
            foreach (var raw in (ini ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                var line = raw.Trim();
                if (line.StartsWith("[") && line.EndsWith("]")) { current = line.Substring(1, line.Length - 2); continue; }
                if (current == section && line.StartsWith(key + "=", StringComparison.Ordinal))
                    return line.Substring(key.Length + 1);
            }
            return null;
        }

        /// <summary>Section des niveaux de qualité (sg.ShadowQuality=3…) dans GameUserSettings.ini.</summary>
        public const string ScalabilitySection = "ScalabilityGroups";

        /// <summary>Toutes les clés « clé=valeur » d'une section, dans l'ordre.</summary>
        public static List<KeyValuePair<string, string>> GetSection(string ini, string section)
        {
            var result = new List<KeyValuePair<string, string>>();
            string current = null;
            foreach (var raw in (ini ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                var line = raw.Trim();
                if (line.StartsWith("[") && line.EndsWith("]")) { current = line.Substring(1, line.Length - 2); continue; }
                var eq = line.IndexOf('=');
                if (current == section && eq > 0)
                    result.Add(new KeyValuePair<string, string>(line.Substring(0, eq), line.Substring(eq + 1)));
            }
            return result;
        }

        /// <summary>Remplace (ou ajoute) une clé dans une section d'un .ini Unreal.</summary>
        public static string SetIni(string ini, string section, string key, string value)
        {
            var lines = new List<string>((ini ?? "").Replace("\r\n", "\n").Split('\n'));
            var header = lines.FindIndex(l => l.Trim() == "[" + section + "]");
            if (header < 0)
            {
                while (lines.Count > 0 && lines[lines.Count - 1].Trim() == "") lines.RemoveAt(lines.Count - 1);
                lines.Add("");
                lines.Add("[" + section + "]");
                lines.Add(key + "=" + value);
                lines.Add("");
                return string.Join("\r\n", lines);
            }
            var end = lines.FindIndex(header + 1, l => l.Trim().StartsWith("["));
            if (end < 0) end = lines.Count;
            var lastContent = header;
            for (var i = header + 1; i < end; i++)
            {
                var line = lines[i].Trim();
                if (line.StartsWith(key + "=", StringComparison.Ordinal))
                {
                    lines[i] = key + "=" + value;
                    return string.Join("\r\n", lines);
                }
                if (line != "") lastContent = i;
            }
            lines.Insert(lastContent + 1, key + "=" + value);
            return string.Join("\r\n", lines);
        }

        // ---------- Sauvegarde des valeurs d'origine (restore.txt) ----------

        public static string FormatFloat(float v) => v.ToString("0.######", CultureInfo.InvariantCulture);

        public static bool TryParseFloat(string s, out float v) =>
            float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);

        /// <summary>« clé=valeur » par ligne → dictionnaire.</summary>
        public static Dictionary<string, string> ParseKeyValues(string text)
        {
            var d = new Dictionary<string, string>();
            foreach (var raw in (text ?? "").Replace("\r\n", "\n").Split('\n'))
            {
                var eq = raw.IndexOf('=');
                if (eq > 0) d[raw.Substring(0, eq).Trim()] = raw.Substring(eq + 1).Trim();
            }
            return d;
        }

        public static string FormatKeyValues(Dictionary<string, string> d)
        {
            var sb = new StringBuilder();
            foreach (var kv in d) sb.Append(kv.Key).Append('=').Append(kv.Value).Append("\r\n");
            return sb.ToString();
        }

        static int IndexOf(byte[] data, byte[] pattern, int start)
        {
            if (data == null) return -1;
            for (var i = Math.Max(0, start); i <= data.Length - pattern.Length; i++)
            {
                var ok = true;
                for (var j = 0; j < pattern.Length && ok; j++) ok = data[i + j] == pattern[j];
                if (ok) return i;
            }
            return -1;
        }
    }
}
