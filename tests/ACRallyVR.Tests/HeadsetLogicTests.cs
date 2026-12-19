using ACRallyVR.Core;
using Xunit;

namespace ACRallyVR.Tests
{
    public class HeadsetLogicTests
    {
        const string MetaXr = @"C:\Program Files\Oculus\Support\oculus-runtime\oculus_openxr_64.json";
        const string SteamXr = @"C:\Program Files (x86)\Steam\steamapps\common\SteamVR\steamxr_win64.json";
        const string VdXr = @"C:\Program Files\Virtual Desktop Streamer\OpenXR\virtualdesktop-openxr.json";

        [Theory]
        [InlineData(MetaXr, HeadsetLogic.XrKind.Meta)]
        [InlineData(SteamXr, HeadsetLogic.XrKind.SteamVR)]
        [InlineData(VdXr, HeadsetLogic.XrKind.VirtualDesktop)]
        [InlineData("", HeadsetLogic.XrKind.Unknown)]
        [InlineData(null, HeadsetLogic.XrKind.Unknown)]
        public void ReconnaitLeRuntimeOpenXR(string path, HeadsetLogic.XrKind expected)
        {
            Assert.Equal(expected, HeadsetLogic.ClassifyOpenXrRuntime(path));
        }

        [Fact]
        public void RienDeLance()
        {
            var s = HeadsetLogic.Detect(new[] { "explorer", "steam" }, MetaXr);
            Assert.Equal(Connection.None, s.Connection);
            Assert.False(s.Ready);
            Assert.False(string.IsNullOrEmpty(s.Advice));
        }

        [Fact]
        public void VirtualDesktopAvecVDXR()
        {
            var s = HeadsetLogic.Detect(new[] { "VirtualDesktop.Server" }, VdXr);
            Assert.Equal(Connection.VirtualDesktop, s.Connection);
            Assert.True(s.Ready);
            Assert.Equal("", s.Advice);
        }

        [Theory]
        [InlineData(MetaXr)]
        [InlineData(SteamXr)]
        [InlineData(null)]
        public void VirtualDesktopSansVDXRDemandeLeReglage(string xr)
        {
            var s = HeadsetLogic.Detect(new[] { "VirtualDesktop.Server", "OVRServer_x64", "vrserver" }, xr);
            Assert.Equal(Connection.VirtualDesktop, s.Connection);
            Assert.False(s.Ready);
            Assert.Contains("VDXR", s.Advice);
        }

        [Fact]
        public void QuestLinkAvecRuntimeMeta()
        {
            var s = HeadsetLogic.Detect(new[] { "OVRServer_x64" }, MetaXr);
            Assert.Equal(Connection.MetaLink, s.Connection);
            Assert.True(s.Ready);
        }

        [Fact]
        public void QuestLinkNePassePasParSteamVR()
        {
            // Même si SteamVR est ouvert, Quest Link doit utiliser le runtime OpenXR de Meta.
            var s = HeadsetLogic.Detect(new[] { "ovrserver_x64", "vrserver" }, SteamXr);
            Assert.Equal(Connection.MetaLink, s.Connection);
            Assert.False(s.Ready);
            Assert.Contains("runtime OpenXR actif", s.Advice);
        }

        [Fact]
        public void SteamLinkEnModeOpenXR()
        {
            var s = HeadsetLogic.Detect(new[] { "vrserver", "vrcompositor" }, SteamXr);
            Assert.Equal(Connection.SteamVR, s.Connection);
            Assert.True(s.Ready);
        }

        [Fact]
        public void SteamLinkSansRuntimeOpenXRSteamDemandeLeReglage()
        {
            var s = HeadsetLogic.Detect(new[] { "vrserver" }, MetaXr);
            Assert.Equal(Connection.SteamVR, s.Connection);
            Assert.False(s.Ready);
            Assert.Contains("OpenXR", s.Advice);
        }

        // ---------- Mode SteamVR (au choix du joueur) ----------

        [Fact]
        public void ModeParDefautOpenXR()
        {
            Assert.Equal(VrMode.OpenXR, HeadsetLogic.Detect(new[] { "OVRServer_x64" }, MetaXr).Mode);
        }

