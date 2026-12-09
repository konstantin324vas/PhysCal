using System;
using Xunit;
using PhysLib;

namespace PhysLib.Tests
{
    public class FormattingTests
    {
        [Theory]
        [InlineData(0, "0")]
        [InlineData(1, "1")]
        [InlineData(10, "10")]
        [InlineData(-10, "-10")]
        [InlineData(1.5, "1.5")]
        [InlineData(-1.5, "-1.5")]
        [InlineData(0.125, "0.125")]
        public void FormatScalarTest(
            double value, string expected)
        {
            Quantity q = new Quantity(value);

            Assert.Equal(expected, q.ToString());
        }
        
        [Fact]
		public void FormatBaseUnitsTest()
		{
		    Assert.Equal("10 m",
		        new Quantity(10, Quantity.M).ToString());
		
		    Assert.Equal("10 kg",
		        new Quantity(10, Quantity.Mass).ToString());
		
		    Assert.Equal("10 s",
		        new Quantity(10, Quantity.Sec).ToString());
		
		    Assert.Equal("10 A",
		        new Quantity(10, Quantity.ElectricCurrent).ToString());
		
		    Assert.Equal("10 K",
		        new Quantity(10, Quantity.Temperature).ToString());
		
		    Assert.Equal("10 mol",
		        new Quantity(10,
		            new Dimension(0, 0, 0, 0, 0, 1, 0)).ToString());
		
		    Assert.Equal("10 cd",
		        new Quantity(10, Quantity.CD, Kind.Cd).ToString());
		}
		
		[Theory]
		[InlineData(1e30, "10 Qm")]
		[InlineData(1e27, "10 Rm")]
		[InlineData(1e24, "10 Ym")]
		[InlineData(1e21, "10 Zm")]
		[InlineData(1e18, "10 Em")]
		[InlineData(1e15, "10 Pm")]
		[InlineData(1e12, "10 Tm")]
		[InlineData(1e9, "10 Gm")]
		[InlineData(1e6, "10 Mm")]
		[InlineData(1e3, "10 km")]
		[InlineData(1e2, "10 hm")]
		[InlineData(1e1, "10 dam")]
		[InlineData(1e-1, "10 dm")]
		[InlineData(1e-2, "10 cm")]
		[InlineData(1e-3, "10 mm")]
		[InlineData(1e-6, "10 μm")]
		[InlineData(1e-9, "10 nm")]
		[InlineData(1e-12, "10 pm")]
		[InlineData(1e-15, "10 fm")]
		[InlineData(1e-18, "10 am")]
		[InlineData(1e-21, "10 zm")]
		[InlineData(1e-24, "10 ym")]
		[InlineData(1e-27, "10 rm")]
		[InlineData(1e-30, "10 qm")]
		public void FormatPrefixTest(
		    double coefficient, string expected)
		{
		    Quantity q = new Quantity(
		        10, coefficient, Quantity.M);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(1, "10 kg")]
		[InlineData(1e-3, "10 g")]
		[InlineData(1e-6, "10 mg")]
		[InlineData(1e-9, "10 μg")]
		[InlineData(1e-12, "10 ng")]
		[InlineData(1e3, "10 tn")]
		public void FormatMassTest(
		    double coefficient, string expected)
		{
		    Quantity q = new Quantity(
		        10, coefficient, Quantity.Mass);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(1, "10 s")]
		[InlineData(60, "10 min")]
		[InlineData(3600, "10 h")]
		[InlineData(0.001, "10 ms")]
		public void FormatTimeTest(
		    double coefficient, string expected)
		{
		    Quantity q = new Quantity(
		        10, coefficient, Quantity.Sec);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(Kind.Work, "10 J")]
		[InlineData(Kind.N_m, "10 N*m")]
		public void FormatEnergyKindTest(
		    Kind kind, string expected)
		{
		    Quantity q = new Quantity(
		        10, Quantity.NM, kind);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(Kind.Gz, "10 Hz")]
		[InlineData(Kind.Bq, "10 Bq")]
		[InlineData(Kind.Rad_S, "10 rad/s")]
		public void FormatFrequencyKindTest(
		    Kind kind, string expected)
		{
		    Quantity q = new Quantity(
		        10, Quantity.naS, kind);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(Kind.Cd, "10 cd")]
		[InlineData(Kind.Lm, "10 lm")]
		public void FormatLuminousKindTest(
		    Kind kind, string expected)
		{
		    Quantity q = new Quantity(
		        10, Quantity.CD, kind);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(Kind.Lx, "10 lx")]
		[InlineData(Kind.Cd_m2, "10 cd/m^2")]
		public void FormatPhotometricKindTest(
		    Kind kind, string expected)
		{
		    Quantity q = new Quantity(
		        10, Quantity.CDnaM2, kind);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(1, "10 rad")]
		[InlineData(Math.PI / 180, "10 °")]
		[InlineData(Math.PI / 10800, "10 ′")]
		[InlineData(Math.PI / 648000, "10 ″")]
		public void FormatAngleTest(
		    double coefficient, string expected)
		{
		    Quantity q = new Quantity(
		        10, coefficient, Kind.Rad);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Fact]
		public void FormatSolidAngleTest()
		{
		    Quantity q = new Quantity(10, Kind.Srad);
		
		    Assert.Equal("10 srad", q.ToString());
		}
		
