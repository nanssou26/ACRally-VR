using System;
using ACRallyVR.Core;
using Xunit;

namespace ACRallyVR.Tests
{
    public class GameSettingsTests
    {
        static byte[] V1 => Convert.FromBase64String(SaveSamples.V1Base64);
        static byte[] V3 => Convert.FromBase64String(SaveSamples.V3Base64);

        [Fact]
        public void LitLaLuminositeReelle()
        {
            var v1 = V1; var v3 = V3;
            Assert.Equal(-0.14f, GameSettings.ReadFloat(v1, GameSettings.FindBrightness(v1)), 3);
            Assert.Equal(-0.60f, GameSettings.ReadFloat(v3, GameSettings.FindBrightness(v3)), 3);
        }

        [Fact]
        public void LitLaGenerationDImagesReelle()
        {
            var v1 = V1; var v3 = V3;
            Assert.Equal(0, v1[GameSettings.FindFrameGeneration(v1)]);
            Assert.Equal(1, v3[GameSettings.FindFrameGeneration(v3)]);
        }

        [Fact]
        public void LaGenerationDImagesEstLeSeulOctetQuiChangeAvecReflex()
        {
            // Entre V1 et V3, seuls la luminosité et 2 octets (génération d'images + Reflex) changent.
            var v1 = V1; var v3 = V3;
            var f = GameSettings.FindFrameGeneration(v1);
            Assert.Equal(f, GameSettings.FindFrameGeneration(v3));
            for (var i = 0; i < v1.Length; i++)
                if (v1[i] != v3[i])
                    Assert.True(i == f || i == f + 1 || (i >= GameSettings.FindBrightness(v1) && i < GameSettings.FindBrightness(v1) + 4),
                        "octet inattendu modifié à " + i);
        }

        [Fact]
        public void EcritLaLuminositeSansToucherAuReste()
        {
            var v = V1; var before = (byte[])v.Clone();
            var b = GameSettings.FindBrightness(v);
            GameSettings.WriteFloat(v, b, -0.68f);
            Assert.Equal(-0.68f, GameSettings.ReadFloat(v, b), 3);
            for (var i = 0; i < v.Length; i++)
                if (i < b || i >= b + 4) Assert.Equal(before[i], v[i]);
        }

        [Fact]
        public void LuminositeBorneeEntreMoinsUnEtUn()
        {
            var v = V1; var b = GameSettings.FindBrightness(v);
            GameSettings.WriteFloat(v, b, -5f);
            Assert.Equal(-1f, GameSettings.ReadFloat(v, b));
        }

        [Fact]
        public void FichierInconnuNeDonneRien()
        {
            var junk = new byte[2000];
            new Random(1).NextBytes(junk);
            Assert.Equal(-1, GameSettings.FindBrightness(junk));
            Assert.Equal(-1, GameSettings.FindFrameGeneration(junk));
            Assert.Equal(-1, GameSettings.FindBrightness(new byte[0]));
        }

        [Fact]
        public void LuminositeIncoherenteRefusee()
        {
            var v = V1; var b = GameSettings.FindBrightness(v);
            BitConverter.GetBytes(12345f).CopyTo(v, b);
            Assert.Equal(-1, GameSettings.FindBrightness(v));
        }

        // ---------- GameUserSettings.ini ----------

        const string Ini = ";METADATA=(Diff=true, UseCommands=true)\r\n[Internationalization]\r\nCulture=FR\r\n\r\n" +
                           "[/Script/dmengine.DMGameUserSettings]\r\nbUseVSync=False\r\nbUseHDRDisplayOutput=True\r\nHDRDisplayOutputNits=1000\r\n\r\n";

        [Fact]
        public void LitLeHDR() =>
            Assert.Equal("True", GameSettings.GetIni(Ini, GameSettings.IniSection, GameSettings.HdrKey));

        [Fact]
        public void CoupeLeHDRSansToucherAuReste()
        {
            var r = GameSettings.SetIni(Ini, GameSettings.IniSection, GameSettings.HdrKey, "False");
            Assert.Equal(Ini.Replace("bUseHDRDisplayOutput=True", "bUseHDRDisplayOutput=False"), r);
        }

