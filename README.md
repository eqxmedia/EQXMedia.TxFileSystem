# EQXMedia.TxFileSystem

[![.NET (main)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/actions/workflows/dotnet.yml?query=branch%3Amain) [![.NET (dev)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/actions/workflows/dotnet.yml/badge.svg?branch=dev)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/actions/workflows/dotnet.yml?query=branch%3Adev) [![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=eqxmedia_EQXMedia.TxFileSystem&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=eqxmedia_EQXMedia.TxFileSystem) [![NuGet Version](https://img.shields.io/nuget/v/EQXMedia.TxFileSystem.svg)](https://www.nuget.org/packages/EQXMedia.TxFileSystem/) [![NuGet Downloads](https://img.shields.io/nuget/dt/EQXMedia.TxFileSystem.svg)](https://www.nuget.org/packages/EQXMedia.TxFileSystem/) [![License](https://img.shields.io/github/license/eqxmedia/EQXMedia.TxFileSystem.svg)](https://github.com/eqxmedia/EQXMedia.TxFileSystem/blob/main/LICENSE)

**Bring ACID-style transactional rollback to the .NET file system alongside your database and message queue operations.**

`EQXMedia.TxFileSystem` is a cross-platform transactional `IFileSystem` wrapper built on [`System.IO.Abstractions`](https://github.com/TestableIO/System.IO.Abstractions) and `System.Transactions.TransactionScope`. Whenever an operation fails inside a `TransactionScope`, `TxFileSystem` automatically rolls back every file, directory, and file stream modification, restoring original contents, attributes, permissions, and timestamps.

---

## Why Use a Transactional File System?

In real-world .NET applications, business workflows rarely touch only a single resource. A single request or background job often needs to:

1. **Write or update files on disk** (invoices, reports, uploaded attachments, exports, configuration bundles),
2. **Persist records in a relational database** (SQL Server, PostgreSQL, SQLite, Entity Framework Core, Dapper), and
3. **Consume or publish messages** (queue workers, transactional outbox tables, MSMQ, Service Bus / MassTransit / NServiceBus pipelines).

Databases and transactional queues roll back automatically on failure, **whereas the standard file system does not**. Without transactional file operations, a failed database commit or crashed message handler leaves behind:

- **Orphaned files** on disk with no matching database record,
- **Half-written or partially migrated directories** that break subsequent retries,
- **Lost data** when an overwritten file cannot be recovered after a downstream exception, and
- **Fragile, hand-rolled cleanup code** (`try`/`catch` blocks that are hard to maintain and easy to get wrong).

### What Makes `EQXMedia.TxFileSystem` Different

| Capability | Value for Developers & Stakeholders |
| --- | --- |
| **Unified `TransactionScope` Enlistment** | Enlists directly in `System.Transactions.Transaction.Current` so file, directory, stream, database, and transactional queue operations commit or roll back together as one atomic unit of work. |
| **Cross-Platform (No Windows TxF Required)** | Works on **Windows, Linux, and macOS** without relying on deprecated Windows-only NTFS Transactional File System (TxF) or OS-specific drivers. |
| **Full Data & Metadata Fidelity on Rollback** | Restores original file/directory contents, `FileAttributes`, Windows ACLs (`FileSecurity` / `DirectorySecurity`), Linux/macOS `UnixFileMode` (`.NET 7.0+`), and UTC timestamps. |
| **Drop-In `IFileSystem` Abstraction** | Implements `System.IO.Abstractions.IFileSystem`. Swap it into any codebase using `IFileSystem` and unit test transactional rollbacks in memory with `MockFileSystem`, with no disk I/O required. |
| **Zero Overhead Outside Transactions** | Instantiated outside a `TransactionScope`, `TxFileSystem` acts as a transparent pass-through proxy to the wrapped `IFileSystem`. |
| **Broad .NET Compatibility** | Ships multi-targeted binaries for `.NET Framework 4.6.1`, `.NET Standard 2.0/2.1`, `.NET 5.0`, and `.NET 8.0` through `.NET 11.0`, verified on Windows and Linux with **>90% line coverage**. |

---

## Installation

### .NET CLI
```bash
dotnet add package EQXMedia.TxFileSystem --version 4.0.1
```

### PackageReference
```xml
<PackageReference Include="EQXMedia.TxFileSystem" Version="4.0.1" />
```

### Package Manager Console
```powershell
Install-Package EQXMedia.TxFileSystem -Version 4.0.1
```

---

## Quick Start

Always instantiate `TxFileSystem` **inside** your `TransactionScope` so its journal enlists in the active ambient transaction:

```csharp
using System;
using System.IO.Abstractions;
using System.Transactions;
using EQXMedia.TxFileSystem;

var filePath = @"C:\data\reports\quarterly-report.txt";

try
{
    using (var scope = new TransactionScope())
    {
        // Instantiate TxFileSystem inside TransactionScope to activate journaling
        var txFileSystem = new TxFileSystem(new FileSystem());

        txFileSystem.Directory.CreateDirectory(@"C:\data\reports");
        txFileSystem.File.WriteAllText(filePath, "Q4 financial summary");

        // Simulate a downstream failure before calling scope.Complete()
        throw new InvalidOperationException("Downstream validation failed.");

        scope.Complete();
    }
}
catch (InvalidOperationException)
{
    // Both the file AND the newly created directory have been automatically rolled back.
    // File.Exists(filePath) == false
    // Directory.Exists(@"C:\data\reports") == false
}
```

---

## Real-World Examples (The USP in Action)

### 1. Database + File System in One Atomic Transaction

A common pain point in document management, e-commerce, and ERP systems is keeping file storage and relational database rows in sync. With `TxFileSystem`, if the database commit fails (constraint violation, deadlock, timeout), the file written to disk is automatically removed, and if a file write fails, the database transaction rolls back too.

```csharp
using System;
using System.Data.SqlClient; // or Microsoft.Data.SqlClient / Npgsql / EF Core
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using EQXMedia.TxFileSystem;

public sealed class InvoiceStorageService
{
    private readonly string _connectionString;
    private readonly string _storageRoot;

    public InvoiceStorageService(string connectionString, string storageRoot)
    {
        _connectionString = connectionString;
        _storageRoot = storageRoot;
    }

    public async Task SaveInvoiceAsync(
        Guid invoiceId,
        string customerNumber,
        byte[] pdfBytes,
        CancellationToken cancellationToken = default)
    {
        // Enable AsyncFlowOption when using async/await inside TransactionScope
        using var scope = new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);

        // 1. Enlist the file system in the ambient transaction
        var txFileSystem = new TxFileSystem();

        var customerDir = txFileSystem.Path.Combine(_storageRoot, customerNumber);
        var pdfPath = txFileSystem.Path.Combine(customerDir, $"{invoiceId}.pdf");

        txFileSystem.Directory.CreateDirectory(customerDir);
        await txFileSystem.File.WriteAllBytesAsync(pdfPath, pdfBytes, cancellationToken);

        // 2. Enlist the database connection in the SAME ambient transaction
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Invoices (Id, CustomerNumber, FilePath, CreatedUtc)
            VALUES (@Id, @CustomerNumber, @FilePath, @CreatedUtc)
            """;
        command.Parameters.AddWithValue("@Id", invoiceId);
        command.Parameters.AddWithValue("@CustomerNumber", customerNumber);
        command.Parameters.AddWithValue("@FilePath", pdfPath);
        command.Parameters.AddWithValue("@CreatedUtc", DateTime.UtcNow);

        // If this throws (e.g. duplicate key or DB outage), the PDF file AND
        // any newly created customer directory are automatically rolled back!
        await command.ExecuteNonQueryAsync(cancellationToken);

        // 3. Commit both the database row and the file system changes together
        scope.Complete();
    }
}
```

---

### 2. Message Queueing + Database + File System in One Transaction

In event-driven architectures, message handlers often generate or transform files, update a database, and publish a follow-up event (either via a transactional message queue or a **Transactional Outbox** table). If any step fails, the message is retried cleanly without leaving behind duplicate, corrupt, or partially written files.

```csharp
using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using EQXMedia.TxFileSystem;

public sealed class ExportOrderMessageHandler
{
    private readonly IOrderRepository _orders;
    private readonly IOutboxRepository _outbox; // or a TransactionScope-enlisted queue client
    private readonly string _exportDirectory;

    public ExportOrderMessageHandler(
        IOrderRepository orders,
        IOutboxRepository outbox,
        string exportDirectory)
    {
        _orders = orders;
        _outbox = outbox;
        _exportDirectory = exportDirectory;
    }

    public async Task HandleAsync(ExportOrderCommand message, CancellationToken cancellationToken)
    {
        using var scope = new TransactionScope(
            TransactionScopeOption.Required,
            TransactionScopeAsyncFlowOption.Enabled);

        var txFileSystem = new TxFileSystem();

        // 1. Load order and mark it as exported in the database
        var order = await _orders.GetByIdAsync(message.OrderId, cancellationToken);
        await _orders.MarkAsExportedAsync(order.Id, cancellationToken);

        // 2. Write the export payload to the file system transactionally
        txFileSystem.Directory.CreateDirectory(_exportDirectory);
        var exportFile = txFileSystem.Path.Combine(_exportDirectory, $"order-{order.Id}.json");
        var json = JsonSerializer.Serialize(order);
        await txFileSystem.File.WriteAllTextAsync(exportFile, json, cancellationToken);

        // 3. Enqueue the downstream "OrderExported" event in the same transaction
        //    (e.g., transactional outbox table or TransactionScope-aware queue).
        //    If enqueuing fails, BOTH the DB status update and the exported JSON file roll back,
        //    leaving the system clean for the message broker's retry.
        await _outbox.EnqueueAsync(
            new OrderExportedEvent(order.Id, exportFile, DateTime.UtcNow),
            cancellationToken);

        // 4. All three resources (DB + File System + Outbox/Queue) commit atomically
        scope.Complete();
    }
}
```

---

### 3. Atomic Multi-File Deployment / Configuration Update with Metadata Restoration

When updating multiple files in place (such as rotating configuration bundles, applying patches, or swapping assets), a failure on file #3 shouldn't leave files #1 and #2 overwritten. `TxFileSystem` restores every overwritten file's original contents, read-only/hidden attributes, ACLs / Unix permissions, and UTC timestamps.

```csharp
using System;
using System.IO;
using System.Transactions;
using EQXMedia.TxFileSystem;

public static class ConfigBundleUpdater
{
    public static void ApplyBundle(string configDir, string stagingDir)
    {
        using var scope = new TransactionScope();
        var txFileSystem = new TxFileSystem();

        // Overwrite multiple existing files and update attributes
        txFileSystem.File.Copy(
            txFileSystem.Path.Combine(stagingDir, "appsettings.json"),
            txFileSystem.Path.Combine(configDir, "appsettings.json"),
            overwrite: true);

        txFileSystem.File.Replace(
            txFileSystem.Path.Combine(stagingDir, "routing.json"),
            txFileSystem.Path.Combine(configDir, "routing.json"),
            txFileSystem.Path.Combine(configDir, "routing.json.bak"));

        txFileSystem.File.SetAttributes(
            txFileSystem.Path.Combine(configDir, "appsettings.json"),
            FileAttributes.ReadOnly);

        // Validate the combined configuration before committing
        ValidateConfiguration(configDir); // If this throws, EVERY file, attribute, ACL/UnixFileMode,
                                          // and timestamp is restored to its exact pre-transaction state!

        scope.Complete();
    }

    private static void ValidateConfiguration(string configDir)
    {
        // Throw if validation fails to trigger full rollback
    }
}
```

---

### 4. Transactional `FileStream` Operations

`TxFileStream` also participates in the ambient `TransactionScope`. Writes made through `txFileSystem.FileStream.New(...)` or `Create(...)` are automatically reverted on rollback, even if the stream was flushed and closed before the exception occurred.

```csharp
using System;
using System.IO;
using System.Text;
using System.Transactions;
using EQXMedia.TxFileSystem;

var logFile = "/var/app/audit.log";

using (var scope = new TransactionScope())
{
    var txFileSystem = new TxFileSystem();

    using (var stream = txFileSystem.FileStream.New(logFile, FileMode.OpenOrCreate, FileAccess.ReadWrite))
    {
        var payload = Encoding.UTF8.GetBytes("Audit entry\n");
        stream.Seek(0, SeekOrigin.End);
        stream.Write(payload, 0, payload.Length);
        stream.Flush();
    }

    // If an exception occurs here (even after the stream is closed),
    // audit.log is restored to its exact original contents and metadata.
    scope.Complete();
}
```

---

### 5. Dependency Injection & In-Memory Unit Testing (`MockFileSystem`)

Because `TxFileSystem` implements `IFileSystem` and wraps any `IFileSystem`, you can inject a factory in ASP.NET Core / Generic Host and unit test both commit and rollback behavior completely in memory using `System.IO.Abstractions.TestingHelpers.MockFileSystem`.

#### Registering in DI

```csharp
// Register the underlying IFileSystem once
services.AddSingleton<IFileSystem, FileSystem>();

// Inject a factory so each TransactionScope gets a fresh TxFileSystem enlisted in Transaction.Current
services.AddSingleton<Func<IFileSystem>>(sp =>
    () => new TxFileSystem(sp.GetRequiredService<IFileSystem>()));
```

#### Unit Testing Commit & Rollback Without Touching Disk

```csharp
using System;
using System.IO.Abstractions.TestingHelpers;
using System.Transactions;
using EQXMedia.TxFileSystem;
using Xunit;

public sealed class DocumentServiceTests
{
    [Fact]
    public void SaveDocument_WhenDownstreamFails_RollsBackFileChangesInMemory()
    {
        // Arrange
        var mockFs = new MockFileSystem();
        mockFs.Directory.CreateDirectory("/docs");
        mockFs.File.WriteAllText("/docs/contract.txt", "v1");

        // Act
        Assert.Throws<InvalidOperationException>(() =>
        {
            using var scope = new TransactionScope();
            var txFs = new TxFileSystem(mockFs);

            txFs.File.WriteAllText("/docs/contract.txt", "v2");
            txFs.File.WriteAllText("/docs/appendix.txt", "new appendix");

            throw new InvalidOperationException("Simulated database failure");
        });

        // Assert: original file restored, newly created file removed
        Assert.Equal("v1", mockFs.File.ReadAllText("/docs/contract.txt"));
        Assert.False(mockFs.File.Exists("/docs/appendix.txt"));
    }
}
```

---

## Supported Operations

| Component | Transactional (Journalized & Rolled Back) | Pass-Through / Info |
| --- | --- | --- |
| **`TxFile`** | `Create`, `CreateText`, `Copy`, `Delete`, `Move`, `Replace`, `WriteAllText` / `Async`, `WriteAllLines` / `Async`, `WriteAllBytes` / `Async`, `AppendAllText` / `Async`, `AppendAllLines` / `Async`, `AppendAllBytes` / `Async`, `AppendText`, `Open`, `OpenWrite`, `SetAttributes`, `SetCreationTime` / `Utc`, `SetLastAccessTime` / `Utc`, `SetLastWriteTime` / `Utc`, `SetAccessControl` (Windows), `Encrypt` / `Decrypt` (Windows), `SetUnixFileMode` (Linux/macOS `.NET 7.0+`), `CreateSymbolicLink` (`.NET 6.0+`), `CreateHardLink` (`.NET 11.0+`) | `Exists`, `ReadAll*`, `ReadLines*`, `OpenRead`, `OpenText`, `GetAttributes`, `Get*Time*`, `GetAccessControl`, `GetUnixFileMode`, `ResolveLinkTarget` |
| **`TxDirectory`** | `CreateDirectory`, `CreateTempSubdirectory` (`.NET 7.0+`), `Delete` (recursive & non-recursive), `Move`, `SetCurrentDirectory`, `SetCreationTime` / `Utc`, `SetLastAccessTime` / `Utc`, `SetLastWriteTime` / `Utc`, `SetAccessControl` (Windows), `CreateSymbolicLink` (`.NET 6.0+`) | `Exists`, `GetFiles`, `GetDirectories`, `GetFileSystemEntries`, `Enumerate*`, `GetCurrentDirectory`, `GetDirectoryRoot`, `GetLogicalDrives`, `GetParent`, `Get*Time*`, `GetAccessControl`, `ResolveLinkTarget` |
| **`TxFileStream`** | `Create` / `New` (path and `SafeFileHandle` overloads) | `Wrap` |
| **Other `IFileSystem` Members** | None | `TxPath`, `TxFileInfo`, `TxDirectoryInfo`, `TxDriveInfo`, `TxFileSystemWatcher`, `TxFileVersionInfo`, `RandomAccess` |

---

## Important Usage Guidelines

- **Instantiate `TxFileSystem` inside the `TransactionScope`**: Journaling is activated when `TxFileSystem` detects an ambient `Transaction.Current` during construction. Creating `TxFileSystem` *before* opening a `TransactionScope` will not enlist operations in that scope.
- **Always use `TransactionScopeAsyncFlowOption.Enabled` with `async`/`await`**: Without it, `Transaction.Current` does not flow across `await` continuations in .NET.
- **Perform all file mutations through the `TxFileSystem` instance**: Operations executed directly on the underlying `IFileSystem` (or `System.IO.File`) bypass the transactional journal.
- **Call `scope.Complete()` last**: Only complete the `TransactionScope` after all file, database, and messaging operations succeed; any unhandled exception or early return triggers automatic rollback and backup cleanup.

---

## Supported Target Frameworks

* .NET Standard 2.0 (`netstandard2.0`)
* .NET Standard 2.1 (`netstandard2.1`)
* .NET Framework 4.6.1 (`net461`)
* .NET 5.0 (`net5.0`)
* .NET 8.0 (`net8.0`)
* .NET 9.0 (`net9.0`)
* .NET 10.0 (`net10.0`)
* .NET 11.0 (`net11.0`)

---

## Testing & Code Coverage

Unit tests in `TxFileSystem.Tests` follow the [Microsoft .NET Unit Testing Best Practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices) using **xUnit**, **Moq**, and **System.IO.Abstractions.TestingHelpers**:

- All tests for a production class are grouped into a single `[ClassTested]Tests` class (e.g., `TxFileTests`, `CreateOperationTests`, `TxJournalTests`) mirroring `src/TxFileSystem/` under `tests/TxFileSystem.Tests/`.
- Platform-specific tests use `[WindowsOnlyFact]` (Windows ACLs, EFS, Win32 handles) and `[LinuxOnlyFact]` (`UnixFileMode`), and GitHub Actions validates the suite on both `windows-latest` and `ubuntu-latest` across `.NET 8.0` through `.NET 11.0` on every pull request and push.
- The test suite enforces **>80% line coverage** (currently **>92%**) on both overall code and new code.

Run tests with code coverage locally:

```powershell
dotnet test tests\TxFileSystem.Tests\TxFileSystem.Tests.csproj -f net11.0 --collect:"XPlat Code Coverage"
```

---

## Documentation & Links

- **Project Website**: [https://txfilesystem.io/](https://txfilesystem.io/)
- **API Documentation**: [https://txfilesystem.io/docs/](https://txfilesystem.io/docs/)
- **NuGet Package**: [https://www.nuget.org/packages/EQXMedia.TxFileSystem/](https://www.nuget.org/packages/EQXMedia.TxFileSystem/)
- **Changelog**: [CHANGELOG.md](https://github.com/eqxmedia/EQXMedia.TxFileSystem/blob/main/CHANGELOG.md)
- **License**: [MIT License](https://github.com/eqxmedia/EQXMedia.TxFileSystem/blob/main/LICENSE)

### About the Project

Designed and maintained by [Jarno Kamminga](https://www.linkedin.com/in/jarnokamminga/) for [EQX Media B.V.](https://www.eqxmedia.com) as an open-source .NET library.
