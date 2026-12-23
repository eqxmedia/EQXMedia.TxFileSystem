#if NET11_0_OR_GREATER
using System;
using System.IO.Abstractions;
using System.Transactions;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class CreateHardLinkOperationTests
    {
        [Fact]
        public void CreateHardLinkOperation_TransactionCompleted_CreatesHardLink()
        {
            var fileSystemMock = new Mock<IFileSystem>();
            var linkInfoMock = new Mock<IFileSystemInfo>();
            var linkPath = "/tmp/hardlink.txt";
            var targetPath = "/tmp/target.txt";

            fileSystemMock.Setup(f => f.File.CreateHardLink(linkPath, targetPath))
                .Returns(linkInfoMock.Object);

            IFileSystemInfo result;
            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(fileSystemMock.Object);
                result = txFileSystem.File.CreateHardLink(linkPath, targetPath);
                transactionScope.Complete();
            }

            Assert.Same(linkInfoMock.Object, result);
            fileSystemMock.Verify(f => f.File.CreateHardLink(linkPath, targetPath), Times.Once);
            fileSystemMock.Verify(f => f.File.Delete(linkPath), Times.Never);
        }

        [Fact]
        public void CreateHardLinkOperation_ExceptionThrown_DeletesCreatedHardLink()
        {
            var fileSystemMock = new Mock<IFileSystem>();
            var linkInfoMock = new Mock<IFileSystemInfo>();
            var linkPath = "/tmp/hardlink.txt";
            var targetPath = "/tmp/target.txt";
            var linkExists = false;

            fileSystemMock.Setup(f => f.File.CreateHardLink(linkPath, targetPath))
                .Callback(() => linkExists = true)
                .Returns(linkInfoMock.Object);
            fileSystemMock.Setup(f => f.File.Exists(linkPath))
                .Returns(() => linkExists);
            fileSystemMock.Setup(f => f.File.Delete(linkPath))
                .Callback(() => linkExists = false);

            TxFileSystem txFileSystem = null;
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(fileSystemMock.Object);
                    txFileSystem.File.CreateHardLink(linkPath, targetPath);
                    throw new InvalidOperationException("Simulated failure");
                }
            }));

            Assert.True(txFileSystem.Journal.IsRolledBack);
            Assert.False(linkExists);
            fileSystemMock.Verify(f => f.File.Delete(linkPath), Times.Once);
        }
    }
}
#endif
