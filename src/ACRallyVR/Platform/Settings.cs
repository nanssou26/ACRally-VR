using System;
using System.Collections.Generic;
using System.IO;
using ACRallyVR.Core;

namespace ACRallyVR.Platform
{
    /// <summary>Choix du joueur, gardés d'un lancement à l'autre (%APPDATA%\ACRally-VR\settings.txt).</summary>
    public static class Settings
    {
        static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ACRally-VR", "settings.txt");

        static Dictionary<string, string> Load()
        {
            try { if (File.Exists(FilePath)) return GameSettings.ParseKeyValues(File.ReadAllText(FilePath)); }
            catch (Exception) { }
            return new Dictionary<string, string>();
        }

        static void Save(string key, string value)
        {
            try
            {
                var d = Load();
                d[key] = value;
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(FilePath, GameSettings.FormatKeyValues(d));
            }
            catch (Exception) { }
        }

        public static VrMode LoadMode() =>
            Load().TryGetValue("mode", out var m) && m.Equals("SteamVR", StringComparison.OrdinalIgnoreCase)
                ? VrMode.SteamVR : VrMode.OpenXR;

        public static void SaveMode(VrMode mode) => Save("mode", mode.ToString());

        public static int LoadRecenterKey() =>
            Load().TryGetValue("recentrer", out var k) && int.TryParse(k, out var vk) ? vk : Uevr.DefaultRecenterKey;

        public static void SaveRecenterKey(int vk) => Save("recentrer", vk.ToString());

        public static WheelBinding LoadWheel() =>
            Load().TryGetValue("bouton_volant", out var w) ? WheelBinding.Parse(w) : null;

        public static void SaveWheel(WheelBinding w) => Save("bouton_volant", w?.Serialize() ?? "");

        public static GraphicsPreset LoadPreset() =>
            Load().TryGetValue("qualite", out var q) && int.TryParse(q, out var v) && v >= 0 && v <= 3
                ? (GraphicsPreset)v : GraphicsPreset.Mine;

        public static void SavePreset(GraphicsPreset p) => Save("qualite", ((int)p).ToString());

        /// <summary>Langue choisie, ou celle de Windows au premier lancement (anglais si non traduite).</summary>
        public static int LoadLanguage()
        {
            var saved = Load().TryGetValue("langue", out var code) ? Strings.IndexOf(code) : -1;
            return saved >= 0 ? saved : Strings.FromCulture(System.Globalization.CultureInfo.CurrentUICulture);
        }

        public static void SaveLanguage(int lang) => Save("langue", Strings.Codes[lang]);
    }
}
