using System;
using Xunit;

namespace PhysLib.Tests
{
    public class GameMixedPrefixTests
    {
        // 1. Проверка регистрации цепочек
        // для всех научных единиц.

        [Theory]

		// Linear units
		[InlineData("gisl", true)]
		[InlineData("ragna", true)]
		[InlineData("cera", true)]
		[InlineData("luma", true)]
		[InlineData("luxar", true)]
		[InlineData("nitor", true)]
		[InlineData("radian", true)]
		[InlineData("steradian", true)]
		[InlineData("becquerel", true)]

		// Mass units
		[InlineData("albert", false)]
		[InlineData("kason", false)]
		[InlineData("lard", false)]
		[InlineData("morr", false)]
		[InlineData("nimif", false)]
		[InlineData("avenc", false)]
		[InlineData("odolo", false)]
		[InlineData("lesti", false)]
		[InlineData("brigitte", false)]
		[InlineData("cels", false)]
		[InlineData("darion", false)]
		[InlineData("triel", false)]
		[InlineData("zidd", false)]
		[InlineData("imal", false)]

		public void GameMixedChainRegistrationTest(
			string unit, bool isLinear)
		{
			Quantity q = Phys.QuantityParse(
				"1" + unit, UnitSystems.Game);

			Assert.True(
				UnitSystems.Game.TryGetMixedUnits(
					q.dimension,
					q.kind,
					out var chain));

			string[] expectedPrefixes = isLinear
				? new[]
				{
					"lieue",
					"mile",
					"furlong",
					"chain",
					"perche",
					"",
					"pied",
					"pouce",
					"ligne",
					"point"
				}
				: new[]
				{
					"tonne",
					"quintal",
					"tod",
					"stone",
					"clove",
					"quartern",
					"",
					"once",
					"gros",
					"dram",
					"grain"
				};

			Assert.Equal(
				expectedPrefixes.Length,
				chain.Count);

			for (int i = 0; i < chain.Count; i++)
			{
				Assert.Equal(
					expectedPrefixes[i] + unit,
					chain[i]);
			}
		}

        // 2. Проверка автоматического
        // смешанного форматирования.

        [Theory]
        [InlineData(
            "2560triel",
            "1 tonnetriel")]

        [InlineData(
            "2688triel",
            "1 tonnetriel 1 quintaltriel")]

        [InlineData(
            "130triel",
            "1 quintaltriel 2 triel")]

        [InlineData(
            "17darion",
            "1 stonedarion 1 darion")]

        [InlineData(
            "33zidd",
            "1 todzidd 1 zidd")]

        [InlineData(
            "9imal",
            "1 cloveimal 1 imal")]

        [InlineData(
            "5lard",
            "1 quarternlard 1 lard")]

        [InlineData(
            "1.0625albert",
            "1 albert 1 oncealbert")]

        [InlineData(
            "0.0625albert",
            "1 oncealbert")]

        [InlineData(
            "0.0078125triel",
            "1 grostriel")]

        [InlineData(
            "0.00390625triel",
            "1 dramtriel")]

        [InlineData(
            "1graintriel",
            "1 graintriel")]

        [InlineData(
            "36graintriel",
            "1 dramtriel")]

        [InlineData(
            "72graintriel",
            "1 grostriel")]

        [InlineData(
            "9216graintriel",
            "1 triel")]

        [InlineData(
            "-130triel",
            "-1 quintaltriel 2 triel")]

        [InlineData(
            "-0.0625albert",
            "-1 oncealbert")]

        [InlineData(
            "0triel",
            "0 graintriel")]

        public void GameMixedPrefixFormattingTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(
                expected,
                q.ToMixedString(UnitSystems.Game));
        }

        // 3. Форматирование величин,
        // первоначально выраженных в СИ.

        [Theory]
        [InlineData(
            "260J",
            "1 quintaltriel 2 triel")]

        [InlineData(
            "17N",
            "1 stonedarion 1 darion")]

        [InlineData(
            "66W",
            "1 todzidd 1 zidd")]

        [InlineData(
            "2.25Pa",
            "1 cloveimal 1 imal")]

        [InlineData(
            "10V",
            "1 quarternlard 1 lard")]

