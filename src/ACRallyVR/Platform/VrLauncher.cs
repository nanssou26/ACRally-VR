using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ACRallyVR.Core;

namespace ACRallyVR.Platform
{
    /// <summary>Enchaîne tout : UEVR, réglages, lancement du jeu, activation de la VR.</summary>
    public static class VrLauncher
    {
        /// <summary>Temps max pour que le jeu ouvre sa fenêtre (compilation des shaders au 1er lancement).</summary>
        const int GameStartTimeoutSeconds = 300;
        /// <summary>Attente après l'ouverture de la fenêtre, avant d'activer la VR.</summary>
        const int InjectDelaySeconds = 15;

        public static async Task Run(GameInstall game, VrMode mode, int recenterKey, GraphicsPreset preset,
                                     WheelBinding wheel, Action<string> progress)
        {
            AppFolders.WriteLog("=== Jouer en VR (" + mode + ") : " + game.Executable);

            // 1) UEVR
            progress(Strings.T("run.checkuevr"));
            await UevrInstaller.EnsureInstalled(progress);
            AppFolders.WriteLog("UEVR " + Uevr.ShortVersion(UevrInstaller.InstalledVersion) + " prêt");

            // 2) Réglages du jeu pour UEVR (on ne remplace jamais ceux du joueur)
            var profile = AppFolders.UevrProfile(Uevr.ProfileFolderName(game.Executable));
            Directory.CreateDirectory(profile);
            ApplyProfileSettings(profile, recenterKey, preset);

            // 3) Lancer le jeu (ou reprendre celui déjà ouvert)
            var processName = Path.GetFileNameWithoutExtension(game.Executable);
            var proc = FindGame(processName);
            bool launchedNow = proc == null;
            if (launchedNow)
            {
                // Jeu fermé : on peut préparer ses réglages pour la VR.
                progress(Strings.T("run.prepare"));
                try { GameSettingsSwitcher.ApplyForVr(processName); }
                catch (Exception ex) { AppFolders.WriteLog("Réglages du jeu non modifiés : " + ex.Message); }

                progress(Strings.T("run.launch"));
                Process.Start("steam://rungameid/" + SteamLibrary.GameAppId);
            }

            // 4) Attendre que le jeu affiche sa fenêtre et ait démarré son moteur graphique
            var waited = 0;
            while (true)
            {
                proc = FindGame(processName);
                if (proc != null && IsRenderingReady(proc)) break;
                if (waited >= GameStartTimeoutSeconds)
                    throw new Exception(Strings.T("err.gamenotopen"));
                progress(Strings.F(proc == null ? "run.launch.wait" : "run.loading.wait", waited));
                await Task.Delay(1000);
                waited++;
            }
            AppFolders.WriteLog("Jeu prêt après " + waited + " s (pid " + proc.Id + ")");

            if (Injector.IsLoaded(proc, Uevr.BackendDll))
            {
                progress(Strings.T("run.already"));
                return;
            }

            // 5) Laisser le jeu finir de démarrer
            var delay = launchedNow ? InjectDelaySeconds : 3;
            for (var s = delay; s > 0; s--)
            {
                if (proc.HasExited) throw new Exception(Strings.T("err.gameclosed"));
                progress(Strings.F("run.countdown", s));
                await Task.Delay(1000);
            }

            // 6) Injection : neutraliser les plugins VR du jeu, runtime, puis UEVR
            progress(Strings.T("run.inject"));
            await Task.Run(() =>
            {
                foreach (var dll in Uevr.InjectionOrder(mode))
                {
                    var path = Path.Combine(AppFolders.Uevr, dll);
                    Injector.Inject(proc, path);
                    AppFolders.WriteLog("Injecté : " + dll);
                    if (dll == Uevr.NullifierDll)
                    {
                        Injector.CallExport(proc, path, Uevr.NullifierExport);
                        AppFolders.WriteLog("Plugins VR du jeu neutralisés");
                    }
                }
            });
            AppFolders.WriteLog("VR activée");

            // Bouton du volant → touche de recentrage, tant que le jeu tourne.
            var running = proc;
            if (wheel != null && recenterKey > 0)
                _ = Joysticks.WatchWhile(wheel, recenterKey, () => { try { return !running.HasExited; } catch (Exception) { return false; } });

            // Quand le joueur quitte le jeu : remettre ses réglages pour l'écran.
            _ = Task.Run(async () =>
            {
                try { running.WaitForExit(); } catch (Exception) { }
                await Task.Delay(3000);   // laisser le jeu finir d'écrire ses fichiers
                GameSettingsSwitcher.RestoreIfPending(processName);
            });
            progress(Strings.T("run.done"));
        }

        /// <summary>
        /// Commandes de démarrage (génération d'images coupée, luminosité) et réglages UEVR
        /// de départ. On ne remplace jamais ce que le joueur a modifié lui-même.
        /// </summary>
        static void ApplyProfileSettings(string profile, int recenterKey, GraphicsPreset preset)
        {
            var script = Path.Combine(profile, "user_script.txt");
            var current = File.Exists(script) ? File.ReadAllText(script) : null;
            var wanted = Uevr.UserScript(preset);
            if (Uevr.ShouldWriteUserScript(current, preset))
            {
                File.WriteAllText(script, wanted);
                AppFolders.WriteLog("Commandes de démarrage écrites (pré-réglage " + preset + ") : " + script);
            }
            else if (current != null && current.Replace("\r\n", "\n").Trim() != wanted.Replace("\r\n", "\n").Trim())
            {
                AppFolders.WriteLog("user_script.txt modifié par le joueur : conservé tel quel");
            }

            // Réglages remis à chaque lancement (menu fermé, touche pour recentrer).
            var config = Path.Combine(profile, "config.txt");
            var text = File.Exists(config) ? File.ReadAllText(config) : "";
            text = Uevr.ApplyConfig(text, Uevr.AlwaysConfig(recenterKey));
            File.WriteAllText(config, text);

            // Réglages de départ : une seule fois par jeu (marqueur dans le dossier du profil).
            // (version 2 : la version 1 baissait la résolution à 80 %, on l'annule.)
            var marker = Path.Combine(profile, "acrally-vr-defaults-2.txt");
            if (File.Exists(marker)) return;
            text = Uevr.UndoOldResolutionScale(text);
            File.WriteAllText(config, Uevr.ApplyConfig(text, Uevr.DefaultConfig));
            File.WriteAllText(marker, "Réglages ACRally-VR appliqués le " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\r\n");
            AppFolders.WriteLog("Réglages UEVR de départ appliqués : " + config);
        }

        static Process FindGame(string processName) =>
            Process.GetProcessesByName(processName).FirstOrDefault(p => !p.HasExited);

        /// <summary>Fenêtre visible + Direct3D chargé = on peut injecter.</summary>
        static bool IsRenderingReady(Process p)
        {
            try
            {
                p.Refresh();
                if (p.MainWindowHandle == IntPtr.Zero) return false;
                return p.Modules.Cast<ProcessModule>().Any(m =>
                    m.ModuleName.Equals("d3d12.dll", StringComparison.OrdinalIgnoreCase) ||
                    m.ModuleName.Equals("d3d11.dll", StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception) { return false; }
        }
    }
}
