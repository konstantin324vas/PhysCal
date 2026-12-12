# Game Measurement System

**PhysLib 1.1.0** · **System:** `UnitSystems.Game`

The game measurement system combines traditional measures with coherent scientific units. It is designed for physical calculations in an educational programming game, including programmable magic, enchanting and alchemy. Its quantities are compatible with the SI system through conversion coefficients.

All symbols are case-sensitive. Full unit names use ASCII spellings without diacritics. Underscores are part of certain symbols. The tables describe the implemented design, rather than historical real-world definitions of similarly named units.

## 1. Base units

| Dimension | Unit | Symbol | SI equivalent |
|---|---|---|---:|
| Length | Toise | `toise` | 2 m |
| Mass | Livre | `livre` | 0.5 kg |
| Time | Goutte | `goutte` | 1 s |
| Electric current | Albert | `albert` | 1 A |
| Temperature | Brigitte | `brigitte` | 1 K |
| Amount of substance | Cels | `cels` | 1.953125 mol |
| Luminous intensity | Cera | `cera` | 1 cd |

For a dimension vector `(L, M, T, I, K, N, J)`, the coherent game-to-SI conversion coefficient is:

```text
coefficient = 2^L * 0.5^M * 1.953125^N
```

The other four base coefficients are one. The physical SI value of a quantity is `val * koef`. Named scientific units are derived coherently; traditional measures and prefixes need not have coefficient one relative to the game base units.

## 2. Traditional length units

| Symbol | SI equivalent (m) | Relation |
|---|---:|---|
| `point` | 1/2592 | 1/6 ligne |
| `ligne` | 1/432 | 1/12 pouce |
| `pouce` | 1/36 | 1/12 pied |
| `hand` | 1/9 | 4 pouce |
| `ling` | 0.24 | 240 mm |
| `pied` | 1/3 | 1/6 toise |
| `yard` | 1 | 1/2 toise |
| `aune` | 1.25 | 45 pouce |
| `toise` | 2 | Base length unit |
| `perche` | 6 | 3 toise |
| `chain` | 24 | 4 perche |
| `fur` | 60 | 10 perche |
| `cable` | 221 | 221 m |
| `furlong` | 240 | 10 chain |
| `mile` | 1920 | 8 furlong |
| `nautical_mile` | 2210 | 10 cable |
| `pectdec` | 3000 | 50 fur |
| `lieue` | 5760 | 3 mile |

## 3. Traditional mass units

| Symbol | SI equivalent (kg) | Relation |
|---|---:|---|
| `grain` | 1/18432 | 1/36 dram |
| `dram` | 1/512 | 1/16 once |
| `gros` | 1/256 | 2 dram |
| `once` | 1/32 | 1/16 livre |
| `pecta` | 0.1 | 1/5 livre |
| `livre` | 0.5 | Base mass unit |
| `quartern` | 2 | 4 livre |
| `clove` | 4 | 8 livre |
| `stone` | 8 | 16 livre |
| `tod` | 16 | 2 stone |
| `cental` | 50 | 100 livre |
| `quintal` | 64 | 8 stone |
| `tonne` | 1280 | 20 quintal |
| `chaldron` | 2688 | 42 quintal |
| `keel` | 21504 | 8 chaldron |

## 4. Time units

| Symbol | SI equivalent (s) | Relation |
|---|---:|---|
| `instant` | 1/60 | 1/60 goutte |
| `goutte` | 1 | Base time unit |
| `coupe` | 60 | 60 goutte |
| `cruche` | 3600 | 60 coupe |
| `jour` | 86400 | 24 cruche |

## 5. Area and volume

Area and geometric volume are expressed through unit powers. For any length unit with coefficient `c` in metres, its square has coefficient `c^2` in square metres, and its cube has coefficient `c^3` in cubic metres.

| Expression | SI equivalent |
|---|---:|
| `pouce^2` | 1/1296 m² |
| `pied^2` | 1/9 m² |
| `yard^2` | 1 m² |
| `toise^2` | 4 m² |
| `perche^2` | 36 m² |
| `pouce^3` | 1/46656 m³ (approximately 21.43347 mL) |
| `pied^3` | 1/27 m³ (approximately 37.03704 L) |
| `yard^3` | 1 m³ (1000 L) |
| `toise^3` | 8 m³ (8000 L) |

