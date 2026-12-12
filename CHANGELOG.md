
# Changelog

All notable changes to PhysLib are documented in this file.

This project follows Semantic Versioning.

## [1.1.0] - 2026-12-12

### Added

#### Measurement Systems

- Introduced the UnitSystem abstraction.
- Added support for custom measurement systems.
- Added built-in SI and Game measurement systems.
- Added configurable base units.
- Added configurable unit dictionaries.
- Added configurable prefix dictionaries.
- Added restrictions on prefix-compatible units.
- Added automatic mixed-unit formatting groups.
- Added defensive copying of configuration collections.

#### Parsing

- Added a universal sequential quantity parser.
- Added measurement-system-aware parsing.
- Added longest-match unit and prefix recognition.
- Added support for custom unit symbols.
- Added mixed quantity parsing.
- Added mixed quantity parsing without mandatory spaces.
- Added signed mixed quantities.
- Added mixed plane and solid angular quantities.
- Extended support for compound units and unit powers.

#### Formatting

- Added measurement-system-aware formatting.
- Added formatting through configurable base units.
- Added mixed-unit formatting.
- Added explicitly specified formatting chains.
- Added automatic formatting chain selection.
- Added automatic scientific unit formatting chains.
- Added separate linear and mass-based formatting groups.
- Improved numerical formatting stability.

#### Game Measurement System

- Added seven coherent base units.
- Added traditional length, mass and time units.
- Added area and volume representation.
- Added electrical and magnetic units.
- Added mechanical and thermal units.
- Added photometric units.
- Added angular and radioactive activity units.
- Added 31 scientific prefixes derived from traditional
  mass and length units.
- Added 28 automatic mixed-unit formatting groups.

#### Testing

- Increased the automated test suite from 476 to 2863 tests.
- Added 713 exhaustive scientific prefix parsing tests.
- Added 713 scientific prefix round-trip tests.
- Added 30 comprehensive physical calculation tests.
- Added 20 arbitrary dimension tests.
- Added 20 numerical boundary tests.
- Added 10 unit system independence tests.
- Added regression tests for mixed angular quantities.
- Added tests for linear and mass-based formatting chains.

### Changed

- Generalized quantity parsing and formatting.
- Updated SI unit symbols.
- Improved physical quantity kind propagation.
- Improved photometric arithmetic.
- Improved angular velocity identification.
- Improved formatting of arbitrary dimensions.

### Fixed

- Fixed mixed quantity parsing ambiguities.
- Fixed mixed quantity sign handling.
- Fixed numerical rounding in mixed formatting.
- Fixed mixed angular quantity parsing.
- Fixed nullable reference type warnings.
- Fixed recursive dimension equality comparisons.

### Release Validation

- Target framework: .NET 8.
- Configuration: Release.
- Tests passed: 2863.
- Tests failed: 0.
- Tests skipped: 0.
- Build errors: 0.
- Build warnings: 0.

## [1.0.0]

### Added

- Initial stable physical computation engine.
- Seven-dimensional physical dimension representation.
- Physical quantity kinds.
- Dimension-aware arithmetic.
- Mathematical quantity operations.
- SI quantity parsing.
- SI quantity formatting.
- Unit prefixes and compound units.
- 476 passing automated tests.
