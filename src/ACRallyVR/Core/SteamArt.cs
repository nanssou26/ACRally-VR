using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ACRallyVR.Core
{
    /// <summary>
    /// Choisit le logo du jeu dans le cache de la bibliothèque Steam du joueur
    /// (Steam\appcache\librarycache). Rien n'est inclus dans ACR VR : on lit ce que Steam a déjà.
    /// Anciennes versions de Steam : « 3917090_library_hero.jpg » ;
    /// récentes : « 3917090\library_hero.jpg » (parfois dans un sous-dossier).
    /// </summary>
    public static class SteamArt
    {
        /// <summary>Logo du jeu (PNG transparent) parmi (chemin, taille), ou null.</summary>
        public static string PickLogo(IEnumerable<KeyValuePair<string, long>> files, string appId)
        {
            return files
                .Where(f => BelongsTo(f.Key, appId))
                .Where(f =>
                {
                    var n = FileName(f.Key).ToLowerInvariant();
                    return n.EndsWith(".png") && n.Contains("logo");
                })
                .OrderByDescending(f => f.Value)
                .Select(f => f.Key)
                .FirstOrDefault();
        }

        static bool BelongsTo(string path, string appId)
        {
            var p = path.Replace('/', '\\');
            var name = FileName(p);
            return name.StartsWith(appId + "_", StringComparison.Ordinal) ||
                   p.IndexOf("\\" + appId + "\\", StringComparison.Ordinal) >= 0;
        }

        /// <summary>Nom du fichier, que le chemin utilise « \ » ou « / » (tests sous Linux).</summary>
        static string FileName(string path)
        {
            var i = Math.Max(path.LastIndexOf('\\'), path.LastIndexOf('/'));
            return i >= 0 ? path.Substring(i + 1) : path;
        }
    }
}
