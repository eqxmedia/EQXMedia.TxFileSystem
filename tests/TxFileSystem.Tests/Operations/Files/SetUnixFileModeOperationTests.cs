#if NET7_0_OR_GREATER
using System;
using System.IO;
using System.IO.Abstractions.TestingHelpers;
using System.Runtime.Versioning;
using System.Transactions;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    [UnsupportedOSPlatform("windows")]
    public sealed class SetUnixFileModeOperationTests
    {
        [LinuxOnlyFact]
        public void SetUnixFileModeOperation_TransactionCompleted_UnixFileModeChanged()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var filePath = "/tmp/unix-mode-commit.txt";
            var originalMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            var modifiedMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(filePath, "content");
            mockFileSystem.File.SetUnixFileMode(filePath, originalMode);

            // Act
            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.File.SetUnixFileMode(filePath, modifiedMode);

                transactionScope.Complete();
            }

            // Assert
            Assert.Equal(modifiedMode, mockFileSystem.File.GetUnixFileMode(filePath));
        }

        [LinuxOnlyFact]
        public void SetUnixFileModeOperation_ExceptionThrown_UnixFileModeRestored()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var filePath = "/tmp/unix-mode-rollback.txt";
            var originalMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            var modifiedMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(filePath, "content");
            mockFileSystem.File.SetUnixFileMode(filePath, originalMode);

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.SetUnixFileMode(filePath, modifiedMode);

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.Equal(originalMode, mockFileSystem.File.GetUnixFileMode(filePath));
        }
    }
}
#endif