### Named volume units

| Symbol | Equivalent (L) | Equivalent (m³) |
|---|---:|---:|
| `boisseau` | 800 | 0.8 |
| `butt` | 400 | 0.4 |
| `hogshead` | 200 | 0.2 |
| `barrel` | 128 | 0.128 |
| `firkin` | 32 | 0.032 |
| `gallon` | 4 | 0.004 |
| `quart` | 1 | 0.001 |
| `pint` | 0.5 | 0.0005 |
| `half` | 0.25 | 0.00025 |
| `gill` | 0.125 | 0.000125 |
| `huit` | 0.0625 | 0.0000625 |
| `fluid_once` | 0.03125 | 0.00003125 |
| `fluid_gros` | 0.03125/8 | 0.00003125/8 |
| `fluid_dram` | 0.03125/16 | 0.00003125/16 |
| `fluid_grain` | 0.03125/576 | 0.00003125/576 |

The fluid subdivisions follow the same internal ratios as the corresponding traditional mass measures. They are volume units, not mass units.

Selected relations:

- 1 cubic toise = 10 boisseau.
- 1 cubic yard = 5 hogshead.
- 1 boisseau = 2 butt = 4 hogshead.
- 1 barrel = 4 firkin.
- 1 firkin = 8 gallon.
- 1 gallon = 4 quart.
- 1 quart = 2 pint = 4 half.
- 1 half = 2 gill.

## 6. Scientific units

The **Group** column indicates the default mixed-formatting chain, not a restriction on which prefix family can be used.

### Mechanics

| Quantity | Full symbol | Alias | SI equivalent | Group |
|---|---|---|---:|---|
| Frequency | `gisl` | `hl` | 1 Hz | Linear |
| Force | `darion` | `d` | 1 N | Mass |
| Energy / work | `triel` | `tr` | 2 J | Mass |
| Power | `zidd` | `s` | 2 W | Mass |
| Pressure | `imal` | `im` | 0.25 Pa | Mass |

### Electricity and magnetism

| Quantity | Full symbol | Alias | SI equivalent | Group |
|---|---|---|---:|---|
| Electric current | `albert` | `a` | 1 A | Mass |
| Charge | `kason` | `k` | 1 C | Mass |
| Voltage | `lard` | `L` | 2 V | Mass |
| Resistance | `morr` | `m` | 2 Ω | Mass |
| Capacitance | `nimif` | `n` | 0.5 F | Mass |
| Conductance | `avenc` | `ab` | 0.5 S | Mass |
| Magnetic flux | `odolo` | `o` | 2 Wb | Mass |
| Magnetic flux density | `ragna` | `r` | 0.5 T | Linear |
| Inductance | `lesti` | `ls` | 2 H | Mass |

### Thermal quantities and amount of substance

| Quantity | Full symbol | Alias | SI equivalent | Group |
|---|---|---|---:|---|
| Absolute temperature | `brigitte` | `b` | 1 K | Mass |
| Amount of substance | `cels` | `c` | 1.953125 mol | Mass |

Brigitte is an absolute temperature unit; no Celsius-style offset is applied.

The cels is defined so that molar masses expressed in grams per mole have the same numerical value in dram per cels:

```text
1 dram / cels = (1/512 kg) / (1.953125 mol)
              = 0.001 kg/mol
              = 1 g/mol
```

For example, the conventional carbon-12 molar mass of approximately 12 g/mol corresponds to approximately 12 dram/cels.

### Photometry

| Quantity | Full symbol | Alias | SI equivalent | Group |
|---|---|---|---:|---|
| Luminous intensity | `cera` | `ce` | 1 cd | Linear |
| Luminous flux | `luma` | `lm` | 1 lm | Linear |
| Illuminance | `luxar` | `lx` | 0.25 lx | Linear |
| Luminance | `nitor` | `nt` | 0.25 cd/m² | Linear |

### Angular and radioactive quantities

| Quantity | Full symbol | Alias | SI equivalent | Group |
|---|---|---|---:|---|
| Plane angle | `radian` | `rad` | 1 rad | Linear |
| Solid angle | `steradian` | `sr` | 1 sr | Linear |
| Radioactive activity | `becquerel` | `Bq` | 1 Bq | Linear |
| Angular velocity | `rad/goutte` | — | 1 rad/s | No default scientific chain |

