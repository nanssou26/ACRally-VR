using System;
using System.IO;
using ACRallyVR.Core;

namespace ACRallyVR.Platform
{
    /// <summary>Choix du joueur, gardé d'un lancement à l'autre (%APPDATA%\ACRally-VR\settings.txt).</summary>
    public static class Settings
    {
        static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ACRally-VR", "settings.txt");

        public static VrMode LoadMode()
        {
            try
            {
                if (File.Exists(FilePath))
                    foreach (var line in File.ReadAllLines(FilePath))
                        if (line.Trim().Equals("mode=SteamVR", StringComparison.OrdinalIgnoreCase))
                            return VrMode.SteamVR;
            }
            catch (Exception) { }
            return VrMode.OpenXR;
        }

        public static void SaveMode(VrMode mode)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(FilePath, "mode=" + mode + Environment.NewLine);
            }
            catch (Exception) { }
        }
    }
}
