using System;
using Xunit;

namespace PhysLib.Tests
{
    public class GameElectricalTests
    {
        // 1. Проверка парсинга, размерностей,
        // коэффициентов и сокращённых обозначений.

        [Theory]
        [InlineData("albert", "A", 1)]
        [InlineData("a", "A", 1)]
        [InlineData("kason", "C", 1)]
        [InlineData("k", "C", 1)]
        [InlineData("lard", "V", 2)]
        [InlineData("L", "V", 2)]
        [InlineData("morr", "Ω", 2)]
        [InlineData("m", "Ω", 2)]
        [InlineData("nimif", "F", 0.5)]
        [InlineData("n", "F", 0.5)]
        [InlineData("avenc", "S", 0.5)]
        [InlineData("ab", "S", 0.5)]
        [InlineData("odolo", "Wb", 2)]
        [InlineData("o", "Wb", 2)]
        [InlineData("ragna", "T", 0.5)]
        [InlineData("r", "T", 0.5)]
        [InlineData("lesti", "H", 2)]
        [InlineData("ls", "H", 2)]
        public void GameElectricalParseTest(
            string gameUnit,
            string siUnit,
            double coefficient)
        {
            Quantity game = Phys.QuantityParse(
                "1" + gameUnit,
                UnitSystems.Game);

            Quantity si = Phys.QuantityParse(
                "1" + siUnit,
                UnitSystems.SI);

            Assert.Equal(si.dimension, game.dimension);
            Assert.Equal(si.kind, game.kind);

            Assert.Equal(
                coefficient * si.val * si.koef,
                game.val * game.koef,
                12);
        }

        // 2. Проверка форматирования и
        // преобразования единиц СИ в игровые.

        [Theory]
        [InlineData("5A", "5 albert")]
        [InlineData("10C", "10 kason")]
        [InlineData("12V", "12 yardlard")]
        [InlineData("100Ω", "100 yardmorr")]
        [InlineData("2F", "4 nimif")]
        [InlineData("3S", "6 avenc")]
        [InlineData("4Wb", "4 yardodolo")]
        [InlineData("5T", "10 ragna")]
        [InlineData("6H", "6 yardlesti")]
        public void GameElectricalFormattingTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToString(UnitSystems.Game));
        }

        // 3. Проверка физических соотношений
        // и когерентности системы измерения.

        [Theory]

        // Закон Ома
        [InlineData("1lard/morr", "1albert")]
        [InlineData("1albert*morr", "1lard")]
        [InlineData("1lard/albert", "1morr")]

        // Электрический заряд
        [InlineData("1albert*goutte", "1kason")]
        [InlineData("1kason/goutte", "1albert")]

        // Электрическая ёмкость
        [InlineData("1kason/lard", "1nimif")]
        [InlineData("1nimif*lard", "1kason")]

        // Магнитный поток
        [InlineData("1lard*goutte", "1odolo")]

        // Индуктивность
        [InlineData("1odolo/albert", "1lesti")]
        [InlineData("1lesti*albert", "1odolo")]

        // Электрическая проводимость
        [InlineData("1morr^-1", "1avenc")]
        [InlineData("1avenc^-1", "1morr")]

        // Магнитная индукция
        [InlineData("1ragna*toise^2", "1odolo")]
        [InlineData("1odolo/toise^2", "1ragna")]

        public void GameElectricalRelationsTest(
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

        // 4. Проверка выражения электрических
        // величин через базовые единицы.

        [Theory]

        // Напряжение
        [InlineData(
            "1livre*toise^2/goutte^3/albert",
            "2V")]

        // Сопротивление
        [InlineData(
            "1livre*toise^2/goutte^3/albert^2",
            "2Ω")]

        // Заряд
        [InlineData(
            "1albert*goutte",
            "1C")]

        // Магнитный поток
        [InlineData(
            "1livre*toise^2/goutte^2/albert",
            "2Wb")]

        // Магнитная индукция
        [InlineData(
            "1livre/goutte^2/albert",
            "0.5T")]

        // Индуктивность
        [InlineData(
            "1livre*toise^2/goutte^2/albert^2",
            "2H")]

        public void GameElectricalBaseUnitsTest(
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

        // 5. Проверка полного цикла преобразований:
        // СИ -> игровая система -> строка -> Quantity.

        [Theory]
        [InlineData("1.234567A")]
        [InlineData("12V")]
        [InlineData("-5.125C")]
        [InlineData("1000Ω")]
        [InlineData("1e-12F")]
        [InlineData("1e6S")]
        [InlineData("0.123456Wb")]
        [InlineData("2.5T")]
        [InlineData("0H")]
        public void GameElectricalRoundTripTest(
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
    }
}
