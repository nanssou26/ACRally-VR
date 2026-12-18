using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ACRallyVR.Core;

namespace ACRallyVR.Platform
{
    /// <summary>Télécharge UEVR depuis sa page officielle (il n'est jamais inclus dans ACRally-VR).</summary>
    public static class UevrInstaller
    {
        static string VersionFile => Path.Combine(AppFolders.Uevr, "version.txt");

        public static string InstalledVersion =>
            File.Exists(VersionFile) ? File.ReadAllText(VersionFile).Trim() : null;

        /// <summary>Fichiers manquants (supprimés par un antivirus par exemple).</summary>
        public static string[] MissingFiles() =>
            Uevr.RequiredDlls.Where(d => !File.Exists(Path.Combine(AppFolders.Uevr, d))).ToArray();

        /// <summary>Installe UEVR s'il manque, ou le met à jour si une nouvelle version existe.</summary>
        public static async Task EnsureInstalled(Action<string> progress)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            using (var http = new HttpClient())
            {
                http.DefaultRequestHeaders.UserAgent.ParseAdd("ACRally-VR");
                http.Timeout = TimeSpan.FromMinutes(5);

                string version, zipUrl;
                try
                {
                    var json = await http.GetStringAsync(Uevr.LatestReleaseApi);
                    if (!Uevr.TryParseRelease(json, out version, out zipUrl))
                        throw new Exception("réponse GitHub illisible");
                }
                catch (Exception ex)
                {
                    // Pas d'Internet : on garde la version déjà installée si elle est complète.
                    if (InstalledVersion != null && MissingFiles().Length == 0)
                    {
                        AppFolders.WriteLog("Vérification de mise à jour impossible (" + ex.Message + "), UEVR " + InstalledVersion + " conservé");
                        return;
                    }
                    throw new Exception("Impossible de télécharger UEVR. Vérifiez votre connexion Internet. (" + ex.Message + ")");
                }

                if (version == InstalledVersion && MissingFiles().Length == 0) return;

                progress("Téléchargement d'UEVR " + Uevr.ShortVersion(version) + "… (40 Mo)");
                AppFolders.WriteLog("Téléchargement d'UEVR " + version + " : " + zipUrl);
                var bytes = await http.GetByteArrayAsync(zipUrl);

                // Vérifie que le fichier n'est ni abîmé ni modifié (empreinte publiée à côté du zip).
                string expected = null;
                try { expected = Uevr.ParseSha256(await http.GetStringAsync(zipUrl + ".sha256")); }
                catch (Exception) { AppFolders.WriteLog("Pas d'empreinte SHA-256 publiée pour ce zip"); }
                if (expected != null)
                {
                    string actual;
                    using (var sha = SHA256.Create())
                        actual = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
                    if (actual != expected)
                        throw new Exception("Le téléchargement d'UEVR est abîmé. Réessayez.");
                    AppFolders.WriteLog("Empreinte SHA-256 vérifiée");
                }

                Directory.CreateDirectory(AppFolders.Uevr);
                using (var zip = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read))
                {
                    foreach (var dll in Uevr.RequiredDlls)
                        if (!zip.Entries.Any(e => e.Name.Equals(dll, StringComparison.OrdinalIgnoreCase)))
                            throw new Exception("Fichier absent du téléchargement UEVR : " + dll);
                    // Toutes les DLL (UEVR peut en charger d'autres, ex. LuaVR.dll).
                    foreach (var entry in zip.Entries.Where(e => e.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)))
                        entry.ExtractToFile(Path.Combine(AppFolders.Uevr, entry.Name), true);
                }
                File.WriteAllText(VersionFile, version);
            }

            // Un antivirus supprime parfois les fichiers juste après l'extraction.
            await Task.Delay(1500);
            var missing = MissingFiles();
            if (missing.Length > 0)
                throw new AntivirusException(missing);
        }
    }

    public sealed class AntivirusException : Exception
    {
        public AntivirusException(string[] missing)
            : base("Votre antivirus a supprimé des fichiers d'UEVR (" + string.Join(", ", missing) + ").\n\n" +
                   "Ajoutez une exception dans votre antivirus pour ce dossier :\n" + AppFolders.Uevr +
                   "\n\npuis cliquez à nouveau sur « Jouer en VR ».") { }
    }
}
