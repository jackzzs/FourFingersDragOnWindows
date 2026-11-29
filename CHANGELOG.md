# Changelog

All notable changes to this project are documented in this file.
Format: Keep a Changelog. Versioning: Semantic Versioning.

## [Unreleased]

## [2.0.1] - Unreleased

### Changed
- Migrate to .NET 11 (net11.0 / net11.0-windows10.0.19041.0); SDK 11.0.100.
- RuntimeIdentifiers win10-* -> win-*; UseRidGraph=true.

### Fixed
- Four-finger: FourFingersDragCursorSpeed / FourFingersDragCursorAcceleration were ignored (three-finger values used); now honored.
- Four-finger acceleration independent of speed (mouseVelocity measured on raw delta before speed/120).
- hasFingersReleased: require contacts to actually change/drop (elapsed>30 && !areContactsIdsCommons); slow frames no longer reset trusted/quarantine or drop delta.
- DistanceManager: contact already trusted no longer re-added to quarantine / duplicated; quarantine not rebuilt each event.

### Added
- Four-finger temporal acceleration (TemporalAccelerator): boost ramps while moving, resets on stop. accel=0 disables. (Not perceptually verified.)
- GitHub Actions release workflow + Scoop manifest.

### Performance
- Fewer per-event allocations; cached Marshal.SizeOf<Input>; HashSet trusted contacts; single timestamps; dx*dx+dy*dy.