The library distinguishes these quantities by `Kind` where dimensions alone are insufficient. In particular, radians and steradians are dimensionless but have different kinds. Frequency and radioactive activity also have different kinds.

**Symbol scope:** symbols are interpreted in the selected measurement system. For example, `m` denotes a metre in SI but a morr in the game system; `s` denotes a second in SI but a zidd in the game system. Prefer full names when ambiguity is possible.

## 7. Scientific coherence

Selected coherent unit equations (physical dimensions and magnitudes):

```text
1 darion = 1 livre * toise / goutte^2
1 triel  = 1 darion * toise
1 zidd   = 1 triel / goutte
1 imal   = 1 darion / toise^2
1 kason  = 1 albert * goutte
1 lard   = 1 triel / kason
1 morr   = 1 lard / albert
1 nimif  = 1 kason / lard
1 avenc  = 1 / morr
1 odolo  = 1 lard * goutte
1 ragna  = 1 odolo / toise^2
1 lesti  = 1 odolo / albert
1 luxar  = 1 luma / toise^2
1 nitor  = 1 cera / toise^2
```

The formulas describe physical equivalence, not necessarily identical inferred `Kind` values for every expression. Energy and torque, for example, share dimensions but require distinct interpretation.

## 8. Scientific prefixes

Prefixes are dimensionless multipliers obtained by dividing a traditional unit's SI coefficient by that of its corresponding base unit. There are 31 registered prefixes: 14 mass-derived and 17 length-derived.

### Mass-derived prefixes

`multiplier = mass in kg / 0.5 kg`

| Prefix | Multiplier |
|---|---:|
| `grain` | 1/9216 |
| `dram` | 1/256 |
| `gros` | 1/128 |
| `once` | 1/16 |
| `pecta` | 1/5 |
| `quartern` | 4 |
| `clove` | 8 |
| `stone` | 16 |
| `tod` | 32 |
| `cental` | 100 |
| `quintal` | 128 |
| `tonne` | 2560 |
| `chaldron` | 5376 |
| `keel` | 43008 |

### Length-derived prefixes

`multiplier = length in m / 2 m`

| Prefix | Multiplier |
|---|---:|
| `point` | 1/5184 |
| `ligne` | 1/864 |
| `pouce` | 1/72 |
| `hand` | 1/18 |
| `ling` | 0.12 |
| `pied` | 1/6 |
| `yard` | 1/2 |
| `aune` | 5/8 |
| `perche` | 3 |
| `chain` | 12 |
| `fur` | 30 |
| `cable` | 110.5 |
| `furlong` | 120 |
| `mile` | 960 |
| `nautical_mile` | 1105 |
| `pectdec` | 1500 |
| `lieue` | 2880 |

### Prefix syntax

Join a prefix directly to the scientific unit or its permitted alias. Both prefix families are available for all 23 prefixable scientific units, regardless of the default formatting group.

| Expression | Equivalent |
|---|---|
| `1stonetriel` | 16 triel = 32 J |
| `1milezidd` | 960 zidd = 1920 W |
| `1dramtriel` | 1/256 triel = 1/128 J |
| `1yardlard` | 1/2 lard = 1 V |
| `1chainluxar` | 12 luxar = 3 lx |
| `1clovecels` | 8 cels = 15.625 mol |

No separator is needed between prefix and unit. Prefix stacking is not supported. Traditional units, such as `livre`, `toise`, and `gallon`, are not prefixable. The compound angular velocity unit is not prefixable as a whole.

## 9. Default mixed-formatting chains

A chain is selected by the pair `(Dimension, Kind)`. The system contains five traditional chains and 23 scientific chains, for 28 default groups in the documented configuration.

### Traditional chains

```text
Length:
lieue > mile > furlong > chain > perche > toise > pied > pouce > ligne > point

Mass:
tonne > quintal > tod > stone > clove > quartern > livre > once > gros > dram > grain

Time:
jour > cruche > coupe > goutte > instant

Area:
lieue^2 > mile^2 > furlong^2 > chain^2 > perche^2 > toise^2 > pied^2 > pouce^2 > ligne^2 > point^2

Volume:
toise^3 > boisseau > butt > hogshead > gallon > quart > pint > half > gill > huit > fluid_once > fluid_gros > fluid_dram > fluid_grain
```

