
# PhysLib API Reference

Version: 1.1.0  
Target framework: .NET 8  
Namespace: `PhysLib`

## Table of Contents

1. Dimension
2. Quantity
3. Kind
4. Phys
5. UnitSystem
6. UnitSystems
7. Parsing rules
8. Formatting rules
9. Error handling
10. Numerical precision

---

## 1. Dimension

The Dimension class represents the physical dimension of
a quantity using seven integer exponents.

### Dimension Components

| Member | Type | Description |
|--------|------|-------------|
| L | int | Length |
| M | int | Mass |
| T | int | Time |
| I | int | Electric current |
| K | int | Temperature |
| N | int | Amount of substance |
| J | int | Luminous intensity |

A dimension is represented mathematically as:

```
L^l * M^m * T^t * I^i * K^k * N^n * J^j
```

A dimensionless quantity has all seven exponents equal
to zero.

### Creating Dimensions

```csharp
Dimension dimensionless = new Dimension();

Dimension length = Quantity.M;
Dimension mass = Quantity.Mass;
Dimension time = Quantity.Sec;
```

### Dimension Arithmetic

Dimension arithmetic operates on the exponents of
the physical dimensions.

| Operation | Description |
|-----------|-------------|
| a + b | Adds corresponding exponents |
| a - b | Subtracts corresponding exponents |
| a * n | Multiplies all exponents by an integer |
| a == b | Compares all seven exponents |
| a != b | Tests dimensional inequality |

Examples:

```csharp
Dimension area = Quantity.M * 2;

Dimension velocity =
    Quantity.M - Quantity.Sec;

Dimension acceleration =
    Quantity.M - Quantity.Sec * 2;

Dimension force =
    Quantity.Mass + acceleration;
```

Multiplication of physical quantities corresponds to
addition of their dimension vectors.

Division of physical quantities corresponds to
subtraction of their dimension vectors.

### Equality

Dimension equality is based on the values of all
seven components, not object identity.

```csharp
Dimension first = Quantity.M * 2;
Dimension second = Quantity.M2;

bool equal = first == second;
```

Dimension equality operators support null operands.

| Expression | Result |
|------------|--------|
| null == null | true |
| dimension == null | false |
| null == dimension | false |
| dimension != null | true |

Dimension instances can be used as dictionary keys.

---

## 2. Quantity

Quantity represents a numerical physical quantity
with a dimension, a conversion coefficient, and
a physical quantity kind.

### Members

| Member | Type | Description |
|--------|------|-------------|
| val | double | Numerical value |
| koef | double | Conversion coefficient |
| dimension | Dimension | Physical dimension |
| kind | Kind | Physical quantity kind |

The physical value expressed in SI units is:

```
physicalValue = val * koef
```

For example:

```csharp
Quantity q = Phys.QuantityParse("250cm");

double physicalValue = q.val * q.koef;
```

The physical value is 2.5 metres.

### Creating Quantities

The recommended method for constructing quantities
is Phys.QuantityParse.

```csharp
Quantity length = Phys.QuantityParse("2m");
Quantity mass = Phys.QuantityParse("5kg");
Quantity time = Phys.QuantityParse("3s");
```

Quantities can also be constructed directly:

```csharp
Quantity length = new Quantity(
    3,
    2,
    Quantity.M,
    Kind.None_kind);
```

This quantity represents 6 metres.

### Dimensionless Quantities

```csharp
Quantity scalar = Phys.QuantityParse("2.5");
```

A dimensionless scalar has zero physical dimension
and an ordinary dimensionless quantity kind.

Angular quantities also have zero physical dimension,
but possess distinct quantity kinds.

### Arithmetic Operators

| Operator | Description |
|----------|-------------|
| + | Addition |
| - | Subtraction |
| * | Multiplication |
| / | Division |

#### Addition

Addition requires compatible dimensions.

```csharp
Quantity a = Phys.QuantityParse("2m");
Quantity b = Phys.QuantityParse("50cm");

Quantity result = a + b;
```

