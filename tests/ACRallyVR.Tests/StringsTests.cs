using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using ACRallyVR.Core;
using Xunit;

namespace ACRallyVR.Tests
{
    public class StringsTests
    {
        [Fact]
        public void CinqLangues()
        {
            Assert.Equal(new[] { "fr", "en", "es", "it", "de" }, Strings.Codes);
            Assert.Equal(5, Strings.Names.Length);
        }

        [Fact]
        public void AucuneTraductionManquante()
        {
            foreach (var key in Strings.Keys)
                for (var lang = 0; lang < Strings.Codes.Length; lang++)
                    Assert.False(string.IsNullOrWhiteSpace(Strings.Get(key, lang)), key + " / " + Strings.Codes[lang]);
        }

        [Fact]
        public void MemesEmplacementsDansToutesLesLangues()
        {
            // Un « {0} » oublié dans une traduction ferait planter l'affichage.
            foreach (var key in Strings.Keys)
            {
                var fr = Regex.Matches(Strings.Get(key, 0), @"\{\d+\}").Cast<Match>().Select(m => m.Value).OrderBy(x => x).ToArray();
                for (var lang = 1; lang < Strings.Codes.Length; lang++)
                {
                    var other = Regex.Matches(Strings.Get(key, lang), @"\{\d+\}").Cast<Match>().Select(m => m.Value).OrderBy(x => x).ToArray();
                    Assert.True(fr.SequenceEqual(other), key + " / " + Strings.Codes[lang]);
                }
            }
        }

        [Fact]
        public void ToutesLesTouchesSontTraduitesOuNommees()
        {
            foreach (var k in Uevr.RecenterKeys)
                if (k.Key.StartsWith("key."))
                    Assert.NotEqual(k.Key, Strings.Get(k.Key, 1));
        }

        [Theory]
        [InlineData("fr-FR", 0)]
        [InlineData("en-US", 1)]
        [InlineData("es-ES", 2)]
        [InlineData("it-IT", 3)]
        [InlineData("de-DE", 4)]
        [InlineData("pt-BR", 1)]   // langue non traduite → anglais
        [InlineData("ja-JP", 1)]
        public void LangueDeWindows(string culture, int expected) =>
            Assert.Equal(expected, Strings.FromCulture(new CultureInfo(culture)));

        [Fact]
        public void CodeLangue()
        {
            Assert.Equal(4, Strings.IndexOf("DE"));
            Assert.Equal(-1, Strings.IndexOf("xx"));
            Assert.Equal(-1, Strings.IndexOf(null));
        }

        [Fact]
        public void CleInconnueRendueTelleQuelle() => Assert.Equal("F9", Strings.Get("F9", 2));
    }
}
