#if NET7_0_OR_GREATER
using System;
using System.IO.Abstractions.TestingHelpers;
using System.Transactions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Directories
{
    public sealed class CreateTempSubdirectoryOperationTests
    {
        [Fact]
        public void CreateTempSubdirectory_Committed_KeepsCreatedDirectory()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            string createdPath;

            // Act
            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(mockFileSystem);
                var directoryInfo = txFileSystem.Directory.CreateTempSubdirectory("txtest_");
                createdPath = directoryInfo.FullName;
                transactionScope.Complete();
            }

            // Assert
            Assert.True(mockFileSystem.Directory.Exists(createdPath));
        }

        [Fact]
        public void CreateTempSubdirectory_ExceptionThrown_RollbackDeletesCreatedDirectory()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            string createdPath = null;

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    var directoryInfo = txFileSystem.Directory.CreateTempSubdirectory("txtest_");
                    createdPath = directoryInfo.FullName;
                    throw new InvalidOperationException("Trigger rollback");
                }
            }));

            // Assert
            Assert.NotNull(createdPath);
            Assert.False(mockFileSystem.Directory.Exists(createdPath));
        }
    }
}
#endif