The result represents 2.5 metres.

#### Subtraction

```csharp
Quantity a = Phys.QuantityParse("2m");
Quantity b = Phys.QuantityParse("50cm");

Quantity result = a - b;
```

The result represents 1.5 metres.

#### Multiplication

Multiplication automatically calculates the resulting
physical dimension.

```csharp
Quantity width = Phys.QuantityParse("2m");
Quantity height = Phys.QuantityParse("3m");

Quantity area = width * height;
```

The result represents 6 square metres.

#### Division

Division automatically subtracts the physical
dimensions of the operands.

```csharp
Quantity distance = Phys.QuantityParse("100m");
Quantity time = Phys.QuantityParse("20s");

Quantity speed = distance / time;
```

The result represents 5 metres per second.

### Scalar Arithmetic

Dimensionless quantities can be used as scalar
operands.

```csharp
Quantity length = Phys.QuantityParse("10m");
Quantity scalar = Phys.QuantityParse("2");

Quantity result = length * scalar;
```

The result represents 20 metres.

### Formatting Methods

#### ToString()

```csharp
string ToString()
```

Formats the quantity using the default SI system.

#### ToString(UnitSystem)

```csharp
string ToString(UnitSystem system)
```

Formats the quantity using the specified measurement
system.

```csharp
Quantity length = Phys.QuantityParse("10m");

string result = length.ToString(UnitSystems.Game);
```

#### ToMixedString(params string[])

```csharp
string ToMixedString(params string[] units)
```

Formats a quantity as a combination of explicitly
specified units using the default SI system.

```csharp
Quantity q = Phys.QuantityParse("2.35m");

string result = q.ToMixedString("m", "cm", "mm");
```

Result:

```
2 m 35 cm
```

#### ToMixedString(UnitSystem, params string[])

```csharp
string ToMixedString(
    UnitSystem system,
    params string[] units)
```

Formats a quantity using explicitly specified units
or the default formatting group of the selected
measurement system.

```csharp
Quantity q = Phys.QuantityParse(
    "130triel", UnitSystems.Game);

string result = q.ToMixedString(UnitSystems.Game);
```

Result:

```
1 quintaltriel 2 triel
```

---

## 3. Kind

The Kind enumeration distinguishes physical quantities
that have identical dimensions but different physical
meanings.

Dimensional equality alone is not always sufficient
to establish the physical meaning of a quantity.

### Selected Quantity Kinds

| Kind | Meaning |
|------|---------|
| None_kind | Ordinary quantity kind |
| Unknown | Unresolved quantity kind |
| Work | Work or energy |
| N_m | Torque |
| Gz | Frequency |
| Bq | Radioactive activity |
| Rad | Plane angle |
| Srad | Solid angle |
| Rad_S | Angular velocity |
| Cd | Luminous intensity |
| Lm | Luminous flux |
| Lx | Illuminance |
| Cd_m2 | Luminance |

### Examples of Identical Dimensions

| Quantity A | Quantity B | Shared dimension |
|------------|------------|------------------|
| Energy | Torque | ML²T⁻² |
| Frequency | Radioactive activity | T⁻¹ |
| Plane angle | Solid angle | Dimensionless |
| Luminous intensity | Luminous flux | J |
| Illuminance | Luminance | JL⁻² |

### Kind Propagation

PhysLib applies special rules to determine the
physical kind of supported arithmetic results.

For example:

```
Luminous intensity * Solid angle = Luminous flux

Luminous flux / Area = Illuminance

Luminous intensity / Area = Luminance

Plane angle / Time = Angular velocity
```

Example:

```csharp
Quantity intensity = Phys.QuantityParse("5cd");
Quantity angle = Phys.QuantityParse("2sr");

Quantity flux = intensity * angle;
```

The resulting quantity represents 10 lumens and
has the Kind.Lm kind.

Automatic kind inference is limited to implemented
physical relationships.

A dimension vector does not uniquely determine
a physical quantity kind.

---

## 4. Phys

