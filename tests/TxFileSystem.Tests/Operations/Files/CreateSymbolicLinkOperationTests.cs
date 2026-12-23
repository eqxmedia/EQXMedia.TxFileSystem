#if NET6_0_OR_GREATER
using System;
using System.IO.Abstractions;
using System.Transactions;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class CreateSymbolicLinkOperationTests
    {
        [Fact]
        public void CreateSymbolicLink_Committed_DelegatesToUnderlyingFile()
        {
            // Arrange
            const string linkPath = "/tmp/file-link";
            const string targetPath = "/tmp/target.txt";
            var linkInfoMock = new Mock<IFileSystemInfo>();
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File.CreateSymbolicLink(linkPath, targetPath))
                .Returns(linkInfoMock.Object);

            // Act
            IFileSystemInfo result;
            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(fileSystemMock.Object);
                result = txFileSystem.File.CreateSymbolicLink(linkPath, targetPath);
                transactionScope.Complete();
            }

            // Assert
            Assert.Same(linkInfoMock.Object, result);
            fileSystemMock.Verify(fs => fs.File.CreateSymbolicLink(linkPath, targetPath), Times.Once);
            fileSystemMock.Verify(fs => fs.File.Delete(linkPath), Times.Never);
        }

        [Fact]
        public void CreateSymbolicLink_ExceptionThrown_RollbackDeletesCreatedLink()
        {
            // Arrange
            const string linkPath = "/tmp/file-link";
            const string targetPath = "/tmp/target.txt";
            var linkInfoMock = new Mock<IFileSystemInfo>();
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File.CreateSymbolicLink(linkPath, targetPath))
                .Returns(linkInfoMock.Object);
            fileSystemMock.Setup(fs => fs.File.Exists(linkPath)).Returns(true);

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(fileSystemMock.Object);
                    txFileSystem.File.CreateSymbolicLink(linkPath, targetPath);
                    throw new InvalidOperationException("Trigger rollback");
                }
            }));

            // Assert
            fileSystemMock.Verify(fs => fs.File.Delete(linkPath), Times.Once);
        }
    }
}
#endif
