using System;
using Xunit;
using PhysLib;

namespace PhysLib.Tests
{
    public class PhysTests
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
        public void SqrtScalarTest()
        {
            Quantity a = new Quantity(25);

            AssertQuantity(
                Phys.Sqrt(a), 5,
                Quantity.NONEdim, Kind.None_kind);
        }

        [Fact]
        public void SqrtAreaTest()
        {
            // √(25 м²) = 5 м
            Quantity a = new Quantity(25, Quantity.M2);

            AssertQuantity(
                Phys.Sqrt(a), 5,
                Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void SqrtWithCoefficientTest()
        {
            // √(100 см²) = 0.1 м
            Quantity a = new Quantity(100, 0.0001, Quantity.M2);

            AssertQuantity(
                Phys.Sqrt(a), 0.1,
                Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void SqrtSquaredSpeedTest()
        {
            Quantity a = new Quantity(
                100, Quantity.Speed * 2);

            AssertQuantity(
                Phys.Sqrt(a), 10,
                Quantity.Speed, Kind.None_kind);
        }

        [Fact]
        public void SqrtNegativeDimensionTest()
        {
            Quantity a = new Quantity(25, Quantity.M_2);

            AssertQuantity(
                Phys.Sqrt(a), 5,
                Quantity.M_, Kind.None_kind);
        }

        [Fact]
        public void SqrtPiTest()
        {
            Quantity a = new Quantity(4, Math.PI);

            AssertQuantity(
                Phys.Sqrt(a), Math.Sqrt(4 * Math.PI),
                Quantity.NONEdim, Kind.None_kind);
        }

        [Fact]
        public void SqrtPiSquaredTest()
        {
            Quantity a = new Quantity(4, Math.PI * Math.PI);

            AssertQuantity(
                Phys.Sqrt(a), 2 * Math.PI,
                Quantity.NONEdim, Kind.None_kind);
        }
        
        [Fact]
		public void SqrtZeroTest()
		{
		    Quantity a = new Quantity(0, Quantity.M2);
		
		    AssertQuantity(
		        Phys.Sqrt(a), 0,
		        Quantity.M, Kind.None_kind);
		}
		
		[Fact]
		public void SqrtNegativeValueTest()
		{
		    Quantity a = new Quantity(-4, Quantity.M2);
		
		    Assert.Throws<ArgumentException>(() => Phys.Sqrt(a));
		}
		
		[Theory]
		[InlineData(1, 0, 0, 0, 0, 0, 0)]
		[InlineData(0, 1, 0, 0, 0, 0, 0)]
		[InlineData(0, 0, 1, 0, 0, 0, 0)]
		[InlineData(0, 0, 0, 1, 0, 0, 0)]
		[InlineData(0, 0, 0, 0, 1, 0, 0)]
		[InlineData(0, 0, 0, 0, 0, 1, 0)]
		[InlineData(0, 0, 0, 0, 0, 0, 1)]
		public void SqrtOddDimensionTest(
		    int l, int m, int t, int i,
		    int k, int n, int j)
		{
		    Quantity a = new Quantity(
		        25, new Dimension(l, m, t, i, k, n, j));
		
		    Assert.Throws<ArgumentException>(() => Phys.Sqrt(a));
		}
		
		[Fact]
		public void SqrtDoesNotModifyOperandTest()
		{
		    Quantity a = new Quantity(4, Math.PI);
		
		    Quantity result = Phys.Sqrt(a);
		
		    Assert.Equal(4.0, a.val);
		    Assert.Equal(Math.PI, a.koef);
		    Assert.Equal(Quantity.NONEdim, a.dimension);
		    Assert.Equal(Kind.None_kind, a.kind);
		}
		
		[Theory]
		[InlineData(25, 100, 25)]
		[InlineData(50, 100, 50)]
		[InlineData(100, 100, 100)]
		[InlineData(200, 100, 200)]
		[InlineData(0, 100, 0)]
		[InlineData(1, 4, 25)]
		[InlineData(-25, 100, -25)]
		public void ProcentTest(
		    double first, double second, double expected)
		{
		    Quantity a = new Quantity(first, Quantity.M);
		    Quantity b = new Quantity(second, Quantity.M);
		
		    Quantity result = Phys.Procent(a, b);
		
		    Assert.Equal(expected, result.val, 10);
		    Assert.Equal(0.01, result.koef);
		    Assert.Equal(Quantity.NONEdim, result.dimension);
		    Assert.Equal(Kind.None_kind, result.kind);
		}
		
		[Fact]
		public void ProcentDifferentCoefficientsTest()
		{
		    // 500 м от 2 км составляют 25%
		    Quantity a = new Quantity(500, Quantity.M);
		    Quantity b = new Quantity(2, 1000, Quantity.M);
		
		    Quantity result = Phys.Procent(a, b);
		
		    Assert.Equal(25.0, result.val, 10);
		    Assert.Equal(0.01, result.koef);
		}
		
		[Fact]
		public void ProcentDifferentDimensionsTest()
		{
		    Quantity a = new Quantity(10, Quantity.M);
		    Quantity b = new Quantity(20, Quantity.Sec);
		
		    Assert.Throws<ArgumentException>(
		        () => Phys.Procent(a, b));
		}
		
		[Fact]
		public void ProcentDifferentKindsTest()
		{
		    Quantity a = new Quantity(10, Quantity.NM, Kind.Work);
		    Quantity b = new Quantity(20, Quantity.NM, Kind.N_m);
		
		    Assert.Throws<ArgumentException>(
		        () => Phys.Procent(a, b));
		}
		
		[Fact]
		public void ProcentDivisionByZeroTest()
		{
		    Quantity a = new Quantity(10, Quantity.M);
		    Quantity b = new Quantity(0, Quantity.M);
		
		    Assert.Throws<DivideByZeroException>(
		        () => Phys.Procent(a, b));
		}
		
		[Fact]
		public void ProcentZeroCoefficientTest()
		{
		    Quantity a = new Quantity(10, Quantity.M);
		    Quantity b = new Quantity(20, 0.0, Quantity.M);
		
		    Assert.Throws<DivideByZeroException>(
		        () => Phys.Procent(a, b));
		}
    }
}
