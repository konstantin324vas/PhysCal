using System;
using Xunit;
using PhysLib;

namespace PhysLib.Tests
{
    public class ParserTests
    {
        private static void AssertQuantity(
            Quantity q,
            double expected,
            Dimension dimension,
            Kind kind)
        {
            Assert.Equal(expected, q.val * q.koef, 10);
            Assert.Equal(dimension, q.dimension);
            Assert.Equal(kind, q.kind);
        }

        [Theory]
        [InlineData("0", 0)]
        [InlineData("1", 1)]
        [InlineData("123", 123)]
        [InlineData("1.5", 1.5)]
        [InlineData("1,5", 1.5)]
        [InlineData("0.001", 0.001)]
        [InlineData(".5", 0.5)]
        [InlineData(",5", 0.5)]
        [InlineData("-10", -10)]
        [InlineData("+10", 10)]
        [InlineData("-1.5", -1.5)]
        [InlineData("-.5", -0.5)]
        public void ParseScalarTest(
            string input, double expected)
        {
            AssertQuantity(
                Phys.QuantityParse(input),
                expected,
                Quantity.NONEdim,
                Kind.None_kind);
        }
        
        [Theory]
		[InlineData("1e3", 1000)]
		[InlineData("1E3", 1000)]
		[InlineData("2e+3", 2000)]
		[InlineData("2e-3", 0.002)]
		[InlineData("-2e3", -2000)]
		[InlineData("1.5e2", 150)]
		[InlineData("1,5e2", 150)]
		[InlineData("0e10", 0)]
		public void ParseScientificNotationTest(
		    string input, double expected)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        expected,
		        Quantity.NONEdim,
		        Kind.None_kind);
		}
		
		[Fact]
		public void ParseBaseUnitsTest()
		{
		    AssertQuantity(
		        Phys.QuantityParse("10m"),
		        10, Quantity.M, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10kg"),
		        10, Quantity.Mass, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10s"),
		        10, Quantity.Sec, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10A"),
		        10, Quantity.ElectricCurrent, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10K"),
		        10, Quantity.Temperature, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10mol"),
		        10, new Dimension(0, 0, 0, 0, 0, 1, 0),
		        Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10cd"),
		        10, Quantity.CD, Kind.Cd);
		}
		
		[Theory]
		[InlineData("10m", 10)]
		[InlineData("-10m", -10)]
		[InlineData("+10m", 10)]
		[InlineData("1.5m", 1.5)]
		[InlineData("1,5m", 1.5)]
		[InlineData(".5m", 0.5)]
		[InlineData("2e3m", 2000)]
		[InlineData("2e-3m", 0.002)]
		[InlineData("10 m", 10)]
		[InlineData(" 10 m ", 10)]
		[InlineData("0m", 0)]
		public void ParseNumberWithUnitTest(
		    string input, double expected)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        expected,
		        Quantity.M,
		        Kind.None_kind);
		}
		
		[Theory]
		[InlineData("π", 1)]
		[InlineData("2π", 2)]
		[InlineData("-π", -1)]
		[InlineData("+π", 1)]
		[InlineData("-2π", -2)]
		[InlineData("π/2", 0.5)]
		[InlineData("π/4", 0.25)]
		[InlineData("3π/2", 1.5)]
		public void ParsePiTest(
		    string input, double multiplier)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        multiplier * Math.PI,
		        Quantity.NONEdim,
		        Kind.None_kind);
		}
		
		[Theory]
		[InlineData("1Qm", 1e30)]
		[InlineData("1Rm", 1e27)]
		[InlineData("1Ym", 1e24)]
		[InlineData("1Zm", 1e21)]
		[InlineData("1Em", 1e18)]
		[InlineData("1Pm", 1e15)]
		[InlineData("1Tm", 1e12)]
		[InlineData("1Gm", 1e9)]
		[InlineData("1Mm", 1e6)]
		[InlineData("1km", 1e3)]
		[InlineData("1hm", 1e2)]
		[InlineData("1dam", 1e1)]
		[InlineData("1dm", 1e-1)]
		[InlineData("1cm", 1e-2)]
		[InlineData("1mm", 1e-3)]
		[InlineData("1μm", 1e-6)]
		[InlineData("1µm", 1e-6)]
		[InlineData("1um", 1e-6)]
		[InlineData("1nm", 1e-9)]
		[InlineData("1pm", 1e-12)]
		[InlineData("1fm", 1e-15)]
		[InlineData("1am", 1e-18)]
		[InlineData("1zm", 1e-21)]
		[InlineData("1ym", 1e-24)]
		[InlineData("1rm", 1e-27)]
		[InlineData("1qm", 1e-30)]
		public void ParsePrefixTest(string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(1.0, q.val);
		
		    Assert.Equal(
		        1.0, q.koef / expected, 10);
		
		    Assert.Equal(Quantity.M, q.dimension);
		    Assert.Equal(Kind.None_kind, q.kind);
		}
		
		[Theory]
		[InlineData("1kg", 1)]
		[InlineData("1g", 1e-3)]
		[InlineData("1mg", 1e-6)]
		[InlineData("1μg", 1e-9)]
		[InlineData("1ng", 1e-12)]
		[InlineData("1Mg", 1e3)]
		[InlineData("1Gg", 1e6)]
		[InlineData("1tn", 1e3)]
		public void ParseMassTest(string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(input);
		
		    Assert.Equal(
		        1.0, q.val * q.koef / expected, 10);
		
		    Assert.Equal(Quantity.Mass, q.dimension);
		    Assert.Equal(Kind.None_kind, q.kind);
		}
		
		[Theory]
		[InlineData("1min", 60)]
		[InlineData("2min", 120)]
		[InlineData("1h", 3600)]
		[InlineData("2h", 7200)]
		[InlineData("0.5h", 1800)]
		[InlineData("1ms", 0.001)]
		public void ParseTimeTest(string input, double expected)
		{
			AssertQuantity(
				Phys.QuantityParse(input),
				expected,
				Quantity.Sec,
				Kind.None_kind);
		}
		
		[Theory]
		[InlineData("1rad", 1)]
		[InlineData("180°", Math.PI)]
		[InlineData("90°", Math.PI / 2)]
		[InlineData("360°", 2 * Math.PI)]
		[InlineData("60′", Math.PI / 180)]
		[InlineData("3600″", Math.PI / 180)]
		[InlineData("πrad", Math.PI)]
		[InlineData("π/2rad", Math.PI / 2)]
		public void ParseAngleTest(string input, double expected)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        expected,
		        Quantity.NONEdim,
		        Kind.Rad);
		}
		
		[Fact]
		public void ParseSolidAngleTest()
		{
		    AssertQuantity(
		        Phys.QuantityParse("2srad"),
		        2,
		        Quantity.NONEdim,
		        Kind.Srad);
		}
		
		[Theory]
		[InlineData("m^2", 2, 1)]
		[InlineData("m^3", 3, 1)]
		[InlineData("m^-1", -1, 1)]
		[InlineData("m^-2", -2, 1)]
		[InlineData("m^-3", -3, 1)]
		[InlineData("m^0", 0, 1)]
		[InlineData("m^1", 1, 1)]
		[InlineData("cm^2", 2, 1e-4)]
		[InlineData("cm^3", 3, 1e-6)]
		[InlineData("mm^2", 2, 1e-6)]
		[InlineData("mm^3", 3, 1e-9)]
		[InlineData("km^2", 2, 1e6)]
		[InlineData("km^3", 3, 1e9)]
		[InlineData("cm^-1", -1, 1e2)]
		[InlineData("cm^-2", -2, 1e4)]
		[InlineData("cm^-3", -3, 1e6)]
		[InlineData("km^-2", -2, 1e-6)]
		[InlineData("μm^3", 3, 1e-18)]
		public void ParseUnitPowerTest(
		    string unit, int power, double expected)
		{
		    Quantity q = Phys.QuantityParse("1" + unit);
		
		    Assert.Equal(
		        1.0, q.val * q.koef / expected, 10);
		
		    Assert.Equal(
		        Quantity.M * power, q.dimension);
		
		    Assert.Equal(Kind.None_kind, q.kind);
		}
		
		[Fact]
		public void ParseMechanicalUnitsTest()
		{
		    AssertQuantity(
		        Phys.QuantityParse("10N"),
		        10, Quantity.Worse, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10J"),
		        10, Quantity.NM, Kind.Work);
		
		    AssertQuantity(
		        Phys.QuantityParse("10N*m"),
		        10, Quantity.NM, Kind.N_m);
		
		    AssertQuantity(
		        Phys.QuantityParse("10W"),
		        10, Quantity.Power, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10Pa"),
		        10, Quantity.Pressure, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10N/m"),
		        10, Quantity.Stiffness, Kind.None_kind);
		}
		
		[Fact]
		public void ParseElectricalUnitsTest()
		{
		    AssertQuantity(
		        Phys.QuantityParse("10q"),
		        10, Quantity.Charge, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10V"),
		        10, Quantity.Voltage, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10Ω"),
		        10, Quantity.Resistanse, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10S"),
		        10, Quantity.Conductivity, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10F"),
		        10, Quantity.Capacity, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10H"),
		        10, Quantity.Inductance, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10T"),
		        10, Quantity.Induction, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("10Wb"),
		        10, Quantity.MagneticFlux, Kind.None_kind);
		}
		
		[Theory]
		[InlineData("10J", Kind.Work)]
		[InlineData("10N*m", Kind.N_m)]
		public void ParseEnergyKindTest(string input, Kind kind)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        10, Quantity.NM, kind);
		}
		
		[Theory]
		[InlineData("10Hz", Kind.Gz)]
		[InlineData("10Bq", Kind.Bq)]
		[InlineData("10rad/s", Kind.Rad_S)]
		[InlineData("10s^-1", Kind.Unknown)]
		public void ParseFrequencyKindTest(string input, Kind kind)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        10, Quantity.naS, kind);
		}
		
		[Theory]
		[InlineData("10cd", Kind.Cd)]
		[InlineData("10lm", Kind.Lm)]
		public void ParseLuminousKindTest(string input, Kind kind)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        10, Quantity.CD, kind);
		}
		
		[Theory]
		[InlineData("10lx", Kind.Lx)]
		[InlineData("10cd/m^2", Kind.Cd_m2)]
		public void ParsePhotometricKindTest(string input, Kind kind)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        10, Quantity.CDnaM2, kind);
		}
		
		[Fact]
		public void ParseDerivedUnitsWithPrefixesTest()
		{
		    AssertQuantity(
		        Phys.QuantityParse("2kN"),
		        2000, Quantity.Worse, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("5kJ"),
		        5000, Quantity.NM, Kind.Work);
		
		    AssertQuantity(
		        Phys.QuantityParse("2MPa"),
		        2e6, Quantity.Pressure, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("3mV"),
		        0.003, Quantity.Voltage, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("5kΩ"),
		        5000, Quantity.Resistanse, Kind.None_kind);
		
		    AssertQuantity(
		        Phys.QuantityParse("2MHz"),
		        2e6, Quantity.naS, Kind.Gz);
		
		    AssertQuantity(
		        Phys.QuantityParse("3kBq"),
		        3000, Quantity.naS, Kind.Bq);
		}
		
		[Theory]
		[InlineData("10m/s", 10)]
		[InlineData("36km/h", 10)]
		[InlineData("72km/h", 20)]
		[InlineData("60m/min", 1)]
		[InlineData("100cm/s", 1)]
		[InlineData("1mm/ms", 1)]
		public void ParseSpeedTest(string input, double expected)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        expected, Quantity.Speed, Kind.None_kind);
		}
		
		[Theory]
		[InlineData("10m/s^2", 10)]
		[InlineData("100cm/s^2", 1)]
		public void ParseAccelerationTest(
		    string input, double expected)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        expected, Quantity.Acceleration, Kind.None_kind);
		}
		
		[Theory]
		[InlineData("1000kg/m^3", 1000)]
		[InlineData("1g/cm^3", 1000)]
		[InlineData("2g/cm^3", 2000)]
		[InlineData("1kg/dm^3", 1000)]
		public void ParseDensityTest(string input, double expected)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        expected, Quantity.Density, Kind.None_kind);
		}
		
		[Fact]
		public void ParseForceFromBaseUnitsTest()
		{
		    AssertQuantity(
		        Phys.QuantityParse("10kg*m/s^2"),
		        10, Quantity.Worse, Kind.None_kind);
		}
		
		[Fact]
		public void ParseEnergyFromBaseUnitsTest()
		{
		    AssertQuantity(
		        Phys.QuantityParse("10kg*m^2/s^2"),
		        10, Quantity.NM, Kind.Unknown);
		}
		
		[Fact]
		public void ParsePressureFromBaseUnitsTest()
		{
		    AssertQuantity(
		        Phys.QuantityParse("10kg/m*s^2"),
		        10, Quantity.Pressure, Kind.None_kind);
		}
		
		[Theory]
		[InlineData("10m/m", 10)]
		[InlineData("1km/m", 1000)]
		[InlineData("1m/km", 0.001)]
		[InlineData("1cm/mm", 10)]
		[InlineData("1kg/g", 1000)]
		[InlineData("1h/s", 3600)]
		public void ParseDimensionCancellationTest(
		    string input, double expected)
		{
		    AssertQuantity(
		        Phys.QuantityParse(input),
		        expected, Quantity.NONEdim, Kind.None_kind);
		}
		
		[Theory]
		[InlineData("")]
		[InlineData(" ")]
		[InlineData("-")]
		[InlineData("+")]
		[InlineData(".")]
		[InlineData(",")]
		[InlineData("--10")]
		[InlineData("++10")]
		[InlineData("+-10")]
		[InlineData("1.2.3")]
		[InlineData("1,2,3")]
		[InlineData("1e")]
		[InlineData("1e+")]
		[InlineData("1e-")]
		[InlineData("NaN")]
		[InlineData("Infinity")]
		public void ParseInvalidNumberTest(string input)
		{
		    Assert.Throws<ArgumentException>(
		        () => Phys.QuantityParse(input));
		}
		
		[Theory]
		[InlineData("10xyz")]
		[InlineData("10abc")]
		[InlineData("10meters")]
		[InlineData("10mxyz")]
		[InlineData("10sxyz")]
		[InlineData("10@")]
		[InlineData("10#")]
		public void ParseUnknownUnitTest(string input)
		{
		    Assert.Throws<ArgumentException>(
		        () => Phys.QuantityParse(input));
		}
		
		[Theory]
		[InlineData("10m^")]
		[InlineData("10m^^2")]
		[InlineData("10m^+")]
		[InlineData("10m^-")]
		[InlineData("10m^2.5")]
		[InlineData("10m^2,5")]
		[InlineData("10m^x")]
		public void ParseInvalidPowerTest(string input)
		{
		    Assert.Throws<ArgumentException>(
		        () => Phys.QuantityParse(input));
		}
		
		[Theory]
		[InlineData("10m*")]
		[InlineData("10m/")]
		[InlineData("10m**s")]
		[InlineData("10m//s")]
		[InlineData("10m/*s")]
		[InlineData("10m*/s")]
		[InlineData("10*m")]
		[InlineData("10/s")]
		[InlineData("10m+s")]
		[InlineData("10m-s")]
		public void ParseInvalidSeparatorTest(string input)
		{
		    Assert.Throws<ArgumentException>(
		        () => Phys.QuantityParse(input));
		}
		
		[Theory]
		[InlineData("ππ")]
		[InlineData("2ππ")]
		[InlineData("π/")]
		[InlineData("π/abc")]
		[InlineData("π/2.5.3")]
		public void ParseInvalidPiTest(string input)
		{
		    Assert.Throws<ArgumentException>(
		        () => Phys.QuantityParse(input));
		}
		
		[Fact]
		public void ParsePiDivisionByZeroTest()
		{
		    Assert.Throws<DivideByZeroException>(
		        () => Phys.QuantityParse("π/0"));
		}
    }
}
