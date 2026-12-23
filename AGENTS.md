# AGENTS.md

Guidelines, guard rails, and conventions for automated agents and contributors working in `EQXMedia.TxFileSystem`.

## Repository Overview

- **Solution**: `TxFileSystem.slnx` (XML solution format; requires .NET 9.0.200+ / .NET 10+ SDK).
- **Projects**:
  - `src/TxFileSystem/`: Core library (`EQXMedia.TxFileSystem`), wrapping `System.IO.Abstractions.IFileSystem` with transactional journaling via `System.Transactions.TransactionScope`.
  - `tests/TxFileSystem.Tests/`: xUnit test suite (`EQXMedia.TxFileSystem.Tests`, non-packable).
  - `Documentation/`: Sandcastle Help File Builder (`.shfbproj`) projects for all 8 supported target frameworks (`net461`, `netstandard2.0`, `netstandard2.1`, `net5.0`, `net8.0`, `net9.0`, `net10.0`, `net11.0`), built only in the `Documentation` configuration.
- **NuGet Configuration**: `nuget.config` configures `./packages` as the local package cache. Never manually edit files under `packages/`.

## Target Frameworks & Compatibility Guard Rails

- **Library (`TxFileSystem.csproj`)**: `netstandard2.0;netstandard2.1;net5.0;net8.0;net9.0;net10.0;net11.0;net461`.
- **Tests (`TxFileSystem.Tests.csproj`)**: `netcoreapp2.0;netcoreapp2.1;netcoreapp3.1;net5.0;net8.0;net9.0;net10.0;net11.0;net461`.
- **Preprocessor Directives**:
  - Prefer `*_OR_GREATER` directives (e.g., `#if NET5_0_OR_GREATER`, `#if NET6_0_OR_GREATER`) instead of exact version checks (`#if NET5_0`) so newer TFMs inherit the implementation automatically.
  - Respect project-defined feature symbols: `ASYNC_IO`, `ENUMERATING_IO`, `PATH_NG`, `SUPPORTED_OS_PLATFORM`, `SUPPRESS_SIMPLE_USING`, and `TESTRUN_ON_WINDOWS`.
- **Language Version Compatibility**:
  - Code compiled for `net461`, `netstandard2.0`, and `netcoreapp2.x` must remain compatible with older C# language versions (use block-scoped namespaces and classic `using (...) { ... }` blocks unless guarded by `#if NET5_0_OR_GREATER` or `#if SUPPRESS_SIMPLE_USING`).
- **SDK Pruning & Reference Assemblies**:
  - Keep `<RestoreEnablePackagePruning Condition=" '$(TargetFramework)' == 'net5.0' ">false</RestoreEnablePackagePruning>` in `TxFileSystem.csproj` so `net5.0` retains `System.IO.FileSystem.AccessControl` when building with .NET 10+ SDKs.
  - Keep `<PackageReference Include="Microsoft.NETFramework.ReferenceAssemblies.net461" Version="1.0.3" PrivateAssets="all" />` under the `net461` `ItemGroup` in `TxFileSystem.csproj` so `net461` builds reliably on GitHub-hosted runners without requiring the .NET Framework 4.6.1 Developer Pack.

## Architecture & Implementation Conventions

- **Wrapper Design**: `TxFileSystem` implements `IFileSystem` and wraps any `IFileSystem` implementation. Transactional journaling is only active when `TxFileSystem` is instantiated inside an ambient `TransactionScope`.
- **Operation Pattern**:
  - Library source lives under `src/TxFileSystem/` and unit tests live under `tests/TxFileSystem.Tests/`.
  - Every file, directory, and file stream method on `TxFile`, `TxDirectory`, and `TxFileStream` delegates to a dedicated `internal sealed` operation class under `src/TxFileSystem/Operations/{Files,Directories,FileStreams}/`.
  - Operations inherit from `FileOperation`, `DirectoryOperation`, or `FileStreamOperation` and implement `IExecutingOperation` or `IReturningOperation<T>`.
  - Modifying operations must specify the appropriate `OperationType`, call `Journalize(this)` before mutating state, and implement `Rollback()` (file operations) or `Restore()` (directory operations) so `TxJournal` can cleanly revert changes on failure and remove backups on commit.
  - Keep operation responsibilities strictly separated: file operations must not perform directory checks and directory operations must not perform unrelated file checks.
