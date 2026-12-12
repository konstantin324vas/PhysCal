using Xunit;

namespace PhysLib.Tests
{
    public class MixedQuantityTests
    {
        [Theory]
        [InlineData("10 km 500m", 10500)]
        [InlineData("10km 500m", 10500)]
        [InlineData("10 km 500 m", 10500)]
        [InlineData("2 m 30 cm", 2.3)]
        [InlineData("2 m 30 cm 5 mm", 2.305)]
        [InlineData("1e3 m 50 cm", 1000.5)]
        [InlineData("1 km 1 m 1 mm", 1001.001)]
        [InlineData("10km500m", 10500)]
		[InlineData("2m30cm5mm", 2.305)]
		[InlineData("10.5m50cm", 11)]
		[InlineData("10,5m50cm", 11)]
		[InlineData("1e3m50cm", 1000.5)]
		[InlineData("1e-3m5mm", 0.006)]
		[InlineData("10km500 m", 10500)]
		[InlineData("10 km500m", 10500)]
		[InlineData("1e6m500km", 1500000)]
		[InlineData("1e-3m500μm", 0.0015)]
		[InlineData("0m0cm0mm", 0)]
		[InlineData("0m5cm", 0.05)]
		[InlineData("1.5m2.5cm", 1.525)]
		[InlineData("1,5m2,5cm", 1.525)]
        public void MixedLengthTest(
            string input, double expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(expected, q.val * q.koef, 10);
            Assert.Equal(Quantity.M, q.dimension);
        }

        [Theory]
        [InlineData("5 kg 300 g", 5.3)]
        [InlineData("1 kg 500 g 20 mg", 1.50002)]
        [InlineData("2 g 500 mg", 0.0025)]
        [InlineData("5kg300g", 5.3)]
		[InlineData("2g500mg", 0.0025)]
        public void MixedMassTest(
            string input, double expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(expected, q.val * q.koef, 10);
            Assert.Equal(Quantity.Mass, q.dimension);
        }

        [Theory]
        [InlineData("1 m^2 500 cm^2", 1.05)]
        [InlineData("2 m^2 100 cm^2", 2.01)]
        [InlineData("10m^2 500cm^2", 10.05)]
		[InlineData("10m^2 5000cm^2", 10.5)]
        public void MixedAreaTest(
            string input, double expected)
        {
            Quantity q = Phys.QuantityParse(input);

            Assert.Equal(expected, q.val * q.koef, 10);
            Assert.Equal(Quantity.M2, q.dimension);
        }

        [Theory]
        [InlineData("10 km 500 g")]
        [InlineData("10 m 20 s")]
        [InlineData("10 km 500")]
        [InlineData("10 20")]
        [InlineData("10 m 20 m^2")]
        [InlineData("10m^2500cm^2")]
        [InlineData("10m^3500cm^3")]
		[InlineData("10m^-2500cm^-2")]
		[InlineData("10J 5N*m")]
		[InlineData("10Hz 5Bq")]
		[InlineData("10rad 5sr")]
		[InlineData("10m/s 5m/s^2")]
		[InlineData("10m500")]
		[InlineData("10m--5cm")]
		[InlineData("10m++5cm")]
		[InlineData("10m 5cm 3kg")]
        public void InvalidMixedQuantityTest(string input)
        {
            Assert.Throws<ArgumentException>(() =>
                Phys.QuantityParse(input));
        }
        
