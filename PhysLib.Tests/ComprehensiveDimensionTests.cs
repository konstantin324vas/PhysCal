using System;
using Xunit;

namespace PhysLib.Tests
{
    public class ComprehensiveDimensionTests
    {
        private static Quantity SI(string input)
        {
            return Phys.QuantityParse(
                input, UnitSystems.SI);
        }

        private static Quantity Game(string input)
        {
            return Phys.QuantityParse(
                input, UnitSystems.Game);
        }

        private static void AssertEquivalent(
            Quantity expected,
            Quantity actual)
        {
            Assert.Equal(
                expected.dimension,
                actual.dimension);

            double e = expected.val * expected.koef;
            double a = actual.val * actual.koef;

            Assert.True(double.IsFinite(e));
            Assert.True(double.IsFinite(a));

            double tolerance =
                Math.Abs(e) * 1e-12;

            Assert.InRange(
                a,
                e - tolerance,
                e + tolerance);
        }

        // 1. Arbitrary dimensions

        [Theory]
        [InlineData(
            "1toise^4",
            "16m^4")]

        [InlineData(
            "1toise^-4",
            "0.0625m^-4")]

        [InlineData(
            "1livre^2",
            "0.25kg^2")]

        [InlineData(
            "1livre^-2",
            "4kg^-2")]

        [InlineData(
            "1toise^3*livre^2/goutte^4",
            "2m^3*kg^2/s^4")]

        [InlineData(
            "1albert^2*brigitte^3",
            "1A^2*K^3")]

        [InlineData(
            "1cels^2",
            "3.814697265625mol^2")]

        [InlineData(
            "1toise*livre*goutte*albert*brigitte*cels*cera",
            "1.953125m*kg*s*A*K*mol*cd")]

        public void ArbitraryDimensionTest(
            string gameInput,
            string siInput)
        {
            AssertEquivalent(
                SI(siInput),
                Game(gameInput));
        }

        // 2. Formatting through base units

        [Theory]
        [InlineData(
            "16m^4",
            "1 toise^4")]

        [InlineData(
            "0.0625m^-4",
            "1 toise^-4")]

        [InlineData(
            "0.25kg^2",
            "1 livre^2")]

        [InlineData(
            "4kg^-2",
            "1 livre^-2")]

        public void GameBaseDimensionFormattingTest(
            string input,
            string expected)
        {
            Quantity q = SI(input);

            Assert.Equal(
                expected,
                q.ToString(UnitSystems.Game));
        }

        // 3. Composite round trip

        [Theory]
        [InlineData("1.234567m^4")]
        [InlineData("12.345kg^2/m^5")]
        [InlineData("0.001A^3*K^2/s^4")]
        [InlineData("123.456mol^2*cd^3/m^4")]
        [InlineData("1.234567kg*m^3/s^5/A^2")]

        public void CompositeDimensionRoundTripTest(
            string input)
        {
            Quantity original = SI(input);

            string formatted =
                original.ToString(UnitSystems.Game);

            Quantity restored =
                Game(formatted);

            AssertEquivalent(original, restored);

            Assert.Equal(
                original.kind,
                restored.kind);

            Assert.Equal(
                formatted,
                restored.ToString(UnitSystems.Game));
        }

        // 4. Dimension cancellation

        [Fact]
        public void CompleteDimensionCancellationTest()
        {
            Quantity a = Game(
                "12toise^3*livre^2/goutte^4");

            Quantity b = Game(
                "3toise^3*livre^2/goutte^4");

            Quantity result = a / b;

            AssertEquivalent(SI("4"), result);

            Assert.Equal(
                Quantity.NONEdim,
                result.dimension);
        }

        [Fact]
        public void PartialDimensionCancellationTest()
        {
            Quantity a = Game(
                "12toise^3*livre^2/goutte^4");

            Quantity b = Game(
                "3toise*livre/goutte^2");

            Quantity result = a / b;

            AssertEquivalent(
                SI("8J"),
                result);
        }

        [Fact]
        public void CrossSystemCancellationTest()
        {
            Quantity a = Game("3toise^4");
            Quantity b = SI("12m^2");

            Quantity result = a / b;

            AssertEquivalent(
                SI("4m^2"),
                result);
        }
    }
}
