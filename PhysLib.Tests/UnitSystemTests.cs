using System;
using System.Collections.Generic;
using Xunit;
using PhysLib;

namespace PhysLib.Tests
{
    public class UnitSystemTests
    {
        private static readonly UnitSystem TestSystem =
		    new UnitSystem(
		        "Test",
		        new Dictionary<string,
		            (double coef, Dimension dimen, Kind ki)>
		        {
		            { "foo", (2.0, Quantity.M, Kind.None_kind) },
		            { "bar", (3.0, Quantity.Mass, Kind.None_kind) }
		        },
		        new Dictionary<string, double>
		        {
		            { "k", 1000.0 }
		        },
		        new string?[]
		        {
		            "foo", "bar", null, null,
		            null, null, null
		        });
		        
		private static readonly UnitSystem RestrictedSystem =
			new UnitSystem(
				"Restricted",
				new Dictionary<string,
					(double coef, Dimension dimen, Kind ki)>
				{
					{ "foo", (2.0, Quantity.M, Kind.None_kind) },
					{ "bar", (3.0, Quantity.Mass, Kind.None_kind) }
				},
				new Dictionary<string, double>
				{
					{ "k", 1000.0 },
					{ "m", 0.001 }
				},
				new string?[]
				{
					"foo", "bar", null, null,
					null, null, null
				},
				new string[] { "foo" });
				
		private static readonly UnitSystem SpecialSymbolSystem =
		    new UnitSystem(
		        "SpecialSymbols",
		        new Dictionary<string, (double, Dimension, Kind)>
		        {
		            ["axe"] = (2, Quantity.M, Kind.None_kind),
		            ["rod"] = (3, Quantity.M, Kind.None_kind),
		            ["@"] = (5, Quantity.M, Kind.None_kind),
		            ["#"] = (7, Quantity.M, Kind.None_kind)
		        },
		        new Dictionary<string, double>(),
		        new string?[]
		        {
		            "axe", null, null, null, null, null, null
		        }
		    );
        
        [Theory]
        [InlineData("10m")]
        [InlineData("25km")]
        [InlineData("10J")]
        [InlineData("72km/h")]
        [InlineData("10cm^2")]
        [InlineData("90°")]
        [InlineData("25%")]
        [InlineData("π")]
        public void ExplicitSITest(string input)
        {
            Quantity a = Phys.QuantityParse(input);
            Quantity b = Phys.QuantityParse(
                input, UnitSystems.SI);

            Assert.Equal(a.val, b.val);
            Assert.Equal(a.koef, b.koef);
            Assert.Equal(a.dimension, b.dimension);
            Assert.Equal(a.kind, b.kind);
        }
        
        [Theory]
		[InlineData("10foo", 20)]
		[InlineData("5foo", 10)]
		[InlineData("2kfoo", 4000)]
		public void CustomUnitSystemTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(input, TestSystem);
		
		    Assert.Equal(expected, q.val * q.koef, 10);
		    Assert.Equal(Quantity.M, q.dimension);
		    Assert.Equal(Kind.None_kind, q.kind);
		}
		
		[Fact]
		public void CustomMassUnitTest()
		{
		    Quantity q = Phys.QuantityParse("5bar", TestSystem);
		
		    Assert.Equal(15.0, q.val * q.koef, 10);
		    Assert.Equal(Quantity.Mass, q.dimension);
		}
		
		[Fact]
		public void CustomUnitPowerTest()
		{
		    Quantity q = Phys.QuantityParse("3foo^2", TestSystem);
		
		    Assert.Equal(12.0, q.val * q.koef, 10);
		    Assert.Equal(Quantity.M2, q.dimension);
		}
		
		[Fact]
		public void CustomUnitSystemIsolationTest()
		{
		    Assert.Throws<ArgumentException>(
		        () => Phys.QuantityParse("10foo", UnitSystems.SI));
		
		    Assert.Throws<ArgumentException>(
		        () => Phys.QuantityParse("10m", TestSystem));
		}
		
