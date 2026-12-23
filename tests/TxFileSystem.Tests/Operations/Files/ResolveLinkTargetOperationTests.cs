#if NET6_0_OR_GREATER
using System.IO.Abstractions;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class ResolveLinkTargetOperationTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ResolveLinkTarget_ValidLink_DelegatesToUnderlyingFile(bool returnFinalTarget)
        {
            // Arrange
            const string linkPath = "/tmp/file-link";
            var targetInfoMock = new Mock<IFileSystemInfo>();
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File.ResolveLinkTarget(linkPath, returnFinalTarget))
                .Returns(targetInfoMock.Object);
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            // Act
            var result = txFileSystem.File.ResolveLinkTarget(linkPath, returnFinalTarget);

            // Assert
            Assert.Same(targetInfoMock.Object, result);
            fileSystemMock.Verify(fs => fs.File.ResolveLinkTarget(linkPath, returnFinalTarget), Times.Once);
        }
    }
}
#endif
