using System;
using Xunit;

namespace PhysLib.Tests
{
    public class GamePrefixTests
    {
        // 1. Проверка всех приставок.

        [Theory]
        [InlineData("grain", 1.0 / 9216)]
        [InlineData("dram", 1.0 / 256)]
        [InlineData("gros", 1.0 / 128)]
        [InlineData("once", 1.0 / 16)]
        [InlineData("pecta", 1.0 / 5)]
        [InlineData("quartern", 4)]
        [InlineData("clove", 8)]
        [InlineData("stone", 16)]
        [InlineData("tod", 32)]
        [InlineData("cental", 100)]
        [InlineData("quintal", 128)]
        [InlineData("tonne", 2560)]
        [InlineData("chaldron", 5376)]
        [InlineData("keel", 43008)]

        [InlineData("point", 1.0 / 5184)]
        [InlineData("ligne", 1.0 / 864)]
        [InlineData("pouce", 1.0 / 72)]
        [InlineData("hand", 1.0 / 18)]
        [InlineData("ling", 0.12)]
        [InlineData("pied", 1.0 / 6)]
        [InlineData("yard", 0.5)]
        [InlineData("aune", 0.625)]
        [InlineData("perche", 3)]
        [InlineData("chain", 12)]
        [InlineData("fur", 30)]
        [InlineData("cable", 110.5)]
        [InlineData("furlong", 120)]
        [InlineData("mile", 960)]
        [InlineData("nautical_mile", 1105)]
        [InlineData("pectdec", 1500)]
        [InlineData("lieue", 2880)]
        public void GamePrefixCoefficientTest(
            string prefix,
            double expected)
        {
            Assert.True(
                UnitSystems.Game.Prefixes.ContainsKey(prefix));

            Assert.Equal(
                expected,
                UnitSystems.Game.Prefixes[prefix],
                12);
        }

        // 2. Парсинг единиц с приставками.

        [Theory]
        [InlineData("1dramtriel", "0.0078125J")]
        [InlineData("1grostriel", "0.015625J")]
        [InlineData("1oncealbert", "0.0625A")]
        [InlineData("1stonedarion", "16N")]
        [InlineData("1quintaltriel", "256J")]
        [InlineData("1milezidd", "1920W")]
        [InlineData("1lieuezidd", "5760W")]
        [InlineData("1yardlard", "1V")]
        [InlineData("1percheimal", "0.75Pa")]
        [InlineData("1centalmorr", "200Ω")]
        [InlineData("1quarternnimif", "2F")]
        [InlineData("1clovecels", "15.625mol")]
        [InlineData("1tonnegisl", "2560Hz")]
        [InlineData("1chainluxar", "3lx")]
        public void GamePrefixedUnitParseTest(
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

        // 3. Приставки с сокращениями.

        [Theory]
        [InlineData("1dramtr", "1dramtriel")]
        [InlineData("1stoned", "1stonedarion")]
        [InlineData("1miles", "1milezidd")]
        [InlineData("1oncea", "1oncealbert")]
        [InlineData("1yardL", "1yardlard")]
        [InlineData("1centalm", "1centalmorr")]
        [InlineData("1quarternn", "1quarternnimif")]
        [InlineData("1clovec", "1clovecels")]
        public void GamePrefixAliasTest(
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

        // 4. Запрет приставок для традиционных мер
        // и запрет двойных приставок.

        [Theory]
        [InlineData("1dramlivre")]
        [InlineData("1miletoise")]
        [InlineData("1stonepied")]
        [InlineData("1centalgoutte")]
        [InlineData("1yardgallon")]
        [InlineData("1dramfluid_once")]
        [InlineData("1dramstonetriel")]
        [InlineData("1yardmilezidd")]
        public void GameInvalidPrefixTest(string input)
        {
            Assert.Throws<ArgumentException>(() =>
                Phys.QuantityParse(
                    input, UnitSystems.Game));
        }

        // 5. Форматирование единиц с приставками.

        [Theory]
        [InlineData("2dramtriel", "2 dramtriel")]
        [InlineData("3stonedarion", "3 stonedarion")]
        [InlineData("5milezidd", "5 milezidd")]
        [InlineData("1oncealbert", "1 oncealbert")]
        [InlineData("2yardlard", "2 yardlard")]
        [InlineData("4centalmorr", "4 centalmorr")]
        public void GamePrefixFormattingTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(
                expected,
                q.ToString(UnitSystems.Game));
        }

        // 6. Возведение единиц с приставками
        // в степень.

        [Theory]
        [InlineData("1stonedarion^2", 256)]
        [InlineData("1yardlard^2", 1)]
        [InlineData("1centalmorr^-1", 0.005)]
        [InlineData("1dramtriel^2", 1.0 / 16384)]
        [InlineData("1milezidd^2", 3686400)]
        public void GamePrefixPowerTest(
            string input,
            double expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(
                expected,
                q.val * q.koef,
                12);
        }

        // 7. RoundTrip.

        [Theory]
        [InlineData("1dramtriel")]
        [InlineData("1.234567graintriel")]
        [InlineData("2.5stonedarion")]
        [InlineData("-12.345milezidd")]
        [InlineData("1pointimal")]
        [InlineData("1keeltriel")]
        [InlineData("1e-12oncealbert")]
        [InlineData("0dramtriel")]
        public void GamePrefixRoundTripTest(string input)
        {
            Quantity original = Phys.QuantityParse(
                input, UnitSystems.Game);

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

        // 8. Независимость приставок систем.

        [Theory]
        [InlineData("1dramtriel")]
        [InlineData("1milezidd")]
        [InlineData("1stoneN")]
        public void SIPrefixIsolationTest(string input)
        {
            Assert.Throws<ArgumentException>(() =>
                Phys.QuantityParse(input, UnitSystems.SI));
        }

        [Theory]
        [InlineData("1ktriel")]
        [InlineData("1mtriel")]
        [InlineData("1μalbert")]
        public void GamePrefixIsolationTest(string input)
        {
            Assert.Throws<ArgumentException>(() =>
                Phys.QuantityParse(
                    input, UnitSystems.Game));
        }

        [Fact]
        public void GamePrefixCountTest()
        {
            Assert.Equal(
                31,
                UnitSystems.Game.Prefixes.Count);
        }
    }
}
