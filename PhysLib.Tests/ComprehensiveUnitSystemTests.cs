using System;
using System.Collections.Generic;
using Xunit;

namespace PhysLib.Tests
{
    public class ComprehensiveUnitSystemTests
    {
        private static Dictionary<
            string,
            (double coef, Dimension dimen, Kind ki)>
            CreateUnits()
        {
            return new()
            {
                ["foo"] = (
                    2, Quantity.M, Kind.None_kind),

                ["bar"] = (
                    10, Quantity.M, Kind.None_kind)
            };
        }

        private static Dictionary<string, double>
            CreatePrefixes()
        {
            return new()
            {
                ["big"] = 100,
                ["small"] = 0.01
            };
        }

        private static void AssertPhysicalEqual(
            double expected,
            Quantity actual)
        {
            Assert.Equal(
                expected,
                actual.val * actual.koef,
                12);
        }

        // 1. Independence from the original
        // unit dictionary.

        [Fact]
        public void UnitDictionaryCopyTest()
        {
            var units = CreateUnits();

            var system = new UnitSystem(
                "Test", units, CreatePrefixes());

            units["foo"] = (
                100, Quantity.M, Kind.None_kind);

            AssertPhysicalEqual(
                2,
                Phys.QuantityParse("1foo", system));
        }

        // 2. Clearing the original dictionary.

        [Fact]
        public void UnitDictionaryClearTest()
        {
            var units = CreateUnits();

            var system = new UnitSystem(
                "Test", units, CreatePrefixes());

            units.Clear();

            AssertPhysicalEqual(
                2,
                Phys.QuantityParse("1foo", system));

            AssertPhysicalEqual(
                10,
                Phys.QuantityParse("1bar", system));
        }

        // 3. Independence from the original
        // prefix dictionary.

        [Fact]
        public void PrefixDictionaryCopyTest()
        {
            var prefixes = CreatePrefixes();

            var system = new UnitSystem(
                "Test", CreateUnits(), prefixes);

            prefixes["big"] = 1000;

            AssertPhysicalEqual(
                200,
                Phys.QuantityParse(
                    "1bigfoo", system));
        }

        // 4. Clearing the prefix dictionary.

        [Fact]
        public void PrefixDictionaryClearTest()
        {
            var prefixes = CreatePrefixes();

            var system = new UnitSystem(
                "Test", CreateUnits(), prefixes);

            prefixes.Clear();

            AssertPhysicalEqual(
                200,
                Phys.QuantityParse(
                    "1bigfoo", system));

            AssertPhysicalEqual(
                0.02,
                Phys.QuantityParse(
                    "1smallfoo", system));
        }

        // 5. Base unit array independence.

        [Fact]
        public void BaseUnitsCopyTest()
        {
            string?[] baseUnits =
            {
                "foo", null, null, null,
                null, null, null
            };

            var system = new UnitSystem(
                "Test",
                CreateUnits(),
                CreatePrefixes(),
                baseUnits: baseUnits);

            baseUnits[0] = "bar";

            Assert.Equal(
                "foo", system.BaseUnits[0]);
        }

        // 6. Prefix whitelist independence.

        [Fact]
        public void PrefixableUnitsCopyTest()
        {
            string[] prefixableUnits =
            {
                "foo"
            };

            var system = new UnitSystem(
                "Test",
                CreateUnits(),
                CreatePrefixes(),
                prefixableUnits: prefixableUnits);

            prefixableUnits[0] = "bar";

            Assert.True(
                system.AllowsPrefix("foo"));

            Assert.False(
                system.AllowsPrefix("bar"));

            AssertPhysicalEqual(
                200,
                Phys.QuantityParse(
                    "1bigfoo", system));

            Assert.Throws<ArgumentException>(() =>
                Phys.QuantityParse(
                    "1bigbar", system));
        }

        // 7. Mixed group dictionary independence.

        [Fact]
        public void MixedGroupDictionaryCopyTest()
        {
            var groups =
                new Dictionary<
                    (Dimension, Kind), string[]>
                {
                    [(Quantity.M, Kind.None_kind)] =
                        new[] { "bar", "foo" }
                };

            var system = new UnitSystem(
                "Test",
                CreateUnits(),
                CreatePrefixes(),
                mixedUnitGroups: groups);

            groups.Clear();

            Assert.True(
                system.TryGetMixedUnits(
                    Quantity.M,
                    Kind.None_kind,
                    out var chain));

            Assert.Equal(2, chain.Count);
            Assert.Equal("bar", chain[0]);
            Assert.Equal("foo", chain[1]);
        }

        // 8. Deep copy of mixed group arrays.

        [Fact]
        public void MixedGroupArrayCopyTest()
        {
            string[] sourceChain =
            {
                "bar", "foo"
            };

            var groups =
                new Dictionary<
                    (Dimension, Kind), string[]>
                {
                    [(Quantity.M, Kind.None_kind)] =
                        sourceChain
                };

            var system = new UnitSystem(
                "Test",
                CreateUnits(),
                CreatePrefixes(),
                mixedUnitGroups: groups);

            sourceChain[0] = "foo";
            sourceChain[1] = "bar";

            Assert.True(
                system.TryGetMixedUnits(
                    Quantity.M,
                    Kind.None_kind,
                    out var chain));

            Assert.Equal("bar", chain[0]);
            Assert.Equal("foo", chain[1]);
        }

        // 9. Independent systems with identical
        // unit symbols.

        [Fact]
        public void IndependentUnitSystemsTest()
        {
            var units = CreateUnits();

            var first = new UnitSystem(
                "First", units, CreatePrefixes());

            units["foo"] = (
                3, Quantity.M, Kind.None_kind);

            var second = new UnitSystem(
                "Second", units, CreatePrefixes());

            AssertPhysicalEqual(
                2,
                Phys.QuantityParse("1foo", first));

            AssertPhysicalEqual(
                3,
                Phys.QuantityParse("1foo", second));

            AssertPhysicalEqual(
                200,
                Phys.QuantityParse(
                    "1bigfoo", first));

            AssertPhysicalEqual(
                300,
                Phys.QuantityParse(
                    "1bigfoo", second));
        }

        // 10. Independent systems with identical
        // prefix symbols.

        [Fact]
        public void IndependentPrefixSystemsTest()
        {
            var prefixes = CreatePrefixes();

            var first = new UnitSystem(
                "First", CreateUnits(), prefixes);

            prefixes["big"] = 1000;

            var second = new UnitSystem(
                "Second", CreateUnits(), prefixes);

            AssertPhysicalEqual(
                200,
                Phys.QuantityParse(
                    "1bigfoo", first));

            AssertPhysicalEqual(
                2000,
                Phys.QuantityParse(
                    "1bigfoo", second));
        }
    }
}
