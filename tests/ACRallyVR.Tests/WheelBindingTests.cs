using ACRallyVR.Core;
using Xunit;

namespace ACRallyVR.Tests
{
    public class WheelBindingTests
    {
        [Fact]
        public void AllerRetour()
        {
            var w = new WheelBinding { Device = 2, Button = 12, Name = "Simagic Alpha" };
            var back = WheelBinding.Parse(w.Serialize());
            Assert.Equal(2, back.Device);
            Assert.Equal(12, back.Button);
            Assert.Equal("Simagic Alpha", back.Name);
        }

        [Fact]
        public void NomAvecBarreVerticale() =>
            Assert.Equal("A/B", WheelBinding.Parse(new WheelBinding { Device = 0, Button = 1, Name = "A|B" }.Serialize()).Name);

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("x|1|nom")]
        [InlineData("0|0|nom")]
        [InlineData("0|33|nom")]
        [InlineData("16|1|nom")]
        public void ValeursInvalides(string text) => Assert.Null(WheelBinding.Parse(text));

        [Fact]
        public void NouveauBoutonEnfonce()
        {
            Assert.Equal(0, WheelBinding.NewlyPressed(0, 0));
            Assert.Equal(1, WheelBinding.NewlyPressed(0, 1));
            Assert.Equal(12, WheelBinding.NewlyPressed(0, 1u << 11));
            Assert.Equal(0, WheelBinding.NewlyPressed(1u << 4, 1u << 4));        // déjà enfoncé avant
            Assert.Equal(6, WheelBinding.NewlyPressed(1u << 4, (1u << 4) | (1u << 5)));
            Assert.Equal(32, WheelBinding.NewlyPressed(0, 1u << 31));
        }

        [Fact]
        public void BoutonEnfonce()
        {
            Assert.True(WheelBinding.IsDown(1u << 11, 12));
            Assert.False(WheelBinding.IsDown(1u << 11, 11));
            Assert.False(WheelBinding.IsDown(uint.MaxValue, 0));
        }
    }
}
