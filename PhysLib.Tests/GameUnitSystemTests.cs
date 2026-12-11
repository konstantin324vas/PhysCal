using System;
using Xunit;

namespace PhysLib.Tests
{
    public class GameUnitSystemTests
    {
        [Theory]
        [InlineData("1point", 1.0 / 2592)]
        [InlineData("1ligne", 1.0 / 432)]
        [InlineData("1pouce", 1.0 / 36)]
        [InlineData("1hand", 1.0 / 9)]
        [InlineData("1ling", 0.24)]
        [InlineData("1pied", 1.0 / 3)]
        [InlineData("1yard", 1)]
        [InlineData("1aune", 1.25)]
        [InlineData("1toise", 2)]
        [InlineData("1perche", 6)]
        [InlineData("1chain", 24)]
        [InlineData("1fur", 60)]
        [InlineData("1cable", 221)]
        [InlineData("1furlong", 240)]
        [InlineData("1mile", 1920)]
        [InlineData("1nautical_mile", 2210)]
        [InlineData("1pectdec", 3000)]
        [InlineData("1lieue", 5760)]
        public void GameLengthParseTest(
            string input, double expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(expected, q.val * q.koef, 12);
            Assert.Equal(Quantity.M, q.dimension);
            Assert.Equal(Kind.None_kind, q.kind);
        }

        [Theory]
        [InlineData("2toise3pied", 5)]
        [InlineData("1toise6pouce", 2.0 + 1.0 / 6)]
        [InlineData("1lieue2mile", 9600)]
        [InlineData("1perche2toise", 10)]
        [InlineData("1mile2furlong", 2400)]
        [InlineData("-2toise3pied", -5)]
        [InlineData("2toise-3pied", 3)]
        [InlineData("1nautical_mile2cable", 2652)]
        public void GameMixedLengthParseTest(
            string input, double expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(expected, q.val * q.koef, 10);
            Assert.Equal(Quantity.M, q.dimension);
        }

        [Theory]
        [InlineData("5m", "2 toise 3 pied")]
        [InlineData("13m", "2 perche 3 pied")]
        [InlineData("2m", "1 toise")]
        [InlineData("6m", "1 perche")]
        [InlineData("1920m", "1 mile")]
        [InlineData("5760m", "1 lieue")]
        [InlineData("9600m", "1 lieue 2 mile")]
        [InlineData("-5m", "-2 toise 3 pied")]
        [InlineData("0m", "0 point")]
        public void GameAutomaticFormattingTest(
            string input, string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToMixedString(UnitSystems.Game));
        }

        [Theory]
        [InlineData("5toise^2", 20)]
        [InlineData("3toise^3", 24)]
        [InlineData("9pied^2", 1)]
        [InlineData("27pied^3", 1)]
        [InlineData("1toise^-1", 0.5)]
        public void GameLengthPowerTest(
            string input, double expected)
        {
            Quantity q = Phys.QuantityParse(
                input, UnitSystems.Game);

            Assert.Equal(expected, q.val * q.koef, 12);
        }
        
        [Theory]
		[InlineData("1grain", 1.0 / 18432)]
		[InlineData("1dram", 1.0 / 512)]
		[InlineData("1gros", 1.0 / 256)]
		[InlineData("1once", 1.0 / 32)]
		[InlineData("1pecta", 0.1)]
		[InlineData("1livre", 0.5)]
		[InlineData("1quartern", 2)]
		[InlineData("1clove", 4)]
		[InlineData("1stone", 8)]
		[InlineData("1tod", 16)]
		[InlineData("1cental", 50)]
		[InlineData("1quintal", 64)]
		[InlineData("1tonne", 1280)]
		[InlineData("1chaldron", 2688)]
		[InlineData("1keel", 21504)]
		public void GameMassParseTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(
		        input, UnitSystems.Game);
		
