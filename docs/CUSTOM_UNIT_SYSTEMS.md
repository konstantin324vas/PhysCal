# Custom Measurement Systems

PhysLib 1.1.0 · .NET 8

This guide explains how to define a measurement system independently of the physical computation engine. All conversion coefficients are expressed relative to SI. A `Quantity` stores its numerical value, coefficient, dimension and kind, not a permanent reference to the system used to parse it.

## 1. Quick start

The following example defines a fictional length system. One `rod` equals two metres; one `pole` equals ten metres.

```csharp
using System;
using System.Collections.Generic;
using PhysLib;

var units = new Dictionary<string, (double coef, Dimension dimen, Kind ki)>
{
    ["rod"] = (2, Quantity.M, Kind.None_kind),
    ["pole"] = (10, Quantity.M, Kind.None_kind)
};

var prefixes = new Dictionary<string, double>
{
    ["big"] = 100,
    ["small"] = 0.01
};

var system = new UnitSystem("Example", units, prefixes);

Quantity q = Phys.QuantityParse("3bigrod", system);
Console.WriteLine(q.val * q.koef); // 600 (metres)
```

No changes to `Phys`, `Quantity` or `Dimension` are required.

## 2. Configuration contract

```csharp
public UnitSystem(
    string name,
    Dictionary<string, (double coef, Dimension dimen, Kind ki)> units,
    Dictionary<string, double> prefixes,
    string?[]? baseUnits = null,
    IEnumerable<string>? prefixableUnits = null,
    Dictionary<(Dimension, Kind), string[]>? mixedUnitGroups = null)
```

| Parameter | Purpose |
|---|---|
| `name` | Descriptive system name |
| `units` | Registered unit symbols and their SI conversion factors |
| `prefixes` | Prefix strings and dimensionless multipliers |
| `baseUnits` | Optional array of seven base unit symbols |
| `prefixableUnits` | Optional whitelist of units accepting prefixes |
| `mixedUnitGroups` | Optional default formatting chains indexed by dimension and kind |

The public configuration properties are `Name`, `Units`, `Prefixes`, `BaseUnits` and `MixedUnitGroups`. `AllowsPrefix` checks prefix eligibility; `TryGetMixedUnits` retrieves a default chain.

## 3. Define units and dimensions

Each unit definition consists of a coefficient, a dimension and a physical quantity kind.

```csharp
(double coef, Dimension dimen, Kind ki)
```

The physical value in SI is `val * koef`. For a unit equal to 2 metres, set its coefficient to 2, its dimension to `Quantity.M` and its kind to `Kind.None_kind`.

Dimensions have seven integer exponents in the order L, M, T, I, K, N, J. Dimension addition combines exponents; subtraction subtracts them; multiplication by an integer scales them.

```csharp
Dimension velocity = Quantity.M - Quantity.Sec;
Dimension force = Quantity.Mass + Quantity.M - Quantity.Sec * 2;
Dimension energy = force + Quantity.M;
```

Use the appropriate `Kind` for named quantities with identical dimensions, for example `Kind.Work` for energy, `Kind.N_m` for torque, `Kind.Gz` for frequency and `Kind.Bq` for radioactive activity. Plane and solid angles have zero dimensional exponents but distinct kinds (`Kind.Rad`, `Kind.Srad`). The engine does not infer every possible physical kind from dimensions alone.

### Symbols and aliases

Symbols are case-sensitive. Use distinct, nonempty symbols and avoid whitespace, numeric beginnings and parser separators (`*`, `/`, `^`) unless deliberately registering a compound symbol and testing its behavior. Aliases may share the same coefficient, dimension and kind. Ordinary formatting need not reproduce the original alias. Prefer placing canonical names before aliases, and test the actual formatted result.

## 4. Configure base units

Base units are used when a compound dimension has no suitable named unit. The array must have seven entries, ordered as follows:

| Index | Dimension | SI symbol |
|---:|---|---|
| 0 | Length | m |
| 1 | Mass | kg |
| 2 | Time | s |
| 3 | Electric current | A |
| 4 | Temperature | K |
| 5 | Amount of substance | mol |
| 6 | Luminous intensity | cd |

A null entry means no base unit is configured for that dimension. Each non-null symbol must be registered. The developer should ensure that its dimension corresponds to the correct slot, its coefficient is positive and finite, and its kind is appropriate. Missing base units can prevent formatting of arbitrary compound dimensions.

For example:

```csharp
var system = new UnitSystem(
    "LengthOnly", units, prefixes,
    baseUnits: new string?[]
    {
        "rod", null, null, null, null, null, null
    });
```

