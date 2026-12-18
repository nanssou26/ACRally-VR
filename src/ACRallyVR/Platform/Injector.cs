using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace ACRallyVR.Platform
{
    /// <summary>
    /// Charge une DLL dans le processus du jeu (méthode classique LoadLibraryW à distance,
    /// la même que l'injecteur officiel d'UEVR et que Chihuahua).
    /// </summary>
    public static class Injector
    {
        const uint PROCESS_ALL_ACCESS = 0x1F0FFF;
        const uint MEM_COMMIT = 0x1000, MEM_RESERVE = 0x2000, MEM_RELEASE = 0x8000;
        const uint PAGE_READWRITE = 0x04;
        const uint DONT_RESOLVE_DLL_REFERENCES = 0x01;

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr proc, IntPtr addr, UIntPtr size, uint type, uint protect);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualFreeEx(IntPtr proc, IntPtr addr, UIntPtr size, uint type);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr proc, IntPtr addr, byte[] buffer, UIntPtr size, out UIntPtr written);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr CreateRemoteThread(IntPtr proc, IntPtr attr, UIntPtr stack, IntPtr start, IntPtr param, uint flags, IntPtr tid);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern uint WaitForSingleObject(IntPtr handle, uint ms);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool CloseHandle(IntPtr handle);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr GetModuleHandle(string name);
        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        static extern IntPtr GetProcAddress(IntPtr module, string name);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr LoadLibraryEx(string path, IntPtr file, uint flags);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FreeLibrary(IntPtr module);

        /// <summary>Vrai si la DLL est déjà chargée dans le jeu.</summary>
        public static bool IsLoaded(Process game, string dllName) => FindModule(game, dllName) != IntPtr.Zero;

        /// <summary>Charge la DLL dans le jeu. Lève une exception claire en cas d'échec.</summary>
        public static void Inject(Process game, string dllPath)
        {
            if (!File.Exists(dllPath)) throw new FileNotFoundException("Fichier introuvable : " + dllPath);
            var handle = Open(game);
            try
            {
                var bytes = Encoding.Unicode.GetBytes(dllPath + "\0");
                var size = (UIntPtr)bytes.Length;
                var remote = VirtualAllocEx(handle, IntPtr.Zero, size, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                if (remote == IntPtr.Zero) throw Fail("VirtualAllocEx");
                try
                {
                    if (!WriteProcessMemory(handle, remote, bytes, size, out _)) throw Fail("WriteProcessMemory");
                    // kernel32 est chargé à la même adresse dans tous les processus d'une session.
                    var loadLibrary = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryW");
                    RunRemote(handle, loadLibrary, remote, 15000);
                }
                finally { VirtualFreeEx(handle, remote, UIntPtr.Zero, MEM_RELEASE); }
            }
            finally { CloseHandle(handle); }

            if (!IsLoaded(game, Path.GetFileName(dllPath)))
                throw new Exception("Le jeu n'a pas chargé " + Path.GetFileName(dllPath) + " (antivirus ?)");
        }

        /// <summary>Appelle une fonction exportée (sans argument) d'une DLL déjà chargée dans le jeu.</summary>
        public static void CallExport(Process game, string dllPath, string export)
        {
            var remoteBase = FindModule(game, Path.GetFileName(dllPath));
            if (remoteBase == IntPtr.Zero) throw new Exception(Path.GetFileName(dllPath) + " n'est pas chargé dans le jeu");

            // Adresse de la fonction = base distante + décalage lu dans une copie locale (sans l'exécuter).
            var local = LoadLibraryEx(dllPath, IntPtr.Zero, DONT_RESOLVE_DLL_REFERENCES);
            if (local == IntPtr.Zero) throw Fail("LoadLibraryEx");
            long offset;
            try
            {
                var fn = GetProcAddress(local, export);
                if (fn == IntPtr.Zero) throw new Exception("Fonction « " + export + " » absente de " + Path.GetFileName(dllPath));
                offset = fn.ToInt64() - local.ToInt64();
            }
            finally { FreeLibrary(local); }

            var handle = Open(game);
            try { RunRemote(handle, new IntPtr(remoteBase.ToInt64() + offset), IntPtr.Zero, 5000); }
            finally { CloseHandle(handle); }
        }

        static IntPtr Open(Process game)
        {
            var h = OpenProcess(PROCESS_ALL_ACCESS, false, game.Id);
            if (h == IntPtr.Zero) throw Fail("OpenProcess");
            return h;
        }

        static void RunRemote(IntPtr handle, IntPtr start, IntPtr param, uint timeoutMs)
        {
            var thread = CreateRemoteThread(handle, IntPtr.Zero, UIntPtr.Zero, start, param, 0, IntPtr.Zero);
            if (thread == IntPtr.Zero) throw Fail("CreateRemoteThread");
            WaitForSingleObject(thread, timeoutMs);
            CloseHandle(thread);
        }

        static IntPtr FindModule(Process game, string dllName)
        {
            try
            {
                game.Refresh();
                var m = game.Modules.Cast<ProcessModule>()
                    .FirstOrDefault(x => x.ModuleName.Equals(dllName, StringComparison.OrdinalIgnoreCase));
                return m?.BaseAddress ?? IntPtr.Zero;
            }
            catch (Exception) { return IntPtr.Zero; }
        }

        static Exception Fail(string what) =>
            new Exception(what + " a échoué : " + new Win32Exception(Marshal.GetLastWin32Error()).Message);
    }
}
