using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using ACRallyVR.Core;

namespace ACRallyVR.Platform
{
    /// <summary>
    /// Images de l'interface : photo de fond intégrée à ACR VR, et logo officiel du jeu
    /// lu dans le cache Steam du joueur (il n'est pas inclus dans ACR VR).
    /// </summary>
    public static class SteamArtLoader
    {
        /// <summary>Photo de fond intégrée au programme.</summary>
        public static Image LoadBackground()
        {
            try
            {
                using (var s = typeof(SteamArtLoader).Assembly.GetManifestResourceStream("ACRallyVR.fond.jpg"))
                using (var img = Image.FromStream(s))
                    return new Bitmap(img);
            }
            catch (Exception ex)
            {
                AppFolders.WriteLog("Photo de fond non chargée : " + ex.Message);
                return null;
            }
        }

        public static Image LoadLogo()
        {
            var best = SteamArt.PickLogo(CacheFiles(), SteamLibrary.GameAppId);
            return best == null ? null : LoadImage(best);
        }

        static IEnumerable<KeyValuePair<string, long>> CacheFiles()
        {
            try
            {
                var steam = SteamLocator.FindSteamFolder();
                if (steam == null) return Enumerable.Empty<KeyValuePair<string, long>>();
                var cache = Path.Combine(steam, "appcache", "librarycache");
                if (!Directory.Exists(cache)) return Enumerable.Empty<KeyValuePair<string, long>>();

                var id = SteamLibrary.GameAppId;
                var files = new List<string>(Directory.GetFiles(cache, id + "_*"));
                var sub = Path.Combine(cache, id);
                if (Directory.Exists(sub)) files.AddRange(Directory.GetFiles(sub, "*", SearchOption.AllDirectories));
                return files.Select(f => new KeyValuePair<string, long>(f, new FileInfo(f).Length)).ToList();
            }
            catch (Exception ex)
            {
                AppFolders.WriteLog("Cache Steam illisible : " + ex.Message);
                return Enumerable.Empty<KeyValuePair<string, long>>();
            }
        }

        /// <summary>Copie en mémoire : le fichier de Steam n'est pas verrouillé.</summary>
        static Image LoadImage(string path)
        {
            try
            {
                using (var ms = new MemoryStream(File.ReadAllBytes(path)))
                using (var img = Image.FromStream(ms))
                    return new Bitmap(img);
            }
            catch (Exception ex)
            {
                AppFolders.WriteLog("Image non chargée (" + path + ") : " + ex.Message);
                return null;
            }
        }
    }
}
