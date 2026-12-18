using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ACRallyVR.Core
{
    /// <summary>
    /// Lecture des fichiers texte de Steam (aucun accès disque ici : testable partout).
    /// </summary>
    public static class SteamLibrary
    {
        /// <summary>Identifiant Steam d'Assetto Corsa Rally.</summary>
        public const string GameAppId = "3917090";

        static readonly Regex PathEntry = new Regex("\"path\"\\s+\"((?:[^\"\\\\]|\\\\.)*)\"", RegexOptions.IgnoreCase);
        static readonly Regex InstallDirEntry = new Regex("\"installdir\"\\s+\"((?:[^\"\\\\]|\\\\.)*)\"", RegexOptions.IgnoreCase);

        /// <summary>Liste des bibliothèques Steam trouvées dans libraryfolders.vdf.</summary>
        public static List<string> ParseLibraryFolders(string vdfText)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(vdfText)) return result;
            foreach (Match m in PathEntry.Matches(vdfText))
            {
                var path = Unescape(m.Groups[1].Value);
                if (path.Length > 0 && !result.Contains(path, StringComparer.OrdinalIgnoreCase))
                    result.Add(path);
            }
            return result;
        }

        /// <summary>Nom du dossier du jeu lu dans appmanifest_XXXX.acf, ou null.</summary>
        public static string ParseInstallDir(string acfText)
        {
            if (string.IsNullOrEmpty(acfText)) return null;
            var m = InstallDirEntry.Match(acfText);
            return m.Success ? Unescape(m.Groups[1].Value) : null;
        }

        /// <summary>
        /// Choisit l'exécutable réel du jeu (celui dans lequel on injectera la VR)
        /// parmi les fichiers .exe trouvés dans le dossier du jeu.
        /// Les jeux Unreal ont un « *-Win64-Shipping.exe » dans Binaries\Win64.
        /// </summary>
        public static string PickGameExecutable(IEnumerable<string> exePaths)
        {
            var list = exePaths
                .Where(p => !string.IsNullOrEmpty(p))
                .Where(p => p.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                .Where(p => !IsHelperExe(p))
                .ToList();

            var shipping = list
                .Where(p => Path.GetFileName(p).EndsWith("-Win64-Shipping.exe", StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Length)
                .FirstOrDefault();
            if (shipping != null) return shipping;

            // Assetto Corsa Rally : « acr\Binaries\Win64\acr.exe » (nom non standard).
            var binaries = list
                .Where(p => IsGameBinariesWin64(p))
                .OrderBy(p => p.Length)
                .FirstOrDefault();
            if (binaries != null) return binaries;

            // Sinon : le .exe le moins profond (lanceur à la racine du jeu).
            return list.OrderBy(p => p.Count(c => c == '\\' || c == '/')).ThenBy(p => p.Length).FirstOrDefault();
        }

        /// <summary>Exe dans « X\Binaries\Win64 » (hors dossier Engine du moteur).</summary>
        static bool IsGameBinariesWin64(string path)
        {
            var p = path.Replace('/', '\\').ToLowerInvariant();
            return p.Contains("\\binaries\\win64\\") && !p.Contains("\\engine\\");
        }

        static bool IsHelperExe(string path)
        {
            var name = Path.GetFileName(path).ToLowerInvariant();
            return name.Contains("crashreport") || name.Contains("unins") || name.Contains("redist")
                || name.Contains("vc_redist") || name.Contains("dxsetup") || name.Contains("prereq")
                || name.Contains("easyanticheat") || name.Contains("dotnet");
        }

        static string Unescape(string s) => s.Replace("\\\\", "\\").Replace("\\\"", "\"");
    }
}
