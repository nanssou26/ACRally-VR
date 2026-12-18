using ACRallyVR.Core;
using Xunit;

namespace ACRallyVR.Tests
{
    public class UevrTests
    {
        [Fact]
        public void OrdreInjectionOpenXR()
        {
            Assert.Equal(new[] { "UEVRPluginNullifier.dll", "openxr_loader.dll", "UEVRBackend.dll" },
                         Uevr.InjectionOrder(VrMode.OpenXR));
        }

        [Fact]
        public void OrdreInjectionSteamVR()
        {
            Assert.Equal(new[] { "UEVRPluginNullifier.dll", "openvr_api.dll", "UEVRBackend.dll" },
                         Uevr.InjectionOrder(VrMode.SteamVR));
        }

        [Fact]
        public void LitLaReponseGitHub()
        {
            const string json = @"{""url"":""x"",""tag_name"": ""1.05"",""assets"":[
                {""name"":""UEVR.zip"",""browser_download_url"":""https://github.com/praydog/UEVR/releases/download/1.05/UEVR.zip""},
                {""name"":""other.zip"",""browser_download_url"":""https://github.com/praydog/UEVR/releases/download/1.05/other.zip""}]}";
            Assert.True(Uevr.TryParseRelease(json, out var v, out var url));
            Assert.Equal("1.05", v);
            Assert.Equal("https://github.com/praydog/UEVR/releases/download/1.05/UEVR.zip", url);
        }

        [Fact]
        public void ReponseGitHubSansZip()
        {
            Assert.False(Uevr.TryParseRelease(@"{""tag_name"":""1.05"",""assets"":[]}", out _, out _));
            Assert.False(Uevr.TryParseRelease("", out _, out _));
        }

        [Fact]
        public void NomDuDossierDeReglages()
        {
            Assert.Equal("acr", Uevr.ProfileFolderName(@"d:\steam\steamapps\common\Assetto Corsa Rally\acr\Binaries\Win64\acr.exe"));
        }

        [Fact]
        public void ScriptCorrigeLaLuminosite()
        {
            Assert.Contains("r.EyeAdaptationQuality 0", Uevr.DefaultUserScript);
        }
    }
}
