using System;
using Xunit;

namespace PhysLib.Tests
{
    public class GameSpecialUnitsTests
    {
        // 1. Фотометрические единицы.

        [Theory]
        [InlineData("1cera", "1cd")]
        [InlineData("1ce", "1cd")]
        [InlineData("1luma", "1lm")]
        [InlineData("1lm", "1lm")]
        [InlineData("1luxar", "0.25lx")]
        [InlineData("1lx", "0.25lx")]
        [InlineData("1nitor", "0.25cd/m^2")]
        [InlineData("1nt", "0.25cd/m^2")]
        public void GamePhotometryParseTest(
            string gameInput,
            string siInput)
        {
            Quantity game = Phys.QuantityParse(
                gameInput, UnitSystems.Game);

            Quantity si = Phys.QuantityParse(
                siInput, UnitSystems.SI);

            Assert.Equal(si.dimension, game.dimension);
            Assert.Equal(si.kind, game.kind);

            Assert.Equal(
                si.val * si.koef,
                game.val * game.koef,
                12);
        }

        // 2. Фотометрическое форматирование.

        [Theory]
        [InlineData("1cd", "1 cera")]
        [InlineData("10cd", "10 cera")]
        [InlineData("1lm", "1 luma")]
        [InlineData("100lm", "100 luma")]
        [InlineData("1lx", "1 quarternluxar")]
        [InlineData("25lx", "25 quarternluxar")]
        [InlineData("1cd/m^2", "1 quarternnitor")]
        [InlineData("100cd/m^2", "100 quarternnitor")]
        public void GamePhotometryFormattingTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToString(UnitSystems.Game));
        }

        // 3. Фотометрические соотношения.

        [Theory]
        [InlineData(
            "1cera*steradian",
            "1luma")]

        [InlineData(
            "1luma/toise^2",
            "1luxar")]

        [InlineData(
            "1cera/toise^2",
            "1nitor")]

        [InlineData(
            "1luxar*toise^2",
            "1luma")]

        [InlineData(
            "1nitor*toise^2",
            "1cera")]

        [InlineData(
            "1luma/steradian",
            "1cera")]

        public void GamePhotometryRelationsTest(
            string first,
            string second)
        {
            Quantity a = Phys.QuantityParse(
                first, UnitSystems.Game);

            Quantity b = Phys.QuantityParse(
                second, UnitSystems.Game);

            Assert.Equal(a.dimension, b.dimension);
            Assert.Equal(a.kind, b.kind);

            Assert.Equal(
                a.val * a.koef,
                b.val * b.koef,
                12);
        }

        // 4. Угловые величины и радиоактивность.

        [Theory]
        [InlineData("1radian", "1rad")]
        [InlineData("1rad", "1rad")]
        [InlineData("1steradian", "1sr")]
        [InlineData("1sr", "1sr")]
        [InlineData("1rad/goutte", "1rad/s")]
        [InlineData("2rad/goutte", "2rad/s")]
        [InlineData("1becquerel", "1Bq")]
        [InlineData("1Bq", "1Bq")]
        public void GameSpecialParseTest(
            string gameInput,
            string siInput)
        {
            Quantity game = Phys.QuantityParse(
                gameInput, UnitSystems.Game);

            Quantity si = Phys.QuantityParse(siInput);

            Assert.Equal(si.dimension, game.dimension);
            Assert.Equal(si.kind, game.kind);

            Assert.Equal(
                si.val * si.koef,
                game.val * game.koef,
                12);
        }

        // 5. Различие родов величин.

        [Theory]
        [InlineData("1cera", "1luma")]
        [InlineData("1luxar", "1nitor")]
        [InlineData("1rad", "1sr")]
        [InlineData("1gisl", "1becquerel")]
        [InlineData("1gisl", "1rad/goutte")]
        [InlineData("1becquerel", "1rad/goutte")]
        public void GameQuantityKindIsolationTest(
            string first,
            string second)
        {
            Quantity a = Phys.QuantityParse(
                first, UnitSystems.Game);

            Quantity b = Phys.QuantityParse(
                second, UnitSystems.Game);

            Assert.Equal(a.dimension, b.dimension);
            Assert.NotEqual(a.kind, b.kind);
        }

        // 6. Мелкие единицы объёма.

        [Theory]
        [InlineData(
            "1fluid_gros",
            0.00003125 / 8)]

        [InlineData(
            "1fluid_dram",
            0.00003125 / 16)]

        [InlineData(
            "1fluid_grain",
            0.00003125 / 576)]

        [InlineData(
            "8fluid_gros",
            0.00003125)]

        [InlineData(
            "16fluid_dram",
            0.00003125)]

        [InlineData(
            "576fluid_grain",
            0.00003125)]

        public void GameSmallVolumeParseTest(
            string input,
            double expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(
                Quantity.M3, q.dimension);

            Assert.Equal(
                Kind.None_kind, q.kind);

            Assert.Equal(
                expected,
                q.val * q.koef,
                15);
        }

        // 7. Смешанное форматирование
        // мелких единиц объёма.

        [Theory]
        [InlineData(
            "1fluid_once",
            "1 fluid_once")]

        [InlineData(
            "1fluid_gros",
            "1 fluid_gros")]

        [InlineData(
            "1fluid_dram",
            "1 fluid_dram")]

        [InlineData(
            "1fluid_grain",
            "1 fluid_grain")]

        [InlineData(
            "36fluid_grain",
            "1 fluid_dram")]

        [InlineData(
            "72fluid_grain",
            "1 fluid_gros")]

        [InlineData(
            "576fluid_grain",
            "1 fluid_once")]

        [InlineData(
            "1fluid_once1fluid_dram",
            "1 fluid_once 1 fluid_dram")]

        [InlineData(
            "0fluid_once",
            "0 fluid_grain")]

        public void GameSmallVolumeFormattingTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(
                expected,
                q.ToMixedString(UnitSystems.Game));
        }

        // 8. RoundTrip специальных величин.

        [Theory]
        [InlineData("1cd")]
        [InlineData("1.234567cd")]
        [InlineData("100lm")]
        [InlineData("0lm")]
        [InlineData("25.125lx")]
        [InlineData("100cd/m^2")]
        [InlineData("1.234567rad")]
        [InlineData("2.5sr")]
        [InlineData("10Bq")]
        [InlineData("1.234567rad/s")]
        [InlineData("1e-12lx")]
        [InlineData("0Bq")]
        public void GameSpecialRoundTripTest(
            string input)
        {
            Quantity original =
                Phys.QuantityParse(input);

            string formatted =
                original.ToString(UnitSystems.Game);

            Quantity restored = Phys.QuantityParse(
                formatted, UnitSystems.Game);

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

        // 9. Проверка наличия всех
        // семи базовых единиц.

        [Fact]
        public void GameBaseUnitsCompletenessTest()
        {
            Assert.Equal(
                7, UnitSystems.Game.BaseUnits.Count);

            foreach (string? symbol
                in UnitSystems.Game.BaseUnits)
            {
                Assert.NotNull(symbol);

                Assert.True(
                    UnitSystems.Game.Units.ContainsKey(
                        symbol!));
            }
        }
        
        [Theory]
		[InlineData("1rad", "1goutte")]
		[InlineData("1radian", "1goutte")]
		[InlineData("1rad", "1coupe")]
		public void GameAngularVelocityDivisionTest(
		    string first, string second)
		{
		    Quantity a = Phys.QuantityParse(
		        first, UnitSystems.Game);
		
		    Quantity b = Phys.QuantityParse(
		        second, UnitSystems.Game);
		
		    Quantity result = a / b;
		
		    Assert.Equal(Quantity.naS, result.dimension);
		    Assert.Equal(Kind.Rad_S, result.kind);
		}
		
		[Theory]
		[InlineData("1luxar", "1toise^2")]
		[InlineData("1toise^2", "1luxar")]
		[InlineData("1luxar", "1pied^2")]
		[InlineData("1pied^2", "1luxar")]
		public void GameLuminousFluxMultiplicationTest(
		    string first, string second)
		{
		    Quantity a = Phys.QuantityParse(
		        first, UnitSystems.Game);
		
		    Quantity b = Phys.QuantityParse(
		        second, UnitSystems.Game);
		
		    Quantity result = a * b;
		
		    Assert.Equal(Quantity.CD, result.dimension);
		    Assert.Equal(Kind.Lm, result.kind);
		}
		
		[Theory]
		[InlineData("1nitor", "1toise^2")]
		[InlineData("1toise^2", "1nitor")]
		[InlineData("1nitor", "1pied^2")]
		[InlineData("1pied^2", "1nitor")]
		public void GameLuminanceMultiplicationTest(
		    string first, string second)
		{
		    Quantity a = Phys.QuantityParse(
		        first, UnitSystems.Game);
		
		    Quantity b = Phys.QuantityParse(
		        second, UnitSystems.Game);
		
		    Quantity result = a * b;
		
		    Assert.Equal(Quantity.CD, result.dimension);
		    Assert.Equal(Kind.Cd, result.kind);
		}
    }
}
