using System;
using Xunit;

namespace PhysLib.Tests
{
    public class ComprehensiveBoundaryTests
    {
        private static void AssertPhysicalEqual(
            double expected,
            double actual)
        {
            Assert.True(double.IsFinite(expected));
            Assert.True(double.IsFinite(actual));

            double tolerance =
                Math.Abs(expected) * 1e-12;

            Assert.InRange(
                actual,
                expected - tolerance,
                expected + tolerance);
        }

        // 1. Extremely small and large values.

        [Theory]
        [InlineData("1e-100triel", 2e-100)]
        [InlineData("1e100triel", 2e100)]
        [InlineData("1e-200albert", 1e-200)]
        [InlineData("1e200albert", 1e200)]
        [InlineData("1e-300darion", 1e-300)]
        [InlineData("1e300darion", 1e300)]
        [InlineData("-1e100triel", -2e100)]
        [InlineData("-1e-100triel", -2e-100)]

        public void ExtremeValueParseTest(
            string input, double expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            AssertPhysicalEqual(
                expected,
                q.val * q.koef);
        }

        // 2. RoundTrip of extreme values.

        [Theory]
        [InlineData("1e-100triel")]
        [InlineData("1e100triel")]
        [InlineData("1e-300albert")]
        [InlineData("1e300albert")]
        [InlineData("-1e-200darion")]
        [InlineData("-1e200darion")]

        public void ExtremeValueRoundTripTest(
            string input)
        {
            Quantity original = Phys.QuantityParse(
                input, UnitSystems.Game);

            string formatted =
                original.ToString(UnitSystems.Game);

            Quantity restored = Phys.QuantityParse(
                formatted, UnitSystems.Game);

            AssertPhysicalEqual(
                original.val * original.koef,
                restored.val * restored.koef);

            Assert.Equal(
                original.dimension,
                restored.dimension);

            Assert.Equal(
                original.kind,
                restored.kind);

            Assert.Equal(
                formatted,
                restored.ToString(UnitSystems.Game));
        }

        // 3. Zero values.

        [Theory]
        [InlineData("0keeltriel")]
        [InlineData("0grainalbert")]
        [InlineData("-0milegisl")]
        [InlineData("0pointsteradian")]

        public void ZeroValueRoundTripTest(
            string input)
        {
            Quantity original = Phys.QuantityParse(
                input, UnitSystems.Game);

            string formatted =
                original.ToString(UnitSystems.Game);

            Quantity restored = Phys.QuantityParse(
                formatted, UnitSystems.Game);

            Assert.Equal(
                0.0,
                restored.val * restored.koef);

            Assert.Equal(
                original.dimension,
                restored.dimension);

            Assert.Equal(
                original.kind,
                restored.kind);
        }

        // 4. Arithmetic boundary values.

        [Fact]
        public void ExtremeMultiplicationTest()
        {
            Quantity a = Phys.QuantityParse(
                "1e150darion", UnitSystems.Game);

            Quantity b = Phys.QuantityParse(
                "1e-150toise", UnitSystems.Game);

            Quantity result = a * b;

            AssertPhysicalEqual(
                2.0,
                result.val * result.koef);

            Assert.Equal(
                Quantity.NM,
                result.dimension);
        }

        [Fact]
        public void ExtremeDivisionTest()
        {
            Quantity a = Phys.QuantityParse(
                "1e-200triel", UnitSystems.Game);

            Quantity b = Phys.QuantityParse(
                "1e-200goutte", UnitSystems.Game);

            Quantity result = a / b;

            AssertPhysicalEqual(
                2.0,
                result.val * result.koef);

            Assert.Equal(
                Quantity.Power,
                result.dimension);
        }
    }
}