Phys is the static utility class providing parsing,
formatting, and mathematical operations on physical
quantities.

### QuantityParse

```csharp
public static Quantity QuantityParse(string str)
```

Parses a physical quantity using the default SI system.

```csharp
Quantity q = Phys.QuantityParse("10kg");
```

#### Measurement System Overload

```csharp
public static Quantity QuantityParse(
    string str,
    UnitSystem system)
```

Parses a physical quantity using the specified
measurement system.

```csharp
Quantity q = Phys.QuantityParse(
    "10livre", UnitSystems.Game);
```

The result represents 5 kilograms.

### FormatQuantity

```csharp
public static string FormatQuantity(Quantity q)
```

Formats a quantity using the default SI system.

```csharp
public static string FormatQuantity(
    Quantity q,
    UnitSystem system)
```

Formats a quantity using the specified measurement
system.

### FormatMixedQuantity

```csharp
public static string FormatMixedQuantity(
    Quantity q,
    UnitSystem system,
    params string[] units)
```

Formats a quantity using a chain of compatible units.

If the units array is empty, the method attempts
to obtain a default chain from the selected
measurement system.

If no default chain exists, ordinary formatting
is used.

### Sqrt

Computes the square root of a physical quantity.

```csharp
Quantity area = Phys.QuantityParse("16m^2");

Quantity length = Phys.Sqrt(area);
```

The result represents 4 metres.

The physical value must be non-negative.

All physical dimension exponents must be compatible
with an integer-exponent square root.

Examples:

| Input | Result |
|-------|--------|
| 16m² | 4m |
| 25s² | 5s |
| 81 | 9 |
| 4m | Invalid dimension |
| -4m² | Invalid numerical value |

### Additional Mathematical Operations

PhysLib includes additional mathematical functionality,
including percentage-related operations.

Consult the current Phys class implementation for
the complete set of mathematical method signatures.

---

## 5. UnitSystem

UnitSystem represents a configurable measurement
system independent of the physical computation engine.

### Constructor

```csharp
public UnitSystem(
    string name,
    Dictionary<string,
        (double coef, Dimension dimen, Kind ki)> units,
    Dictionary<string, double> prefixes,
    string?[]? baseUnits = null,
    IEnumerable<string>? prefixableUnits = null,
    Dictionary<(Dimension, Kind), string[]>?
        mixedUnitGroups = null)
```

### Parameters

| Parameter | Description |
|-----------|-------------|
| name | Measurement system name |
| units | Dictionary of registered units |
| prefixes | Dictionary of prefix coefficients |
| baseUnits | Seven configurable base unit symbols |
| prefixableUnits | Units allowing prefixes |
| mixedUnitGroups | Automatic formatting chains |

### Unit Dictionary

Each unit is represented by a tuple:

```csharp
(double coef, Dimension dimen, Kind ki)
```

The coefficient expresses the unit in SI terms.

Example:

```csharp
var units =
    new Dictionary<string,
        (double coef, Dimension dimen, Kind ki)>
{
    ["foo"] = (2, Quantity.M, Kind.None_kind),

    ["bar"] = (10, Quantity.M, Kind.None_kind)
};
```

### Prefix Dictionary

Each prefix is represented by a string and
a numerical multiplier.

```csharp
var prefixes = new Dictionary<string, double>
{
    ["big"] = 100,
    ["small"] = 0.01
};
```

The coefficient of a prefixed unit is:

```
prefixedCoefficient =
    prefixCoefficient * unitCoefficient
```

### Base Units

The base unit array contains seven elements in
the following order:

| Index | Dimension |
|-------|-----------|
| 0 | Length |
| 1 | Mass |
| 2 | Time |
| 3 | Electric current |
| 4 | Temperature |
| 5 | Amount of substance |
| 6 | Luminous intensity |

A null element represents an unspecified base unit.

```csharp
string?[] baseUnits =
{
    "foo",
    null,
    null,
    null,
    null,
    null,
    null
};
```

Registered base units are used to format arbitrary
compound physical dimensions.

