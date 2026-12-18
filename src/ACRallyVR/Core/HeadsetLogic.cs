using System;
using System.Collections.Generic;
using System.Linq;

namespace ACRallyVR.Core
{
    /// <summary>Façon dont le casque est relié au PC.</summary>
    public enum Connection
    {
        None,
        VirtualDesktop,
        MetaLink,   // câble Link ou Air Link (application Meta Quest Link)
        SteamVR     // Steam Link (ou SteamVR ouvert seul)
    }

    /// <summary>Mode VR choisi par le joueur.</summary>
    public enum VrMode
    {
        OpenXR,   // recommandé : plus fluide, sans passer par SteamVR (sauf Steam Link)
        SteamVR   // OpenVR via SteamVR, pour ceux qui préfèrent
    }

    /// <summary>Résultat de la vérification du casque.</summary>
    public sealed class HeadsetStatus
    {
        public Connection Connection { get; set; }
        public VrMode Mode { get; set; }
        public bool Ready { get; set; }
        /// <summary>Phrase courte affichée en gros.</summary>
        public string Title { get; set; }
        /// <summary>Explication / conseil en mots simples (peut être vide).</summary>
        public string Advice { get; set; }
    }

    /// <summary>
    /// Devine le branchement du casque à partir des programmes ouverts et du
    /// « runtime OpenXR actif » de Windows. Aucune dépendance à Windows ici.
    /// </summary>
    public static class HeadsetLogic
    {
        public const string VirtualDesktopProcess = "VirtualDesktop.Server";
        public static readonly string[] MetaLinkProcesses = { "OVRServer_x64", "OculusDash" };
        public static readonly string[] SteamVRProcesses = { "vrserver", "vrcompositor" };

        public enum XrKind { Unknown, VirtualDesktop, Meta, SteamVR }

        /// <summary>Reconnaît le runtime OpenXR actif d'après son fichier .json.</summary>
        public static XrKind ClassifyOpenXrRuntime(string activeRuntimePath)
        {
            if (string.IsNullOrEmpty(activeRuntimePath)) return XrKind.Unknown;
            var p = activeRuntimePath.Replace('/', '\\');
            var file = p.Substring(p.LastIndexOf('\\') + 1).ToLowerInvariant();
            var full = p.ToLowerInvariant();
            if (file.StartsWith("virtualdesktop") || full.Contains("\\virtual desktop")) return XrKind.VirtualDesktop;
            if (file.StartsWith("oculus") || file.StartsWith("meta") || full.Contains("\\oculus\\")) return XrKind.Meta;
            if (file.StartsWith("steamxr") || full.Contains("\\steamvr\\")) return XrKind.SteamVR;
            return XrKind.Unknown;
        }

        public static HeadsetStatus Detect(IEnumerable<string> runningProcesses, string activeOpenXrRuntime,
                                           VrMode mode = VrMode.OpenXR)
        {
            var procs = new HashSet<string>(runningProcesses ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            var status = mode == VrMode.SteamVR
                ? DetectSteamVR(procs)
                : DetectOpenXR(procs, ClassifyOpenXrRuntime(activeOpenXrRuntime));
            status.Mode = mode;
            return status;
        }

        /// <summary>Mode SteamVR : n'importe quel branchement, mais SteamVR doit être ouvert.</summary>
        static HeadsetStatus DetectSteamVR(HashSet<string> procs)
        {
            bool steamVrOn = SteamVRProcesses.Any(procs.Contains);
            Connection c;
            string name;
            if (procs.Contains(VirtualDesktopProcess)) { c = Connection.VirtualDesktop; name = "Virtual Desktop"; }
            else if (MetaLinkProcesses.Any(procs.Contains)) { c = Connection.MetaLink; name = "Quest Link (câble ou Air Link)"; }
            else if (steamVrOn) { c = Connection.SteamVR; name = "Steam Link"; }
            else return NoHeadset();

            if (steamVrOn) return Ok(c, name + " détecté, via SteamVR");
            return NeedsSetting(c, name + " détecté, SteamVR fermé",
                "Lancez SteamVR (dans Steam : bouton « VR » en haut à droite), " +
                "ou choisissez le mode OpenXR ci-dessous.");
        }

        /// <summary>Mode OpenXR : chaque branchement doit avoir SON runtime OpenXR actif.</summary>
        static HeadsetStatus DetectOpenXR(HashSet<string> procs, XrKind xr)
        {

            // 1) Virtual Desktop (prioritaire : c'est lui qui transmet l'image s'il est lancé)
            if (procs.Contains(VirtualDesktopProcess))
            {
                if (xr == XrKind.VirtualDesktop)
                    return Ok(Connection.VirtualDesktop, "Virtual Desktop détecté");
                return NeedsSetting(Connection.VirtualDesktop, "Virtual Desktop détecté, réglage à faire",
                    "Dans le casque : menu Virtual Desktop → Paramètres → Streaming, " +
                    "choisissez « OpenXR Runtime : VDXR ». La détection se met à jour toute seule.");
            }

            // 2) Application Meta Quest Link (câble ou Air Link)
            if (MetaLinkProcesses.Any(procs.Contains))
            {
                if (xr == XrKind.Meta)
                    return Ok(Connection.MetaLink, "Quest Link détecté (câble ou Air Link)");
                return NeedsSetting(Connection.MetaLink, "Quest Link détecté, réglage à faire",
                    "Ouvrez l'application Meta Quest Link sur le PC → Paramètres → Général, " +
                    "puis cliquez sur « Définir Meta Quest Link comme runtime OpenXR actif ».");
            }

            // 3) Steam Link : passe forcément par SteamVR, mais on utilise son mode OpenXR.
            if (SteamVRProcesses.Any(procs.Contains))
            {
                if (xr == XrKind.SteamVR)
                    return Ok(Connection.SteamVR, "Steam Link détecté");
                return NeedsSetting(Connection.SteamVR, "Steam Link détecté, réglage à faire",
                    "Dans SteamVR sur le PC : menu ≡ → Paramètres → OpenXR, " +
                    "puis cliquez sur « Définir SteamVR comme runtime OpenXR ».");
            }

            return NoHeadset();
        }

        static HeadsetStatus NoHeadset()
        {
            return new HeadsetStatus
            {
                Connection = Connection.None,
                Ready = false,
                Title = "Aucun casque détecté",
                Advice = "Allumez votre Quest 3 et connectez-le au PC avec l'une de ces méthodes :\n" +
                         "• Câble Link ou Air Link : lancez l'application Meta Quest Link sur le PC.\n" +
                         "• Virtual Desktop : lancez Virtual Desktop dans le casque.\n" +
                         "• Steam Link : lancez Steam Link dans le casque.\n" +
                         "La détection se met à jour toute seule."
            };
        }

        static HeadsetStatus NeedsSetting(Connection c, string title, string advice) =>
            new HeadsetStatus { Connection = c, Ready = false, Title = title, Advice = advice };

        static HeadsetStatus Ok(Connection c, string title) =>
            new HeadsetStatus { Connection = c, Ready = true, Title = title, Advice = "" };
    }
}