        [Theory]
		[InlineData("-2m30cm", -2.3)]
		[InlineData("-2 m 30 cm", -2.3)]
		[InlineData("+2m30cm", 2.3)]
		[InlineData("2m-30cm", 1.7)]
		[InlineData("2m+30cm", 2.3)]
		[InlineData("-2m+30cm", -1.7)]
		[InlineData("-2m-30cm", -2.3)]
		[InlineData("-2m30cm5mm", -2.305)]
		[InlineData("-2m30cm+5mm", -2.295)]
		[InlineData("-0m30cm", -0.3)]
		[InlineData("-0m0cm5mm", -0.005)]
		[InlineData("-10km500m", -10500)]
		[InlineData("-1e3m50cm", -1000.5)]
		[InlineData("-1e-3m5mm", -0.006)]
		[InlineData("2m-200cm", 0)]
		[InlineData("2m-300cm", -1)]
		[InlineData("-2m+300cm", 1)]
		public void SignedMixedQuantityTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(expected, q.val * q.koef, 10);
		    Assert.Equal(Quantity.M, q.dimension);
		    Assert.Equal(Kind.None_kind, q.kind);
		}
		
		[Theory]
		[InlineData("-5kg300g", -5.3)]
		[InlineData("5kg-300g", 4.7)]
		[InlineData("-5kg+300g", -4.7)]
		public void SignedMixedMassTest(
			string input, double expected)
		{
			Quantity q = Phys.QuantityParse(input);

			Assert.Equal(expected, q.val * q.koef, 10);
			Assert.Equal(Quantity.Mass, q.dimension);
		}
		
		[Theory]
		[InlineData("2h30min", 9000)]
		[InlineData("1h30min15s", 5415)]
		[InlineData("1min30s", 90)]
		[InlineData("-1h30min", -5400)]
		[InlineData("1h-30min", 1800)]
		public void MixedTimeTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(expected, q.val * q.koef, 10);
		    Assert.Equal(Quantity.Sec, q.dimension);
		}
		
		[Theory]
		[InlineData("36km/h 5m/s", 15)]
		[InlineData("10m/s 50cm/s", 10.5)]
		[InlineData("2m/s^2 50cm/s^2", 2.5)]
		[InlineData("2m^3 500cm^3", 2.0005)]
		[InlineData("1m^-1 1cm^-1", 101)]
		public void MixedDerivedQuantityTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(expected, q.val * q.koef, 10);
		}
		
		[Theory]
		[InlineData("1.23m", "1 m 23 cm")]
		[InlineData("1.01m", "1 m 1 cm")]
		[InlineData("1.99m", "1 m 99 cm")]
		[InlineData("0.03m", "3 cm")]
		[InlineData("0.29m", "29 cm")]
		[InlineData("2.35m", "2 m 35 cm")]
		[InlineData("10.07m", "10 m 7 cm")]
		[InlineData("-1.23m", "-1 m 23 cm")]
		[InlineData("1.234m", "1 m 23.4 cm")]
		[InlineData("1.2345m", "1 m 23.45 cm")]
		public void MixedFormattingPrecisionTest(
		    string input, string expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(
		        expected,
		        q.ToMixedString("m", "cm"));
		}
		
		[Theory]
		[InlineData("1.234m", "1 m 23 cm 4 mm")]
		[InlineData("1.001m", "1 m 1 mm")]
		[InlineData("1.999m", "1 m 99 cm 9 mm")]
		[InlineData("1.03m", "1 m 3 cm")]
		[InlineData("0.029m", "2 cm 9 mm")]
		[InlineData("1.005m", "1 m 5 mm")]
		[InlineData("1.009m", "1 m 9 mm")]
		[InlineData("-1.234m", "-1 m 23 cm 4 mm")]
		public void MixedThreeUnitsPrecisionTest(
		    string input, string expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(
		        expected,
		        q.ToMixedString("m", "cm", "mm"));
		}
		
		[Theory]
		[InlineData("0.000001m", "0.001 mm")]
		[InlineData("0.000000001m", "1E-06 mm")]
		[InlineData("1.000001m", "1 m 0.001 mm")]
		[InlineData("1.13m", "1 m 13 cm")]
		[InlineData("1.14m", "1 m 14 cm")]
		[InlineData("1.15m", "1 m 15 cm")]
		public void MixedSmallRemainderTest(
		    string input, string expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(
		        expected,
		        q.ToMixedString("m", "cm", "mm"));
		}
    }
}
