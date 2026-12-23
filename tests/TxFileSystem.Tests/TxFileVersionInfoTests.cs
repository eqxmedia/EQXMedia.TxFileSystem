#if ABSTRACTIONS_23
using System.IO.Abstractions;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests
{
    public sealed class TxFileVersionInfoTests
    {
        [Fact]
        public void GetVersionInfo_ValidFileName_DelegatesToUnderlyingFileSystem()
        {
            // Arrange
            const string fileName = "/tmp/app.dll";
            var versionInfoMock = new Mock<IFileVersionInfo>();
            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.FileVersionInfo.GetVersionInfo(fileName))
                .Returns(versionInfoMock.Object);
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            // Act
            var result = txFileSystem.FileVersionInfo.GetVersionInfo(fileName);

            // Assert
            Assert.Same(versionInfoMock.Object, result);
            Assert.Same(txFileSystem, txFileSystem.FileVersionInfo.FileSystem);
            fileSystemMock.Verify(fs => fs.FileVersionInfo.GetVersionInfo(fileName), Times.Once);
        }
    }
}
#endif
