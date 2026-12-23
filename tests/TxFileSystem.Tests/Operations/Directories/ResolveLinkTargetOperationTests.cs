#if NET6_0_OR_GREATER
using System.IO.Abstractions;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Directories
{
    public sealed class ResolveLinkTargetOperationTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ResolveLinkTarget_ValidLink_DelegatesToUnderlyingDirectory(bool returnFinalTarget)
        {
            // Arrange
            const string linkPath = "/tmp/dir-link";
            var targetInfoMock = new Mock<IFileSystemInfo>();
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.Directory.ResolveLinkTarget(linkPath, returnFinalTarget))
                .Returns(targetInfoMock.Object);
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            // Act
            var result = txFileSystem.Directory.ResolveLinkTarget(linkPath, returnFinalTarget);

            // Assert
            Assert.Same(targetInfoMock.Object, result);
            fileSystemMock.Verify(fs => fs.Directory.ResolveLinkTarget(linkPath, returnFinalTarget), Times.Once);
        }
    }
}
#endif
