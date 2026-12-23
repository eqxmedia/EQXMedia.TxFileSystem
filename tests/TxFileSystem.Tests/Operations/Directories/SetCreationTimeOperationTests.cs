using System;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Reflection;
using System.Transactions;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Directories
{
    public sealed class SetCreationTimeOperationTests
    {
        [Fact]
        public void SetCreationTimeOperation_CreationTimeChanged()
        {
            #region CodeExample_Directory_SetCreationTime_Changed

            var dirName = "/tmp/dirtochangecreationtimeof";

            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory(dirName);

            var originalCreationTime = txFileSystem.Directory.GetCreationTime(dirName);
            var modifiedCreationTime = originalCreationTime.AddDays(-7);

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.SetCreationTime(dirName, modifiedCreationTime);

                transactionScope.Complete();

                Assert.Equal(modifiedCreationTime, txFileSystem.Directory.GetCreationTime(dirName));
            }

            #endregion
        }

        [Fact]
        public void SetCreationTimeOperation_ExceptionThrown_CreationTimeUnchanged()
        {
            #region CodeExample_Directory_SetCreationTime_Unchanged

            var dirName = "/tmp/dirtochangecreationtimeof";

            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory(dirName);

            var originalCreationTime = txFileSystem.Directory.GetCreationTime(dirName);
            var modifiedCreationTime = originalCreationTime.AddDays(-7);

            Assert.ThrowsAsync<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.Directory.SetCreationTime(dirName, modifiedCreationTime);

                    throw new Exception("Error occurred right after changing creation time");
                }
            });

            Assert.NotEqual(modifiedCreationTime, txFileSystem.Directory.GetCreationTime(dirName));
            Assert.Equal(originalCreationTime.Year, txFileSystem.Directory.GetCreationTime(dirName).Year);
            Assert.Equal(originalCreationTime.Month, txFileSystem.Directory.GetCreationTime(dirName).Month);
            Assert.Equal(originalCreationTime.Day, txFileSystem.Directory.GetCreationTime(dirName).Day);
            Assert.Equal(originalCreationTime.Hour, txFileSystem.Directory.GetCreationTime(dirName).Hour);
            Assert.Equal(originalCreationTime.Minute, txFileSystem.Directory.GetCreationTime(dirName).Minute);
            Assert.Equal(originalCreationTime.Second, txFileSystem.Directory.GetCreationTime(dirName).Second);

            #endregion
        }

        [Fact, FsFact]
        public void SetCreationTimeOperation_AsUtc_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var dirName = "/tmp/dirtochangecreationtimeof";
            var dateTime = DateTime.UtcNow;

            fileSystemMock.Setup(f => f.Directory.SetCreationTimeUtc(It.Is<string>((s) => s == dirName),
                It.Is<DateTime>((d) => d == dateTime)));

            var txFileSystem = new TxFileSystem(fileSystemMock.Object);
            txFileSystem.Directory.SetCreationTimeUtc(dirName, dateTime);

            fileSystemMock.Verify(f => f.Directory.SetCreationTimeUtc(It.Is<string>((s) => s == dirName),
                It.Is<DateTime>((d) => d == dateTime)), Times.Once);
        }

        [Fact]
        public void SetCreationTimeOperation_AsUtc_PreservesExactUtcTimestamp()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            mockFileSystem.Directory.CreateDirectory("/tmp/dir");
            var originalUtc = new DateTime(2020, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            mockFileSystem.Directory.SetCreationTimeUtc("/tmp/dir", originalUtc);
            var targetUtc = new DateTime(2025, 6, 15, 8, 30, 0, DateTimeKind.Utc);

            // Act
            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.SetCreationTimeUtc("/tmp/dir", targetUtc);
                Assert.Equal(targetUtc, txFileSystem.Directory.GetCreationTimeUtc("/tmp/dir"));
                transactionScope.Complete();
            }

            // Assert
            Assert.Equal(targetUtc, mockFileSystem.Directory.GetCreationTimeUtc("/tmp/dir"));
        }
    }
}