- **Data Integrity & Metadata Preservation**:
  - Wrapper properties (`File`, `Directory`, `FileStream`, `Path`, `FileInfo`, `DirectoryInfo`, `DriveInfo`, `FileSystemWatcher`) must expose `TxFileSystem` as their `FileSystem` instance rather than leaking the underlying unwrapped `IFileSystem`.
  - Rollbacks must restore the filesystem to its original state, including file/directory contents, attributes, permissions (`FileSecurity` / `DirectorySecurity` on Windows and `UnixFileMode` on non-Windows `.NET 7.0+`), and UTC timestamps via `FileMetadataSnapshot`, `DirectoryMetadataSnapshot`, and `DirectoryTreeMetadataSnapshot` under `src/TxFileSystem/Backups/`.

## Code Style & XML Documentation

- Follow the official [Microsoft .NET / C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions), enforced via the root `.editorconfig` and `<EnableNETAnalyzers>true</EnableNETAnalyzers>` / `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>`:
  - Place `using` directives **outside** the `namespace` block with `System.*` namespaces sorted first.
  - Use **Allman** brace style, 4-space indentation for `.cs` files, and 2-space indentation for XML/JSON/YAML/project files.
  - Use `PascalCase` for types, methods, properties, constants, and events; `I` + `PascalCase` for interfaces; `_camelCase` for `private` fields.
  - Use C# language keywords (`int`, `string`, `bool`) instead of framework type names (`Int32`, `String`, `Boolean`), require explicit accessibility modifiers on non-interface members, and omit unnecessary `this.` qualification.
  - Keep block-scoped namespaces and classic `using (...) { ... }` blocks where required for `net461` / `netstandard2.0` / `netcoreapp2.x` compatibility.
  - Honor `dotnet_code_quality.enable_platform_analyzer_on_pre_net5_target=true` in `.editorconfig` and guard `[SupportedOSPlatform("windows")]` attributes with `#if SUPPORTED_OS_PLATFORM`.
- `GenerateDocumentationFile` is enabled for all target frameworks. Every `public` type and member must have XML documentation comments (use `<inheritdoc cref="..." />` and `<include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" ... />` consistent with sibling members).

## C# Static Analysis (SonarQube)

Follow SonarQube Cloud (`eqxmedia_EQXMedia.TxFileSystem`) and Roslyn analyzer rules when authoring or refactoring code:

- **Must-Not-Break (Reliability, Nullability, `IDisposable`, Async)**:
  - **Null & logic safety (`S2259`, `S2583`, `S2589`)**: Guard nullable parameters and return values before dereferencing; avoid tautological or unreachable branches.
  - **Resource disposal (`S2930`, `S2931`)**: Dispose `IDisposable` resources (`Stream`, `SafeFileHandle`, `TransactionScope`, etc.) deterministically using classic `using (...) { ... }` blocks (for `net461`/`netstandard2.0` compatibility).
  - **Async & constructors (`S3168`, `S4462`, `S1699`)**: Never write `async void` methods; avoid `.Wait()`/`.Result` in library code; avoid invoking virtual methods from constructors unless intentionally designed as part of the operation backup lifecycle.
- **Maintainability (Complexity, Duplication, Dead Code, Design)**:
  - **Keep methods small and flat (`S3776`, `S107`, `S1066`)**: Keep cognitive complexity ≤ 15 by extracting focused private helpers; keep constructors/methods ≤ 7 parameters; merge collapsible nested `if` statements.
  - **No silent errors or dead code (`S108`, `S1144`, `S1481`, `S1192`)**: Never leave empty `catch` blocks (either handle/log or centralize best-effort handling with an explanatory comment); remove unused private members/locals; extract repeated string literals into constants.
  - **Overloads & Roslyn hygiene (`S4136`, `IDE0065`, `CA1822`, `CA1829`, `CA1854`, `CA1866`)**: Keep method overloads grouped adjacently (including `#if NET*_OR_GREATER` overloads); place `using` directives outside `namespace`; mark non-instance helpers `static`; prefer `.Length`/`.Count` over LINQ `.Count()`, `TryGetValue` over `ContainsKey` + indexer, and `char` overloads for single-character `IndexOf`/`LastIndexOf`.
