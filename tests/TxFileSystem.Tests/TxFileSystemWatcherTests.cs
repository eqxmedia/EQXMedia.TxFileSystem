using System;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Reflection;
using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests
{
    public sealed class TxFileSystemWatcherTests
    {
        [Fact]
        public void TxFileSystemWatcher_FileSystem_SameFileSystemReturned()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);

            Assert.Equal(mockFileSystem, txFileSystem.FileSystemWatcher.TxFileSystem.FileSystem);
        }

        [Fact, FsFact]
        public void TxFileSystemWatcher_CreateNew_ReturnsFileSystemWatcher()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var mockFileSystemWatcherFactory = new Mock<IFileSystemWatcherFactory>();
            fileSystemMock.SetupGet(f => f.FileSystemWatcher)
                .Returns(mockFileSystemWatcherFactory.Object);
            var mockFileSystemWatcher = new Mock<IFileSystemWatcher>();
            mockFileSystemWatcherFactory.Setup(f => f.New())
                .Returns(mockFileSystemWatcher.Object);
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var fileSystemWatcherReturned = txFileSystem.FileSystemWatcher.New();

            mockFileSystemWatcherFactory.Verify(f => f.New(), Times.Once);

            Assert.IsAssignableFrom<IFileSystemWatcher>(fileSystemWatcherReturned);
            Assert.Equal(mockFileSystemWatcher.Object, fileSystemWatcherReturned);
        }

        [Fact, FsFact]
        public void TxFileSystemWatcher_CreateNew_WithPath_ReturnsFileSystemWatcher()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var pathToWatch = "/tmp/dirtowatch";

            var mockFileSystemWatcherFactory = new Mock<IFileSystemWatcherFactory>();
            fileSystemMock.SetupGet(f => f.FileSystemWatcher)
                .Returns(mockFileSystemWatcherFactory.Object);
            var mockFileSystemWatcher = new Mock<IFileSystemWatcher>();
            mockFileSystemWatcherFactory.Setup(f => f.New(It.Is<string>((p) => p == pathToWatch)))
                .Returns(mockFileSystemWatcher.Object);
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var fileSystemWatcherReturned = txFileSystem.FileSystemWatcher.New(pathToWatch);

            mockFileSystemWatcherFactory.Verify(f => f.New(It.Is<string>((p) => p == pathToWatch)),
                Times.Once);

            Assert.IsAssignableFrom<IFileSystemWatcher>(fileSystemWatcherReturned);
            Assert.Equal(mockFileSystemWatcher.Object, fileSystemWatcherReturned);
        }

        [Fact, FsFact]
        public void TxFileSystemWatcher_CreateNew_WithPathAndFilter_ReturnsFileSystemWatcher()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var pathToWatch = "/tmp/dirtowatch";
            var watchFilter = "*.out";

            var mockFileSystemWatcherFactory = new Mock<IFileSystemWatcherFactory>();
            fileSystemMock.SetupGet(f => f.FileSystemWatcher)
                .Returns(mockFileSystemWatcherFactory.Object);
            var mockFileSystemWatcher = new Mock<IFileSystemWatcher>();
            mockFileSystemWatcherFactory.Setup(f => f.New(It.Is<string>((p) => p == pathToWatch),
                It.Is<string>((p) => p == watchFilter)))
                .Returns(mockFileSystemWatcher.Object);
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var fileSystemWatcherReturned = txFileSystem.FileSystemWatcher.New(pathToWatch, watchFilter);

            mockFileSystemWatcherFactory.Verify(f => f.New(It.Is<string>((p) => p == pathToWatch),
                It.Is<string>((p) => p == watchFilter)), Times.Once);

            Assert.IsAssignableFrom<IFileSystemWatcher>(fileSystemWatcherReturned);
            Assert.Equal(mockFileSystemWatcher.Object, fileSystemWatcherReturned);
        }
    }
}
