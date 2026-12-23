# EQXMedia.TxFileSystem

[![.NET (main)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/actions/workflows/dotnet.yml?query=branch%3Amain) [![.NET (dev)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/actions/workflows/dotnet.yml/badge.svg?branch=dev)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/actions/workflows/dotnet.yml?query=branch%3Adev) [![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=eqxmedia_EQXMedia.TxFileSystem&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=eqxmedia_EQXMedia.TxFileSystem) [![NuGet Version](https://img.shields.io/nuget/v/EQXMedia.TxFileSystem.svg)](https://www.nuget.org/packages/EQXMedia.TxFileSystem/) [![NuGet Downloads](https://img.shields.io/nuget/dt/EQXMedia.TxFileSystem.svg)](https://www.nuget.org/packages/EQXMedia.TxFileSystem/) [![License](https://img.shields.io/github/license/eqxmedia/EQXMedia.TxFileSystem.svg)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/blob/main/LICENSE)

`EQXMedia.TxFileSystem` is a transactional file system wrapper using the .NET file system abstraction from `System.IO.Abstractions`.

This file system wrapper supports transactional operations on:
*   Files,
*   Directories,
*   File streams.

When an error occurs inside a `TransactionScope`, rolled-back operations restore the filesystem to its original state, including contents, file/directory attributes, permissions (`FileSecurity` / `DirectorySecurity` on Windows and `UnixFileMode` on Linux/macOS `.NET 7.0+`), and timestamps.

## Supported Target Frameworks

*   .NET Standard 2.0 (`netstandard2.0`)
*   .NET Standard 2.1 (`netstandard2.1`)
*   .NET Framework 4.6.1 (`net461`)
*   .NET 5.0 (`net5.0`)
*   .NET 8.0 (`net8.0`)
*   .NET 9.0 (`net9.0`)
*   .NET 10.0 (`net10.0`)
*   .NET 11.0 (`net11.0`)

## About the Project

### Project Development

This library has been designed and implemented by [Jarno Kamminga](https://www.linkedin.com/in/jarnokamminga/ "Visit the profile of Jarno Kamminga on LinkedIn") for [EQX Media B.V.](https://www.eqx-media.nl "Visit the website of EQX Media B.V."), and published as an OpenSource project on GitHub.

### Project Website

The project has a website of its own which can be found at [https://txfilesystem.io/](https://txfilesystem.io/ "Visit the project website of EQXMedia.TxFileSystem").

### Library Documentation

The documentation of the library can be found at [https://txfilesystem.io/docs/](https://txfilesystem.io/docs/ "Read the documentation of EQXMedia.TxFileSystem").

## NuGet Package

A NuGet package is created of every `EQXMedia.TxFileSystem` release and can be installed to your .NET project using the *NuGet Package Manager* or `dotnet` command.

More information about the NuGet package can be found at NuGet.org:

[https://www.nuget.org/packages/EQXMedia.TxFileSystem/](https://www.nuget.org/packages/EQXMedia.TxFileSystem/ "Visit the NuGet package listing of EQXMedia.TxFileSystem")

### Installing the package

#### Package Manager
```powershell
PS> Install-Package EQXMedia.TxFileSystem -Version 4.0.0
```

#### .NET CLI
```
$ dotnet add package EQXMedia.TxFileSystem --version 4.0.0
```

#### Package Reference
```xml
<PackageReference Include="EQXMedia.TxFileSystem" Version="4.0.0" />
```

## Code Example

```csharp

/**
*
* Because an error occurs inside the transaction scope, the creation of the file will not take place
* (or better said be rolled back):
*
* txFileSystem.File.Exists(@"C:\Users\JohnDoe\Documents\example.txt");
*
* Would simply return 'false' after execution of the below code.
*
**/

using System;
using System.IO.Abstractions;
using System.Transactions;
using EQXMedia.TxFileSystem;
    
using var transactionScope = new TransactionScope();

var txFileSystem = new TxFileSystem(new FileSystem());
txFileSystem.File.Create(@"C:\Users\JohnDoe\Documents\example.txt");

throw new Exception("Error occurs after creating the file. Resulting in the creation to be rolled back.");

transactionScope.Complete();

```

## Testing & Code Coverage

Unit tests in `TxFileSystem.Tests` follow the [Microsoft .NET Unit Testing Best Practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices) using **xUnit**, **Moq**, and **System.IO.Abstractions.TestingHelpers**:

- All tests for a production class are grouped into a single `[ClassTested]Tests` class (e.g., `TxFileTests`, `CreateOperationTests`, `TxJournalTests`) mirroring the `src/TxFileSystem/` folder structure under `tests/TxFileSystem.Tests/`.
- Tests follow the **Arrange / Act / Assert** pattern and verify both successful transaction commits and rollbacks (including attribute and permission restoration).
- Platform-specific tests use `[WindowsOnlyFact]` (Windows ACLs) and `[LinuxOnlyFact]` (`UnixFileMode`), and GitHub Actions runs the test suite on both `windows-latest` and `ubuntu-latest` across `.NET 8.0`–`.NET 11.0` on every pull request and push, followed by building all 8 target frameworks and packing `.nupkg` and `.snupkg` artifacts.
- The test suite maintains **>80% line coverage** on `EQXMedia.TxFileSystem`.

Run tests with code coverage:

```powershell
dotnet test tests\TxFileSystem.Tests\TxFileSystem.Tests.csproj -f net11.0 --collect:"XPlat Code Coverage"
```
