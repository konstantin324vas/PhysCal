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
        });
        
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
    }
}
