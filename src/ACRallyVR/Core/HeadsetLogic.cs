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
        Pico,       // Pico Connect / Streaming Assistant (non testé)
        Pimax,      // Pimax Play (non testé)
        SteamVR     // SteamVR : Steam Link, Valve Index, HTC Vive, Bigscreen…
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
        // Noms relevés dans Chihuahua et la documentation des éditeurs : non vérifiés sur un vrai casque.
        public static readonly string[] PicoProcesses = { "PICO Connect", "Streaming Assistant", "PicoStreamingAssistant" };
        public static readonly string[] PimaxProcesses = { "PimaxClient", "Pimax Play", "PiService", "pi_server" };

        public enum XrKind { Unknown, VirtualDesktop, Meta, Pico, Pimax, SteamVR }

        /// <summary>Reconnaît le runtime OpenXR actif d'après son fichier .json.</summary>
        public static XrKind ClassifyOpenXrRuntime(string activeRuntimePath)
        {
            if (string.IsNullOrEmpty(activeRuntimePath)) return XrKind.Unknown;
            var p = activeRuntimePath.Replace('/', '\\');
            var file = p.Substring(p.LastIndexOf('\\') + 1).ToLowerInvariant();
            var full = p.ToLowerInvariant();
            if (file.StartsWith("virtualdesktop") || full.Contains("\\virtual desktop")) return XrKind.VirtualDesktop;
            if (file.StartsWith("oculus") || file.StartsWith("meta") || full.Contains("\\oculus\\")) return XrKind.Meta;
            if (file.Contains("pico") || full.Contains("\\pico")) return XrKind.Pico;
            if (file.Contains("pimax") || full.Contains("\\pimax")) return XrKind.Pimax;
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
            else if (MetaLinkProcesses.Any(procs.Contains)) { c = Connection.MetaLink; name = Strings.T("hs.name.link"); }
            else if (PicoProcesses.Any(procs.Contains)) { c = Connection.Pico; name = "Pico Connect"; }
            else if (PimaxProcesses.Any(procs.Contains)) { c = Connection.Pimax; name = "Pimax Play"; }
            else if (steamVrOn) { c = Connection.SteamVR; name = Strings.T("hs.name.steamvr"); }
            else return NoHeadset();

            if (steamVrOn) return Ok(c, Strings.F("hs.via.steamvr", name));
            return NeedsSetting(c, Strings.F("hs.steamvr.closed", name), Strings.T("hs.steamvr.help"));
        }

        /// <summary>Mode OpenXR : chaque branchement doit avoir SON runtime OpenXR actif.</summary>
        static HeadsetStatus DetectOpenXR(HashSet<string> procs, XrKind xr)
        {

            // 1) Virtual Desktop (prioritaire : c'est lui qui transmet l'image s'il est lancé)
            if (procs.Contains(VirtualDesktopProcess))
            {
                if (xr == XrKind.VirtualDesktop)
                    return Ok(Connection.VirtualDesktop, Strings.T("hs.vd"));
                return NeedsSetting(Connection.VirtualDesktop, Strings.T("hs.vd.setup"), Strings.T("hs.vd.help"));
            }

            // 2) Application Meta Quest Link (câble ou Air Link)
            if (MetaLinkProcesses.Any(procs.Contains))
            {
                if (xr == XrKind.Meta)
                    return Ok(Connection.MetaLink, Strings.T("hs.link"));
                return NeedsSetting(Connection.MetaLink, Strings.T("hs.link.setup"), Strings.T("hs.link.help"));
            }

            // 3) Pico Connect (non testé) : son propre runtime OpenXR, ou celui de SteamVR
            if (PicoProcesses.Any(procs.Contains))
            {
                if (xr == XrKind.Pico || xr == XrKind.SteamVR)
                    return Ok(Connection.Pico, Strings.T("hs.pico"));
                return NeedsSetting(Connection.Pico, Strings.T("hs.pico.setup"), Strings.T("hs.pico.help"));
            }

            // 4) Pimax Play (non testé) : runtime OpenXR de Pimax, ou celui de SteamVR
            if (PimaxProcesses.Any(procs.Contains))
            {
                if (xr == XrKind.Pimax || xr == XrKind.SteamVR)
                    return Ok(Connection.Pimax, Strings.T("hs.pimax"));
                return NeedsSetting(Connection.Pimax, Strings.T("hs.pimax.setup"), Strings.T("hs.pimax.help"));
            }

            // 5) SteamVR : Steam Link, Valve Index, HTC Vive… On utilise son mode OpenXR.
            if (SteamVRProcesses.Any(procs.Contains))
            {
                if (xr == XrKind.SteamVR)
                    return Ok(Connection.SteamVR, Strings.T("hs.steamvr"));
                return NeedsSetting(Connection.SteamVR, Strings.T("hs.steamvr.setup"), Strings.T("hs.steamlink.help"));
            }

            return NoHeadset();
        }

        static HeadsetStatus NoHeadset()
        {
            return new HeadsetStatus
            {
                Connection = Connection.None,
                Ready = false,
                Title = Strings.T("hs.none"),
                Advice = Strings.T("hs.none.help")
            };
        }

        static HeadsetStatus NeedsSetting(Connection c, string title, string advice) =>
            new HeadsetStatus { Connection = c, Ready = false, Title = title, Advice = advice };

        static HeadsetStatus Ok(Connection c, string title) =>
            new HeadsetStatus { Connection = c, Ready = true, Title = title, Advice = "" };
    }
}
