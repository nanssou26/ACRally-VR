using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ACRallyVR.Core
{
    /// <summary>Pré-réglage graphique appliqué pendant la VR.</summary>
    public enum GraphicsPreset
    {
        Mine = 0,     // ne rien changer
        Low = 1,      // petite config
        Medium = 2,   // config moyenne
        High = 3      // grosse config
    }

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

        /// <summary>
        /// Commandes lancées par UEVR dès que la VR démarre (user_script.txt).
        /// </summary>
        public const string DefaultUserScript =
            // Pas de r.EyeAdaptationQuality 0 (conseillé par d'anciens guides) : sans exposition
            // automatique, les zones claires (neige, route au soleil) sont « brûlées ».
            "r.Streamline.DLSSG.Enable 0\r\n" +     // génération d'images DLSS : gèle le PC en VR
            "r.FidelityFX.FI.Enabled 0\r\n" +       // génération d'images FSR 3 : idem
            "r.HDR.EnableHDROutput 0\r\n" +         // HDR : image blanchâtre et sans couleurs dans le casque
            "r.Tonemapper.Sharpen 0.5\r\n" +        // léger renforcement de netteté (le DLSS adoucit l'image en VR)
            "t.MaxFPS 0\r\n";                       // pas de limite d'images/s (le jeu bloque souvent à 60)

        /// <summary>Anciennes versions de notre user_script.txt (on peut les remplacer sans risque).</summary>
        static readonly string[] PreviousUserScripts =
        {
            "r.EyeAdaptationQuality 0\r\n",
            // V0.2.2
            "r.EyeAdaptationQuality 0\r\nr.Streamline.DLSSG.Enable 0\r\nr.FidelityFX.FI.Enabled 0\r\n",
            // V0.2.3
            "r.EyeAdaptationQuality 0\r\nr.Streamline.DLSSG.Enable 0\r\nr.FidelityFX.FI.Enabled 0\r\nr.HDR.EnableHDROutput 0\r\n",
            // V0.3.1 et V0.3.2
            "r.Streamline.DLSSG.Enable 0\r\nr.FidelityFX.FI.Enabled 0\r\nr.HDR.EnableHDROutput 0\r\nr.Tonemapper.Sharpen 0.5\r\n",
            // V0.2.4 à V0.3.0
            "r.EyeAdaptationQuality 0\r\nr.Streamline.DLSSG.Enable 0\r\nr.FidelityFX.FI.Enabled 0\r\nr.HDR.EnableHDROutput 0\r\nr.Tonemapper.Sharpen 0.5\r\n",
        };

        /// <summary>
        /// Vrai si on peut (ré)écrire user_script.txt : absent, ou écrit par une ancienne
        /// version d'ACRally-VR. Faux si le joueur l'a modifié lui-même.
        /// </summary>
        public static bool ShouldWriteUserScript(string existing) => ShouldWriteUserScript(existing, GraphicsPreset.Mine);

        public static bool ShouldWriteUserScript(string existing, GraphicsPreset preset)
        {
            if (existing == null) return true;
            var norm = Normalize(existing);
            if (norm == Normalize(UserScript(preset))) return false; // déjà à jour
            foreach (GraphicsPreset p in Enum.GetValues(typeof(GraphicsPreset)))
                if (norm == Normalize(UserScript(p))) return true;   // autre pré-réglage écrit par nous
            foreach (var old in PreviousUserScripts)
                if (norm == Normalize(old)) return true;
            return false;
        }

        /// <summary>Commandes de démarrage complètes : réglages VR + pré-réglage graphique choisi.</summary>
        public static string UserScript(GraphicsPreset preset)
        {
            var levels = PresetLevels(preset);
            if (levels == null) return DefaultUserScript;
            var sb = new System.Text.StringBuilder(DefaultUserScript);
            foreach (var kv in levels) sb.Append(kv.Key).Append(' ').Append(kv.Value).Append("\r\n");
            return sb.ToString();
        }

        /// <summary>
        /// Niveaux de qualité du moteur Unreal (0 = bas, 1 = moyen, 2 = élevé, 3 = épique)
        /// pour chaque pré-réglage. Null = on ne touche pas aux réglages du joueur.
        /// </summary>
        public static KeyValuePair<string, int>[] PresetLevels(GraphicsPreset preset)
        {
            switch (preset)
            {
                case GraphicsPreset.Low: return Levels(shadows: 1, gi: 1, reflections: 1, post: 1, effects: 1, foliage: 1, view: 2, textures: 2, aa: 2, shading: 1);
                case GraphicsPreset.Medium: return Levels(shadows: 2, gi: 2, reflections: 2, post: 2, effects: 2, foliage: 2, view: 3, textures: 3, aa: 3, shading: 2);
                case GraphicsPreset.High: return Levels(shadows: 3, gi: 3, reflections: 3, post: 3, effects: 3, foliage: 3, view: 3, textures: 3, aa: 3, shading: 3);
                default: return null;
            }
        }

        static KeyValuePair<string, int>[] Levels(int shadows, int gi, int reflections, int post, int effects,
                                                   int foliage, int view, int textures, int aa, int shading) => new[]
        {
            new KeyValuePair<string, int>("sg.ShadowQuality", shadows),
            new KeyValuePair<string, int>("sg.GlobalIlluminationQuality", gi),
            new KeyValuePair<string, int>("sg.ReflectionQuality", reflections),
            new KeyValuePair<string, int>("sg.PostProcessQuality", post),
            new KeyValuePair<string, int>("sg.EffectsQuality", effects),
            new KeyValuePair<string, int>("sg.FoliageQuality", foliage),
            new KeyValuePair<string, int>("sg.ViewDistanceQuality", view),
            new KeyValuePair<string, int>("sg.TextureQuality", textures),
            new KeyValuePair<string, int>("sg.AntiAliasingQuality", aa),
            new KeyValuePair<string, int>("sg.ShadingQuality", shading),
        };

        static string Normalize(string s) => s.Replace("\r\n", "\n").Trim();

        /// <summary>
        /// Réglages UEVR posés une seule fois (le joueur peut les changer ensuite dans le menu UEVR).
        /// Noms relevés dans le config.txt d'UEVR nightly 01143.
        /// </summary>
        public static readonly KeyValuePair<string, string>[] DefaultConfig =
        {
            // Pas de réglage de résolution : l'application du casque (Meta, VD, SteamVR) la choisit
            // déjà selon la carte graphique. Une baisse ici s'y ajoute et rend l'image floue.
        };

        /// <summary>
        /// Réglages UEVR remis à chaque lancement : menu fermé au démarrage (sinon il faut
        /// appuyer sur Inser à chaque fois) et touche pour recentrer la vue.
        /// </summary>
        public static KeyValuePair<string, string>[] AlwaysConfig(int recenterKey) => new[]
        {
            new KeyValuePair<string, string>("FrameworkConfig_MenuOpen", "false"),
            // Sans ceci, UEVR rouvre le menu à chaque démarrage malgré MenuOpen=false.
            new KeyValuePair<string, string>("FrameworkConfig_RememberMenuState", "true"),
            new KeyValuePair<string, string>("VR_RecenterViewKey", recenterKey.ToString()),
        };

        /// <summary>
        /// Touches proposées pour recentrer la vue (code de touche Windows).
        /// Le nom est une clé de traduction (Strings) ou le nom de la touche lui-même (F5…).
        /// </summary>
        public static readonly KeyValuePair<string, int>[] RecenterKeys =
        {
            new KeyValuePair<string, int>("key.none", -1),
            new KeyValuePair<string, int>("F5", 0x74),
            new KeyValuePair<string, int>("F6", 0x75),
            new KeyValuePair<string, int>("F7", 0x76),
            new KeyValuePair<string, int>("F8", 0x77),
            new KeyValuePair<string, int>("F9", 0x78),
            new KeyValuePair<string, int>("F10", 0x79),
            new KeyValuePair<string, int>("F11", 0x7A),
            new KeyValuePair<string, int>("key.num0", 0x60),
            new KeyValuePair<string, int>("key.num5", 0x65),
            new KeyValuePair<string, int>("key.home", 0x24),
            new KeyValuePair<string, int>("key.end", 0x23),
            new KeyValuePair<string, int>("key.pause", 0x13),
        };

        /// <summary>Touche par défaut : F9 (libre dans le jeu, contrairement à F12 = capture Steam).</summary>
        public const int DefaultRecenterKey = 0x78;

        /// <summary>
        /// Les V0.2.2 et V0.2.3 mettaient la résolution UEVR à 80 % (image floue) :
        /// on remet 100 % si la valeur est toujours celle que nous avions posée.
        /// </summary>
        public static string UndoOldResolutionScale(string config)
        {
            if (config == null) return null;
            var lines = config.Replace("\r\n", "\n").Split('\n');
            for (var i = 0; i < lines.Length; i++)
                if (lines[i].Trim() == "OpenXR_ResolutionScale=0.800000")
                    lines[i] = "OpenXR_ResolutionScale=1.000000";
            return string.Join("\n", lines);
        }

        /// <summary>Applique nos réglages à un config.txt (texte « clé=valeur » par ligne).</summary>
        public static string ApplyConfig(string existing, IEnumerable<KeyValuePair<string, string>> values)
        {
            var lines = new List<string>((existing ?? "").Replace("\r\n", "\n").Split('\n'));
            while (lines.Count > 0 && lines[lines.Count - 1].Trim() == "") lines.RemoveAt(lines.Count - 1);
            foreach (var kv in values)
            {
                var i = lines.FindIndex(l => l.StartsWith(kv.Key + "=", StringComparison.Ordinal));
                var line = kv.Key + "=" + kv.Value;
                if (i >= 0) lines[i] = line; else lines.Add(line);
            }
            return string.Join("\n", lines) + "\n";
        }
    }
}
