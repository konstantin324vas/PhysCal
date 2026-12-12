using System;
using Xunit;

namespace PhysLib.Tests
{
    public class ComprehensivePhysicsTests
    {
        private static Quantity SI(string input)
        {
            return Phys.QuantityParse(
                input, UnitSystems.SI);
        }

        private static Quantity Game(string input)
        {
            return Phys.QuantityParse(
                input, UnitSystems.Game);
        }

        private static void AssertQuantity(
            Quantity expected,
            Quantity actual)
        {
            Assert.Equal(
                expected.dimension,
                actual.dimension);

            double e = expected.val * expected.koef;
            double a = actual.val * actual.koef;

            Assert.True(double.IsFinite(e));
            Assert.True(double.IsFinite(a));

            double tolerance =
                Math.Abs(e) * 1e-12;

            Assert.InRange(
                a,
                e - tolerance,
                e + tolerance);
        }

        // Здесь будут тесты.
        
        [Fact]
		public void VelocityTest()
		{
		    Quantity result =
		        Game("10toise") / Game("4goutte");
		
		    AssertQuantity(SI("5m/s"), result);
		}
		
		[Fact]
		public void AccelerationTest()
		{
		    Quantity result =
		        SI("20m/s") / Game("4goutte");
		
		    AssertQuantity(SI("5m/s^2"), result);
		}
		
		[Fact]
		public void NewtonSecondLawTest()
		{
		    Quantity result =
		        Game("8livre") * SI("3m/s^2");
		
		    AssertQuantity(Game("12darion"), result);
		}
		
		[Fact]
		public void MomentumTest()
		{
		    Quantity result =
		        Game("8livre") * SI("5m/s");
		
		    AssertQuantity(SI("20kg*m/s"), result);
		}
		
		[Fact]
		public void MechanicalWorkTest()
		{
		    Quantity result =
		        Game("10darion") * Game("3toise");
		
		    AssertQuantity(Game("30triel"), result);
		}
		
		[Fact]
		public void KineticEnergyTest()
		{
		    Quantity m = Game("8livre");
		    Quantity v = SI("5m/s");
		
		    Quantity result =
		        m * v * v / SI("2");
		
		    AssertQuantity(Game("25triel"), result);
		}
		
		[Fact]
		public void MechanicalPowerTest()
		{
		    Quantity result =
		        Game("100triel") / Game("5goutte");
		
		    AssertQuantity(Game("20zidd"), result);
		}
		
		[Fact]
		public void PressureTest()
		{
		    Quantity result =
		        Game("100darion") / Game("5toise^2");
		
		    AssertQuantity(Game("20imal"), result);
		}
		
		[Fact]
		public void DensityTest()
		{
		    Quantity result =
		        Game("1stone") / Game("2gallon");
		
		    AssertQuantity(SI("1000kg/m^3"), result);
		}
		
		[Fact]
		public void HookeLawTest()
		{
		    Quantity result =
		        Game("12darion") / Game("3pied");
		
		    AssertQuantity(SI("12N/m"), result);
		}
		
		[Fact]
		public void OhmLawCurrentTest()
		{
		    Quantity result =
		        Game("12lard") / Game("4morr");
		
		    AssertQuantity(Game("3albert"), result);
		}
		
		[Fact]
		public void OhmLawVoltageTest()
		{
		    Quantity result =
		        Game("3albert") * Game("4morr");
		
		    AssertQuantity(Game("12lard"), result);
		}
		
		[Fact]
		public void OhmLawResistanceTest()
		{
		    Quantity result =
		        Game("12lard") / Game("3albert");
		
		    AssertQuantity(Game("4morr"), result);
		}
		
		[Fact]
		public void ElectricalPowerTest()
		{
		    Quantity result =
		        Game("6lard") * Game("5albert");
		
		    AssertQuantity(Game("30zidd"), result);
		}
		
		[Fact]
		public void ElectricalEnergyTest()
		{
		    Quantity result =
		        Game("10zidd") * Game("3coupe");
		
		    AssertQuantity(Game("1800triel"), result);
		}
		
		[Fact]
		public void JouleLenzLawTest()
		{
		    Quantity i = Game("2albert");
		    Quantity r = Game("3morr");
		    Quantity t = Game("10goutte");
		
		    Quantity result = i * i * r * t;
		
		    AssertQuantity(Game("120triel"), result);
		}
		
		[Fact]
		public void ElectricalChargeTest()
		{
		    Quantity result =
		        Game("3albert") * Game("2coupe");
		
		    AssertQuantity(Game("360kason"), result);
		}
		
		[Fact]
		public void CapacitanceTest()
		{
		    Quantity result =
		        Game("20kason") / Game("5lard");
		
		    AssertQuantity(Game("4nimif"), result);
		}
		
		[Fact]
		public void MagneticFluxTest()
		{
		    Quantity result =
		        Game("3ragna") * Game("2toise^2");
		
		    AssertQuantity(Game("6odolo"), result);
		}
		
		[Fact]
		public void InductanceTest()
		{
		    Quantity result =
		        Game("12odolo") / Game("3albert");
		
		    AssertQuantity(Game("4lesti"), result);
		}
		
		[Fact]
		public void HeatEnergyTest()
		{
		    Quantity c = SI("4200J/kg/K");
		    Quantity m = Game("4livre");
		    Quantity dt = Game("10brigitte");
		
		    Quantity result = c * m * dt;
		
		    AssertQuantity(Game("42000triel"), result);
		}
		
		[Fact]
		public void HeatCapacityTest()
		{
		    Quantity result =
		        Game("500triel") /
		        Game("10brigitte");
		
		    AssertQuantity(SI("100J/K"), result);
		}
		
		[Fact]
		public void SpecificHeatCapacityTest()
		{
		    Quantity result =
		        Game("1000triel") /
		        Game("4livre") /
		        Game("10brigitte");
		
		    AssertQuantity(SI("100J/kg/K"), result);
		}
		
		[Fact]
		public void MolarMassTest()
		{
		    Quantity result =
		        Game("12dram") / Game("1cels");
		
		    AssertQuantity(SI("12g/mol"), result);
		}
		
		[Fact]
		public void AmountOfSubstanceTest()
		{
		    Quantity result =
		        Game("24dram") /
		        SI("12g/mol");
		
		    AssertQuantity(Game("2cels"), result);
		}
		
		[Fact]
		public void MolarConcentrationTest()
		{
		    Quantity result =
		        Game("4cels") / Game("2toise^3");
		
		    AssertQuantity(
		        SI("0.48828125mol/m^3"),
		        result);
		}
		
		[Fact]
		public void LuminousFluxTest()
		{
		    Quantity result =
		        Game("5cera") * Game("2steradian");
		
		    AssertQuantity(Game("10luma"), result);
		    Assert.Equal(Kind.Lm, result.kind);
		}
		
		[Fact]
		public void IlluminanceTest()
		{
		    Quantity result =
		        Game("20luma") / Game("2toise^2");
		
		    AssertQuantity(Game("10luxar"), result);
		    Assert.Equal(Kind.Lx, result.kind);
		}
		
		[Fact]
		public void LuminanceTest()
		{
		    Quantity result =
		        Game("20cera") / Game("2toise^2");
		
		    AssertQuantity(Game("10nitor"), result);
		    Assert.Equal(Kind.Cd_m2, result.kind);
		}
		
		[Fact]
		public void AngularVelocityTest()
		{
		    Quantity result =
		        Game("12radian") / Game("3goutte");
		
		    AssertQuantity(SI("4rad/s"), result);
		    Assert.Equal(Kind.Rad_S, result.kind);
		}
    }
}
