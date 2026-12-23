using System;
using System.IO;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Text;
using System.Transactions;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class CreateOperationTests
    {
        [Fact]
        public void CreateOperation_FileExists()
        {
            var fileName = "/var/log/logtocreate.log";

            var mockFileSystem = new MockFileSystem();
            TxFileSystem txFileSystem = null;

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.CreateDirectory("/var/log");
                txFileSystem.File.Create(fileName);

                transactionScope.Complete();
            }

            Assert.True(txFileSystem.File.Exists(fileName));
        }

        [Fact]
        public void CreateOperation_ExceptionThrown_FileDoesntExists()
        {
            var fileName = "/var/log/logtocreate.log";

            var mockFileSystem = new MockFileSystem();
            TxFileSystem txFileSystem = null;

            Assert.ThrowsAsync<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.Directory.CreateDirectory("/var/log");
                    txFileSystem.File.Create(fileName).Dispose();

                    throw new Exception("Error occured right after creating the file");
                }
            });

            Assert.False(txFileSystem.File.Exists(fileName));
        }

        [Fact]
        public void CreateOperation_ReturnsStream()
        {
            var fileName = "/var/log/logtocreate.log";

            var mockFileSystem = new MockFileSystem();

            Stream createdStream = null;

            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.CreateDirectory("/var/log");
                createdStream = txFileSystem.File.Create(fileName);

                transactionScope.Complete();
            }

            Assert.IsAssignableFrom<Stream>(createdStream);
        }

        [Fact]
        public void CreateOperation_Calls_CreateWithBufferSize_CalledOnce_ReturnsStream()
        {
            var fileName = "/var/log/logtocreate.log";
            var byteSize = 4096;
            var mockFileSystem = new MockFileSystem();
            mockFileSystem.Directory.CreateDirectory("/var/log");
            var streamMock = mockFileSystem.File.Create(fileName);

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File.Create(It.Is<string>((f) => f == fileName),
                It.Is<int>(i => i == byteSize)))
                .Returns(streamMock);

            var txFileSystem = new TxFileSystem(fileSystemMock.Object);
            var streamReturned = txFileSystem.File.Create(fileName, byteSize);

            fileSystemMock.Verify(fs => fs.File.Create(It.Is<string>((f) => f == fileName),
                It.Is<int>(i => i == byteSize)), Times.Once);

            Assert.IsAssignableFrom<Stream>(streamReturned);
            Assert.Equal(streamMock, streamReturned);
        }

        [Fact]
        public void CreateOperation_Calls_CreateWithBufferSizeAndFileOptions_CalledOnce()
        {
            var fileName = "/var/log/logtocreate.log";
            var byteSize = 4096;
            var fileOptions = FileOptions.DeleteOnClose;

            var fileSystemMock = new Mock<IFileSystem>();
            fileSystemMock.Setup(fs => fs.File.Create(It.Is<string>((f => f == fileName)), It.Is<int>(i => i == byteSize),
                It.Is<FileOptions>(o => o == fileOptions)));

            var txFileSystem = new TxFileSystem(fileSystemMock.Object);
            txFileSystem.File.Create(fileName, byteSize, fileOptions);

            fileSystemMock.Verify(fs => fs.File.Create(It.Is<string>((f => f == fileName)), It.Is<int>(i => i == byteSize),
                It.Is<FileOptions>(o => o == fileOptions)), Times.Once);
        }

        [Fact]
        public void CreateOperation_OverwritingExistingFile_RollbackRestoresOriginalContents()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText("/tmp/existing.txt", "original content");

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    using (var stream = txFileSystem.File.Create("/tmp/existing.txt"))
                    {
                        var bytes = Encoding.UTF8.GetBytes("overwritten");
                        stream.Write(bytes, 0, bytes.Length);
                    }

                    throw new InvalidOperationException("Trigger rollback");
                }
            }));

            // Assert
            Assert.True(mockFileSystem.File.Exists("/tmp/existing.txt"));
            Assert.Equal("original content", mockFileSystem.File.ReadAllText("/tmp/existing.txt"));
            Assert.Single(mockFileSystem.Directory.GetFiles("/tmp"));
        }
    }
}