- **Security & Hotspots**:
  - **File paths & temp files (`S2083`, `S5445`)**: Avoid insecure temp-file creation (`Path.GetTempFileName()`) in new code. Use `Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())` instead (only wrap `IPath.GetTempFileName()` where required by the `IPath` interface).
  - **Secrets & credentials (`S2068`, `S1313`)**: Never hardcode tokens, credentials, or IP addresses in source, tests, or workflows.
- **Tests**:
  - **Meaningful assertions (`S2699`)**: Every `[Fact]` / `[Theory]` must contain at least one explicit xUnit assertion.
  - **Clean test code (`CA1825`, `CA1861`, `CA1829`, `CA1416`)**: Use `Array.Empty<T>()` for empty arrays, hoist constant array arguments into `private static readonly` fields, use `.Length` on arrays, and guard platform-specific test APIs with `[WindowsOnlyFact]` / `[LinuxOnlyFact]` and `[SupportedOSPlatform("windows")]` (`#if SUPPORTED_OS_PLATFORM`).
- **Suppression Policy**:
  - Always prefer fixing the root cause over suppressing a warning.
  - Do **not** add `#pragma warning disable Sxxxx` (or Roslyn `CAxxxx`/`CSxxxx`) or `[SuppressMessage]` unless strictly unavoidable (e.g., implementing required `[Obsolete]` `IFileSystem` interface members `S1133`/`CS0618`, legacy serialization constructors `SYSLIB0051`, or cross-TFM Win32 `DllImport` `SYSLIB1054`).
  - When a suppression is unavoidable, keep it tightly scoped to the exact member/lines and document a one-line reason in the PR/commit message (and in `Justification` when using `[SuppressMessage]`).

## Testing Conventions

- Follow the official [Microsoft .NET Unit Testing Best Practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices):
  - Group all unit tests for a single production class into one test class named `[ClassTested]Tests` (e.g., `TxFileTests`, `CreateOperationTests`, `TxJournalTests`) in a matching `[ClassTested]Tests.cs` file.
  - Mirror production structure under `tests/TxFileSystem.Tests/` (including `Operations/{Files,Directories,FileStreams}/`).
  - Name test methods using `[UnitOfWork]_[Scenario]_[ExpectedResult]`, structure test bodies with clear **Arrange / Act / Assert (AAA)** sections, keep tests isolated and deterministic (no shared mutable state), avoid logic in tests, and prefer `[Theory]` / `[InlineData]` for parameterized cases.
- Tests use **xUnit**, **Moq**, and **System.IO.Abstractions.TestingHelpers** (`MockFileSystem`).
- Use `[WindowsOnlyFact]` for Windows-only tests (e.g., `FileSecurity` / `DirectorySecurity` ACLs) and `[LinuxOnlyFact]` for Linux-only tests (e.g., `UnixFileMode`) so the GitHub Actions matrix (`windows-latest` and `ubuntu-latest`) runs cleanly on every PR and push.
- Test execution is intentionally serialized (`xunit.runner.json`: `parallelizeTestCollections: false`, `maxParallelThreads: 1`).
- Every new transactional operation must include unit tests covering both:
  1. Successful completion (`transactionScope.Complete()`).
  2. Rollback when an exception is thrown inside the `TransactionScope`.
