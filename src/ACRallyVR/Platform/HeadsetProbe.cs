using System;
using System.Diagnostics;
using System.Linq;
using ACRallyVR.Core;
using Microsoft.Win32;

namespace ACRallyVR.Platform
{
    /// <summary>Lit l'état réel du PC (programmes ouverts, runtime OpenXR) pour HeadsetLogic.</summary>
    public static class HeadsetProbe
    {
        public static HeadsetStatus Check(VrMode mode)
        {
            string[] names;
            try { names = Process.GetProcesses().Select(p => p.ProcessName).ToArray(); }
            catch (Exception) { names = new string[0]; }
            return HeadsetLogic.Detect(names, ActiveOpenXrRuntime(), mode);
        }

        /// <summary>Chemin du runtime OpenXR choisi dans Windows (ou null).</summary>
        public static string ActiveOpenXrRuntime()
        {
            var env = Environment.GetEnvironmentVariable("XR_RUNTIME_JSON");
            if (!string.IsNullOrEmpty(env)) return env;
            try
            {
                using (var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                using (var key = hklm.OpenSubKey(@"SOFTWARE\Khronos\OpenXR\1"))
                    return key?.GetValue("ActiveRuntime") as string;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