### Scientific mass-based chain

| Prefix | Multiplier | Ratio to next unit |
|---|---:|---:|
| tonne | 2560 | 20 |
| quintal | 128 | 4 |
| tod | 32 | 2 |
| stone | 16 | 2 |
| clove | 8 | 2 |
| quartern | 4 | 4 |
| None | 1 | 16 |
| once | 1/16 | 8 |
| gros | 1/128 | 2 |
| dram | 1/256 | 36 |
| grain | 1/9216 | — |

Applied to 14 scientific units: `albert`, `kason`, `lard`, `morr`, `nimif`, `avenc`, `odolo`, `lesti`, `brigitte`, `cels`, `darion`, `triel`, `zidd`, `imal`.

### Scientific linear chain

| Prefix | Multiplier | Ratio to next unit |
|---|---:|---:|
| lieue | 2880 | 3 |
| mile | 960 | 8 |
| furlong | 120 | 10 |
| chain | 12 | 4 |
| perche | 3 | 3 |
| None | 1 | 6 |
| pied | 1/6 | 12 |
| pouce | 1/72 | 12 |
| ligne | 1/864 | 6 |
| point | 1/5184 | — |

Applied to nine scientific units: `gisl`, `ragna`, `cera`, `luma`, `luxar`, `nitor`, `radian`, `steradian`, `becquerel`.

Both chains have integer ratios between successive scales. Prefixes omitted from the chains remain available for parsing, ordinary formatting and explicit mixed-formatting requests. The chains are a presentation convention, not a fundamental classification of physical dimensions.

## 10. Usage examples

```csharp
using PhysLib;

var game = UnitSystems.Game;

Quantity length = Phys.QuantityParse("1toise 2pied", game);
Quantity energy = Phys.QuantityParse("130triel", game);
Quantity frequency = Phys.QuantityParse("1000gisl", game);

Console.WriteLine(energy.ToMixedString(game));
// 1 quintaltriel 2 triel

Console.WriteLine(frequency.ToMixedString(game));
// 1 milegisl 3 chaingisl 1 perchegisl 1 gisl

Quantity voltage = Phys.QuantityParse("12V", UnitSystems.SI);
Console.WriteLine(voltage.ToString(game));
// 12 yardlard
```

Ordinary formatting attempts to preserve the stored scale; it does not automatically select the most convenient prefix by numerical magnitude. Mixed formatting decomposes the physical value from the largest to the smallest configured scale. The last component can be fractional. A leading negative sign applies to unsigned subsequent components when parsing a mixed quantity.

### Explicit formatting chain

```csharp
Quantity q = Phys.QuantityParse("960triel", game);
Console.WriteLine(q.ToMixedString(game, "miletriel", "triel"));
// 1 miletriel
```

This overrides the default mass-based chain without changing the unit system.

### Cross-system physics

```csharp
Quantity mass = Phys.QuantityParse("8livre", game);
Quantity acceleration = Phys.QuantityParse("3m/s^2", UnitSystems.SI);
Quantity force = mass * acceleration;
// Physical result: 12 N, equivalent to 12 darion.
```

## 11. Source and implementation notes

The traditional measures originate from the project's original Russian metrology document. This reference follows the subsequently developed PhysLib configuration. The original document lists a cubic pied as 111.111... L and equates a cubic yard to nine cubic pieds. These are inconsistent with `pied = 1/3 m` and `yard = 1 m`; the implementation design uses 1/27 m³ per cubic pied and 27 cubic pieds per cubic yard. The relation `half = 2 gill` follows the listed volume coefficients. The scientific units, ASCII symbols, prefixes and formatting groups are later design decisions.

The documented configuration contains 18 named length units, 15 mass units, 5 time units, 15 named volume units, 23 prefixable scientific units and one registered compound angular-velocity expression (77 entries excluding aliases). Powers of units are not counted as additional named entries.

Release validation reported by the developer: 2863 passing tests, no build errors and no warnings in Release. The final repository source should remain the authoritative reference for exact registered symbols and API behavior. The documentation examples have not been independently compiled as part of this document's preparation.