- **Code Coverage Guard Rail (Mandatory)**:
  - Line coverage on `EQXMedia.TxFileSystem` **MUST remain strictly above 80% (`> 80%`) at all times** for both **overall code** and **new/changed code** (including refactored or reordered methods counted as New Code by SonarQube Cloud's Quality Gate) across every tested modern target framework (`net8.0`, `net9.0`, `net10.0`, `net11.0`), verified via `--collect:"XPlat Code Coverage"`.
  - Every change that adds, modifies, moves, or refactors production code must be accompanied by sufficient unit tests so both overall line coverage and line coverage on new/changed code stay strictly above 80%.
  - Do **not** finalize, commit, or propose changes if either overall line coverage or new-code line coverage is `<= 80%`; add the missing test coverage first.
  - Never weaken the threshold, suppress coverage collection, or exclude production code from coverage solely to satisfy this rule.

## NuGet Packaging, Versioning & Open Source Conventions

- **`.nuspec` Manifests Only**:
  - All NuGet package metadata belongs in `src/TxFileSystem/TxFileSystem.nuspec` and `src/TxFileSystem/TxFileSystem.Symbols.nuspec`.
  - Do **not** add NuGet packaging properties (`PackageId`, `Description`, `PackageReleaseNotes`, `GeneratePackageOnBuild`, `PackageTags`, `PackageIcon`, `PackageLicenseFile`, `PackageProjectUrl`, `RepositoryUrl`, etc.) to `.csproj` files.
  - Keep `<dependencies>` groups and `<files>` entries in both `.nuspec` files synchronized whenever target frameworks or package dependencies change.
- **Version Synchronization**:
  - Keep the version in sync across `src/TxFileSystem/TxFileSystem.csproj`, `tests/TxFileSystem.Tests/TxFileSystem.Tests.csproj`, `src/TxFileSystem/TxFileSystem.nuspec`, `src/TxFileSystem/TxFileSystem.Symbols.nuspec`, `README.md`, and `CHANGELOG.md`.
- **Root Markdown Files**:
  - Follow Open Source uppercase naming for root repository files (`README.md`, `LICENSE`, `CHANGELOG.md`, `AGENTS.md`).
  - Never use relative links or relative file/image references in `README.md`. Always use absolute `https://` URLs, since `README.md` is embedded and rendered on NuGet.org as well as GitHub.
  - Never use Unicode long dashes (em-dashes or en-dashes) in documentation, comments, or release notes; write natural prose using standard keyboard punctuation.
  - Maintain `CHANGELOG.md` according to [Keep a Changelog 1.1.0](https://keepachangelog.com/en/1.1.0/) and [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html), keeping an `[Unreleased]` section at the top and comparison links at the bottom.

## Build, Test & Pack Verification

Before finalizing changes, verify:

```powershell
# Restore all projects
dotnet restore TxFileSystem.slnx

# Verify code formatting matches .editorconfig
dotnet format src\TxFileSystem\TxFileSystem.csproj --no-restore --verify-no-changes
dotnet format tests\TxFileSystem.Tests\TxFileSystem.Tests.csproj --no-restore --verify-no-changes

# Build library across all target frameworks in Release mode
dotnet build src\TxFileSystem\TxFileSystem.csproj -c Release --no-restore

# Run tests, collect coverage, and enforce >80% line coverage across supported modern runtimes
foreach ($tfm in @("net8.0", "net9.0", "net10.0", "net11.0")) {
    $resultsDir = "tests\TxFileSystem.Tests\TestResults\$tfm"
    if (Test-Path $resultsDir) { Remove-Item $resultsDir -Recurse -Force }

    dotnet test tests\TxFileSystem.Tests\TxFileSystem.Tests.csproj --no-restore -f $tfm --results-directory $resultsDir --collect:"XPlat Code Coverage"
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    $covFile = Get-ChildItem -Path $resultsDir -Filter "coverage.cobertura.xml" -Recurse | Select-Object -First 1
    [xml]$cov = Get-Content $covFile.FullName
    $pkg = $cov.coverage.packages.package | Where-Object { $_.name -eq "EQXMedia.TxFileSystem" }
    $lineRate = [double]$pkg.'line-rate' * 100
    Write-Host ("{0} line coverage: {1:F2}%" -f $tfm, $lineRate)
    if ($lineRate -le 80.0) {
        throw "Line coverage for $tfm ($($lineRate.ToString('F2'))%) is not above the required 80% threshold."
    }
}

# Verify both NuGet manifests pack cleanly
dotnet pack src\TxFileSystem\TxFileSystem.csproj --no-build -c Release -p:NuspecFile=TxFileSystem.nuspec -o src\TxFileSystem\bin\Release
dotnet pack src\TxFileSystem\TxFileSystem.csproj --no-build -c Release -p:NuspecFile=TxFileSystem.Symbols.nuspec -o src\TxFileSystem\bin\Release\symbols
```

Do not commit build outputs (`bin/`, `obj/`, `*.nupkg`, `*.snupkg`).
