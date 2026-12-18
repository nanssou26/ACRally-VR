using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ACRallyVR.Core;
using Microsoft.Win32;

namespace ACRallyVR.Platform
{
    /// <summary>Où est installé le jeu (résultat de la recherche).</summary>
    public sealed class GameInstall
    {
        public string Folder { get; set; }
        public string Executable { get; set; }
    }

    /// <summary>Recherche d'Assetto Corsa Rally dans les bibliothèques Steam du PC.</summary>
    public static class SteamLocator
    {
        public static string FindSteamFolder()
        {
            var candidates = new List<string>
            {
                Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string,
                Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath", null) as string,
                Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam", "InstallPath", null) as string,
                @"C:\Program Files (x86)\Steam",
                @"C:\Program Files\Steam",
            };
            foreach (var c in candidates)
            {
                if (string.IsNullOrEmpty(c)) continue;
                var path = c.Replace('/', '\\');
                if (Directory.Exists(Path.Combine(path, "steamapps"))) return path;
            }
            return null;
        }

        public static GameInstall FindGame()
        {
            var steam = FindSteamFolder();
            if (steam == null) return null;

            var libraries = new List<string> { steam };
            var vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
            if (File.Exists(vdf))
                libraries.AddRange(SteamLibrary.ParseLibraryFolders(SafeRead(vdf)));

            foreach (var lib in libraries.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var manifest = Path.Combine(lib, "steamapps", "appmanifest_" + SteamLibrary.GameAppId + ".acf");
                if (!File.Exists(manifest)) continue;

                var dir = SteamLibrary.ParseInstallDir(SafeRead(manifest));
                if (string.IsNullOrEmpty(dir)) continue;

                var folder = Path.Combine(lib, "steamapps", "common", dir);
                if (!Directory.Exists(folder)) continue;

                string[] exes;
                try { exes = Directory.GetFiles(folder, "*.exe", SearchOption.AllDirectories); }
                catch (Exception) { exes = new string[0]; }

                return new GameInstall { Folder = folder, Executable = SteamLibrary.PickGameExecutable(exes) };
            }
            return null;
        }

        static string SafeRead(string path)
        {
            try { return File.ReadAllText(path); }
            catch (Exception) { return ""; }
        }
    }
}
