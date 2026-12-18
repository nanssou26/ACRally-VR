using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ACRallyVR.Core
{
    /// <summary>Tout ce qui concerne UEVR sans toucher au disque ni au réseau (testable).</summary>
    public static class Uevr
    {
        /// <summary>
        /// Version « nightly » : la stable (1.05, novembre 2024) est plus ancienne que le jeu
        /// et n'arrive pas à afficher l'image dans le casque (constaté le 2026-12-18).
        /// </summary>
        public const string LatestReleaseApi = "https://api.github.com/repos/praydog/UEVR-nightly/releases/latest";
        public const string NullifierDll = "UEVRPluginNullifier.dll";
        public const string NullifierExport = "nullify";
        public const string OpenXrLoaderDll = "openxr_loader.dll";
        public const string OpenVrApiDll = "openvr_api.dll";
        public const string BackendDll = "UEVRBackend.dll";

        /// <summary>Fichiers d'UEVR à extraire du zip officiel.</summary>
        public static readonly string[] RequiredDlls = { NullifierDll, OpenXrLoaderDll, OpenVrApiDll, BackendDll };

        /// <summary>
        /// Ordre d'injection dans le jeu (comme le fait l'injecteur officiel) :
        /// 1. neutraliser les plugins VR du jeu, 2. le runtime choisi, 3. UEVR lui-même.
        /// </summary>
        public static List<string> InjectionOrder(VrMode mode) => new List<string>
        {
            NullifierDll,
            mode == VrMode.SteamVR ? OpenVrApiDll : OpenXrLoaderDll,
            BackendDll
        };

        static readonly Regex TagName = new Regex("\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
        static readonly Regex ZipUrl = new Regex("\"browser_download_url\"\\s*:\\s*\"([^\"]*/UEVR\\.zip)\"", RegexOptions.IgnoreCase);
        static readonly Regex Sha256Hex = new Regex("\\b([0-9a-fA-F]{64})\\b");

        /// <summary>Lit la version et l'adresse du zip dans la réponse de l'API GitHub.</summary>
        public static bool TryParseRelease(string json, out string version, out string zipUrl)
        {
            version = null; zipUrl = null;
            if (string.IsNullOrEmpty(json)) return false;
            var t = TagName.Match(json);
            var z = ZipUrl.Match(json);
            if (!t.Success || !z.Success) return false;
            version = t.Groups[1].Value;
            zipUrl = z.Groups[1].Value;
            return true;
        }

        /// <summary>« nightly-01143-4ee5c6b… » → « nightly 01143 » (affichage).</summary>
        public static string ShortVersion(string tag)
        {
            if (string.IsNullOrEmpty(tag)) return tag;
            var m = Regex.Match(tag, "^nightly-(\\d+)", RegexOptions.IgnoreCase);
            return m.Success ? "nightly " + m.Groups[1].Value : tag;
        }

        /// <summary>Empreinte SHA-256 lue dans le fichier « uevr.zip.sha256 » (ou null).</summary>
        public static string ParseSha256(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            var m = Sha256Hex.Match(text);
            return m.Success ? m.Groups[1].Value.ToLowerInvariant() : null;
        }

        /// <summary>Nom du dossier de réglages UEVR : le nom de l'exe sans « .exe ».</summary>
        public static string ProfileFolderName(string gameExePath)
        {
            var name = gameExePath.Replace('/', '\\');
            name = name.Substring(name.LastIndexOf('\\') + 1);
            return name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? name.Substring(0, name.Length - 4) : name;
        }

        /// <summary>Commandes lancées par UEVR au démarrage du jeu (user_script.txt).</summary>
        public const string DefaultUserScript =
            "r.EyeAdaptationQuality 0\r\n";   // corrige l'image trop lumineuse au démarrage
    }
}