### Prefix Restrictions

The prefixableUnits parameter specifies which
registered units allow prefixes.

```csharp
string[] prefixableUnits =
{
    "foo"
};
```

If the parameter is null, all registered units
are initially eligible for prefixes.

An empty collection disables prefixes for all units.

#### AllowsPrefix

```csharp
public bool AllowsPrefix(string symbol)
```

Returns whether the specified unit is allowed
to use prefixes.

### Mixed Formatting Groups

Mixed formatting groups associate a dimension
and physical quantity kind with a sequence
of compatible unit symbols.

```csharp
var groups =
    new Dictionary<(Dimension, Kind), string[]>
{
    [(Quantity.M, Kind.None_kind)] =
        new[] { "bar", "foo" }
};
```

#### TryGetMixedUnits

```csharp
public bool TryGetMixedUnits(
    Dimension dimension,
    Kind kind,
    out IReadOnlyList<string> units)
```

Attempts to obtain the registered formatting chain
for the specified dimension and physical kind.

### Properties

| Property | Description |
|----------|-------------|
| Name | System name |
| Units | Registered unit definitions |
| Prefixes | Registered prefix definitions |
| BaseUnits | Configured base units |
| MixedUnitGroups | Automatic formatting groups |

The system exposes read-only configuration collections.

The constructor copies the original unit dictionary,
prefix dictionary, base unit array, prefix whitelist,
and mixed formatting groups.

Changes to the original input collections do not
modify an existing UnitSystem.

### Complete Example

```csharp
using PhysLib;
using System.Collections.Generic;

var units =
    new Dictionary<string,
        (double coef, Dimension dimen, Kind ki)>
{
    ["foo"] = (2, Quantity.M, Kind.None_kind),
    ["bar"] = (10, Quantity.M, Kind.None_kind)
};

var prefixes = new Dictionary<string, double>
{
    ["big"] = 100,
    ["small"] = 0.01
};

var groups =
    new Dictionary<(Dimension, Kind), string[]>
{
    [(Quantity.M, Kind.None_kind)] =
        new[] { "bar", "foo" }
};

var system = new UnitSystem(
    "Example",
    units,
    prefixes,
    baseUnits: new string?[]
    {
        "foo", null, null, null,
        null, null, null
    },
    prefixableUnits: new[] { "foo" },
    mixedUnitGroups: groups);

Quantity q = Phys.QuantityParse("12foo", system);

Console.WriteLine(q.ToMixedString(system));
```

Result:

```
2 bar 2 foo
```

The physical value is 24 metres.

---

## 6. UnitSystems

UnitSystems provides built-in measurement systems.

### SI

```csharp
UnitSystems.SI
```

The International System of Units is the default
measurement system of PhysLib.

Its base units are:

```
m, kg, s, A, K, mol, cd
```

### Game

```csharp
UnitSystems.Game
```

The fictional measurement system designed for
the educational programming game.

Its base units are:

```
toise, livre, goutte, albert,
brigitte, cels, cera
```

The system contains traditional units and coherent
scientific units.

Scientific units support prefixes derived from
traditional measures of length and mass.

Default scientific formatting chains are divided
into linear and mass-based groups.

### Cross-System Arithmetic

Quantities originating from different systems can
participate in the same physical calculations.

```csharp
Quantity a = Phys.QuantityParse("10m");

Quantity b = Phys.QuantityParse(
    "2toise", UnitSystems.Game);

Quantity result = a + b;
```

The physical result represents 14 metres.

A Quantity stores its dimension, value, coefficient,
and physical kind rather than a permanent reference
to its original measurement system.

---

## 7. Parsing Rules

### Numerical Values

The parser supports signed decimal values and
scientific notation.

Examples:

```
10m
-10m
+10m
0.5kg
0,5kg
1.5e-10m
```

### Unit Powers

The exponent operator is represented by `^`.

```
10m^2
5m^-2
3kg^3
```

### Compound Units

The multiplication and division operators are
represented by `*` and `/`.

