using System;
using System.Collections.Generic;
using Xunit;

namespace PhysLib.Tests
{
    public class ComprehensiveGamePrefixTests
    {
        // ==========================================
        // 1. Эталонные коэффициенты приставок
        // ==========================================

        private static readonly
            (string symbol, double coefficient)[] Prefixes =
        {
            // Mass prefixes

            ("grain",    1.0 / 9216),
            ("dram",     1.0 / 256),
            ("gros",     1.0 / 128),
            ("once",     1.0 / 16),
            ("pecta",    1.0 / 5),
            ("quartern", 4),
            ("clove",    8),
            ("stone",    16),
            ("tod",      32),
            ("cental",   100),
            ("quintal",  128),
            ("tonne",    2560),
            ("chaldron", 5376),
            ("keel",     43008),

            // Linear prefixes

            ("point",         1.0 / 5184),
            ("ligne",         1.0 / 864),
            ("pouce",         1.0 / 72),
            ("hand",          1.0 / 18),
            ("ling",          0.12),
            ("pied",          1.0 / 6),
            ("yard",          0.5),
            ("aune",          0.625),
            ("perche",        3),
            ("chain",         12),
            ("fur",           30),
            ("cable",         110.5),
            ("furlong",       120),
            ("mile",          960),
            ("nautical_mile", 1105),
            ("pectdec",       1500),
            ("lieue",         2880)
        };

        // ==========================================
        // 2. Эталонные научные единицы
        // ==========================================

        private static readonly
            (string symbol,
             string siUnit,
             double coefficient)[] ScientificUnits =
        {
            // Electrical and magnetic units

            ("albert", "A", 1),
            ("kason",  "C", 1),
            ("lard",   "V", 2),
            ("morr",   "Ω", 2),
            ("nimif",  "F", 0.5),
            ("avenc",  "S", 0.5),
            ("odolo",  "Wb", 2),
            ("ragna",  "T", 0.5),
            ("lesti",  "H", 2),

            // Thermal units

            ("brigitte", "K", 1),
            ("cels", "mol", 1.953125),

            // Mechanical units

            ("gisl",   "Hz", 1),
            ("darion", "N", 1),
            ("triel",  "J", 2),
            ("zidd",   "W", 2),
            ("imal",   "Pa", 0.25),

            // Photometric units

            ("cera",  "cd", 1),
            ("luma",  "lm", 1),
            ("luxar", "lx", 0.25),
            ("nitor", "cd/m^2", 0.25),

            // Special units

            ("becquerel", "Bq", 1),
            ("radian",    "rad", 1),
            ("steradian", "sr", 1)
        };

        // ==========================================
        // 3. Generation of all combinations
        // ==========================================

        public static IEnumerable<object[]>
            AllPrefixUnitCombinations()
        {
            foreach (var prefix in Prefixes)
            {
                foreach (var unit in ScientificUnits)
                {
                    yield return new object[]
                    {
                        prefix.symbol,
                        unit.symbol,
                        unit.siUnit,
                        prefix.coefficient,
                        unit.coefficient
                    };
                }
            }
        }

        // ==========================================
        // 4. Relative equality
        // ==========================================

        private static void AssertPhysicalEqual(
            double expected,
            double actual)
        {
            Assert.True(double.IsFinite(expected));
            Assert.True(double.IsFinite(actual));

            double tolerance =
                Math.Abs(expected) * 1e-12;

            Assert.InRange(
                actual,
                expected - tolerance,
                expected + tolerance);
        }

        // ==========================================
        // 5. Exhaustive prefix parsing test
        // ==========================================

        [Theory]
        [MemberData(nameof(AllPrefixUnitCombinations))]
        public void AllGamePrefixedUnitsParseTest(
            string prefix,
            string unit,
            string siUnit,
            double prefixCoefficient,
            double unitCoefficient)
        {
            string input = "1" + prefix + unit;

            Quantity actual = Phys.QuantityParse(
                input,
                UnitSystems.Game);

            Quantity reference = Phys.QuantityParse(
                "1" + siUnit,
                UnitSystems.SI);

            double expectedValue =
                prefixCoefficient * unitCoefficient;

            double actualValue =
                actual.val * actual.koef;

            // Dimension

            Assert.Equal(
                reference.dimension,
                actual.dimension);

            // Physical kind

            Assert.Equal(
                reference.kind,
                actual.kind);

            // Physical value

            AssertPhysicalEqual(
                expectedValue,
                actualValue);
        }
        
        [Theory]
		[MemberData(nameof(AllPrefixUnitCombinations))]
		public void AllGamePrefixedUnitsRoundTripTest(
		    string prefix,
		    string unit,
		    string siUnit,
		    double prefixCoefficient,
		    double unitCoefficient)
		{
		    const double value = 1.234567;
		
		    string input = "1.234567" + prefix + unit;
		
		    Quantity original = Phys.QuantityParse(
		        input,
		        UnitSystems.Game);
		
		    string formatted =
		        original.ToString(UnitSystems.Game);
		
		    Quantity restored = Phys.QuantityParse(
		        formatted,
		        UnitSystems.Game);
		
		    Quantity reference = Phys.QuantityParse(
		        "1" + siUnit,
		        UnitSystems.SI);
		
		    double expected =
		        value *
		        prefixCoefficient *
		        unitCoefficient;
		
		    // Physical value
		
		    AssertPhysicalEqual(
		        expected,
		        original.val * original.koef);
		
		    AssertPhysicalEqual(
		        expected,
		        restored.val * restored.koef);
		
		    // Dimension
		
		    Assert.Equal(
		        reference.dimension,
		        restored.dimension);
		
		    // Physical kind
		
		    Assert.Equal(
		        reference.kind,
		        restored.kind);
		
		    // Formatting stability
		
		    Assert.Equal(
		        formatted,
		        restored.ToString(UnitSystems.Game));
		}
    }
}
