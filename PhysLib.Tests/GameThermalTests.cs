using System;
using Xunit;

namespace PhysLib.Tests
{
    public class GameThermalTests
    {
        // 1. Парсинг базовых единиц

        [Theory]
        [InlineData("1brigitte", "1K")]
        [InlineData("1b", "1K")]
        [InlineData("273.15brigitte", "273.15K")]
        [InlineData("0brigitte", "0K")]
        [InlineData("1cels", "1.953125mol")]
        [InlineData("1c", "1.953125mol")]
        [InlineData("64cels", "125mol")]
        [InlineData("0.512cels", "1mol")]
        public void GameThermalParseTest(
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

        // 2. Форматирование базовых единиц

        [Theory]
        [InlineData("1K", "1 brigitte")]
        [InlineData("300K", "300 brigitte")]
        [InlineData("0K", "0 brigitte")]
        [InlineData("1.953125mol", "1 cels")]
        [InlineData("3.90625mol", "2 cels")]
        [InlineData("125mol", "64 cels")]
        [InlineData("250mol", "128 cels")]
        [InlineData("0mol", "0 cels")]
        public void GameThermalFormattingTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToString(UnitSystems.Game));
        }

        // 3. Производные термодинамические величины

        [Theory]

        // Теплоёмкость
        [InlineData(
            "1livre*toise^2/goutte^2/brigitte",
            "2kg*m^2/s^2/K")]

        // Удельная теплоёмкость
        [InlineData(
            "1toise^2/goutte^2/brigitte",
            "4m^2/s^2/K")]

        // Молярная теплоёмкость
        [InlineData(
            "1livre*toise^2/goutte^2/cels/brigitte",
            "1.024kg*m^2/s^2/mol/K")]

        // Молярная масса
        [InlineData(
            "1livre/cels",
            "0.256kg/mol")]

        // Удельная энергия
        [InlineData(
            "1toise^2/goutte^2",
            "4m^2/s^2")]

        // Молярная энергия
        [InlineData(
            "1livre*toise^2/goutte^2/cels",
            "1.024kg*m^2/s^2/mol")]

        // Молярная концентрация
        [InlineData(
            "1cels/toise^3",
            "0.244140625mol/m^3")]

        // Молярный объём
        [InlineData(
            "1toise^3/cels",
            "4.096m^3/mol")]

        // Температурный градиент
        [InlineData(
            "1brigitte/toise",
            "0.5K/m")]

        // Скорость изменения температуры
        [InlineData(
            "1brigitte/goutte",
            "1K/s")]

        public void GameThermalRelationsTest(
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

        // 4. RoundTrip-тестирование

        [Theory]
        [InlineData("273.15K")]
        [InlineData("1.234567K")]
        [InlineData("1e-12K")]
        [InlineData("0K")]
        [InlineData("1mol")]
        [InlineData("125mol")]
        [InlineData("1.234567mol")]
        [InlineData("0mol")]
        public void GameThermalRoundTripTest(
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
        
        [Theory]
		[InlineData(1.008)]   // Hydrogen
		[InlineData(12.0)]    // Carbon-12
		[InlineData(12.011)]  // Carbon
		[InlineData(15.999)]  // Oxygen
		[InlineData(55.845)]  // Iron
		[InlineData(196.967)] // Gold
		public void GameMolarMassEquivalenceTest(double value)
		{
		    string number = value.ToString(
		        System.Globalization.CultureInfo.InvariantCulture);
		
		    Quantity game = Phys.QuantityParse(
		        number + "dram/cels",
		        UnitSystems.Game);
		
		    Quantity si = Phys.QuantityParse(
		        number + "g/mol",
		        UnitSystems.SI);
		
		    Assert.Equal(si.dimension, game.dimension);
		    Assert.Equal(si.kind, game.kind);
		
		    Assert.Equal(
		        si.val * si.koef,
		        game.val * game.koef,
		        12);
		}
    }
}
