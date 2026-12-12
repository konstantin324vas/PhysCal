using System;
using Xunit;

namespace PhysLib.Tests
{
    public class GameMechanicsTests
    {
        // 1. Парсинг полных названий
        // и сокращённых обозначений.

        [Theory]
        [InlineData("1gisl", "1Hz")]
        [InlineData("1hl", "1Hz")]
        [InlineData("1darion", "1N")]
        [InlineData("1d", "1N")]
        [InlineData("1triel", "2J")]
        [InlineData("1tr", "2J")]
        [InlineData("1zidd", "2W")]
        [InlineData("1s", "2W")]
        [InlineData("1imal", "0.25Pa")]
        [InlineData("1im", "0.25Pa")]
        public void GameMechanicsParseTest(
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

        // 2. Форматирование.

        [Theory]
        [InlineData("1Hz", "1 gisl")]
        [InlineData("60Hz", "60 gisl")]
        [InlineData("10N", "10 darion")]
        [InlineData("20J", "20 yardtriel")]
        [InlineData("100J", "100 yardtriel")]
        [InlineData("20W", "20 yardzidd")]
        [InlineData("100W", "100 yardzidd")]
        [InlineData("1Pa", "1 quarternimal")]
        [InlineData("100Pa", "100 quarternimal")]
        [InlineData("-10N", "-10 darion")]
        [InlineData("0J", "0 yardtriel")]
        [InlineData("0Pa", "0 quarternimal")]
        public void GameMechanicsFormattingTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToString(UnitSystems.Game));
        }

        // 3. Проверка размерностей и
        // когерентности механических единиц.

        [Theory]
        [InlineData(
            "1livre*toise/goutte^2",
            "1darion")]

        [InlineData(
            "1livre*toise^2/goutte^2",
            "1triel")]

        [InlineData(
            "1livre*toise^2/goutte^3",
            "1zidd")]

        [InlineData(
            "1livre/toise/goutte^2",
            "1imal")]

        [InlineData(
            "1darion*toise",
            "1triel")]

        [InlineData(
            "1triel/toise",
            "1darion")]

        [InlineData(
            "1triel/goutte",
            "1zidd")]

        [InlineData(
            "1zidd*goutte",
            "1triel")]

        [InlineData(
            "1darion/toise^2",
            "1imal")]

        [InlineData(
            "1imal*toise^2",
            "1darion")]

        [InlineData(
            "1imal*toise^3",
            "1triel")]

        [InlineData(
            "1goutte^-1",
            "1gisl")]

        public void GameMechanicsRelationsTest(
            string first,
            string second)
        {
            Quantity a = Phys.QuantityParse(
                first, UnitSystems.Game);

            Quantity b = Phys.QuantityParse(
                second, UnitSystems.Game);

            Assert.Equal(a.dimension, b.dimension);

            Assert.Equal(
                a.val * a.koef,
                b.val * b.koef,
                12);
        }

        // 4. Связь механических и
        // электрических величин.

        [Theory]
        [InlineData(
            "1lard*albert",
            "1zidd")]

        [InlineData(
            "1lard*kason",
            "1triel")]

        [InlineData(
            "1albert^2*morr",
            "1zidd")]

        [InlineData(
            "1lard^2/morr",
            "1zidd")]

        [InlineData(
            "1nimif*lard^2",
            "1triel")]

        [InlineData(
            "1lesti*albert^2",
            "1triel")]

        [InlineData(
            "1zidd/albert",
            "1lard")]

        [InlineData(
            "1triel/kason",
            "1lard")]

        public void GameElectromechanicalTest(
            string first,
            string second)
        {
            Quantity a = Phys.QuantityParse(
                first, UnitSystems.Game);

            Quantity b = Phys.QuantityParse(
                second, UnitSystems.Game);

            Assert.Equal(a.dimension, b.dimension);

            Assert.Equal(
                a.val * a.koef,
                b.val * b.koef,
                12);
        }

        // 5. Связь механических и
        // термодинамических величин.

        [Theory]
        [InlineData(
            "1triel/brigitte",
            "2kg*m^2/s^2/K")]

        [InlineData(
            "1triel/livre/brigitte",
            "4m^2/s^2/K")]

        [InlineData(
            "1triel/cels/brigitte",
            "1.024kg*m^2/s^2/mol/K")]

        [InlineData(
            "1triel/livre",
            "4m^2/s^2")]

        [InlineData(
            "1triel/cels",
            "1.024kg*m^2/s^2/mol")]

        public void GameThermomechanicalTest(
            string gameInput,
            string siInput)
        {
            Quantity game = Phys.QuantityParse(
                gameInput, UnitSystems.Game);

            Quantity si = Phys.QuantityParse(siInput);

            Assert.Equal(si.dimension, game.dimension);

            Assert.Equal(
                si.val * si.koef,
                game.val * game.koef,
                12);
        }

        // 6. RoundTrip-тестирование.

        [Theory]
        [InlineData("50Hz")]
        [InlineData("1.234567Hz")]
        [InlineData("9.81N")]
        [InlineData("-125.75N")]
        [InlineData("1234.567J")]
        [InlineData("1e-12J")]
        [InlineData("0J")]
        [InlineData("1500W")]
        [InlineData("0.000001W")]
        [InlineData("101325Pa")]
        [InlineData("0.123456Pa")]
        [InlineData("0Pa")]
        public void GameMechanicsRoundTripTest(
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

        // 7. Независимость систем измерения.

        [Fact]
        public void GameAndSIUnitIsolationTest()
        {
            Quantity game = Phys.QuantityParse(
                "1s", UnitSystems.Game);

            Quantity si = Phys.QuantityParse(
                "1s", UnitSystems.SI);

            Assert.Equal(
                Quantity.Power, game.dimension);

            Assert.Equal(
                Quantity.Sec, si.dimension);

            Assert.Equal(2.0, game.val * game.koef);
            Assert.Equal(1.0, si.val * si.koef);

            Assert.NotEqual(
                game.dimension, si.dimension);
        }
    }
}
