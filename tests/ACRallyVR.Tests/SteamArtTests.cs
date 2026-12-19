using System.Collections.Generic;
using ACRallyVR.Core;
using Xunit;

namespace ACRallyVR.Tests
{
    public class SteamArtTests
    {
        static KeyValuePair<string, long> F(string p, long size) => new KeyValuePair<string, long>(p, size);
        const string Cache = @"C:\Steam\appcache\librarycache\";

        [Fact]
        public void AncienneDispositionDeSteam()
        {
            var files = new[]
            {
                F(Cache + "3917090_header.jpg", 50_000),
                F(Cache + "3917090_logo.png", 200_000),
                F(Cache + "244210_logo.png", 999_999),
            };
            Assert.Equal(Cache + "3917090_logo.png", SteamArt.PickLogo(files, "3917090"));
        }

        [Fact]
        public void NouvelleDispositionDeSteam()
        {
            var files = new[]
            {
                F(Cache + @"3917090\header.jpg", 50_000),
                F(Cache + @"3917090\def456\logo.png", 150_000),
                F(Cache + @"3917090\def456\logo_small.png", 15_000),
            };
            Assert.Equal(Cache + @"3917090\def456\logo.png", SteamArt.PickLogo(files, "3917090"));
        }

        [Fact]
        public void RienPourUnAutreJeu()
        {
            Assert.Null(SteamArt.PickLogo(new[] { F(Cache + "244210_logo.png", 1) }, "3917090"));
        }
    }
}