		    Assert.Equal(expected, q.val * q.koef, 12);
		    Assert.Equal(Quantity.Mass, q.dimension);
		    Assert.Equal(Kind.None_kind, q.kind);
		}
		
		[Theory]
		[InlineData("2livre8once", 1.25)]
		[InlineData("1stone2livre", 9)]
		[InlineData("1quintal2stone", 80)]
		[InlineData("1tonne2quintal", 1408)]
		[InlineData("1keel2chaldron", 26880)]
		[InlineData("1gros2dram", 1.0 / 128)]
		[InlineData("1dram36grain", 1.0 / 256)]
		[InlineData("-2livre8once", -1.25)]
		[InlineData("2livre-8once", 0.75)]
		[InlineData("1cental2pecta", 50.2)]
		public void GameMixedMassParseTest(
			string input, double expected)
		{
			Quantity q = Phys.QuantityParse(
				input, UnitSystems.Game);

			Assert.Equal(expected, q.val * q.koef, 10);
			Assert.Equal(Quantity.Mass, q.dimension);
		}
		
		[Theory]
		[InlineData("0.5kg", "1 livre")]
		[InlineData("1kg", "2 livre")]
		[InlineData("1.25kg", "2 livre 8 once")]
		[InlineData("8kg", "1 stone")]
		[InlineData("9kg", "1 stone 2 livre")]
		[InlineData("80kg", "1 quintal 1 tod")]
		[InlineData("1280kg", "1 tonne")]
		[InlineData("1408kg", "1 tonne 2 quintal")]
		[InlineData("0.03125kg", "1 once")]
		[InlineData("-1.25kg", "-2 livre 8 once")]
		[InlineData("0kg", "0 grain")]
		public void GameMassAutomaticFormattingTest(
		    string input, string expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(
		        expected,
		        q.ToMixedString(UnitSystems.Game));
		}
		
		[Theory]
		[InlineData("1.234567kg")]
		[InlineData("0.000001kg")]
		[InlineData("-12.345kg")]
		[InlineData("21504.12345kg")]
		[InlineData("1e-12kg")]
		[InlineData("0kg")]
		public void GameMassRoundTripTest(string input)
		{
			Quantity original = Phys.QuantityParse(input);

			string formatted =
				original.ToMixedString(UnitSystems.Game);

			Quantity restored = Phys.QuantityParse(
				formatted, UnitSystems.Game);

			double expected = original.val * original.koef;
			double actual = restored.val * restored.koef;

			double tolerance = Math.Abs(expected) * 1e-12;

			Assert.InRange(
				actual,
				expected - tolerance,
				expected + tolerance);

			Assert.Equal(original.dimension, restored.dimension);
			Assert.Equal(original.kind, restored.kind);

			Assert.Equal(
				formatted,
				restored.ToMixedString(UnitSystems.Game));
		}
		
		[Theory]
		[InlineData("1instant", 1.0 / 60)]
		[InlineData("1goutte", 1)]
		[InlineData("1coupe", 60)]
		[InlineData("1cruche", 3600)]
		[InlineData("1jour", 86400)]
		[InlineData("60instant", 1)]
		[InlineData("60goutte", 60)]
		[InlineData("60coupe", 3600)]
		[InlineData("24cruche", 86400)]
		public void GameTimeParseTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(
		        input, UnitSystems.Game);
		
		    Assert.Equal(expected, q.val * q.koef, 12);
		    Assert.Equal(Quantity.Sec, q.dimension);
		    Assert.Equal(Kind.None_kind, q.kind);
		}
		
		[Theory]
		[InlineData("2cruche30coupe", 9000)]
		[InlineData("1cruche30coupe15goutte", 5415)]
		[InlineData("1jour2cruche", 93600)]
		[InlineData("1coupe30goutte", 90)]
		[InlineData("1goutte30instant", 1.5)]
		[InlineData("1jour1cruche1coupe1goutte", 90061)]
		[InlineData("-2cruche30coupe", -9000)]
		[InlineData("2cruche-30coupe", 5400)]
		public void GameMixedTimeParseTest(
			string input, double expected)
		{
			Quantity q = Phys.QuantityParse(
				input, UnitSystems.Game);

			Assert.Equal(expected, q.val * q.koef, 10);
			Assert.Equal(Quantity.Sec, q.dimension);
		}
		
		[Theory]
		[InlineData("1s", "1 goutte")]
		[InlineData("60s", "1 coupe")]
		[InlineData("3600s", "1 cruche")]
		[InlineData("86400s", "1 jour")]
		[InlineData("9000s", "2 cruche 30 coupe")]
		[InlineData("5415s", "1 cruche 30 coupe 15 goutte")]
		[InlineData("93600s", "1 jour 2 cruche")]
		[InlineData("90s", "1 coupe 30 goutte")]
		[InlineData("0.5s", "30 instant")]
		[InlineData("1.5s", "1 goutte 30 instant")]
		[InlineData("-9000s", "-2 cruche 30 coupe")]
		[InlineData("0s", "0 instant")]
		public void GameTimeAutomaticFormattingTest(
			string input, string expected)
		{
			Quantity q = Phys.QuantityParse(input);

			Assert.Equal(
				expected,
				q.ToMixedString(UnitSystems.Game));
		}
		
		[Theory]
		[InlineData("1.234567s")]
		[InlineData("5415.125s")]
		[InlineData("86400.12345s")]
		[InlineData("-93600.5s")]
		[InlineData("1e-12s")]
		[InlineData("0s")]
		public void GameTimeRoundTripTest(string input)
		{
			Quantity original = Phys.QuantityParse(input);

			string formatted =
				original.ToMixedString(UnitSystems.Game);

			Quantity restored = Phys.QuantityParse(
				formatted, UnitSystems.Game);

			double expected = original.val * original.koef;
			double actual = restored.val * restored.koef;

			double tolerance = Math.Abs(expected) * 1e-12;

			Assert.InRange(
				actual,
				expected - tolerance,
				expected + tolerance);

			Assert.Equal(original.dimension, restored.dimension);
			Assert.Equal(original.kind, restored.kind);

			Assert.Equal(
				formatted,
				restored.ToMixedString(UnitSystems.Game));
		}
		
		[Theory]
		[InlineData("1toise/goutte", 2)]
		[InlineData("1toise/goutte^2", 2)]
		[InlineData("1livre*toise/goutte", 1)]
		[InlineData("1livre*toise/goutte^2", 1)]
		[InlineData("1livre*toise^2/goutte^2", 2)]
		[InlineData("1livre*toise^2/goutte^3", 2)]
		[InlineData("1livre/toise/goutte^2", 0.25)]
		public void GameMechanicalQuantityParseTest(
			string input, double expected)
		{
			Quantity q = Phys.QuantityParse(
				input, UnitSystems.Game);

			Assert.Equal(expected, q.val * q.koef, 12);
		}
    }
}
