using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace ACRallyVR.Platform
{
    /// <summary>
    /// Exception Windows Defender pour le seul dossier d'UEVR.
    /// UEVR « injecte » la VR dans le jeu : les antivirus le confondent souvent avec un virus.
    /// </summary>
    public static class DefenderHelper
    {
        static string Marker => Path.Combine(AppFolders.Root, "defender-ok.txt");

        public static bool AlreadyDone => File.Exists(Marker);

        /// <summary>
        /// Demande à Windows (fenêtre « Oui / Non » administrateur) d'ajouter l'exception.
        /// Renvoie false si le joueur refuse ou si Defender n'est pas disponible.
        /// </summary>
        public static bool AddExclusion(string folder)
        {
            Directory.CreateDirectory(folder);
            var safe = folder.Replace("'", "''");
            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -Command " +
                            "\"Add-MpPreference -ExclusionPath '" + safe + "'\"",
                Verb = "runas",               // demande l'accord administrateur
                UseShellExecute = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            try
            {
                using (var p = Process.Start(psi))
                {
                    p.WaitForExit(60000);
                    if (p.HasExited && p.ExitCode == 0)
                    {
                        File.WriteAllText(Marker, folder);
                        AppFolders.WriteLog("Exception Windows Defender ajoutée : " + folder);
                        return true;
                    }
                    AppFolders.WriteLog("Exception Defender : échec (code " + (p.HasExited ? p.ExitCode.ToString() : "?") + ")");
                }
            }
            catch (Win32Exception)
            {
                AppFolders.WriteLog("Exception Defender : refusée par le joueur");
            }
            catch (Exception ex)
            {
                AppFolders.WriteLog("Exception Defender : " + ex.Message);
            }
            return false;
        }
    }
}