		[Theory]
		[InlineData(1, "π")]
		[InlineData(2, "2π")]
		[InlineData(-1, "-π")]
		[InlineData(-2, "-2π")]
		[InlineData(1.5, "1.5π")]
		public void FormatPiTest(double value, string expected)
		{
		    Quantity q = new Quantity(value, Math.PI);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(0, "0%")]
		[InlineData(10, "10%")]
		[InlineData(100, "100%")]
		[InlineData(150, "150%")]
		[InlineData(-25, "-25%")]
		[InlineData(12.5, "12.5%")]
		public void FormatProcentTest(double value, string expected)
		{
		    Quantity q = new Quantity(value, 0.01);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Theory]
		[InlineData(2, 1, "10 m^2")]
		[InlineData(3, 1, "10 m^3")]
		[InlineData(-1, 1, "10 m^-1")]
		[InlineData(-2, 1, "10 m^-2")]
		[InlineData(-3, 1, "10 m^-3")]
		[InlineData(2, 1e-4, "10 cm^2")]
		[InlineData(3, 1e-6, "10 cm^3")]
		[InlineData(2, 1e-6, "10 mm^2")]
		[InlineData(3, 1e-9, "10 mm^3")]
		[InlineData(2, 1e6, "10 km^2")]
		[InlineData(3, 1e9, "10 km^3")]
		[InlineData(-1, 1e2, "10 cm^-1")]
		[InlineData(-2, 1e4, "10 cm^-2")]
		[InlineData(-3, 1e6, "10 cm^-3")]
		[InlineData(3, 1e-18, "10 μm^3")]
		public void FormatUnitPowerTest(
		    int power, double coefficient, string expected)
		{
		    Quantity q = new Quantity(
		        10, coefficient, Quantity.M * power);
		
		    Assert.Equal(expected, q.ToString());
		}
		
		[Fact]
		public void FormatDerivedUnitsWithPrefixesTest()
		{
		    Assert.Equal("10 kN",
		        new Quantity(10, 1e3, Quantity.Worse).ToString());
		
		    Assert.Equal("10 kJ",
		        new Quantity(10, 1e3, Quantity.NM,
		            Kind.Work).ToString());
		
		    Assert.Equal("10 MPa",
		        new Quantity(10, 1e6, Quantity.Pressure).ToString());
		
		    Assert.Equal("10 mV",
		        new Quantity(10, 1e-3, Quantity.Voltage).ToString());
		
		    Assert.Equal("10 kΩ",
		        new Quantity(10, 1e3, Quantity.Resistanse).ToString());
		
		    Assert.Equal("10 MHz",
		        new Quantity(10, 1e6, Quantity.naS,
		            Kind.Gz).ToString());
		
		    Assert.Equal("10 kBq",
		        new Quantity(10, 1e3, Quantity.naS,
		            Kind.Bq).ToString());
		}
		
		[Fact]
		public void FormatSpeedTest()
		{
		    Quantity q = new Quantity(10, Quantity.Speed);
		
		    Assert.Equal("10 m/s", q.ToString());
		}
		
		[Fact]
		public void FormatAccelerationTest()
		{
		    Quantity q = new Quantity(10, Quantity.Acceleration);
		
		    Assert.Equal("10 m/s^2", q.ToString());
		}
		
		[Fact]
		public void FormatUnknownEnergyTest()
		{
		    Quantity q = new Quantity(
		        10, Quantity.NM, Kind.Unknown);
		
		    Assert.Equal("10 m^2*kg/s^2", q.ToString());
		}
		
		[Fact]
		public void FormatArbitraryDimensionTest()
		{
		    Dimension dim = new Dimension(2, 3, -4, 0, 0, 0, 0);
		
		    Quantity q = new Quantity(10, dim);
		
		    Assert.Equal("10 m^2*kg^3/s^4", q.ToString());
		}
		
		[Fact]
		public void FormatAllPositiveExponentsTest()
		{
		    Dimension dim = new Dimension(1, 1, 1, 1, 1, 1, 1);
		
		    Quantity q = new Quantity(10, dim);
		
		    Assert.Equal("10 m*kg*s*A*K*mol*cd", q.ToString());
		}
		
		[Fact]
		public void FormatAllNegativeExponentsTest()
		{
		    Dimension dim = new Dimension(-1, -1, -1, -1, -1, -1, -1);
		
		    Quantity q = new Quantity(10, dim);
		
		    Assert.Equal(
		        "10 m^-1*kg^-1*s^-1*A^-1*K^-1*mol^-1*cd^-1",
		        q.ToString());
		}
		
		[Fact]
		public void FormatNonStandardCoefficientTest()
		{
		    Quantity q = new Quantity(10, 2.5, Quantity.M);
		
		    Assert.Equal("25 m", q.ToString());
		}
		
		[Fact]
		public void FormatNonStandardScalarCoefficientTest()
		{
		    Quantity q = new Quantity(10, 2.5);
		
		    Assert.Equal("25", q.ToString());
		}
		
		[Fact]
		public void FormatNonStandardDerivedCoefficientTest()
		{
		    Quantity q = new Quantity(
		        10, 2.5, Quantity.NM, Kind.Work);
		
		    Assert.Equal("25 J", q.ToString());
		}
		
		[Fact]
		public void ToStringDoesNotModifyQuantityTest()
		{
		    Quantity q = new Quantity(
		        10, 2.5, Quantity.NM, Kind.Work);
		
		    string first = q.ToString();
		    string second = q.ToString();
		
		    Assert.Equal(first, second);
		
		    Assert.Equal(10.0, q.val);
		    Assert.Equal(2.5, q.koef);
		    Assert.Equal(Quantity.NM, q.dimension);
		    Assert.Equal(Kind.Work, q.kind);
		}
    }
}
