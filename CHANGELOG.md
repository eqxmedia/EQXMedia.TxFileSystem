# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [4.0.2] - 2026-12-23

### Changed

- Expanded NuGet package tags in `TxFileSystem.nuspec` and `TxFileSystem.Symbols.nuspec` for improved search discoverability on NuGet.org.

## [4.0.1] - 2026-12-23

### Changed

- Resolved SonarQube Cloud maintainability and Roslyn analyzer issues across `src/TxFileSystem`, `tests/TxFileSystem.Tests`, and `.editorconfig`.
- Expanded unit test coverage for modern `.NET 8.0` through `.NET 11.0` `TxFile`, `TxPath`, `TxFileSystem`, `TxFileSystemWatcher`, `AppendAllBytesOperation`, `CreateHardLinkOperation`, and `GetFileSystemEntriesOperation` overloads (>92% line coverage).
- Added SonarQube static analysis rules and mandatory >80% overall and new-code line coverage guard rails to `AGENTS.md`.

### Fixed

- Removed non-`.pdb` entries from `TxFileSystem.Symbols.nuspec` so `.snupkg` symbols packages pass NuGet.org validation.
- Fixed a Win32 `SafeFileHandle` double-close race in `CreateFromSafeFileHandleOperationTests`.

## [4.0.0] - 2026-12-23

### Added

- Support for `.NET 8.0`, `.NET 9.0`, `.NET 10.0`, and `.NET 11.0` target frameworks and SDKs.
- Transactional `CreateSymbolicLink` operations for `TxDirectory` and `TxFile` on `.NET 6.0` and later.
- `TxFileSystem.nuspec` and `TxFileSystem.Symbols.nuspec` NuGet package manifests.
- Sandcastle Help File Builder (`.shfbproj`) documentation projects for `.NET 8.0`, `.NET 9.0`, `.NET 10.0`, and `.NET 11.0`.
- `FileMetadataSnapshot`, `DirectoryMetadataSnapshot`, and `DirectoryTreeMetadataSnapshot` to preserve and restore file/directory attributes, permissions (`FileSecurity` / `DirectorySecurity` on Windows, `UnixFileMode` on non-Windows `.NET 7.0+`), and UTC timestamps during rollbacks.
- `WindowsOnlyFactAttribute`, `LinuxOnlyFactAttribute`, and Linux `UnixFileMode` unit tests (`SetUnixFileModeOperationTests` and metadata rollback tests).
- `AGENTS.md` repository guidelines and root `.editorconfig` enforcing Microsoft .NET coding conventions.

### Changed

- Reorganized repository layout into `src/TxFileSystem/` and `tests/TxFileSystem.Tests/` and standardized unit tests into `[ClassTested]Tests` classes following Microsoft Unit Testing Best Practices (>80% line coverage).
- Upgraded `System.IO.Abstractions` (and `System.IO.Abstractions.TestingHelpers`) to `23.1.1` for `netstandard2.0`, `netstandard2.1`, and `.NET 8.0` through `.NET 11.0`, and to `19.2.91` for `net461` and `net5.0`.
- Migrated the solution file from `TxFileSystem.sln` to the `.slnx` format (`TxFileSystem.slnx`).
- Moved NuGet packaging properties out of `TxFileSystem.csproj` into `.nuspec` manifests and added `Microsoft.NETFramework.ReferenceAssemblies.net461` (`PrivateAssets="all"`).
- Renamed root documentation and license files (`README.md`, `LICENSE`, `CHANGELOG.md`) to follow Open Source naming conventions.
- Updated GitHub Actions workflow (`.github/workflows/dotnet.yml`) to run unit tests on both `windows-latest` and `ubuntu-latest` across `.NET 8.0` through `.NET 11.0` on every PR and push, build all 8 target frameworks, pack `.nupkg` and `.snupkg` artifacts, and publish to NuGet.org on `v*` tags (removing the self-hosted runner requirement).

### Fixed

- Rollback data integrity across file, directory, and file stream operations, ensuring original contents, attributes, permissions, and timestamps are restored and temporary backups are cleaned up cleanly.

## [3.0.0] - 2024-11-13

### Added

- Support for `.NET 7` and `.NET 8` in GitHub Actions workflows.
- SonarCloud status badge in `README.md`.

### Changed

- Updated package versions for the `3.0.0` release.

## [3.0.0-beta1] - 2024-11-11

### Added

- Support for `.NET 6.0`, `.NET 7.0`, `.NET 8.0`, and symbolic links.

### Changed

- Upgraded `System.IO.Abstractions` and `System.IO.Abstractions.TestingHelpers` to `17.2.3`.
- Upgraded documentation projects.

### Fixed

- Missing XML documentation warnings.
- Unit test failures on GitHub Actions.

## [2.1.1] - 2022-11-10

### Changed

- Updated documentation projects for `.NET 6.0`.

## [2.1.0] - 2021-12-29

### Added

- Support for `.NET 6.0`.

## [2.0.2] - 2021-05-19

### Fixed

- Directories already existing when invoking `Directory.CreateDirectory` are no longer removed after rollback execution.

## [2.0.1] - 2021-05-01

### Added

- Support for symbol files (`.pdb`).
- Testing helpers to aid projects in unit testing.

## [2.0.0] - 2021-04-27

### Added

- Support for IntelliSense via XML documentation.
- Documentation for all supported framework versions (generated HTML documentation and Windows Help File).

### Changed

- Minimized binary size of built libraries.

### Fixed

- `TxFileSystem` now implements `IFileSystem` directly.
- Exposed `TxFileSystem` on property instances to maintain data integrity.

## [1.3.0] - 2021-04-16

### Added

- Support for `.NET Framework 4.6.1`, matching `System.IO.Abstractions`.
- Unit tests targeting `.NET Framework 4.6.1`.

## [1.2.0] - 2021-04-10

### Added

- Support for `.NET Standard 2.0`, matching `System.IO.Abstractions`.
- Unit tests across all supported framework versions.

## [1.1.1] - 2021-04-08

### Fixed

- Rollback functionality of `File.Move(string sourceFileName, string destFileName, bool overwrite)` on `.NET 5.0` and later.

## [1.1.0] - 2021-04-08

### Added

- Multi-targeting support for `.NET Standard 2.1` and `.NET 5.0`.

## [1.0.0] - 2021-04-08

### Added

- Transactional `System.IO.Abstractions` file system wrapper (`TxFileSystem`) supporting any `IFileSystem` implementation.
- Transactional operations for files, directories, and file streams.
- Plain proxy functionality for all remaining `System.IO.Abstractions` interfaces.
- Unit test suite with 100% code coverage.

[Unreleased]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v4.0.2...HEAD
[4.0.2]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v4.0.1...v4.0.2
[4.0.1]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v4.0.0...v4.0.1
[4.0.0]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v3.0.0...v4.0.0
[3.0.0]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v3.0.0-beta1...v3.0.0
[3.0.0-beta1]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v2.1.1...v3.0.0-beta1
[2.1.1]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v2.1.0...v2.1.1
[2.1.0]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v2.0.2...v2.1.0
[2.0.2]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v2.0.1...v2.0.2
[2.0.1]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v2.0.0...v2.0.1
[2.0.0]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v1.3.0...v2.0.0
[1.3.0]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v1.2.0...v1.3.0
[1.2.0]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v1.1.1...v1.2.0
[1.1.1]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/eqxmedia/EQXMedia.TxFileSystem/releases/tag/v1.0.0
