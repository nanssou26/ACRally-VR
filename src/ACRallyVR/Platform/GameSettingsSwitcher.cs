using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using ACRallyVR.Core;

namespace ACRallyVR.Platform
{
    /// <summary>
    /// Avant la VR : luminosité baissée, génération d'images, HDR et limite d'images/s coupés.
    /// Après la VR (jeu fermé) : on remet les valeurs d'origine du joueur.
    /// Seules ces 4 valeurs sont touchées : progression, temps, voitures… restent intacts.
    /// </summary>
    public static class GameSettingsSwitcher
    {
        /// <summary>Luminosité conseillée en VR (menu du jeu : -68), si le joueur n'en a pas choisi.</summary>
        public const float DefaultVrBrightness = -0.68f;

        static string RestoreFile => Path.Combine(AppFolders.Root, "reglages-a-restaurer.txt");
        static string VrBrightnessFile => Path.Combine(AppFolders.Root, "luminosite-vr.txt");
        static string BackupFolder => Path.Combine(AppFolders.Root, "sauvegardes");

        static string GameSaved(string projectName) => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), projectName, "Saved");
        static string SaveFile(string projectName) => Path.Combine(GameSaved(projectName), "SaveGames", "PlayerDataSaveSlot.sav");
        static string IniFile(string projectName) => Path.Combine(GameSaved(projectName), "Config", "Windows", "GameUserSettings.ini");

        public static bool RestorePending => File.Exists(RestoreFile);

        /// <summary>Met les réglages « VR ». À appeler jeu fermé.</summary>
        public static void ApplyForVr(string projectName)
        {
            var originals = RestorePending
                ? GameSettings.ParseKeyValues(File.ReadAllText(RestoreFile))   // déjà en mode VR : on garde les vraies valeurs d'origine
                : new Dictionary<string, string>();
            var firstTime = !RestorePending;

            // 1) PlayerDataSaveSlot.sav : luminosité + génération d'images
            var save = SaveFile(projectName);
            if (File.Exists(save))
            {
                var bytes = File.ReadAllBytes(save);
                if (firstTime) Backup(save);
                var changed = false;

                var b = GameSettings.FindBrightness(bytes);
                if (b >= 0)
                {
                    if (!originals.ContainsKey("luminosite"))
                        originals["luminosite"] = GameSettings.FormatFloat(GameSettings.ReadFloat(bytes, b));
                    GameSettings.WriteFloat(bytes, b, VrBrightness());
                    changed = true;
                }
                else AppFolders.WriteLog("Luminosité introuvable dans la sauvegarde (version du jeu différente ?) : non modifiée");

                var f = GameSettings.FindFrameGeneration(bytes);
                if (f >= 0)
                {
                    if (!originals.ContainsKey("generation_images"))
                        originals["generation_images"] = bytes[f].ToString();
                    bytes[f] = 0;
                    changed = true;
                }
                else AppFolders.WriteLog("Génération d'images introuvable dans la sauvegarde : non modifiée");

                if (changed) File.WriteAllBytes(save, bytes);
            }
            else AppFolders.WriteLog("Sauvegarde du jeu absente : " + save);

            // 2) GameUserSettings.ini : HDR + limite d'images/s (la VR vise 72 à 120 images/s)
            var ini = IniFile(projectName);
            if (File.Exists(ini))
            {
                var text = File.ReadAllText(ini);
                if (firstTime) Backup(ini);
                if (!originals.ContainsKey("hdr"))
                    originals["hdr"] = GameSettings.GetIni(text, GameSettings.IniSection, GameSettings.HdrKey) ?? "";
                if (!originals.ContainsKey("limite_ips"))
                    originals["limite_ips"] = GameSettings.GetIni(text, GameSettings.IniSection, GameSettings.FrameRateLimitKey) ?? "";
                // Niveaux de qualité (sg.*) : notés pour être remis tels quels après la VR,
                // au cas où le jeu enregistrerait ceux du pré-réglage VR en quittant.
                // Affichage (résolution, plein écran) : remis tel quel après la VR.
                foreach (var key in GameSettings.DisplayKeys)
                    if (!originals.ContainsKey("aff:" + key))
                    {
                        var v = GameSettings.GetIni(text, GameSettings.IniSection, key);
                        if (v != null) originals["aff:" + key] = v;
                    }

                if (!originals.ContainsKey("sg_notes"))
                {
                    foreach (var kv in GameSettings.GetSection(text, GameSettings.ScalabilitySection))
                        originals["sg:" + kv.Key] = kv.Value;
                    originals["sg_notes"] = "1";
                }
                text = GameSettings.SetIni(text, GameSettings.IniSection, GameSettings.HdrKey, "False");
                text = GameSettings.SetIni(text, GameSettings.IniSection, GameSettings.FrameRateLimitKey, GameSettings.NoFrameRateLimit);
                File.WriteAllText(ini, text);
            }

            Directory.CreateDirectory(AppFolders.Root);
            File.WriteAllText(RestoreFile, GameSettings.FormatKeyValues(originals));
            AppFolders.WriteLog("Réglages VR appliqués (origine : " + GameSettings.FormatKeyValues(originals).Replace("\r\n", " ").Trim() + ")");
        }

        /// <summary>
        /// Remet les réglages d'origine si une session VR est terminée (jeu fermé).
        /// Retient au passage la luminosité choisie en VR pour la prochaine fois.
        /// </summary>
        public static bool RestoreIfPending(string projectName)
        {
            if (!RestorePending) return false;
            if (Process.GetProcessesByName(projectName).Length > 0) return false;   // jeu encore ouvert
            try
            {
                var originals = GameSettings.ParseKeyValues(File.ReadAllText(RestoreFile));

                var save = SaveFile(projectName);
                if (File.Exists(save))
                {
                    var bytes = File.ReadAllBytes(save);
                    var b = GameSettings.FindBrightness(bytes);
                    if (b >= 0 && originals.TryGetValue("luminosite", out var lum) && GameSettings.TryParseFloat(lum, out var orig))
                    {
                        // Le joueur a peut-être ajusté la luminosité pendant la VR : on la retient.
                        var vr = GameSettings.ReadFloat(bytes, b);
                        File.WriteAllText(VrBrightnessFile, GameSettings.FormatFloat(vr));
                        GameSettings.WriteFloat(bytes, b, orig);
                    }
                    var f = GameSettings.FindFrameGeneration(bytes);
                    if (f >= 0 && originals.TryGetValue("generation_images", out var fg) && byte.TryParse(fg, out var fgv) && fgv <= 1)
                        bytes[f] = fgv;
                    File.WriteAllBytes(save, bytes);
                }

                var ini = IniFile(projectName);
                if (File.Exists(ini))
                {
                    var text = File.ReadAllText(ini);
                    if (originals.TryGetValue("hdr", out var hdr) && hdr != "")
                        text = GameSettings.SetIni(text, GameSettings.IniSection, GameSettings.HdrKey, hdr);
                    if (originals.TryGetValue("limite_ips", out var fps) && fps != "")
                        text = GameSettings.SetIni(text, GameSettings.IniSection, GameSettings.FrameRateLimitKey, fps);
                    foreach (var kv in originals)
                        if (kv.Key.StartsWith("aff:"))
                            text = GameSettings.SetIni(text, GameSettings.IniSection, kv.Key.Substring(4), kv.Value);
                    foreach (var kv in originals)
                        if (kv.Key.StartsWith("sg:"))
                            text = GameSettings.SetIni(text, GameSettings.ScalabilitySection, kv.Key.Substring(3), kv.Value);
                    File.WriteAllText(ini, text);
                }

                File.Delete(RestoreFile);
                AppFolders.WriteLog("Réglages d'origine du jeu restaurés");
                return true;
            }
            catch (Exception ex)
            {
                AppFolders.WriteLog("Restauration des réglages impossible : " + ex.Message);
                return false;
            }
        }

        static float VrBrightness()
        {
            try
            {
                if (File.Exists(VrBrightnessFile) &&
                    GameSettings.TryParseFloat(File.ReadAllText(VrBrightnessFile).Trim(), out var v) && v >= -1 && v <= 1)
                    return v;
            }
            catch (Exception) { }
            return DefaultVrBrightness;
        }

        /// <summary>Copie de sécurité avant toute modification (la plus récente seulement).</summary>
        static void Backup(string file)
        {
            try
            {
                Directory.CreateDirectory(BackupFolder);
                File.Copy(file, Path.Combine(BackupFolder, Path.GetFileName(file)), true);
            }
            catch (Exception ex) { AppFolders.WriteLog("Copie de sécurité impossible : " + ex.Message); }
        }
    }
}
