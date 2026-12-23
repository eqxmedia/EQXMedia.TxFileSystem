using System;
using System.IO;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Reflection;
using System.Text;
using System.Transactions;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using global::EQXMedia.TxFileSystem.Tests.Operations.FileStreams.Utils;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.FileStreams
{
    public sealed class CreateFromPathOperationTests
    {
        [Fact]
        public void CreateFromPathOperation_Open_ContentsChanged()
        {
            var fileSystem = new FileSystem();
            var txFileSystem = new TxFileSystem(fileSystem);

            string fileName = UnitTestUtils.GetTempFileName(txFileSystem);

            var streamWriter = txFileSystem.File.CreateText(fileName);
            streamWriter.Write("Original contents" + Environment.NewLine);
            streamWriter.Flush();
            streamWriter.Close();

            Stream fileStream = null;

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(fileSystem);
                fileStream = txFileSystem.FileStream.Create(fileName, FileMode.Open);
                var data = Encoding.Default.GetBytes("Written" + Environment.NewLine);
                fileStream.Seek(fileStream.Length, SeekOrigin.Begin);
                fileStream.SetLength(fileStream.Length + data.Length);
                fileStream.Write(data, 0, data.Length);
                fileStream.Flush();

                transactionScope.Complete();
            }

            fileStream.Close();

            Assert.Equal("Original contents" + Environment.NewLine
                + "Written" + Environment.NewLine, txFileSystem.File.ReadAllText(fileName));

            txFileSystem.File.Delete(fileName);
        }

        [Fact]
        public void CreateFromPathHandleOperation_Open_ExceptionThrown_ContentsUnchanged()
        {
            var fileSystem = new FileSystem();
            var txFileSystem = new TxFileSystem(fileSystem);

            string fileName = UnitTestUtils.GetTempFileName(txFileSystem);

            var streamWriter = txFileSystem.File.CreateText(fileName);
            streamWriter.Write("Original contents" + Environment.NewLine);
            streamWriter.Flush();
            streamWriter.Close();

            Stream fileStream = null;
            var data = Encoding.Default.GetBytes("Written" + Environment.NewLine);

            Assert.ThrowsAny<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(fileSystem);
                    fileStream = txFileSystem.FileStream.Create(fileName, FileMode.Open);
                    fileStream.Seek(fileStream.Length, SeekOrigin.Begin);
                    fileStream.SetLength(fileStream.Length + data.Length);
                    fileStream.Write(data, 0, data.Length);
                    fileStream.Flush();

                    throw new Exception("Error occurred right after writing to stream");
                }
            });

            fileStream.Close();

            Assert.Equal("Original contents" + Environment.NewLine, txFileSystem.File.ReadAllText(fileName));

            txFileSystem.File.Delete(fileName);
        }

        [Fact, FsFact]
        public void CreateFromPathOperation_FileModeAndFileAccess_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var fileName = UnitTestUtils.GetTempFileName(txFileSystem);
            var fileMode = FileMode.OpenOrCreate;
            var fileAccess = FileAccess.ReadWrite;

            var fileStreamMock = new Mock<FileStream>(MockBehavior.Loose, fileName, fileMode, fileAccess);
            var wrappedStream = new Mock<FileSystemStream>(fileStreamMock.Object, fileName, false).Object;

            fileSystemMock.Setup(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess)))
                .Returns(wrappedStream);

            var fileStreamReturned = txFileSystem.FileStream.New(fileName, fileMode, fileAccess);

            fileSystemMock.Verify(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess)), Times.Once);

            Assert.Equal(wrappedStream, fileStreamReturned);
        }

        [Fact, FsFact]
        public void CreateFromPathOperation_FileModeAndFileAccessAndFileShare_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var fileName = UnitTestUtils.GetTempFileName(txFileSystem);
            var fileMode = FileMode.OpenOrCreate;
            var fileAccess = FileAccess.ReadWrite;
            var fileShare = FileShare.Read;

            var fileStreamMock = new Mock<FileStream>(MockBehavior.Loose, fileName, fileMode, fileAccess, fileShare);
            var wrappedStream = new Mock<FileSystemStream>(fileStreamMock.Object, fileName, false).Object;

            fileSystemMock.Setup(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess),
                It.Is<FileShare>((s) => s == fileShare)))
                .Returns(wrappedStream);

            var fileStreamReturned = txFileSystem.FileStream.New(fileName, fileMode, fileAccess, fileShare);

            fileSystemMock.Verify(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess),
                It.Is<FileShare>((s) => s == fileShare)), Times.Once);

            Assert.Equal(wrappedStream, fileStreamReturned);
        }

        [Fact, FsFact]
        public void CreateFromPathOperation_FileModeAndFileAccessAndFileShareAndBufferSize_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var fileName = UnitTestUtils.GetTempFileName(txFileSystem);
            var fileMode = FileMode.OpenOrCreate;
            var fileAccess = FileAccess.ReadWrite;
            var fileShare = FileShare.Read;
            var bufferSize = 512;

            var fileStreamMock = new Mock<FileStream>(MockBehavior.Loose, fileName, fileMode, fileAccess, fileShare,
                bufferSize);
            var wrappedStream = new Mock<FileSystemStream>(fileStreamMock.Object, fileName, false).Object;

            fileSystemMock.Setup(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess),
                It.Is<FileShare>((s) => s == fileShare), It.Is<int>((s) => s == bufferSize)))
                .Returns(wrappedStream);

            var fileStreamReturned = txFileSystem.FileStream.New(fileName, fileMode, fileAccess,
                fileShare, bufferSize);

            fileSystemMock.Verify(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess),
                It.Is<FileShare>((s) => s == fileShare), It.Is<int>((s) => s == bufferSize)), Times.Once);

            Assert.Equal(wrappedStream, fileStreamReturned);
        }

        [Fact, FsFact]
        public void CreateFromPathOperation_FileModeAndFileAccessAndFileShareAndBufferSizeAndUseAsync_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var fileName = UnitTestUtils.GetTempFileName(txFileSystem);
            var fileMode = FileMode.OpenOrCreate;
            var fileAccess = FileAccess.ReadWrite;
            var fileShare = FileShare.Read;
            var useAsync = false;
            var bufferSize = 512;

            var fileStreamMock = new Mock<FileStream>(MockBehavior.Loose, fileName, fileMode, fileAccess, fileShare,
                bufferSize, useAsync);
            var wrappedStream = new Mock<FileSystemStream>(fileStreamMock.Object, fileName, false).Object;

            fileSystemMock.Setup(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess),
                It.Is<FileShare>((s) => s == fileShare), It.Is<int>((s) => s == bufferSize),
                It.Is<bool>((a) => a == useAsync)))
                .Returns(wrappedStream);

            var fileStreamReturned = txFileSystem.FileStream.New(fileName, fileMode, fileAccess,
                fileShare, bufferSize, useAsync);

            fileSystemMock.Verify(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess),
                It.Is<FileShare>((s) => s == fileShare), It.Is<int>((s) => s == bufferSize),
                It.Is<bool>((a) => a == useAsync)), Times.Once);

            Assert.Equal(wrappedStream, fileStreamReturned);
        }

        [Fact, FsFact]
        public void CreateFromPathOperation_FileModeAndFileAccessAndFileShareAndBufferSizeAndFileOptions_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var fileName = UnitTestUtils.GetTempFileName(txFileSystem);
            var fileMode = FileMode.OpenOrCreate;
            var fileAccess = FileAccess.ReadWrite;
            var fileShare = FileShare.Read;
            var bufferSize = 512;
            var fileOptions = FileOptions.SequentialScan;

            var fileStreamMock = new Mock<FileStream>(MockBehavior.Loose, fileName, fileMode, fileAccess, fileShare,
                bufferSize, fileOptions);
            var wrappedStream = new Mock<FileSystemStream>(fileStreamMock.Object, fileName, false).Object;

            fileSystemMock.Setup(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess),
                It.Is<FileShare>((s) => s == fileShare), It.Is<int>((s) => s == bufferSize),
                It.Is<FileOptions>((o) => o == fileOptions)))
                .Returns(wrappedStream);

            var fileStreamReturned = txFileSystem.FileStream.New(fileName, fileMode, fileAccess,
                fileShare, bufferSize, fileOptions);

            fileSystemMock.Verify(fs => fs.FileStream.New(It.Is<string>((f) => f == fileName),
                It.Is<FileMode>((m) => m == fileMode), It.Is<FileAccess>((a) => a == fileAccess),
                It.Is<FileShare>((s) => s == fileShare), It.Is<int>((s) => s == bufferSize),
                It.Is<FileOptions>((o) => o == fileOptions)), Times.Once);

            Assert.Equal(wrappedStream, fileStreamReturned);
        }

        [Fact]
        public void CreateFromPathOperation_CreateOverwritingExistingFile_DisposedBeforeRollback_RestoresOriginalContents()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText("/tmp/stream.txt", "original stream content");

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    using (var stream = txFileSystem.FileStream.New("/tmp/stream.txt", FileMode.Create, FileAccess.Write))
                    {
                        var bytes = Encoding.UTF8.GetBytes("truncated and overwritten");
                        stream.Write(bytes, 0, bytes.Length);
                    }

                    throw new InvalidOperationException("Trigger rollback");
                }
            }));

            // Assert
            Assert.Equal("original stream content", mockFileSystem.File.ReadAllText("/tmp/stream.txt"));
            Assert.Single(mockFileSystem.Directory.GetFiles("/tmp"));
        }

        [Fact]
        public void CreateFromPathOperation_NewFile_RollbackDeletesOrphanedFile()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            mockFileSystem.Directory.CreateDirectory("/tmp");

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    using (var stream = txFileSystem.FileStream.New("/tmp/newstream.txt", FileMode.Create, FileAccess.Write))
                    {
                        var bytes = Encoding.UTF8.GetBytes("new content");
                        stream.Write(bytes, 0, bytes.Length);
                    }

                    throw new InvalidOperationException("Trigger rollback");
                }
            }));

            // Assert
            Assert.False(mockFileSystem.File.Exists("/tmp/newstream.txt"));
            Assert.Empty(mockFileSystem.Directory.GetFiles("/tmp"));
        }
    }
}