        [Fact]
        public void SupprimeLaLimiteDImagesParSeconde()
        {
            // Valeurs relevées dans le vrai GameUserSettings.ini.
            var ini = "[/Script/dmengine.DMGameUserSettings]\r\nbUseVSync=False\r\nFrameRateLimit=60.000000\r\nbUseHDRDisplayOutput=False\r\n";
            Assert.Equal("60.000000", GameSettings.GetIni(ini, GameSettings.IniSection, GameSettings.FrameRateLimitKey));
            var r = GameSettings.SetIni(ini, GameSettings.IniSection, GameSettings.FrameRateLimitKey, GameSettings.NoFrameRateLimit);
            Assert.Equal(ini.Replace("FrameRateLimit=60.000000", "FrameRateLimit=0.000000"), r);
        }

        [Fact]
        public void AjouteLaCleSiAbsente()
        {
            var ini = "[/Script/dmengine.DMGameUserSettings]\r\nbUseVSync=False\r\n\r\n[Autre]\r\nX=1\r\n";
            var r = GameSettings.SetIni(ini, GameSettings.IniSection, GameSettings.HdrKey, "False");
            Assert.Equal("[/Script/dmengine.DMGameUserSettings]\r\nbUseVSync=False\r\nbUseHDRDisplayOutput=False\r\n\r\n[Autre]\r\nX=1\r\n", r);
        }

        [Fact]
        public void NeConfondPasAvecUneAutreSection()
        {
            var ini = "[Autre]\r\nbUseHDRDisplayOutput=True\r\n";
            Assert.Null(GameSettings.GetIni(ini, GameSettings.IniSection, GameSettings.HdrKey));
            var r = GameSettings.SetIni(ini, GameSettings.IniSection, GameSettings.HdrKey, "False");
            Assert.Contains("[Autre]\r\nbUseHDRDisplayOutput=True", r);
            Assert.Equal("False", GameSettings.GetIni(r, GameSettings.IniSection, GameSettings.HdrKey));
        }

        [Fact]
        public void ValeursDOrigineAllerRetour()
        {
            var d = GameSettings.ParseKeyValues("luminosite=-0.14\r\ngeneration_images=1\r\nhdr=True\r\n");
            Assert.Equal("-0.14", d["luminosite"]);
            Assert.Equal(d, GameSettings.ParseKeyValues(GameSettings.FormatKeyValues(d)));
            Assert.True(GameSettings.TryParseFloat(d["luminosite"], out var f));
            Assert.Equal(-0.14f, f);
            Assert.Equal("-0.68", GameSettings.FormatFloat(-0.68f));
        }

        [Fact]
        public void LitLesNiveauxDeQualite()
        {
            var ini = "[/Script/Engine.GameUserSettings]\r\nbUseDesiredScreenHeight=False\r\n\r\n[ScalabilityGroups]\r\n" +
                      "sg.ResolutionQuality=0\r\nsg.ShadowQuality=3\r\n\r\n[Autre]\r\nX=1\r\n";
            var sg = GameSettings.GetSection(ini, GameSettings.ScalabilitySection);
            Assert.Equal(2, sg.Count);
            Assert.Equal("sg.ShadowQuality", sg[1].Key);
            Assert.Equal("3", sg[1].Value);
            var back = GameSettings.SetIni(ini.Replace("sg.ShadowQuality=3", "sg.ShadowQuality=1"),
                GameSettings.ScalabilitySection, "sg.ShadowQuality", "3");
            Assert.Equal(ini, back);
        }

        [Fact]
        public void ResolutionEtPleinEcranRemisApresLaVR()
        {
            // Extrait du vrai GameUserSettings.ini de l'utilisateur (écran 3440 x 1440).
            const string avant = "[/Script/dmengine.DMGameUserSettings]\r\nResolutionSizeX=3440\r\nResolutionSizeY=1440\r\n" +
                                 "FullscreenMode=0\r\nLastConfirmedFullscreenMode=1\r\n";
            var notes = new System.Collections.Generic.Dictionary<string, string>();
            foreach (var key in GameSettings.DisplayKeys)
            {
                var v = GameSettings.GetIni(avant, GameSettings.IniSection, key);
                if (v != null) notes[key] = v;
            }
            Assert.Equal(4, notes.Count);

            // Le jeu a enregistré l'image double de la VR en quittant
            var apres = avant.Replace("ResolutionSizeX=3440", "ResolutionSizeX=4544").Replace("FullscreenMode=0", "FullscreenMode=2");
            foreach (var kv in notes) apres = GameSettings.SetIni(apres, GameSettings.IniSection, kv.Key, kv.Value);
            Assert.Equal(avant, apres);
        }
    }
}