		[Theory]
		[InlineData("10foo", "10 foo")]
		[InlineData("5bar", "5 bar")]
		[InlineData("2kfoo", "2 kfoo")]
		public void CustomSystemFormatTest(
		    string input, string expected)
		{
		    Quantity q = Phys.QuantityParse(input, TestSystem);
		
		    Assert.Equal(expected, q.ToString(TestSystem));
		}
		
		[Fact]
		public void CustomSystemToSIFormatTest()
		{
		    Quantity q = Phys.QuantityParse("10foo", TestSystem);
		
		    Assert.Equal("20 m", q.ToString(UnitSystems.SI));
		}
		
		[Fact]
		public void SIToCustomSystemFormatTest()
		{
		    Quantity q = Phys.QuantityParse("10m");
		
		    string result = q.ToString(TestSystem);
		
		    Quantity parsed = Phys.QuantityParse(result, TestSystem);
		
		    Assert.Equal(q.val * q.koef,
		        parsed.val * parsed.koef, 10);
		
		    Assert.Equal(q.dimension, parsed.dimension);
		    Assert.Equal(q.kind, parsed.kind);
		}
		
		[Theory]
		[InlineData(0, "m")]
		[InlineData(1, "kg")]
		[InlineData(2, "s")]
		[InlineData(3, "A")]
		[InlineData(4, "K")]
		[InlineData(5, "mol")]
		[InlineData(6, "cd")]
		public void SIBaseUnitsTest(int index, string expected)
		{
		    Assert.Equal(
		        expected, UnitSystems.SI.BaseUnits[index]);
		}
		
		[Fact]
		public void CustomBaseUnitsTest()
		{
		    Assert.Equal("foo", TestSystem.BaseUnits[0]);
		    Assert.Equal("bar", TestSystem.BaseUnits[1]);
		    Assert.Null(TestSystem.BaseUnits[2]);
		}
		
		[Fact]
		public void InvalidBaseUnitsCountTest()
		{
		    Assert.Throws<ArgumentException>(() =>
		        new UnitSystem(
		            "Invalid",
		            new(),
		            new(),
		            new string?[] { "m" }));
		}
		
		[Fact]
		public void UnknownBaseUnitTest()
		{
		    Assert.Throws<ArgumentException>(() =>
		        new UnitSystem(
		            "Invalid",
		            new(),
		            new(),
		            new string?[]
		            {
		                "foo", null, null, null,
		                null, null, null
		            }));
		}
		
		[Theory]
		[InlineData("20m^2", "5 foo^2")]
		[InlineData("24m^3", "3 foo^3")]
		[InlineData("12kg/m", "8 bar/foo")]
		[InlineData("12kg*m", "2 foo*bar")]
		[InlineData("6m^-1", "12 foo^-1")]
		[InlineData("12m^-2", "48 foo^-2")]
		[InlineData("3kg/m^3", "8 bar/foo^3")]
		public void CustomCompoundFormatTest(
			string input, string expected)
		{
			Quantity q = Phys.QuantityParse(input);

			Assert.Equal(expected, q.ToString(TestSystem));
		}
		
		[Theory]
		[InlineData("20m^2")]
		[InlineData("24m^3")]
		[InlineData("12kg/m")]
		[InlineData("12kg*m")]
		[InlineData("6m^-1")]
		[InlineData("12m^-2")]
		[InlineData("3kg/m^3")]
		public void CustomCompoundRoundTripTest(string input)
		{
			Quantity original = Phys.QuantityParse(input);

			string formatted = original.ToString(TestSystem);

			Quantity restored =
				Phys.QuantityParse(formatted, TestSystem);

			Assert.Equal(
				original.val * original.koef,
				restored.val * restored.koef,
				10);

			Assert.Equal(original.dimension, restored.dimension);
			Assert.Equal(original.kind, restored.kind);
		}
		
		[Fact]
		public void MissingBaseUnitTest()
		{
		    Quantity q = Phys.QuantityParse("10m/s");
		
		    Assert.Throws<InvalidOperationException>(
		        () => q.ToString(TestSystem));
		}
		
