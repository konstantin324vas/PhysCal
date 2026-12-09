using System;
using Xunit;
using PhysLib;

namespace PhysLib.Tests
{
    public class RoundTripTests
    {
        private static void AssertRoundTrip(Quantity original)
        {
            double expected = original.val * original.koef;
            Dimension dimension = original.dimension;
            Kind kind = original.kind;

            string text = original.ToString();

            Quantity restored = Phys.QuantityParse(text);

            double actual = restored.val * restored.koef;

            Assert.True(double.IsFinite(expected));
            Assert.True(double.IsFinite(actual));

            if (expected == 0)
            {
                Assert.Equal(0.0, actual);
            }
            else
            {
                Assert.Equal(1.0, actual / expected, 10);
            }

            Assert.Equal(dimension, restored.dimension);
            Assert.Equal(kind, restored.kind);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(-1)]
        [InlineData(123.456)]
        [InlineData(-123.456)]
        [InlineData(1e30)]
        [InlineData(1e-30)]
        public void ScalarRoundTripTest(double value)
        {
            AssertRoundTrip(new Quantity(value));
        }
        
        [Theory]
		[InlineData("10m")]
		[InlineData("-10m")]
		[InlineData("1.25km")]
		[InlineData("10mm")]
		[InlineData("10Qm")]
		[InlineData("10qm")]
		[InlineData("10μm")]
		[InlineData("10kg")]
		[InlineData("10mg")]
		[InlineData("10ng")]
		[InlineData("10tn")]
		[InlineData("10min")]
		[InlineData("10h")]
		[InlineData("10ms")]
		[InlineData("10m^2")]
		[InlineData("10cm^2")]
		[InlineData("10mm^3")]
		[InlineData("10cm^-2")]
		[InlineData("10m/s")]
		[InlineData("72km/h")]
		[InlineData("10m/s^2")]
		[InlineData("1g/cm^3")]
		[InlineData("10N")]
		[InlineData("10J")]
		[InlineData("10N*m")]
		[InlineData("10kJ")]
		[InlineData("10MPa")]
		[InlineData("10kΩ")]
		[InlineData("10Hz")]
		[InlineData("10Bq")]
		[InlineData("10rad/s")]
		[InlineData("10s^-1")]
		[InlineData("10cd")]
		[InlineData("10lm")]
		[InlineData("10lx")]
		[InlineData("10cd/m^2")]
		[InlineData("10rad")]
		[InlineData("10srad")]
		[InlineData("90°")]
		[InlineData("60′")]
		[InlineData("60″")]
		[InlineData("π")]
		[InlineData("-π")]
		[InlineData("π/2")]
		[InlineData("3π/2")]
		[InlineData("1km/m")]
		[InlineData("10kg*m^2/s^2")]
		public void ParsedQuantityRoundTripTest(string input)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    AssertRoundTrip(q);
		}
		
		[Fact]
		public void AdditionRoundTripTest()
		{
		    Quantity a = Phys.QuantityParse("2km");
		    Quantity b = Phys.QuantityParse("500m");
		
		    AssertRoundTrip(a + b);
		}
		
		[Fact]
		public void SubtractionRoundTripTest()
		{
		    Quantity a = Phys.QuantityParse("2km");
		    Quantity b = Phys.QuantityParse("500m");
		
		    AssertRoundTrip(a - b);
		}
		
		[Fact]
		public void MultiplicationRoundTripTest()
		{
		    Quantity a = Phys.QuantityParse("2km");
		    Quantity b = Phys.QuantityParse("50cm");
		
		    AssertRoundTrip(a * b);
		}
		
		[Fact]
		public void DivisionRoundTripTest()
		{
		    Quantity a = Phys.QuantityParse("72km");
		    Quantity b = Phys.QuantityParse("1h");
		
		    AssertRoundTrip(a / b);
		}
		
		[Fact]
		public void SqrtRoundTripTest()
		{
		    Quantity a = Phys.QuantityParse("100cm^2");
		
		    AssertRoundTrip(Phys.Sqrt(a));
		}
		
		[Fact]
		public void ProcentRoundTripTest()
		{
		    Quantity a = Phys.QuantityParse("500m");
		    Quantity b = Phys.QuantityParse("2km");
		
		    AssertRoundTrip(Phys.Procent(a, b));
		}
		
		[Fact]
		public void ArbitraryDimensionRoundTripTest()
		{
		    Dimension dim = new Dimension(
		        2, 3, -4, 0, 0, 0, 0);
		
		    AssertRoundTrip(new Quantity(10, dim));
		}
		
		[Fact]
		public void AllPositiveExponentsRoundTripTest()
		{
		    Dimension dim = new Dimension(
		        1, 1, 1, 1, 1, 1, 1);
		
		    AssertRoundTrip(new Quantity(10, dim));
		}
		
		[Fact]
		public void AllNegativeExponentsRoundTripTest()
		{
		    Dimension dim = new Dimension(
		        -1, -1, -1, -1, -1, -1, -1);
		
		    AssertRoundTrip(new Quantity(10, dim));
		}
		
		[Fact]
		public void NonStandardCoefficientRoundTripTest()
		{
		    AssertRoundTrip(
		        new Quantity(10, 2.5, Quantity.M));
		}
		
		[Fact]
		public void NonStandardKindCoefficientRoundTripTest()
		{
		    AssertRoundTrip(
		        new Quantity(10, 2.5, Quantity.NM, Kind.Work));
		}
		
		[Theory]
		[InlineData(0)]
		[InlineData(25)]
		[InlineData(-25)]
		[InlineData(150)]
		public void ProcentValueRoundTripTest(double value)
		{
		    AssertRoundTrip(new Quantity(value, 0.01));
		}
		
		[Theory]
		[InlineData("0%", 0)]
		[InlineData("25%", 25)]
		[InlineData("100%", 100)]
		[InlineData("150%", 150)]
		[InlineData("-25%", -25)]
		[InlineData("12.5%", 12.5)]
		[InlineData("12,5%", 12.5)]
		[InlineData("25 %", 25)]
		public void ParseProcentTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(expected, q.val, 10);
		    Assert.Equal(0.01, q.koef);
		    Assert.Equal(Quantity.NONEdim, q.dimension);
		    Assert.Equal(Kind.None_kind, q.kind);
		}
		
		[Theory]
		[InlineData("10%%")]
		[InlineData("10k%")]
		[InlineData("10%^2")]
		[InlineData("10%*m")]
		[InlineData("10%/s")]
		[InlineData("%")]
		public void ParseInvalidProcentTest(string input)
		{
		    Assert.Throws<ArgumentException>(
		        () => Phys.QuantityParse(input));
		}
    }
}
