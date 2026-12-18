using ACRallyVR.Core;
using Xunit;

namespace ACRallyVR.Tests
{
    public class SteamLibraryTests
    {
        const string LibraryFolders = @"""libraryfolders""
{
	""0""
	{
		""path""		""C:\\Program Files (x86)\\Steam""
		""label""		""""
		""apps""
		{
			""228980""		""123""
		}
	}
	""1""
	{
		""path""		""D:\\SteamLibrary""
		""apps""
		{
			""3917090""		""456""
		}
	}
}";

        [Fact]
        public void LitToutesLesBibliotheques()
        {
            var libs = SteamLibrary.ParseLibraryFolders(LibraryFolders);
            Assert.Equal(new[] { @"C:\Program Files (x86)\Steam", @"D:\SteamLibrary" }, libs);
        }

        [Fact]
        public void BibliothequeVideOuNulle()
        {
            Assert.Empty(SteamLibrary.ParseLibraryFolders(""));
            Assert.Empty(SteamLibrary.ParseLibraryFolders(null));
        }

        [Fact]
        public void LitLeDossierDuJeu()
        {
            const string acf = @"""AppState""
{
	""appid""		""3917090""
	""name""		""Assetto Corsa Rally""
	""installdir""		""Assetto Corsa Rally""
}";
            Assert.Equal("Assetto Corsa Rally", SteamLibrary.ParseInstallDir(acf));
            Assert.Null(SteamLibrary.ParseInstallDir("{}"));
        }

        [Fact]
        public void ChoisitLExecutableShipping()
        {
            var exes = new[]
            {
                @"D:\G\ACR\ACR.exe",
                @"D:\G\ACR\Engine\Binaries\Win64\CrashReportClient.exe",
                @"D:\G\ACR\ACR\Binaries\Win64\ACR-Win64-Shipping.exe",
                @"D:\G\ACR\_CommonRedist\vc_redist.x64.exe",
            };
            Assert.Equal(@"D:\G\ACR\ACR\Binaries\Win64\ACR-Win64-Shipping.exe", SteamLibrary.PickGameExecutable(exes));
        }

        [Fact]
        public void SansShippingPrendLeLanceurALaRacine()
        {
            var exes = new[]
            {
                @"D:\G\ACR\Engine\Binaries\Win64\CrashReportClient.exe",
                @"D:\G\ACR\Tools\Sub\helper.exe",
                @"D:\G\ACR\ACR.exe",
            };
            Assert.Equal(@"D:\G\ACR\ACR.exe", SteamLibrary.PickGameExecutable(exes));
        }

        [Fact]
        public void CasReelAssettoCorsaRally()
        {
            // Relevé sur un vrai PC le 2026-12-18.
            var root = @"d:\programmes\steam\steamapps\common\Assetto Corsa Rally";
            var exes = new[]
            {
                root + @"\Engine\Binaries\Win64\CrashReportClient.exe",
                root + @"\Engine\Binaries\Win64\EpicWebHelper.exe",
                root + @"\acr\Binaries\Win64\acr.exe",
            };
            Assert.Equal(root + @"\acr\Binaries\Win64\acr.exe", SteamLibrary.PickGameExecutable(exes));
        }

        [Fact]
        public void PrefereBinariesWin64AuLanceurRacine()
        {
            var exes = new[] { @"D:\G\ACR\launcher.exe", @"D:\G\ACR\acr\Binaries\Win64\acr.exe" };
            Assert.Equal(@"D:\G\ACR\acr\Binaries\Win64\acr.exe", SteamLibrary.PickGameExecutable(exes));
        }

        [Fact]
        public void AucunExecutable()
        {
            Assert.Null(SteamLibrary.PickGameExecutable(new string[0]));
        }
    }
}
