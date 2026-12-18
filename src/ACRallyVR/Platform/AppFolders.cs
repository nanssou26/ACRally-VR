using System;
using System.IO;

namespace ACRallyVR.Platform
{
    /// <summary>Dossiers utilisés par l'outil.</summary>
    public static class AppFolders
    {
        /// <summary>%LOCALAPPDATA%\ACRally-VR</summary>
        public static string Root => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACRally-VR");

        /// <summary>Fichiers d'UEVR téléchargés (seul dossier mis en exception antivirus).</summary>
        public static string Uevr => Path.Combine(Root, "uevr");

        /// <summary>Réglages UEVR par jeu : %APPDATA%\UnrealVRMod\&lt;nom de l'exe&gt;</summary>
        public static string UevrProfile(string profileName) => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "UnrealVRMod", profileName);

        public static string Log => Path.Combine(Root, "journal.txt");

        public static void WriteLog(string line)
        {
            try
            {
                Directory.CreateDirectory(Root);
                File.AppendAllText(Log, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + line + Environment.NewLine);
            }
            catch (Exception) { }
        }
    }
}
