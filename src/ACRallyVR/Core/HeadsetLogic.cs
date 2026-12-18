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
        SteamVR     // Steam Link ou tout autre casque passant par SteamVR
    }

    /// <summary>Système VR que UEVR utilisera.</summary>
    public enum VrRuntime
    {
        OpenXR,
        OpenVR
    }

    /// <summary>Résultat de la vérification du casque.</summary>
    public sealed class HeadsetStatus
    {
        public Connection Connection { get; set; }
        public VrRuntime Runtime { get; set; }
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

        public static HeadsetStatus Detect(IEnumerable<string> runningProcesses, string activeOpenXrRuntime)
        {
            var procs = new HashSet<string>(runningProcesses ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            var xr = ClassifyOpenXrRuntime(activeOpenXrRuntime);
            bool steamVrOn = SteamVRProcesses.Any(procs.Contains);

            // 1) Virtual Desktop (prioritaire : c'est lui qui transmet l'image s'il est lancé)
            if (procs.Contains(VirtualDesktopProcess))
            {
                if (xr == XrKind.VirtualDesktop || xr == XrKind.SteamVR)
                    return Ok(Connection.VirtualDesktop, VrRuntime.OpenXR, "Virtual Desktop détecté");
                return new HeadsetStatus
                {
                    Connection = Connection.VirtualDesktop,
                    Runtime = VrRuntime.OpenXR,
                    Ready = true,
                    Title = "Virtual Desktop détecté",
                    Advice = "Conseil : dans le casque, menu Virtual Desktop → Paramètres → Streaming, " +
                             "choisissez « OpenXR Runtime : VDXR » pour une image plus fluide."
                };
            }

            // 2) Application Meta Quest Link (câble ou Air Link)
            if (MetaLinkProcesses.Any(procs.Contains))
            {
                if (xr == XrKind.Meta)
                    return Ok(Connection.MetaLink, VrRuntime.OpenXR, "Quest Link détecté (câble ou Air Link)");
                if (steamVrOn)
                    return Ok(Connection.MetaLink, VrRuntime.OpenVR, "Quest Link détecté (câble ou Air Link) via SteamVR");
                return new HeadsetStatus
                {
                    Connection = Connection.MetaLink,
                    Runtime = VrRuntime.OpenXR,
                    Ready = false,
                    Title = "Quest Link détecté, réglage à faire",
                    Advice = "Ouvrez l'application Meta Quest Link sur le PC → Paramètres → Général, " +
                             "puis cliquez sur « Définir Meta Quest Link comme runtime OpenXR actif »."
                };
            }

            // 3) SteamVR (Steam Link, ou autre casque)
            if (steamVrOn)
                return Ok(Connection.SteamVR, xr == XrKind.SteamVR ? VrRuntime.OpenXR : VrRuntime.OpenVR, "SteamVR détecté (Steam Link)");

            // 4) Rien
            return new HeadsetStatus
            {
                Connection = Connection.None,
                Runtime = VrRuntime.OpenXR,
                Ready = false,
                Title = "Aucun casque détecté",
                Advice = "Allumez votre Quest 3 et connectez-le au PC avec l'une de ces méthodes :\n" +
                         "• Câble Link ou Air Link : lancez l'application Meta Quest Link sur le PC.\n" +
                         "• Steam Link : lancez Steam Link dans le casque.\n" +
                         "• Virtual Desktop : lancez Virtual Desktop dans le casque.\n" +
                         "La détection se met à jour toute seule."
            };
        }

        static HeadsetStatus Ok(Connection c, VrRuntime r, string title) =>
            new HeadsetStatus { Connection = c, Runtime = r, Ready = true, Title = title, Advice = "" };
    }
}
