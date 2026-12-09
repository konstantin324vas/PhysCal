using System;
using Xunit;
using PhysLib;

namespace PhysLib.Tests
{

    public class QuantityTests
    {
        private static void AssertQuantity(
            Quantity q,
            double val,
            double koef,
            Dimension dimension,
            Kind kind)
        {
            Assert.Equal(val, q.val);
            Assert.Equal(koef, q.koef);
            Assert.Equal(dimension, q.dimension);
            Assert.Equal(kind, q.kind);
        }

        [Fact]
        public void ConstructorWithAllParametersTest()
        {
            Quantity q = new Quantity(
                10, 1000, 2, 1, -2, 0, 0, 0, 0, Kind.Work);

            AssertQuantity(
                q, 10, 1000, Quantity.NM, Kind.Work);
        }

        [Fact]
        public void ConstructorWithoutKindTest()
        {
            Quantity q = new Quantity(
				10, 1000.0, 1, 0, 0, 0, 0, 0, 0);

            AssertQuantity(
                q, 10, 1000, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void ConstructorWithoutCoefficientTest()
        {
            Quantity q = new Quantity(
                10, 2, 1, -2, 0, 0, 0, 0, Kind.Work);

            AssertQuantity(
                q, 10, 1, Quantity.NM, Kind.Work);
        }

        [Fact]
        public void ConstructorWithExponentsTest()
        {
            Quantity q = new Quantity(
                10, 1, 0, 0, 0, 0, 0, 0);

            AssertQuantity(
                q, 10, 1, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void DimensionlessWithKindTest()
        {
            Quantity q = new Quantity(90, Math.PI / 180, Kind.Rad);

            AssertQuantity(
                q, 90, Math.PI / 180, Quantity.NONEdim, Kind.Rad);
        }

        [Fact]
        public void DimensionlessWithCoefficientTest()
        {
            Quantity q = new Quantity(50, 0.01);

            AssertQuantity(
                q, 50, 0.01, Quantity.NONEdim, Kind.None_kind);
        }

        [Fact]
        public void DimensionlessWithValueAndKindTest()
        {
            Quantity q = new Quantity(10, Kind.Srad);

            AssertQuantity(
                q, 10, 1, Quantity.NONEdim, Kind.Srad);
        }

        [Fact]
        public void ScalarConstructorTest()
        {
            Quantity q = new Quantity(10);

            AssertQuantity(
                q, 10, 1, Quantity.NONEdim, Kind.None_kind);
        }

        [Fact]
        public void ConstructorWithDimensionAndKindTest()
        {
            Quantity q = new Quantity(
                10, 1000, Quantity.NM, Kind.Work);

            AssertQuantity(
                q, 10, 1000, Quantity.NM, Kind.Work);
        }

        [Fact]
        public void ConstructorWithDimensionAndCoefficientTest()
        {
            Quantity q = new Quantity(10, 0.001, Quantity.M);

            AssertQuantity(
                q, 10, 0.001, Quantity.M, Kind.None_kind);
        }

        [Fact]
        public void ConstructorWithDimensionAndDefaultCoefficientTest()
        {
            Quantity q = new Quantity(10, Quantity.NM, Kind.Work);

            AssertQuantity(
                q, 10, 1, Quantity.NM, Kind.Work);
        }

        [Fact]
        public void ConstructorWithValueAndDimensionTest()
        {
            Quantity q = new Quantity(10, Quantity.M);

            AssertQuantity(
                q, 10, 1, Quantity.M, Kind.None_kind);
        }
    }
}
