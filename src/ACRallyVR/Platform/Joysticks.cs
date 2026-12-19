using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ACRallyVR.Core;

namespace ACRallyVR.Platform
{
    /// <summary>
    /// Lecture des volants / manettes avec l'API Windows classique (winmm : 16 appareils,
    /// 32 boutons) et envoi de la touche de recentrage quand le bouton choisi est enfoncé.
    /// </summary>
    public static class Joysticks
    {
        const int JOYERR_NOERROR = 0;
        const uint JOY_RETURNBUTTONS = 0x80;

        [StructLayout(LayoutKind.Sequential)]
        struct JOYINFOEX
        {
            public uint dwSize, dwFlags, dwXpos, dwYpos, dwZpos, dwRpos, dwUpos, dwVpos,
                        dwButtons, dwButtonNumber, dwPOV, dwReserved1, dwReserved2;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct JOYCAPS
        {
            public ushort wMid, wPid;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szPname;
            public uint wXmin, wXmax, wYmin, wYmax, wZmin, wZmax, wNumButtons, wPeriodMin, wPeriodMax,
                        wRmin, wRmax, wUmin, wUmax, wVmin, wVmax, wCaps, wMaxAxes, wNumAxes, wMaxButtons;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szRegKey;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szOEMVxD;
        }

        [DllImport("winmm.dll")] static extern int joyGetPosEx(uint id, ref JOYINFOEX info);
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] static extern int joyGetDevCapsW(UIntPtr id, ref JOYCAPS caps, uint size);
        [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
        [DllImport("user32.dll")] static extern uint MapVirtualKey(uint code, uint mapType);

        /// <summary>Boutons enfoncés de l'appareil (bit 0 = bouton 1), ou null s'il n'est pas branché.</summary>
        public static uint? ReadButtons(int device)
        {
            var info = new JOYINFOEX { dwSize = (uint)Marshal.SizeOf(typeof(JOYINFOEX)), dwFlags = JOY_RETURNBUTTONS };
            try { return joyGetPosEx((uint)device, ref info) == JOYERR_NOERROR ? info.dwButtons : (uint?)null; }
            catch (Exception) { return null; }
        }

        public static string DeviceName(int device)
        {
            var caps = new JOYCAPS();
            try
            {
                return joyGetDevCapsW((UIntPtr)device, ref caps, (uint)Marshal.SizeOf(typeof(JOYCAPS))) == JOYERR_NOERROR
                    ? (caps.szPname ?? "").Trim() : "";
            }
            catch (Exception) { return ""; }
        }

        /// <summary>Appareils branchés : numéro → boutons enfoncés actuellement.</summary>
        public static Dictionary<int, uint> ReadAll()
        {
            var d = new Dictionary<int, uint>();
            for (var i = 0; i < 16; i++)
            {
                var b = ReadButtons(i);
                if (b.HasValue) d[i] = b.Value;
            }
            return d;
        }

        /// <summary>Retrouve l'appareil enregistré (par son nom si son numéro a changé).</summary>
        public static int Resolve(WheelBinding binding)
        {
            if (!string.IsNullOrEmpty(binding.Name))
            {
                if (ReadButtons(binding.Device).HasValue && DeviceName(binding.Device) == binding.Name) return binding.Device;
                for (var i = 0; i < 16; i++)
                    if (ReadButtons(i).HasValue && DeviceName(i) == binding.Name) return i;
            }
            return binding.Device;
        }

        /// <summary>Simule un appui sur une touche du clavier (lu par UEVR).</summary>
        public static void TapKey(int vk)
        {
            var scan = (byte)MapVirtualKey((uint)vk, 0);
            keybd_event((byte)vk, scan, 0, UIntPtr.Zero);
            Thread.Sleep(40);
            keybd_event((byte)vk, scan, 2 /* KEYEVENTF_KEYUP */, UIntPtr.Zero);
        }

        /// <summary>
        /// Tant que le jeu tourne : bouton du volant enfoncé → touche de recentrage envoyée.
        /// </summary>
        public static Task WatchWhile(WheelBinding binding, int vk, Func<bool> keepGoing)
        {
            return Task.Run(() =>
            {
                var device = Resolve(binding);
                AppFolders.WriteLog("Bouton de recentrage : appareil " + device + " (" + DeviceName(device) + "), bouton " + binding.Button);
                var wasDown = false;
                while (keepGoing())
                {
                    var b = ReadButtons(device);
                    var down = b.HasValue && WheelBinding.IsDown(b.Value, binding.Button);
                    if (down && !wasDown)
                    {
                        TapKey(vk);
                        AppFolders.WriteLog("Recentrage demandé depuis le volant");
                    }
                    wasDown = down;
                    Thread.Sleep(b.HasValue ? 15 : 1000);   // appareil débranché : on réessaie doucement
                    if (!b.HasValue) device = Resolve(binding);
                }
            });
        }
    }
}
