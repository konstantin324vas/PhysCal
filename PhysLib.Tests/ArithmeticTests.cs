using System;
using Xunit;
using PhysLib;

namespace PhysLib.Tests
{
    public class ArithmeticTests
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

        [Fact]
        public void AdditionTest()
        {
            Quantity a = new Quantity(10, Quantity.M);
            Quantity b = new Quantity(5, Quantity.M);

            AssertQuantity(
                a + b, 15, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void SubtractionTest()
        {
            Quantity a = new Quantity(10, Quantity.M);
            Quantity b = new Quantity(5, Quantity.M);

            AssertQuantity(
                a - b, 5, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void AdditionDifferentCoefficientsTest()
        {
            // 2 км + 500 м = 2500 м
            Quantity a = new Quantity(2, 1000, Quantity.M);
            Quantity b = new Quantity(500, Quantity.M);

            AssertQuantity(
                a + b, 2500, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void SubtractionDifferentCoefficientsTest()
        {
            // 2 км - 500 м = 1500 м
            Quantity a = new Quantity(2, 1000, Quantity.M);
            Quantity b = new Quantity(500, Quantity.M);

            AssertQuantity(
                a - b, 1500, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void NegativeResultTest()
        {
            Quantity a = new Quantity(5, Quantity.M);
            Quantity b = new Quantity(10, Quantity.M);

            AssertQuantity(
                a - b, -5, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void ZeroResultTest()
        {
            Quantity a = new Quantity(10, Quantity.M);

            AssertQuantity(
                a - a, 0, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void DifferentDimensionsAdditionTest()
        {
            Quantity a = new Quantity(10, Quantity.M);
            Quantity b = new Quantity(5, Quantity.Sec);

            Assert.Throws<ArgumentException>(() => a + b);
        }

        [Fact]
        public void DifferentDimensionsSubtractionTest()
        {
            Quantity a = new Quantity(10, Quantity.M);
            Quantity b = new Quantity(5, Quantity.Sec);

            Assert.Throws<ArgumentException>(() => a - b);
        }
        
        [Theory]
		[InlineData(Kind.Work, Kind.Work, Kind.Work)]
		[InlineData(Kind.Work, Kind.Unknown, Kind.Work)]
		[InlineData(Kind.Unknown, Kind.Work, Kind.Work)]
		[InlineData(Kind.Unknown, Kind.Unknown, Kind.Unknown)]
		[InlineData(Kind.N_m, Kind.Unknown, Kind.N_m)]
		[InlineData(Kind.Unknown, Kind.N_m, Kind.N_m)]
		public void AdditionKindTest(Kind first, Kind second, Kind expected)
		{
		    Quantity a = new Quantity(10, Quantity.NM, first);
		    Quantity b = new Quantity(5, Quantity.NM, second);
		
		    AssertQuantity(a + b, 15, Quantity.NM, expected);
		}
		
		[Theory]
		[InlineData(Kind.Work, Kind.Work, Kind.Work)]
		[InlineData(Kind.Work, Kind.Unknown, Kind.Work)]
		[InlineData(Kind.Unknown, Kind.Work, Kind.Work)]
		[InlineData(Kind.Unknown, Kind.Unknown, Kind.Unknown)]
		[InlineData(Kind.N_m, Kind.Unknown, Kind.N_m)]
		[InlineData(Kind.Unknown, Kind.N_m, Kind.N_m)]
		public void SubtractionKindTest(Kind first, Kind second, Kind expected)
		{
		    Quantity a = new Quantity(10, Quantity.NM, first);
		    Quantity b = new Quantity(5, Quantity.NM, second);
		
		    AssertQuantity(a - b, 5, Quantity.NM, expected);
		}
		
		[Fact]
		public void DifferentKindsAdditionTest()
		{
		    Quantity a = new Quantity(10, Quantity.NM, Kind.Work);
		    Quantity b = new Quantity(5, Quantity.NM, Kind.N_m);
		
		    Assert.Throws<ArgumentException>(() => a + b);
		}
		
		[Fact]
		public void DifferentKindsSubtractionTest()
		{
		    Quantity a = new Quantity(10, Quantity.NM, Kind.Work);
		    Quantity b = new Quantity(5, Quantity.NM, Kind.N_m);
		
		    Assert.Throws<ArgumentException>(() => a - b);
		}
		
		[Fact]
		public void MultiplicationTest()
		{
		    // 10 м * 5 м = 50 м²
		    Quantity a = new Quantity(10, Quantity.M);
		    Quantity b = new Quantity(5, Quantity.M);
		
		    AssertQuantity(
		        a * b, 50, Quantity.M2, Kind.None_kind);
		}
		
		[Fact]
		public void DivisionTest()
		{
		    // 100 м / 20 с = 5 м/с
		    Quantity a = new Quantity(100, Quantity.M);
		    Quantity b = new Quantity(20, Quantity.Sec);
		
		    AssertQuantity(
		        a / b, 5, Quantity.Speed, Kind.None_kind);
		}
		
		[Fact]
		public void MultiplicationDifferentCoefficientsTest()
		{
		    // 2 км * 50 см = 1000 м²
		    Quantity a = new Quantity(2, 1000, Quantity.M);
		    Quantity b = new Quantity(50, 0.01, Quantity.M);
		
		    AssertQuantity(
		        a * b, 1000, Quantity.M2, Kind.None_kind);
		}
		
		[Fact]
		public void DivisionDifferentCoefficientsTest()
		{
		    // 72 км / 1 ч = 20 м/с
		    Quantity a = new Quantity(72, 1000, Quantity.M);
		    Quantity b = new Quantity(1, 3600, Quantity.Sec);
		
		    AssertQuantity(
		        a / b, 20, Quantity.Speed, Kind.None_kind);
		}
		
		[Theory]
		[InlineData(Kind.Work)]
		[InlineData(Kind.N_m)]
		[InlineData(Kind.Unknown)]
		public void ScalarMultiplicationKindTest(Kind kind)
		{
		    Quantity a = new Quantity(10, Quantity.NM, kind);
		    Quantity b = new Quantity(2);
		
		    AssertQuantity(a * b, 20, Quantity.NM, kind);
		    AssertQuantity(b * a, 20, Quantity.NM, kind);
		}
		
		[Theory]
		[InlineData(Kind.Work)]
		[InlineData(Kind.N_m)]
		[InlineData(Kind.Unknown)]
		public void ScalarDivisionKindTest(Kind kind)
		{
		    Quantity a = new Quantity(10, Quantity.NM, kind);
		    Quantity b = new Quantity(2);
		
		    AssertQuantity(a / b, 5, Quantity.NM, kind);
		}
		
		[Theory]
		[InlineData(Kind.Rad)]
		[InlineData(Kind.Srad)]
		public void AngleScalingTest(Kind kind)
		{
		    Quantity a = new Quantity(10, kind);
		    Quantity b = new Quantity(2);
		
		    AssertQuantity(a * b, 20, Quantity.NONEdim, kind);
		    AssertQuantity(b * a, 20, Quantity.NONEdim, kind);
		    AssertQuantity(a / b, 5, Quantity.NONEdim, kind);
		}
		
		[Fact]
		public void LuminousFluxTest()
		{
		    // 10 кд * 2 ср = 20 лм
		    Quantity a = new Quantity(10, Quantity.CD, Kind.Cd);
		    Quantity b = new Quantity(2, Kind.Srad);
		
		    AssertQuantity(
		        a * b, 20, Quantity.CD, Kind.Lm);
		
		    AssertQuantity(
		        b * a, 20, Quantity.CD, Kind.Lm);
		}
		
		[Fact]
		public void LuminousIntensityTest()
		{
		    // 10 лм / 2 ср = 5 кд
		    Quantity a = new Quantity(10, Quantity.CD, Kind.Lm);
		    Quantity b = new Quantity(2, Kind.Srad);
		
		    AssertQuantity(
		        a / b, 5, Quantity.CD, Kind.Cd);
		}
		
		[Fact]
		public void IlluminanceTest()
		{
		    // 10 лм / 2 м² = 5 лк
		    Quantity a = new Quantity(10, Quantity.CD, Kind.Lm);
		    Quantity b = new Quantity(2, Quantity.M2);
		
		    AssertQuantity(
		        a / b, 5, Quantity.CDnaM2, Kind.Lx);
		}
		
		[Fact]
		public void LuminanceTest()
		{
		    // 10 кд / 2 м² = 5 кд/м²
		    Quantity a = new Quantity(10, Quantity.CD, Kind.Cd);
		    Quantity b = new Quantity(2, Quantity.M2);
		
		    AssertQuantity(
		        a / b, 5, Quantity.CDnaM2, Kind.Cd_m2);
		}
		
		[Fact]
		public void UnknownEnergyKindTest()
		{
		    // Н * м: работа или момент силы?
		    Quantity a = new Quantity(10, Quantity.Worse);
		    Quantity b = new Quantity(2, Quantity.M);
		
		    AssertQuantity(
		        a * b, 20, Quantity.NM, Kind.Unknown);
		}
		
		[Fact]
		public void UnknownFrequencyKindTest()
		{
		    // Обратная секунда: частота или активность?
		    Quantity a = new Quantity(10);
		    Quantity b = new Quantity(2, Quantity.Sec);
		
		    AssertQuantity(
		        a / b, 5, Quantity.naS, Kind.Unknown);
		}
		
		[Fact]
		public void MultiplicationByZeroTest()
		{
		    Quantity a = new Quantity(10, Quantity.M);
		    Quantity b = new Quantity(0);
		
		    AssertQuantity(
		        a * b, 0, Quantity.M, Kind.None_kind);
		}
		
		[Fact]
		public void MultiplicationByNegativeNumberTest()
		{
		    Quantity a = new Quantity(10, Quantity.M);
		    Quantity b = new Quantity(-2);
		
		    AssertQuantity(
		        a * b, -20, Quantity.M, Kind.None_kind);
		}
		
		[Fact]
		public void DivisionByZeroTest()
		{
		    Quantity a = new Quantity(10, Quantity.M);
		    Quantity b = new Quantity(0);
		
		    Assert.Throws<DivideByZeroException>(() => a / b);
		}
		
		[Fact]
		public void ZeroNumeratorTest()
		{
		    Quantity a = new Quantity(0, Quantity.M);
		    Quantity b = new Quantity(2, Quantity.Sec);
		
		    AssertQuantity(
		        a / b, 0, Quantity.Speed, Kind.None_kind);
		}
		
		[Fact]
		public void MultiplicationAndDivisionDoNotModifyOperands()
		{
		    Quantity a = new Quantity(10, 1000, Quantity.M);
		    Quantity b = new Quantity(5, 60, Quantity.Sec);
		
		    Quantity product = a * b;
		    Quantity quotient = a / b;
		
		    Assert.Equal(10.0, a.val);
		    Assert.Equal(1000.0, a.koef);
		    Assert.Equal(Quantity.M, a.dimension);
		    Assert.Equal(Kind.None_kind, a.kind);
		
		    Assert.Equal(5.0, b.val);
		    Assert.Equal(60.0, b.koef);
		    Assert.Equal(Quantity.Sec, b.dimension);
		    Assert.Equal(Kind.None_kind, b.kind);
		}
		
		[Theory]
		[InlineData(Kind.None_kind)]
		[InlineData(Kind.Rad)]
		[InlineData(Kind.Srad)]
		public void DivisionSameKindCancellationTest(Kind kind)
		{
			Dimension dim = kind == Kind.None_kind
				? Quantity.M
				: Quantity.NONEdim;

			Quantity a = new Quantity(10, dim, kind);
			Quantity b = new Quantity(2, dim, kind);

			AssertQuantity(
				a / b, 5, Quantity.NONEdim, Kind.None_kind);
		}
    }
}
