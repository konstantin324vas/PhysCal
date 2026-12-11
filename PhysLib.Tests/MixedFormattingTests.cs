using Xunit;

namespace PhysLib.Tests
{
    public class MixedFormattingTests
    {
        [Theory]
        [InlineData("10500m", "10 km 500 m")]
        [InlineData("10000m", "10 km")]
        [InlineData("500m", "500 m")]
        [InlineData("0m", "0 m")]
        [InlineData("-10500m", "-10 km 500 m")]
        [InlineData("-500m", "-500 m")]
        [InlineData("10500.5m", "10 km 500.5 m")]
        public void MixedLengthFormattingTest(
            string input, string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToMixedString("km", "m"));
        }

        [Theory]
        [InlineData("5.5kg", "5 kg 500 g")]
        [InlineData("2kg", "2 kg")]
        [InlineData("0.5kg", "500 g")]
        [InlineData("-5.5kg", "-5 kg 500 g")]
        public void MixedMassFormattingTest(
            string input, string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToMixedString("kg", "g"));
        }

        [Theory]
        [InlineData("9000s", "2 h 30 min")]
        [InlineData("5415s", "1 h 30 min 15 s")]
        [InlineData("90s", "1 min 30 s")]
        [InlineData("15s", "15 s")]
        [InlineData("-5415s", "-1 h 30 min 15 s")]
        public void MixedTimeFormattingTest(
            string input, string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToMixedString("h", "min", "s"));
        }

        [Fact]
        public void MixedFormattingSortTest()
        {
            Quantity q = Phys.QuantityParse("10500m");

            Assert.Equal(
                "10 km 500 m",
                q.ToMixedString("m", "km"));
        }

        [Fact]
        public void IncompatibleMixedFormattingTest()
        {
            Quantity q = Phys.QuantityParse("10m");

            Assert.Throws<System.ArgumentException>(
                () => q.ToMixedString("km", "kg"));
        }
    }
}
