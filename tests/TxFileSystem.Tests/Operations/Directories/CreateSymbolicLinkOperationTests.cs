#if NET6_0_OR_GREATER
using System;
using System.IO.Abstractions;
using System.Transactions;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Directories
{
    public sealed class CreateSymbolicLinkOperationTests
    {
        [Fact]
        public void CreateSymbolicLink_Committed_DelegatesToUnderlyingDirectory()
        {
            // Arrange
            const string linkPath = "/tmp/dir-link";
            const string targetPath = "/tmp/target-dir";
            var linkInfoMock = new Mock<IFileSystemInfo>();
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory.CreateSymbolicLink(linkPath, targetPath))
                .Returns(linkInfoMock.Object);

            // Act
            IFileSystemInfo result;
            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(fileSystemMock.Object);
                result = txFileSystem.Directory.CreateSymbolicLink(linkPath, targetPath);
                transactionScope.Complete();
            }

            // Assert
            Assert.Same(linkInfoMock.Object, result);
            fileSystemMock.Verify(fs => fs.Directory.CreateSymbolicLink(linkPath, targetPath), Times.Once);
            fileSystemMock.Verify(fs => fs.Directory.Delete(linkPath), Times.Never);
        }

        [Fact]
        public void CreateSymbolicLink_ExceptionThrown_RollbackDeletesCreatedLink()
        {
            // Arrange
            const string linkPath = "/tmp/dir-link";
            const string targetPath = "/tmp/target-dir";
            var linkInfoMock = new Mock<IFileSystemInfo>();
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory.CreateSymbolicLink(linkPath, targetPath))
                .Returns(linkInfoMock.Object);
            fileSystemMock.Setup(fs => fs.Directory.Exists(linkPath)).Returns(true);

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(fileSystemMock.Object);
                    txFileSystem.Directory.CreateSymbolicLink(linkPath, targetPath);
                    throw new InvalidOperationException("Trigger rollback");
                }
            }));

            // Assert
            fileSystemMock.Verify(fs => fs.Directory.Delete(linkPath), Times.Once);
        }
    }
}
#endif
