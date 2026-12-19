using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ACRallyVR
{
    static class Program
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main()
        {
            // Texte net sur les écrans en 125 % / 150 %.
            try { SetProcessDPIAware(); } catch (Exception) { }
            Core.Strings.Lang = Platform.Settings.LoadLanguage();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
