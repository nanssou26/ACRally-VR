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
            Assert.Equal(VrRuntime.OpenXR, s.Runtime);
            Assert.True(s.Ready);
            Assert.Equal("", s.Advice);
        }

        [Fact]
        public void VirtualDesktopSansVDXRDonneUnConseil()
        {
            var s = HeadsetLogic.Detect(new[] { "VirtualDesktop.Server", "OVRServer_x64" }, MetaXr);
            Assert.Equal(Connection.VirtualDesktop, s.Connection);
            Assert.True(s.Ready);
            Assert.Contains("VDXR", s.Advice);
        }

        [Fact]
        public void QuestLinkAvecRuntimeMeta()
        {
            var s = HeadsetLogic.Detect(new[] { "OVRServer_x64" }, MetaXr);
            Assert.Equal(Connection.MetaLink, s.Connection);
            Assert.Equal(VrRuntime.OpenXR, s.Runtime);
            Assert.True(s.Ready);
        }

        [Fact]
        public void QuestLinkAvecSteamVRPasseParOpenVR()
        {
            var s = HeadsetLogic.Detect(new[] { "ovrserver_x64", "vrserver" }, SteamXr);
            Assert.Equal(Connection.MetaLink, s.Connection);
            Assert.Equal(VrRuntime.OpenVR, s.Runtime);
            Assert.True(s.Ready);
        }

        [Fact]
        public void QuestLinkSansRuntimeExpliqueLeReglage()
        {
            var s = HeadsetLogic.Detect(new[] { "OVRServer_x64" }, SteamXr);
            Assert.Equal(Connection.MetaLink, s.Connection);
            Assert.False(s.Ready);
            Assert.Contains("runtime OpenXR actif", s.Advice);
        }

        [Fact]
        public void SteamLinkViaSteamVR()
        {
            var s = HeadsetLogic.Detect(new[] { "vrserver", "vrcompositor" }, SteamXr);
            Assert.Equal(Connection.SteamVR, s.Connection);
            Assert.Equal(VrRuntime.OpenXR, s.Runtime);
            Assert.True(s.Ready);
        }

        [Fact]
        public void SteamVRSansRuntimeOpenXRSteamPasseParOpenVR()
        {
            var s = HeadsetLogic.Detect(new[] { "vrserver" }, null);
            Assert.Equal(VrRuntime.OpenVR, s.Runtime);
            Assert.True(s.Ready);
        }
    }
}