With this configuration, `Phys.QuantityParse("16m^4").ToString(system)` is expected to produce `1 rod^4`.

## 5. Coherent scientific units

A coherent derived unit has a coefficient equal to the product of its base unit coefficients raised to the corresponding dimension exponents.

For a system with length coefficient 2, mass coefficient 0.5 and time coefficient 1, the coherent force coefficient is `0.5 * 2 / 1^2 = 1`; the coherent energy coefficient is `0.5 * 2^2 / 1^2 = 2`.

The following is a reusable helper for fully specified systems. The caller supplies the seven positive, finite coefficients in dimension order.

```csharp
static double CoherentCoefficient(Dimension d, double[] b)
{
    if (b.Length != 7)
        throw new ArgumentException("Seven coefficients required.");

    return Math.Pow(b[0], d.L)
         * Math.Pow(b[1], d.M)
         * Math.Pow(b[2], d.T)
         * Math.Pow(b[3], d.I)
         * Math.Pow(b[4], d.K)
         * Math.Pow(b[5], d.N)
         * Math.Pow(b[6], d.J);
}
```

Traditional units need not be coherent. Affine conversions (such as Celsius absolute temperatures) cannot be represented by a multiplicative coefficient alone.

## 6. Prefixes and restrictions

A prefixed unit coefficient is the prefix multiplier times the unprefixed coefficient. Prefixes need not be decimal powers. For example, a prefix with coefficient 16 multiplies a unit by sixteen.

If `prefixableUnits` is omitted or null, all registered units are eligible. An empty collection disables prefixes. A nonempty collection explicitly lists eligible unit symbols.

```csharp
var restricted = new UnitSystem(
    "Restricted", units, prefixes,
    prefixableUnits: new[] { "rod" });
```

Here `bigrod` is allowed while `bigpole` is not. Eligibility is assigned per symbol, so aliases must be included explicitly when required.

The parser chooses the longest recognized unit or prefixed-unit match; exact units win equal-length matches. Avoid ambiguous concatenations such as two prefix/unit pairs that produce identical strings with different coefficients. Use distinct, nonempty prefix strings and positive, finite multipliers. Do not rely on configuration validation alone to detect every ambiguity.

## 7. Mixed formatting chains

A default chain is indexed by `(Dimension, Kind)` and contains parseable unit symbols from the target system.

```csharp
var groups = new Dictionary<(Dimension, Kind), string[]>
{
    [(Quantity.M, Kind.None_kind)] = new[] { "pole", "rod" }
};
```

The formatter processes units from larger to smaller coefficients. Intermediate components are integers; the final component can be fractional. Prefer chains with integral ratios between successive coefficients for predictable mixed notation. This is a design recommendation, not a requirement that every possible chain must satisfy.

The units in a chain must have matching dimensions and kinds. All coefficients must be finite and positive. A chain can include prefixed symbols, compound units or powers, provided the parser recognizes them and their dimensions and kinds match the quantity.

Mixed scalar strings are not supported for ordinary dimensionless numbers. Mixed plane and solid angles are supported separately. An initial minus sign applies to subsequent unsigned components in mixed parsing.

```csharp
var configured = new UnitSystem(
    "Configured", units, prefixes,
    baseUnits: new string?[]
    {
        "rod", null, null, null, null, null, null
    },
    prefixableUnits: new[] { "rod" },
    mixedUnitGroups: groups);

Quantity length = Phys.QuantityParse("12rod", configured);
Console.WriteLine(length.ToMixedString(configured));
// Expected: 2 pole 2 rod (24 metres)
```

To override the default chain for an individual call:

```csharp
Console.WriteLine(length.ToMixedString(configured, "pole", "rod"));
```

When no explicit chain is supplied and no default group exists, mixed formatting falls back to ordinary formatting.

### Multiple scientific families

One system can assign distinct default chains to different physical quantities. PhysLib's built-in Game system uses mass-derived prefixes for some scientific units and length-derived prefixes for others. This only determines the default mixed formatting chain; it does not automatically restrict which prefixes the parser accepts.

For the built-in example, see [Game Measurement System](GAME_UNITS.md).

## 8. Complete example: a mechanical measurement system

This standalone console example defines length, mass, time, force and energy. It configures three base units, two prefixes and one mixed formatting chain.