```
10kg*m/s^2
5J/kg/K
20m/s
```

After the first division separator, subsequent
unit factors remain in the denominator.

For example:

```
J/kg/K
```

represents:

```
J/(kg*K)
```

### Unit Prefixes

Prefixes are attached directly to unit symbols.

```
10km
20cm
5kPa
1stonetriel
1milegisl
```

Unit recognition uses longest-match logic.

Exact unit matches have priority over equally
long prefixed unit matches.

### Mixed Quantities

Multiple compatible quantities can be combined
within one input string.

```
2m 30cm
2m30cm
1toise 2pied
1quintaltriel 2triel
```

Every component must have a compatible dimension
and physical kind.

### Signed Mixed Quantities

An initial negative sign applies to subsequent
unsigned components of a mixed quantity.

```
-2m30cm
```

represents:

```
-2m -30cm
```

Explicit signs can override this behavior.

### Mixed Angular Quantities

Plane and solid angles support mixed parsing
despite their zero physical dimensions.

```
1radian 2piedradian
1steradian 3piedsteradian
```

Plane angles and solid angles cannot be mixed
with each other.

Ordinary dimensionless scalar sequences are
not valid mixed quantities.

---

## 8. Formatting Rules

### Ordinary Formatting

Ordinary formatting attempts to preserve the
quantity scale through matching registered units
or prefixed units.

The resulting representation may differ from
the original input symbol while preserving
the physical value.

Formatting does not guarantee preservation of
the original textual unit alias.

### Mixed Formatting

Mixed formatting decomposes a physical value
using an ordered chain of compatible units.

Units are processed from larger to smaller
conversion coefficients.

For example:

```
130triel
```

becomes:

```
1 quintaltriel 2 triel
```

Intermediate components are integral whenever
possible.

The smallest component may contain a fractional
value to preserve numerical accuracy.

### Automatic Formatting Chains

When no explicit units are specified, the system
selects a chain using the dimension and physical
quantity kind.

The game measurement system uses separate linear
and mass-based scientific formatting chains.

These default chains do not restrict which
prefixes can be used during parsing.

### Round-Trip Formatting

A round-trip operation consists of:

```
Parse -> Format -> Parse
```

The important properties are preservation of:

- Physical value.
- Physical dimension.
- Physical quantity kind, where representable.

Formatting stability is tested for supported
registered units and numerous compound dimensions.

The original input spelling is not necessarily
preserved.

---

## 9. Error Handling

Invalid input and incompatible operations may
produce exceptions.

### Common Error Conditions

- Empty or malformed quantity input.
- Unknown unit symbols.
- Invalid unit powers.
- Invalid prefix combinations.
- Incompatible mixed quantity dimensions.
- Incompatible mixed quantity kinds.
- Invalid dimensional arithmetic.
- Division by zero.
- Invalid square root arguments.
- Missing base units required for formatting.

Malformed quantity input generally produces
ArgumentException.

Exact exception types for individual arithmetic
operations should be verified against the
current implementation.

### Example

```csharp
try
{
    Quantity q = Phys.QuantityParse("10unknown");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
```

Applications should validate user-provided
expressions and handle relevant exceptions.

---

## 10. Numerical Precision

PhysLib uses double-precision floating-point
arithmetic.

Consequently:

- Decimal values may not be represented exactly.
- Intermediate calculations may introduce
  rounding errors.
- Equivalent physical quantities may have
  slightly different floating-point representations.

For numerical comparisons, applications should
use suitable absolute or relative tolerances.

The comprehensive prefix tests use a relative
tolerance of 1e-12.

The test suite includes finite numerical values
between 1e-300 and 1e300 in selected scenarios.

A fully defined handling policy for overflow,
underflow, NaN, infinity, and subnormal numbers
is not yet available.

---

## Release Validation

PhysLib 1.1.0 has been validated using:

- .NET 8.
- Release configuration.
- 2863 automated tests.
- Zero failed tests.
- Zero build errors.
- Zero build warnings.
