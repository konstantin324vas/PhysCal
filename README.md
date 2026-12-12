
# PhysLib

A dimension-aware physical computation library for .NET 8.

PhysLib provides arithmetic operations on physical quantities,
dimensional analysis, unit conversion, customizable measurement
systems, and flexible quantity parsing and formatting.

The library was originally developed as the physical computation
foundation for an educational programming game featuring
programmable magic and realistic physical laws.

![Version](https://img.shields.io/badge/version-1.1.0-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![Language](https://img.shields.io/badge/language-C%23-green)
![Tests](https://img.shields.io/badge/tests-2863%20passed-brightgreen)

## Features

- Seven-dimensional physical quantity representation.
- Dimension-aware arithmetic.
- Physical quantity kind identification.
- Mathematical operations on physical quantities.
- Automatic unit conversion.
- International System of Units (SI).
- Custom measurement systems.
- Unit prefixes and compound units.
- Positive and negative unit powers.
- Mixed quantity parsing.
- Automatic mixed-unit formatting.
- Scientific notation support.
- Immutable unit system configurations.
- A built-in fictional measurement system.
- 2863 passing automated tests.

## Requirements

- .NET 8 SDK
- C#

## Installation

Clone the repository:

```bash
git clone https://github.com/konstantin324vas/PhysCal.git
cd PhysCal
```

Build the library:

```bash
dotnet build PhysLib/PhysLib.csproj -c Release
```

Add a reference to PhysLib from your project:

```bash
dotnet add reference /path/to/PhysCal/PhysLib/PhysLib.csproj
```

## Quick Start

```csharp
using PhysLib;

Quantity mass = Phys.QuantityParse("10kg");
Quantity acceleration = Phys.QuantityParse("5m/s^2");

Quantity force = mass * acceleration;

Console.WriteLine(force);
```

Result:

```text
50 N
```

## Physical Quantities

A physical quantity contains four main components:

| Component | Description |
|-----------|-------------|
| val | Numerical value |
| koef | Unit conversion coefficient |
| dimension | Physical dimension |
| kind | Physical quantity kind |

The physical value in SI units is represented by:

```
SI value = val * koef
```

This representation allows quantities expressed in different
units to participate in the same calculations.

## Dimensional Analysis

PhysLib represents physical dimensions using seven exponents:

| Symbol | Dimension |
|--------|-----------|
| L | Length |
| M | Mass |
| T | Time |
| I | Electric current |
| K | Temperature |
| N | Amount of substance |
| J | Luminous intensity |

Examples:

| Quantity | Dimension |
|----------|-----------|
| Length | L |
| Area | L² |
| Volume | L³ |
| Velocity | LT⁻¹ |
| Acceleration | LT⁻² |
| Force | MLT⁻² |
| Energy | ML²T⁻² |
| Power | ML²T⁻³ |
| Pressure | ML⁻¹T⁻² |

Dimensional analysis is performed during arithmetic operations.

## Physical Quantity Kinds

Different physical quantities may share the same dimension.

PhysLib uses the Kind enumeration to distinguish supported
quantity kinds where dimensional analysis alone is insufficient.

Examples include:

- Energy and torque.
- Frequency and radioactive activity.
- Plane and solid angles.
- Luminous intensity and luminous flux.
- Illuminance and luminance.

## Parsing Quantities

```csharp
Quantity length = Phys.QuantityParse("12km");
Quantity mass = Phys.QuantityParse("250g");
Quantity speed = Phys.QuantityParse("20m/s");
Quantity acceleration = Phys.QuantityParse("9.81m/s^2");
Quantity energy = Phys.QuantityParse("100J");
Quantity pressure = Phys.QuantityParse("25kPa");
```

Scientific notation is supported:

```csharp
Quantity q = Phys.QuantityParse("1.5e-12m");
```

Compound units and negative powers are supported:

```csharp
Quantity q1 = Phys.QuantityParse("10kg*m/s^2");
Quantity q2 = Phys.QuantityParse("5m^-2");
```

## Arithmetic

```csharp
Quantity a = Phys.QuantityParse("2m");
Quantity b = Phys.QuantityParse("50cm");

Quantity sum = a + b;
Quantity difference = a - b;
Quantity area = a * b;
Quantity ratio = a / b;
```

Addition and subtraction require compatible physical quantities.

Multiplication and division calculate the resulting dimensions
automatically.

## Mathematical Operations

PhysLib provides mathematical operations designed for
dimension-aware calculations.

```csharp
Quantity area = Phys.QuantityParse("16m^2");
Quantity length = Phys.Sqrt(area);
```

The square root operation requires compatible dimension
exponents and a non-negative physical value.

## Measurement Systems

PhysLib includes two built-in measurement systems:

```csharp
UnitSystems.SI
UnitSystems.Game
```

The SI system is used by default.

```csharp
Quantity a = Phys.QuantityParse("10m");

Quantity b = Phys.QuantityParse(
    "5toise", UnitSystems.Game);
```

Both quantities represent the same physical length.

## Game Measurement System

The fictional measurement system includes traditional units
of length, mass, time, area, and volume, together with
coherent scientific units.

### Base Units

| Dimension | Game unit | SI equivalent |
|-----------|-----------|---------------|
| Length | toise | 2 m |
| Mass | livre | 0.5 kg |
| Time | goutte | 1 s |
| Electric current | albert | 1 A |
| Temperature | brigitte | 1 K |
| Amount of substance | cels | 1.953125 mol |
| Luminous intensity | cera | 1 cd |

### Scientific Units

| Quantity | Unit | SI equivalent |
|----------|------|---------------|
| Force | darion | 1 N |
| Energy | triel | 2 J |
| Power | zidd | 2 W |
| Pressure | imal | 0.25 Pa |
| Frequency | gisl | 1 Hz |
| Electric charge | kason | 1 C |
| Voltage | lard | 2 V |
| Resistance | morr | 2 Ω |
| Capacitance | nimif | 0.5 F |
| Conductance | avenc | 0.5 S |
| Magnetic flux | odolo | 2 Wb |
| Magnetic induction | ragna | 0.5 T |
| Inductance | lesti | 2 H |
| Luminous flux | luma | 1 lm |
| Illuminance | luxar | 0.25 lx |
| Luminance | nitor | 0.25 cd/m² |

### Scientific Prefixes

The game measurement system supports 31 prefixes derived
from traditional length and mass units.

```csharp
Quantity energy = Phys.QuantityParse(
    "1stonetriel", UnitSystems.Game);
```

One stonetriel represents 16 triel, or 32 joules.

Scientific units are assigned to linear or mass-based
groups for automatic mixed-unit formatting.

Both prefix families remain available for parsing
and ordinary formatting.

## Mixed Quantities

PhysLib supports quantities expressed using multiple units.

```csharp
Quantity length = Phys.QuantityParse("2m 30cm");

Quantity mass = Phys.QuantityParse(
    "3livre 2once",
    UnitSystems.Game);
```

Mixed quantities must have compatible dimensions and kinds.

Mixed angular quantities are also supported.

## Formatting

### Standard Formatting

```csharp
Quantity q = Phys.QuantityParse("10m");

Console.WriteLine(q.ToString());
Console.WriteLine(q.ToString(UnitSystems.Game));
```

Standard formatting attempts to preserve the quantity scale
using compatible units or prefixed units.

### Mixed Formatting

```csharp
Quantity q = Phys.QuantityParse("2.35m");

Console.WriteLine(q.ToMixedString("m", "cm", "mm"));
```

Expected result:

```text
2 m 35 cm
```

### Automatic Mixed Formatting

Measurement systems can define default formatting chains.

```csharp
Quantity energy = Phys.QuantityParse(
    "130triel", UnitSystems.Game);

Console.WriteLine(
    energy.ToMixedString(UnitSystems.Game));
```

Result:

```text
1 quintaltriel 2 triel
```

Linear scientific quantities use their own formatting chain:

```csharp
Quantity frequency = Phys.QuantityParse(
    "1000gisl", UnitSystems.Game);

Console.WriteLine(
    frequency.ToMixedString(UnitSystems.Game));
```

Result:

```text
1 milegisl 3 chaingisl 1 perchegisl 1 gisl
```

## Custom Measurement Systems

Applications can define their own measurement systems
without modifying the computation engine.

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

var system = new UnitSystem(
    "Custom", units, prefixes);

Quantity q = Phys.QuantityParse(
    "3bigfoo", system);
```

The resulting quantity represents 600 metres.

Custom systems support:

- Custom unit symbols.
- Custom conversion coefficients.
- Custom prefixes.
- Configurable base units.
- Prefix restrictions.
- Automatic mixed-unit formatting chains.

Unit system configurations are protected from subsequent
modifications of the original input collections.

## Testing

PhysLib uses xUnit for automated testing.

Run all tests:

```bash
dotnet test
```

Run the Release test suite:

```bash
dotnet test -c Release
```

Build with warnings treated as errors:

```bash
dotnet build -c Release -warnaserror
```

### Release 1.1.0 Test Results

| Metric | Result |
|--------|--------|
| Total tests | 2863 |
| Passed | 2863 |
| Failed | 0 |
| Skipped | 0 |
| Build errors | 0 |
| Build warnings | 0 |

The test suite covers:

- Dimensional arithmetic.
- Mathematical operations.
- Quantity parsing and formatting.
- Unit conversion.
- Mixed quantities.
- Custom measurement systems.
- 713 scientific unit and prefix combinations.
- 713 corresponding round-trip tests.
- Comprehensive physical calculations.
- Arbitrary compound dimensions.
- Extreme finite numerical values.
- Unit system configuration independence.

## Known Limitations

- Calculations use double-precision floating-point arithmetic.
- Floating-point rounding errors may occur.
- Overflow, NaN, infinity and subnormal values do not yet
  have a fully defined handling policy.
- Original textual unit aliases are not necessarily preserved.
- Automatic quantity kind inference is limited to supported rules.
- Ordinary formatting does not automatically select the
  most readable prefix based on numerical magnitude.

## Roadmap

- Extended mathematical functions.
- Improved numerical error handling.
- Extended physical quantity kind inference.
- Integration with the Imal programming language.
- Educational physics and programmable magic applications.

## Version History

- v1.0.0 — Initial stable physical computation library.
- v1.1.0 — Custom measurement systems, fictional units,
  scientific prefixes and mixed formatting.

## Author

Konstantin Vasiliev



## Documentation

- [API Reference](docs/API.md)
- [Game Measurement System](docs/GAME_UNITS.md)
- [Custom Measurement Systems](docs/CUSTOM_UNIT_SYSTEMS.md)
- [Changelog](CHANGELOG.md)


