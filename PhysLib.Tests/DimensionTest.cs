using System;
using Xunit;
using PhysLib;

namespace PhysLib.Tests
{
    public class DimensionTests
    {
        [Fact]
        public void ConstructorTest()
        {
            Dimension d = new Dimension(1, 2, 3, 4, 5, 6, 7);

            Assert.Equal(1, d.L);
            Assert.Equal(2, d.M);
            Assert.Equal(3, d.T);
            Assert.Equal(4, d.I);
            Assert.Equal(5, d.K);
            Assert.Equal(6, d.N);
            Assert.Equal(7, d.J);
        }

        [Fact]
        public void DefaultConstructorTest()
        {
            Dimension d = new Dimension();

            Assert.Equal(
                new Dimension(0, 0, 0, 0, 0, 0, 0), d);
        }

        [Fact]
        public void EqualityTest()
        {
            Dimension a = new Dimension(1, 0, -1, 0, 0, 0, 0);
            Dimension b = new Dimension(1, 0, -1, 0, 0, 0, 0);

            Assert.True(a == b);
            Assert.False(a != b);
            Assert.Equal(a, b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void InequalityTest()
        {
            Assert.True(Quantity.M != Quantity.Sec);
            Assert.False(Quantity.M == Quantity.Sec);
        }

        [Fact]
        public void AdditionTest()
        {
            Dimension result = Quantity.M + Quantity.M;

            Assert.Equal(Quantity.M2, result);
        }

        [Fact]
        public void SubtractionTest()
        {
            Dimension result = Quantity.M - Quantity.Sec;

            Assert.Equal(Quantity.Speed, result);
        }

        [Fact]
        public void MultiplicationTest()
        {
            Assert.Equal(Quantity.M3, Quantity.M * 3);
            Assert.Equal(Quantity.M3, 3 * Quantity.M);
        }
        
        [Theory]
		[InlineData("L")]
		[InlineData("M")]
		[InlineData("T")]
		[InlineData("I")]
		[InlineData("K")]
		[InlineData("N")]
		[InlineData("J")]
		public void DimensionPropertyIsReadOnly(string name)
		{
			var property = typeof(Dimension).GetProperty(name);

			Assert.NotNull(property);
			Assert.False(property.CanWrite);
		}
		
		[Fact]
		public void OperationsDoNotModifyOperands()
		{
			Dimension a = new Dimension(1, 2, 3, 4, 5, 6, 7);
			Dimension b = new Dimension(7, 6, 5, 4, 3, 2, 1);

			Dimension sum = a + b;
			Dimension difference = a - b;
			Dimension product = a * 3;

			Assert.Equal(
				new Dimension(1, 2, 3, 4, 5, 6, 7), a);

			Assert.Equal(
				new Dimension(7, 6, 5, 4, 3, 2, 1), b);
		}
		
		[Fact]
		public void MultiplicationByZeroTest()
		{
			Dimension d = new Dimension(1, 2, 3, 4, 5, 6, 7);

			Assert.Equal(new Dimension(), d * 0);
		}
		
		[Fact]
		public void NegativePowerTest()
		{
			Dimension d = new Dimension(1, 2, 3, 4, 5, 6, 7);

			Assert.Equal(
				new Dimension(-1, -2, -3, -4, -5, -6, -7),
				d * (-1));
		}
		
		[Fact]
		public void SubtractSameDimensionTest()
		{
			Dimension d = new Dimension(1, 2, 3, 4, 5, 6, 7);

			Assert.Equal(new Dimension(), d - d);
		}
		
		[Fact]
		public void NullComparisonTest()
		{
			Dimension? a = null;
			Dimension b = new Dimension();

			Assert.False(a == b);
			Assert.True(a != b);
			Assert.True(a == null);
			Assert.False(b == null);
		}
		
		[Fact]
		public void AdditionWithZeroDimensionTest()
		{
			Dimension d = new Dimension(1, 2, 3, 4, 5, 6, 7);

			Assert.Equal(d, d + new Dimension());
			Assert.Equal(d, new Dimension() + d);
		}
		
		[Fact]
		public void MechanicsDimensionsTest()
		{
		    // v = l / t
		    Assert.Equal(
		        Quantity.Speed,
		        Quantity.M - Quantity.Sec);
		
		    // a = v / t
		    Assert.Equal(
		        Quantity.Acceleration,
		        Quantity.Speed - Quantity.Sec);
		
		    // F = m * a
		    Assert.Equal(
		        Quantity.Worse,
		        Quantity.Mass + Quantity.Acceleration);
		
		    // p = m * v
		    Assert.Equal(
		        Quantity.Impulse,
		        Quantity.Mass + Quantity.Speed);
		
		    // ρ = m / V
		    Assert.Equal(
		        Quantity.Density,
		        Quantity.Mass - Quantity.M3);
		
		    // A = F * l
		    Assert.Equal(
		        Quantity.NM,
		        Quantity.Worse + Quantity.M);
		
		    // P = A / t
		    Assert.Equal(
		        Quantity.Power,
		        Quantity.NM - Quantity.Sec);
		
		    // p = F / S
		    Assert.Equal(
		        Quantity.Pressure,
		        Quantity.Worse - Quantity.M2);
		
		    // k = F / x
		    Assert.Equal(
		        Quantity.Stiffness,
		        Quantity.Worse - Quantity.M);
		}
		
		[Fact]
		public void ElectromagneticDimensionsTest()
		{
		    // q = I * t
		    Assert.Equal(
		        Quantity.Charge,
		        Quantity.ElectricCurrent + Quantity.Sec);
		
		    // U = A / q
		    Assert.Equal(
		        Quantity.Voltage,
		        Quantity.NM - Quantity.Charge);
		
		    // R = U / I
		    Assert.Equal(
		        Quantity.Resistanse,
		        Quantity.Voltage - Quantity.ElectricCurrent);
		
		    // G = 1 / R
		    Assert.Equal(
		        Quantity.Conductivity,
		        Quantity.Resistanse * (-1));
		
		    // ρ = R * S / l
		    Assert.Equal(
		        Quantity.Resistivity,
		        Quantity.Resistanse + Quantity.M);
		
		    // E = U / l
		    Assert.Equal(
		        Quantity.Strength,
		        Quantity.Voltage - Quantity.M);
		
		    // C = q / U
		    Assert.Equal(
		        Quantity.Capacity,
		        Quantity.Charge - Quantity.Voltage);
		
		    // ε = C / l
		    Assert.Equal(
		        Quantity.ElectricConst,
		        Quantity.Capacity - Quantity.M);
		
		    // σ = q / S
		    Assert.Equal(
		        Quantity.KlnaM2,
		        Quantity.Charge - Quantity.M2);
		
		    // Φ = U * t
		    Assert.Equal(
		        Quantity.MagneticFlux,
		        Quantity.Voltage + Quantity.Sec);
		
		    // B = Φ / S
		    Assert.Equal(
		        Quantity.Induction,
		        Quantity.MagneticFlux - Quantity.M2);
		
		    // L = Φ / I
		    Assert.Equal(
		        Quantity.Inductance,
		        Quantity.MagneticFlux - Quantity.ElectricCurrent);
		
		    // μ = L / l
		    Assert.Equal(
		        Quantity.MagneticConst,
		        Quantity.Inductance - Quantity.M);
		
		    // H = I / l
		    Assert.Equal(
		        Quantity.Magnetization,
		        Quantity.ElectricCurrent - Quantity.M);
		}
		
		[Fact]
		public void ThermodynamicDimensionsTest()
		{
		    Dimension mol = new Dimension(0, 0, 0, 0, 0, 1, 0);
		
		    // M = m / n
		    Assert.Equal(
		        Quantity.Molar_mass,
		        Quantity.Mass - mol);
		
		    // C = Q / ΔT
		    Assert.Equal(
		        Quantity.JK,
		        Quantity.NM - Quantity.Temperature);
		
		    // c = Q / (m * ΔT)
		    Assert.Equal(
		        Quantity.HC_KG,
		        Quantity.NM - Quantity.Mass - Quantity.Temperature);
		
		    // Cm = Q / (n * ΔT)
		    Assert.Equal(
		        Quantity.Molar_hc,
		        Quantity.NM - mol - Quantity.Temperature);
		
		    // Удельная энергия
		    Assert.Equal(
		        Quantity.J_kg,
		        Quantity.NM - Quantity.Mass);
		}
		
		[Fact]
		public void OtherDimensionsTest()
		{
		    // Площадь
		    Assert.Equal(Quantity.M2, Quantity.M * 2);
		
		    // Объём
		    Assert.Equal(Quantity.M3, Quantity.M * 3);
		
		    // Обратная длина
		    Assert.Equal(Quantity.M_, Quantity.M * (-1));
		
		    // Обратная площадь
		    Assert.Equal(Quantity.M_2, Quantity.M * (-2));
		
		    // Обратный объём
		    Assert.Equal(Quantity.M_3, Quantity.M * (-3));
		
		    // Частота
		    Assert.Equal(Quantity.naS, Quantity.Sec * (-1));
		
		    // Яркость и освещённость
		    Assert.Equal(
		        Quantity.CDnaM2,
		        Quantity.CD - Quantity.M2);
		
		    // Безразмерная величина
		    Assert.Equal(
		        Quantity.NONEdim,
		        Quantity.M - Quantity.M);
		}
    }
}
