using System;
using Xunit;

namespace PhysLib.Tests
{
    public class MixedRoundTripTests
    {
        private static void CheckRoundTrip(
            string input,
            params string[] units)
        {
            Quantity original =
                Phys.QuantityParse(input);

            string formatted =
                original.ToMixedString(units);

            Quantity restored =
                Phys.QuantityParse(formatted);

            Assert.Equal(
                original.dimension,
                restored.dimension);

            Assert.Equal(
                original.kind,
                restored.kind);

            double expected =
                original.val * original.koef;

            double actual =
                restored.val * restored.koef;

            double tolerance =
                Math.Abs(expected) * 1e-12;

            Assert.InRange(
                actual,
                expected - tolerance,
                expected + tolerance);

            // Повторное форматирование
            Assert.Equal(
                formatted,
                restored.ToMixedString(units));
        }

        [Theory]
        [InlineData("10532.75m")]
        [InlineData("1.2345m")]
        [InlineData("-10532.75m")]
        [InlineData("-0.000001m")]
        [InlineData("0m")]
        [InlineData("1e-12m")]
        [InlineData("1e12m")]
        [InlineData("10km500m")]
        [InlineData("2m30cm5mm")]
        [InlineData("1.999999999m")]
        public void MixedLengthRoundTripTest(
            string input)
        {
            CheckRoundTrip(
                input, "km", "m", "cm", "mm");
        }

        [Theory]
        [InlineData("5.123456kg")]
        [InlineData("-5.123456kg")]
        [InlineData("0kg")]
        [InlineData("1mg")]
        [InlineData("1e-12kg")]
        [InlineData("3kg500g25mg")]
        public void MixedMassRoundTripTest(
            string input)
        {
            CheckRoundTrip(
                input, "kg", "g", "mg");
        }

        [Theory]
        [InlineData("5415.125s")]
        [InlineData("-5415.125s")]
        [InlineData("0s")]
        [InlineData("0.001s")]
        [InlineData("86400s")]
        [InlineData("2h30min15s")]
        public void MixedTimeRoundTripTest(
            string input)
        {
            CheckRoundTrip(
                input, "h", "min", "s", "ms");
        }

        [Theory]
        [InlineData("1.234567m^2")]
        [InlineData("-1.234567m^2")]
        [InlineData("0m^2")]
        [InlineData("1e-12m^2")]
        public void MixedAreaRoundTripTest(
            string input)
        {
            CheckRoundTrip(
                input, "m^2", "cm^2", "mm^2");
        }

        [Theory]
        [InlineData("1.234567m^3")]
        [InlineData("-1.234567m^3")]
        [InlineData("0m^3")]
        [InlineData("1e-12m^3")]
        public void MixedVolumeRoundTripTest(
            string input)
        {
            CheckRoundTrip(
                input, "m^3", "cm^3", "mm^3");
        }
    }
}
