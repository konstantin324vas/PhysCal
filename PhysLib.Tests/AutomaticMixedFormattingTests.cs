using System;
using System.Collections.Generic;
using Xunit;

namespace PhysLib.Tests
{
    public class AutomaticMixedFormattingTests
    {
        private static readonly UnitSystem CustomSystem =
		    new UnitSystem(
		        "Custom",
		        new Dictionary<string,
		            (double, Dimension, Kind)>
		        {
		            ["foo"] = (2, Quantity.M, Kind.None_kind),
		            ["bar"] = (0.5, Quantity.M, Kind.None_kind)
		        },
		        new Dictionary<string, double>(),
		        mixedUnitGroups:
		            new Dictionary<(Dimension, Kind), string[]>
		            {
		                [(Quantity.M, Kind.None_kind)] =
		                    new[] { "foo", "bar" }
		            });
        
        [Theory]
        [InlineData("10532.75m", "10 km 532 m 75 cm")]
        [InlineData("1.234m", "1 m 23 cm 4 mm")]
        [InlineData("1.03m", "1 m 3 cm")]
        [InlineData("-10500m", "-10 km 500 m")]
        [InlineData("5.123kg", "5 kg 123 g")]
        [InlineData("5415s", "1 h 30 min 15 s")]
        [InlineData("90s", "1 min 30 s")]
        [InlineData("1.25m^2", "1 m^2 2500 cm^2")]
        [InlineData("1.25m^3", "1 m^3 250 dm^3")]
        [InlineData("0m", "0 mm")]
        public void AutomaticMixedFormattingTest(
            string input, string expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                expected,
                q.ToMixedString());
        }

        [Theory]
        [InlineData("10N")]
        [InlineData("5J")]
        [InlineData("2W")]
        [InlineData("100Pa")]
        [InlineData("5rad")]
        [InlineData("3.14")]
        public void AutomaticFallbackTest(string input)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(
                q.ToString(),
                q.ToMixedString());
        }

        [Fact]
        public void ExplicitUnitsPriorityTest()
        {
            Quantity q = Phys.QuantityParse("1.234m");

            Assert.Equal(
                "123.4 cm",
                q.ToMixedString("cm"));
        }
        
        [Theory]
		[InlineData("5.5m", "2 foo 3 bar")]
		[InlineData("4m", "2 foo")]
		[InlineData("1.5m", "3 bar")]
		[InlineData("-5.5m", "-2 foo 3 bar")]
		[InlineData("0m", "0 bar")]
		public void AutomaticCustomFormattingTest(
		    string input, string expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(
		        expected,
		        q.ToMixedString(CustomSystem));
		}
    }
}