        [Fact]
        public void SteamVRAvecQuestLinkEtSteamVROuvert()
        {
            var s = HeadsetLogic.Detect(new[] { "OVRServer_x64", "vrserver" }, MetaXr, VrMode.SteamVR);
            Assert.Equal(VrMode.SteamVR, s.Mode);
            Assert.Equal(Connection.MetaLink, s.Connection);
            Assert.True(s.Ready);
        }

        [Fact]
        public void SteamVRFermeDemandeDeLeLancer()
        {
            var s = HeadsetLogic.Detect(new[] { "VirtualDesktop.Server" }, VdXr, VrMode.SteamVR);
            Assert.Equal(Connection.VirtualDesktop, s.Connection);
            Assert.False(s.Ready);
            Assert.Contains("SteamVR", s.Advice);
        }

        [Fact]
        public void SteamVRSansCasque()
        {
            var s = HeadsetLogic.Detect(new[] { "explorer" }, null, VrMode.SteamVR);
            Assert.Equal(Connection.None, s.Connection);
            Assert.False(s.Ready);
        }

        [Fact]
        public void SteamLinkEnModeSteamVR()
        {
            var s = HeadsetLogic.Detect(new[] { "vrserver" }, null, VrMode.SteamVR);
            Assert.Equal(Connection.SteamVR, s.Connection);
            Assert.True(s.Ready);
        }

        // ---------- Autres casques (non testés en vrai) ----------

        [Fact]
        public void PicoConnectAvecRuntimeSteamVR()
        {
            var s = HeadsetLogic.Detect(new[] { "PICO Connect", "vrserver" }, SteamXr);
            Assert.Equal(Connection.Pico, s.Connection);
            Assert.True(s.Ready);
        }

        [Fact]
        public void PicoConnectAvecSonPropreRuntime()
        {
            var s = HeadsetLogic.Detect(new[] { "Streaming Assistant" }, @"C:\Program Files\PICO Connect\openxr\pico_openxr.json");
            Assert.Equal(Connection.Pico, s.Connection);
            Assert.True(s.Ready);
        }

        [Fact]
        public void PicoConnectSansRuntimeDemandeLeReglage()
        {
            var s = HeadsetLogic.Detect(new[] { "PICO Connect" }, MetaXr);
            Assert.Equal(Connection.Pico, s.Connection);
            Assert.False(s.Ready);
        }

        [Fact]
        public void PimaxPlayAvecSonRuntime()
        {
            var s = HeadsetLogic.Detect(new[] { "PimaxClient" }, @"C:\Program Files\Pimax\Runtime\pimax_openxr.json");
            Assert.Equal(Connection.Pimax, s.Connection);
            Assert.True(s.Ready);
        }

        [Fact]
        public void PimaxPlaySansRuntimeDemandeLeReglage()
        {
            var s = HeadsetLogic.Detect(new[] { "PimaxClient" }, null);
            Assert.Equal(Connection.Pimax, s.Connection);
            Assert.False(s.Ready);
        }

        [Fact]
        public void IndexOuViveViaSteamVRNeDitPlusSteamLink()
        {
            var s = HeadsetLogic.Detect(new[] { "vrserver", "vrcompositor" }, SteamXr);
            Assert.Equal(Connection.SteamVR, s.Connection);
            Assert.StartsWith("SteamVR", s.Title);
        }

        [Fact]
        public void PicoEnModeSteamVR()
        {
            var s = HeadsetLogic.Detect(new[] { "PICO Connect", "vrserver" }, null, VrMode.SteamVR);
            Assert.Equal(Connection.Pico, s.Connection);
            Assert.True(s.Ready);
        }

        [Theory]
        [InlineData(@"C:\Program Files\PICO Connect\pico_openxr.json", HeadsetLogic.XrKind.Pico)]
        [InlineData(@"C:\Pimax\pimax-openxr.json", HeadsetLogic.XrKind.Pimax)]
        public void ReconnaitLesRuntimesPicoEtPimax(string path, HeadsetLogic.XrKind expected) =>
            Assert.Equal(expected, HeadsetLogic.ClassifyOpenXrRuntime(path));
    }
}