		[Theory]
		[InlineData("foo", true)]
		[InlineData("bar", false)]
		[InlineData("unknown", false)]
		public void AllowsPrefixTest(
		    string symbol, bool expected)
		{
		    Assert.Equal(
		        expected,
		        RestrictedSystem.AllowsPrefix(symbol));
		}
		
		[Theory]
		[InlineData("10foo", 20.0)]
		[InlineData("10kfoo", 20000.0)]
		[InlineData("10mfoo", 0.02)]
		[InlineData("10bar", 30.0)]
		public void AllowedPrefixParseTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(
		        input, RestrictedSystem);
		
		    Assert.Equal(expected, q.val * q.koef, 10);
		}
		
		[Theory]
		[InlineData("10kbar")]
		[InlineData("10mbar")]
		public void ForbiddenPrefixParseTest(string input)
		{
		    Assert.Throws<ArgumentException>(() =>
		        Phys.QuantityParse(input, RestrictedSystem));
		}
		
		[Fact]
		public void ForbiddenPrefixFormatTest()
		{
		    Quantity q = Phys.QuantityParse("2kbar", TestSystem);
		
		    string result = q.ToString(RestrictedSystem);
		
		    Assert.Equal("2000 bar", result);
		}
		
		[Fact]
		public void AllowedPrefixFormatTest()
		{
		    Quantity q = Phys.QuantityParse("2kfoo", TestSystem);
		
		    Assert.Equal(
		        "2 kfoo",
		        q.ToString(RestrictedSystem));
		}
		
		[Fact]
		public void UnknownPrefixableUnitTest()
		{
		    Assert.Throws<ArgumentException>(() =>
		        new UnitSystem(
		            "Invalid",
		            new(),
		            new(),
		            null,
		            new string[] { "foo" }));
		}
		
		[Theory]
		[InlineData("m")]
		[InlineData("g")]
		[InlineData("J")]
		[InlineData("N")]
		[InlineData("Pa")]
		[InlineData("Ω")]
		public void SIPrefixPermissionTest(string symbol)
		{
			Assert.True(UnitSystems.SI.AllowsPrefix(symbol));
		}
		
		[Theory]
		[InlineData("10 foo 5 foo", 30)]
		[InlineData("2 kfoo 5 foo", 4010)]
		[InlineData("3 bar 2 bar", 15)]
		public void CustomMixedQuantityTest(
		    string input, double expected)
		{
		    Quantity q = Phys.QuantityParse(input, TestSystem);
		
		    Assert.Equal(expected, q.val * q.koef, 10);
		}
		
		[Theory]
		[InlineData("-2kfoo5foo", -4010)]
		[InlineData("-2kfoo+5foo", -3990)]
		[InlineData("2kfoo-5foo", 3990)]
		[InlineData("-3bar2bar", -15)]
		public void SignedCustomMixedQuantityTest(
			string input, double expected)
		{
			Quantity q = Phys.QuantityParse(
				input, TestSystem);

			Assert.Equal(expected, q.val * q.koef, 10);
		}
		
		[Theory]
		[InlineData("2axe3rod", 13)]
		[InlineData("2axe3axe", 10)]
		[InlineData("2@3#", 31)]
		[InlineData("2#3@", 29)]
		[InlineData("2axe3@", 19)]
		[InlineData("2@3axe", 16)]
		[InlineData("-2axe3rod", -13)]
		[InlineData("-2@+3#", 11)]
		[InlineData("2axe3rod4@", 33)]
		[InlineData("2 axe 3 rod", 13)]
		public void SpecialSymbolMixedQuantityTest(
			string input, double expected)
		{
			Quantity q = Phys.QuantityParse(
				input, SpecialSymbolSystem);

			Assert.Equal(expected, q.val * q.koef, 10);
			Assert.Equal(Quantity.M, q.dimension);
			Assert.Equal(Kind.None_kind, q.kind);
		}
    }
}
