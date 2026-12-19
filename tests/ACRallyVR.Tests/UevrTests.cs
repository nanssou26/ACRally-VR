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
        public void ScriptCorrigeLaLuminositeEtCoupeLaGenerationDImages()
        {
            Assert.Contains("r.Streamline.DLSSG.Enable 0", Uevr.DefaultUserScript);
            Assert.Contains("r.FidelityFX.FI.Enabled 0", Uevr.DefaultUserScript);
        }

        [Fact]
        public void ScriptGardeLExpositionAutomatique() =>
            Assert.DoesNotContain("EyeAdaptation", Uevr.DefaultUserScript);

        [Fact]
        public void ScriptMisAJourDepuisLaV030() =>
            Assert.True(Uevr.ShouldWriteUserScript(
                "r.EyeAdaptationQuality 0\r\nr.Streamline.DLSSG.Enable 0\r\nr.FidelityFX.FI.Enabled 0\r\nr.HDR.EnableHDROutput 0\r\nr.Tonemapper.Sharpen 0.5\r\n"));

        [Fact]
        public void ScriptSupprimeLaLimiteDImages() =>
            Assert.Contains("t.MaxFPS 0", Uevr.DefaultUserScript);

        [Fact]
        public void ScriptMisAJourDepuisLaV032() =>
            Assert.True(Uevr.ShouldWriteUserScript(
                "r.Streamline.DLSSG.Enable 0\r\nr.FidelityFX.FI.Enabled 0\r\nr.HDR.EnableHDROutput 0\r\nr.Tonemapper.Sharpen 0.5\r\n"));

        [Fact]
        public void ScriptCoupeLeHDR() =>
            Assert.Contains("r.HDR.EnableHDROutput 0", Uevr.DefaultUserScript);

        [Fact]
        public void ScriptMisAJourDepuisLaV022() =>
            Assert.True(Uevr.ShouldWriteUserScript(
                "r.EyeAdaptationQuality 0\r\nr.Streamline.DLSSG.Enable 0\r\nr.FidelityFX.FI.Enabled 0\r\n"));

        [Fact]
        public void ScriptEcritSiAbsent() => Assert.True(Uevr.ShouldWriteUserScript(null));

        [Fact]
        public void ScriptMisAJourDepuisLAncienneVersion() =>
            Assert.True(Uevr.ShouldWriteUserScript("r.EyeAdaptationQuality 0\r\n"));

        [Fact]
        public void ScriptDejaAJour() =>
            Assert.False(Uevr.ShouldWriteUserScript(Uevr.DefaultUserScript.Replace("\r\n", "\n")));

        [Fact]
        public void ScriptModifieParLeJoueurConserve() =>
            Assert.False(Uevr.ShouldWriteUserScript("r.EyeAdaptationQuality 0\r\nstat fps\r\n"));

        [Fact]
        public void ConfigRemplaceLesValeursExistantes()
        {
            // Extrait du vrai config.txt d'UEVR nightly 01143.
            var cfg = "FrameworkConfig_MenuOpen=true\r\nFrameworkConfig_RememberMenuState=false\r\n" +
                      "OpenXR_ResolutionScale=1.300000\r\nVR_RecenterViewKey=-1\r\nVR_RenderingMethod=0\r\n";
            var result = Uevr.ApplyConfig(cfg, Uevr.AlwaysConfig(0x78));
            Assert.Equal("FrameworkConfig_MenuOpen=false\nFrameworkConfig_RememberMenuState=true\n" +
                         "OpenXR_ResolutionScale=1.300000\nVR_RecenterViewKey=120\nVR_RenderingMethod=0\n", result);
        }

        [Fact]
        public void ConfigCreeSiVide()
        {
            Assert.Equal("FrameworkConfig_MenuOpen=false\nFrameworkConfig_RememberMenuState=true\nVR_RecenterViewKey=-1\n",
                Uevr.ApplyConfig("", Uevr.AlwaysConfig(-1)));
        }

        [Fact]
        public void ConfigNeConfondPasLesClesProches()
        {
            var result = Uevr.ApplyConfig("FrameworkConfig_MenuOpenX=true\n",
                new[] { new System.Collections.Generic.KeyValuePair<string, string>("FrameworkConfig_MenuOpen", "false") });
            Assert.Equal("FrameworkConfig_MenuOpenX=true\nFrameworkConfig_MenuOpen=false\n", result);
        }

        [Fact]
        public void ToucheRecentrerParDefautF9()
        {
            Assert.Equal(0x78, Uevr.DefaultRecenterKey);
            Assert.Contains(Uevr.RecenterKeys, k => k.Key == "F9" && k.Value == 0x78);
            Assert.Equal(-1, Uevr.RecenterKeys[0].Value);   // « Aucune » en premier
        }

        [Fact]
        public void NeTouchePlusALaResolution()
        {
            Assert.DoesNotContain(Uevr.DefaultConfig, kv => kv.Key == "OpenXR_ResolutionScale");
        }

        [Fact]
        public void AnnuleLaResolution80PourcentDesAnciennesVersions()
        {
            Assert.Equal("A=1\nOpenXR_ResolutionScale=1.000000\n",
                Uevr.UndoOldResolutionScale("A=1\r\nOpenXR_ResolutionScale=0.800000\r\n"));
        }

        [Fact]
        public void GardeLaResolutionChoisieParLeJoueur()
        {
            Assert.Equal("OpenXR_ResolutionScale=1.200000\n",
                Uevr.UndoOldResolutionScale("OpenXR_ResolutionScale=1.200000\n"));
        }

        [Fact]
        public void ScriptAjouteUnPeuDeNettete() =>
            Assert.Contains("r.Tonemapper.Sharpen 0.5", Uevr.DefaultUserScript);

        [Fact]
        public void ScriptMisAJourDepuisLaV023() =>
            Assert.True(Uevr.ShouldWriteUserScript(
                "r.EyeAdaptationQuality 0\r\nr.Streamline.DLSSG.Enable 0\r\nr.FidelityFX.FI.Enabled 0\r\nr.HDR.EnableHDROutput 0\r\n"));

        [Fact]
        public void UtiliseLaVersionNightly()
        {
            Assert.Contains("UEVR-nightly", Uevr.LatestReleaseApi);
        }

        [Fact]
        public void LitLaReponseNightlyEnMinuscules()
        {
            const string json = @"{""tag_name"":""nightly-01143-4ee5c6b6162dee2291fc75f9dfc57667f6d45a2d"",""assets"":[
                {""name"":""uevr.zip"",""browser_download_url"":""https://github.com/praydog/UEVR-nightly/releases/download/nightly-01143-4ee5/uevr.zip""},
                {""name"":""uevr.zip.sha256"",""browser_download_url"":""https://github.com/praydog/UEVR-nightly/releases/download/nightly-01143-4ee5/uevr.zip.sha256""}]}";
            Assert.True(Uevr.TryParseRelease(json, out var v, out var url));
            Assert.EndsWith("/uevr.zip", url);
            Assert.Equal("nightly 01143", Uevr.ShortVersion(v));
        }

        [Fact]
        public void VersionStableAfficheeTelleQuelle()
        {
            Assert.Equal("1.05", Uevr.ShortVersion("1.05"));
        }

        [Fact]
        public void LitLEmpreinteSha256()
        {
            // Contenu réel du fichier uevr.zip.sha256 (majuscules + retour à la ligne Windows).
            Assert.Equal("4cd6932d1d01168178aef70499d40b101ea6f19868cf76099d8e0087ef8dc6d8",
                Uevr.ParseSha256("4CD6932D1D01168178AEF70499D40B101EA6F19868CF76099D8E0087EF8DC6D8\r\n"));
            Assert.Null(Uevr.ParseSha256("rien"));
        }

        // ---------- Pré-réglages graphiques ----------

        [Fact]
        public void MesReglagesNeTouchePasALaQualite()
        {
            Assert.Equal(Uevr.DefaultUserScript, Uevr.UserScript(GraphicsPreset.Mine));
            Assert.DoesNotContain("sg.", Uevr.UserScript(GraphicsPreset.Mine));
        }

        [Theory]
        [InlineData(GraphicsPreset.Low, "sg.ShadowQuality 1")]
        [InlineData(GraphicsPreset.Medium, "sg.ShadowQuality 2")]
        [InlineData(GraphicsPreset.High, "sg.ShadowQuality 3")]
        public void PreReglageAjouteLesNiveaux(GraphicsPreset p, string line)
        {
            var script = Uevr.UserScript(p);
            Assert.StartsWith(Uevr.DefaultUserScript, script);
            Assert.Contains(line + "\r\n", script);
        }

        [Fact]
        public void NiveauxCroissants()
        {
            var low = Uevr.PresetLevels(GraphicsPreset.Low);
            var mid = Uevr.PresetLevels(GraphicsPreset.Medium);
            var high = Uevr.PresetLevels(GraphicsPreset.High);
            for (var i = 0; i < low.Length; i++)
            {
                Assert.True(low[i].Value <= mid[i].Value && mid[i].Value <= high[i].Value, low[i].Key);
                Assert.InRange(low[i].Value, 0, 3);
                Assert.InRange(high[i].Value, 0, 3);
            }
        }

        [Fact]
        public void ChangerDePreReglageReecritLeScript()
        {
            Assert.True(Uevr.ShouldWriteUserScript(Uevr.UserScript(GraphicsPreset.High), GraphicsPreset.Low));
            Assert.False(Uevr.ShouldWriteUserScript(Uevr.UserScript(GraphicsPreset.Low), GraphicsPreset.Low));
            Assert.False(Uevr.ShouldWriteUserScript(Uevr.UserScript(GraphicsPreset.Low) + "stat fps\r\n", GraphicsPreset.Low));
        }
    }
}
