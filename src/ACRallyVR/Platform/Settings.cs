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
    }
}