        [InlineData(
            "1.0625A",
            "1 albert 1 oncealbert")]

        [InlineData(
            "128K",
            "1 quintalbrigitte")]

        [InlineData(
            "250mol",
            "1 quintalcels")]

        [InlineData(
            "0.25lx",
            "1 luxar")]

        [InlineData("33lm", "2 chainluma 3 percheluma")]

        public void SIToGameMixedPrefixTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToMixedString(UnitSystems.Game));
        }

        // 4. Проверка размерностей, Kind
        // и коэффициентов всей цепочки.

        [Theory]
        [InlineData("triel")]
        [InlineData("albert")]
        [InlineData("imal")]
        [InlineData("cels")]
        [InlineData("luxar")]
        [InlineData("radian")]
        [InlineData("steradian")]
        public void GameMixedChainConsistencyTest(
            string unit)
        {
            Quantity original = Phys.QuantityParse(
                "1" + unit, UnitSystems.Game);

            Assert.True(
                UnitSystems.Game.TryGetMixedUnits(
                    original.dimension,
                    original.kind,
                    out var chain));

            double previous =
                double.PositiveInfinity;

            foreach (string symbol in chain)
            {
                Quantity q = Phys.QuantityParse(
                    "1" + symbol, UnitSystems.Game);

                Assert.Equal(
                    original.dimension, q.dimension);

                Assert.Equal(
                    original.kind, q.kind);

                double coef = q.val * q.koef;

                Assert.True(coef > 0);
                Assert.True(coef < previous);

                previous = coef;
            }
        }

        // 5. Проверка целочисленных отношений
        // между соседними элементами цепочки.

        [Theory]
        [InlineData("triel")]
        [InlineData("imal")]
        [InlineData("cels")]
        [InlineData("brigitte")]
        [InlineData("lard")]
        public void GameMixedChainIntegerRatioTest(
            string unit)
        {
            Quantity original = Phys.QuantityParse(
                "1" + unit, UnitSystems.Game);

            Assert.True(
                UnitSystems.Game.TryGetMixedUnits(
                    original.dimension,
                    original.kind,
                    out var chain));

            for (int i = 0; i < chain.Count - 1; i++)
            {
                Quantity a = Phys.QuantityParse(
                    "1" + chain[i], UnitSystems.Game);

                Quantity b = Phys.QuantityParse(
                    "1" + chain[i + 1],
                    UnitSystems.Game);

                double ratio =
                    (a.val * a.koef) /
                    (b.val * b.koef);

                Assert.Equal(
                    Math.Round(ratio),
                    ratio,
                    10);
            }
        }

        // 6. RoundTrip.

        [Theory]
        [InlineData("130triel")]
        [InlineData("1.234567triel")]
        [InlineData("0.0000001albert")]
        [InlineData("1234567.891darion")]
        [InlineData("-123.456zidd")]
        [InlineData("1.234567cels")]
        [InlineData("273.15brigitte")]
        [InlineData("1.234567luma")]
        [InlineData("1.234567nitor")]
        [InlineData("1.234567radian")]
        [InlineData("2.5steradian")]
        [InlineData("0triel")]
        public void GameMixedPrefixRoundTripTest(
            string input)
        {
            Quantity original = Phys.QuantityParse(
                input, UnitSystems.Game);

            string formatted =
                original.ToMixedString(UnitSystems.Game);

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
                restored.ToMixedString(
                    UnitSystems.Game));
        }

        // 7. Сохранение старых цепочек.

        [Theory]
        [InlineData(
            "1toise1pied",
            "1 toise 1 pied")]

        [InlineData(
            "1livre1once",
            "1 livre 1 once")]

        [InlineData(
            "1coupe1goutte",
            "1 coupe 1 goutte")]

        [InlineData(
            "1gallon1quart",
            "1 gallon 1 quart")]

        [InlineData(
            "1toise^2 1pied^2",
            "1 toise^2 1 pied^2")]

        public void GameTraditionalChainPreservationTest(
            string input,
            string expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(
                expected,
                q.ToMixedString(UnitSystems.Game));
        }

        // 8. Независимость обычного
        // и смешанного форматирования.

        [Fact]
        public void GameFormattingModeIsolationTest()
        {
            Quantity q = Phys.QuantityParse(
                "130triel", UnitSystems.Game);

            Assert.Equal(
                "130 triel",
                q.ToString(UnitSystems.Game));

            Assert.Equal(
                "1 quintaltriel 2 triel",
                q.ToMixedString(UnitSystems.Game));
        }
        
        [Theory]
		[InlineData("1rad8oncerad", 1.5, Kind.Rad)]
		[InlineData("2sr8oncesr", 2.5, Kind.Srad)]
		[InlineData("1rad1dramrad", 1.00390625, Kind.Rad)]
		[InlineData("1sr1dramsr", 1.00390625, Kind.Srad)]
		[InlineData("-1rad8oncerad", -1.5, Kind.Rad)]
		[InlineData("-2sr8oncesr", -2.5, Kind.Srad)]
		[InlineData("1rad-8oncerad", 0.5, Kind.Rad)]
		[InlineData("2sr-8oncesr", 1.5, Kind.Srad)]
		public void GameMixedAngularParseTest(
		    string input,
		    double expected,
		    Kind expectedKind)
		{
		    Quantity q = Phys.QuantityParse(
		        input, UnitSystems.Game);
		
		    Assert.Equal(Quantity.NONEdim, q.dimension);
		    Assert.Equal(expectedKind, q.kind);
		
		    Assert.Equal(
		        expected,
		        q.val * q.koef,
		        12);
		}
		
		[Theory]
		[InlineData("1 2")]
		[InlineData("1 2 3")]
		[InlineData("1rad2sr")]
		[InlineData("1sr2rad")]
		[InlineData("1rad2")]
		[InlineData("1sr2")]
		[InlineData("1rad2triel")]
		[InlineData("1sr2goutte")]
		public void GameInvalidMixedAngularParseTest(
		    string input)
		{
		    Assert.Throws<ArgumentException>(() =>
		        Phys.QuantityParse(
		            input, UnitSystems.Game));
		}
		
		[Theory]
		[InlineData("2880gisl", "1 lieuegisl")]
		[InlineData("960gisl", "1 milegisl")]
		[InlineData("120gisl", "1 furlonggisl")]
		[InlineData("12gisl", "1 chaingisl")]
		[InlineData("3gisl", "1 perchegisl")]
		[InlineData("1gisl", "1 gisl")]
		
		[InlineData("1000gisl",
		    "1 milegisl 3 chaingisl 1 perchegisl 1 gisl")]
		
		[InlineData("960ragna", "1 mileragna")]
		[InlineData("123cera", "1 furlongcera 1 perchecera")]
		[InlineData("33luma", "2 chainluma 3 percheluma")]
		[InlineData("13luxar", "1 chainluxar 1 luxar")]
		[InlineData("4nitor", "1 perchenitor 1 nitor")]
		
		[InlineData("1piedradian", "1 piedradian")]
		[InlineData("12pouceradian", "1 piedradian")]
		[InlineData("12lignesteradian", "1 poucesteradian")]
		[InlineData("6pointsteradian", "1 lignesteradian")]
		
		[InlineData("-13gisl", "-1 chaingisl 1 gisl")]
		[InlineData("0gisl", "0 pointgisl")]
		[InlineData("0radian", "0 pointradian")]
		[InlineData("0steradian", "0 pointsteradian")]
		
		public void GameLinearMixedFormattingTest(
		    string input, string expected)
		{
		    Quantity q = Phys.QuantityParse(
		        input, UnitSystems.Game);
		
		    Assert.Equal(
		        expected,
		        q.ToMixedString(UnitSystems.Game));
		}
		
		[Theory]
		[InlineData("1stoneluma",
		    "1 chainluma 1 percheluma 1 luma")]
		
		[InlineData("1miletriel",
		    "7 quintaltriel 2 todtriel")]
		
		[InlineData("1quarternradian",
		    "1 percheradian 1 radian")]
		
		[InlineData("1perchedarion",
		    "3 darion")]
		
		public void GameCrossGroupPrefixFormattingTest(
		    string input, string expected)
		{
		    Quantity q = Phys.QuantityParse(
		        input, UnitSystems.Game);
		
		    Assert.Equal(
		        expected,
		        q.ToMixedString(UnitSystems.Game));
		}
    }
}