```csharp
using System;
using System.Collections.Generic;
using PhysLib;

var units = new Dictionary<string, (double coef, Dimension dimen, Kind ki)>
{
    ["rod"] = (2, Quantity.M, Kind.None_kind),
    ["pole"] = (10, Quantity.M, Kind.None_kind),
    ["weight"] = (0.5, Quantity.Mass, Kind.None_kind),
    ["tick"] = (1, Quantity.Sec, Kind.None_kind),
    ["push"] = (1, Quantity.Worse, Kind.None_kind),
    ["spark"] = (2, Quantity.NM, Kind.Work)
};

var prefixes = new Dictionary<string, double>
{
    ["big"] = 100,
    ["small"] = 0.01
};

var groups = new Dictionary<(Dimension, Kind), string[]>
{
    [(Quantity.M, Kind.None_kind)] = new[] { "pole", "rod" },
    [(Quantity.NM, Kind.Work)] = new[] { "bigspark", "spark", "smallspark" }
};

var system = new UnitSystem(
    "Mechanical", units, prefixes,
    baseUnits: new string?[]
    {
        "rod", "weight", "tick", null, null, null, null
    },
    prefixableUnits: new[] { "push", "spark" },
    mixedUnitGroups: groups);

Quantity force = Phys.QuantityParse("5push", system);
Quantity distance = Phys.QuantityParse("3rod", system);
Quantity work = force * distance;
Console.WriteLine(work.val * work.koef); // 30 joules

// Parse a named energy unit to obtain an explicit Work kind.
Quantity energy = Phys.QuantityParse("123spark", system);
Console.WriteLine(energy.ToMixedString(system));
// Expected: 1 bigspark 23 spark
```

The explicit energy example avoids assuming that force multiplied by length always infers work rather than torque. Both have the same dimension.

## 9. Cross-system calculations

Quantities from different systems can participate in the same calculation. Always specify the system for parsing custom symbols and for formatting into custom units.

```csharp
Quantity a = Phys.QuantityParse("10m");
Quantity b = Phys.QuantityParse("2rod", system);
Quantity sum = a + b;

Console.WriteLine(sum.val * sum.koef); // 14 metres
Console.WriteLine(sum.ToMixedString(system));
// Expected: 1 pole 2 rod
```

`ToString()` without a system uses SI. `ToMixedString()` without a system uses SI as well. Ordinary formatting is scale-preserving where possible, not an automatic best-prefix selector based on numerical magnitude.

## 10. Configuration independence

`UnitSystem` defensively copies the input unit and prefix dictionaries, base unit array, prefix whitelist, and mixed group dictionary including its arrays. Subsequent modifications of the source collections do not modify an existing system. To change configuration, construct another `UnitSystem`.

Two systems may assign different meanings to the same symbol. Always pass the intended system explicitly when parsing.

## 11. Validation and testing

Use independent expected coefficients rather than reading expected values from the same dictionary being tested. Test each unit, every allowed prefix combination, rejected prefixes, dimensions, physical kinds, cross-system calculations and round-trip stability. Include tests for mixed formatting, negative values, zero, arbitrary compound dimensions and configuration independence.

Example xUnit test using the mechanical configuration above (expose it through your own `CreateMechanicalSystem` helper):

```csharp
[Fact]
public void EnergyRoundTrip()
{
    UnitSystem system = CreateMechanicalSystem();
    Quantity original = Phys.QuantityParse("123spark", system);
    string formatted = original.ToMixedString(system);
    Quantity restored = Phys.QuantityParse(formatted, system);

    Assert.Equal("1 bigspark 23 spark", formatted);
    Assert.Equal(original.dimension, restored.dimension);
    Assert.Equal(Kind.Work, restored.kind);
    Assert.InRange(restored.val * restored.koef,
        246 - 246e-12, 246 + 246e-12);
    Assert.Equal(formatted, restored.ToMixedString(system));
}
```

Use suitable floating-point tolerances. Reject malformed inputs and catch relevant exceptions at application boundaries. The implementation does not yet define a complete policy for overflow, underflow, NaN, infinity or subnormal values. Do not assume arbitrary extreme coefficients or exponents are safe.

## 12. Configuration checklist

- [ ] Unit symbols are unique and unambiguous.
- [ ] Coefficients are positive, finite and independently verified.
- [ ] Dimensions and kinds match their physical meaning.
- [ ] Base unit symbols match their dimension slots.
- [ ] Prefix eligibility is explicitly configured where needed.
- [ ] Prefix concatenations are checked for collisions.
- [ ] Formatting chains contain compatible, parseable units.
- [ ] Canonical aliases and formatting expectations are tested.
- [ ] Cross-system and round-trip tests pass.

## Further reading

- [API Reference](API.md)
- [Game Measurement System](GAME_UNITS.md)
- [Project README](../README.md)

