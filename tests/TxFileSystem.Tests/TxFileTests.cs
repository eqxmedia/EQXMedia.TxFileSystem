using System;
using System.IO;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.Win32.SafeHandles;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests
{
    public sealed class TxFileTests
    {
        private static readonly byte[] SampleBytes = new byte[] { 10, 20, 30 };

        [Fact]
        public void TxFile_FileSystem_SameFileSystemReturned()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);

            Assert.Equal(mockFileSystem, txFileSystem.File.TxFileSystem.FileSystem);
        }

#if NET6_0_OR_GREATER
        [Fact]
        public void TxFile_OpenWithFileStreamOptionsAndOpenHandle_DelegateToWrappedFile()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.WriteAllText("/tmp/openopt.txt", "hello");

            var options = new FileStreamOptions
            {
                Mode = FileMode.Open,
                Access = FileAccess.Read,
                Share = FileShare.Read
            };

            using (var stream = txFileSystem.File.Open("/tmp/openopt.txt", options))
            {
                Assert.NotNull(stream);
            }

            var fileSystemMock = new Mock<IFileSystem>();
            using (var expectedHandle = new SafeFileHandle(IntPtr.Zero, ownsHandle: false))
            {
                fileSystemMock.Setup(f => f.File.OpenHandle(
                    "/tmp/openopt.txt", FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.None, 0))
                    .Returns(expectedHandle);

                var mockedTx = new TxFileSystem(fileSystemMock.Object);
                var actualHandle = mockedTx.File.OpenHandle("/tmp/openopt.txt");

                Assert.Same(expectedHandle, actualHandle);
            }
        }
#endif

#if NET7_0_OR_GREATER
        [Fact]
        public async Task TxFile_ReadLinesAsyncOverloads_ReturnAllLines()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.WriteAllText("/tmp/lines.txt", "first" + Environment.NewLine + "second", Encoding.UTF8);

            var countDefault = 0;
            await foreach (var _ in txFileSystem.File.ReadLinesAsync("/tmp/lines.txt"))
            {
                countDefault++;
            }

            var countEncoded = 0;
            await foreach (var _ in txFileSystem.File.ReadLinesAsync("/tmp/lines.txt", Encoding.UTF8))
            {
                countEncoded++;
            }

            Assert.Equal(2, countDefault);
            Assert.Equal(2, countEncoded);
        }
#endif

#if NET8_0_OR_GREATER
        [Fact]
        public void TxFile_SafeFileHandleMetadataOverloads_DelegateToWrappedFile()
        {
            var fileSystemMock = new Mock<IFileSystem>();
            var expectedTime = new DateTime(2025, 1, 2, 3, 4, 5, DateTimeKind.Utc);

            using (var handle = new SafeFileHandle(IntPtr.Zero, ownsHandle: false))
            {
                fileSystemMock.Setup(f => f.File.GetAttributes(handle)).Returns(FileAttributes.ReadOnly);
                fileSystemMock.Setup(f => f.File.GetCreationTime(handle)).Returns(expectedTime);
                fileSystemMock.Setup(f => f.File.GetCreationTimeUtc(handle)).Returns(expectedTime);
                fileSystemMock.Setup(f => f.File.GetLastAccessTime(handle)).Returns(expectedTime);
                fileSystemMock.Setup(f => f.File.GetLastAccessTimeUtc(handle)).Returns(expectedTime);
                fileSystemMock.Setup(f => f.File.GetLastWriteTime(handle)).Returns(expectedTime);
                fileSystemMock.Setup(f => f.File.GetLastWriteTimeUtc(handle)).Returns(expectedTime);

                var txFileSystem = new TxFileSystem(fileSystemMock.Object);

                Assert.Equal(FileAttributes.ReadOnly, txFileSystem.File.GetAttributes(handle));
                Assert.Equal(expectedTime, txFileSystem.File.GetCreationTime(handle));
                Assert.Equal(expectedTime, txFileSystem.File.GetCreationTimeUtc(handle));
                Assert.Equal(expectedTime, txFileSystem.File.GetLastAccessTime(handle));
                Assert.Equal(expectedTime, txFileSystem.File.GetLastAccessTimeUtc(handle));
                Assert.Equal(expectedTime, txFileSystem.File.GetLastWriteTime(handle));
                Assert.Equal(expectedTime, txFileSystem.File.GetLastWriteTimeUtc(handle));

                txFileSystem.File.SetAttributes(handle, FileAttributes.Normal);
                txFileSystem.File.SetCreationTime(handle, expectedTime);
                txFileSystem.File.SetCreationTimeUtc(handle, expectedTime);
                txFileSystem.File.SetLastAccessTime(handle, expectedTime);
                txFileSystem.File.SetLastAccessTimeUtc(handle, expectedTime);
                txFileSystem.File.SetLastWriteTime(handle, expectedTime);
                txFileSystem.File.SetLastWriteTimeUtc(handle, expectedTime);

                fileSystemMock.Verify(f => f.File.SetAttributes(handle, FileAttributes.Normal), Times.Once);
                fileSystemMock.Verify(f => f.File.SetCreationTime(handle, expectedTime), Times.Once);
                fileSystemMock.Verify(f => f.File.SetCreationTimeUtc(handle, expectedTime), Times.Once);
                fileSystemMock.Verify(f => f.File.SetLastAccessTime(handle, expectedTime), Times.Once);
                fileSystemMock.Verify(f => f.File.SetLastAccessTimeUtc(handle, expectedTime), Times.Once);
                fileSystemMock.Verify(f => f.File.SetLastWriteTime(handle, expectedTime), Times.Once);
                fileSystemMock.Verify(f => f.File.SetLastWriteTimeUtc(handle, expectedTime), Times.Once);
            }
        }
#endif

#if NET9_0_OR_GREATER
        [Fact]
        public async Task TxFile_SpanAndMemoryTextAndByteOverloads_WriteAndAppendTransactionally()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");

            using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                txFileSystem = new TxFileSystem(mockFileSystem);

                txFileSystem.File.WriteAllText("/tmp/span1.txt", "hello".AsSpan());
                txFileSystem.File.AppendAllText("/tmp/span1.txt", " world".AsSpan());

                txFileSystem.File.WriteAllText("/tmp/span2.txt", "abc".AsSpan(), Encoding.UTF8);
                txFileSystem.File.AppendAllText("/tmp/span2.txt", "def".AsSpan(), Encoding.UTF8);

                await txFileSystem.File.WriteAllTextAsync("/tmp/mem1.txt", "foo".AsMemory(), CancellationToken.None);
                await txFileSystem.File.AppendAllTextAsync("/tmp/mem1.txt", "bar".AsMemory(), CancellationToken.None);

                await txFileSystem.File.WriteAllTextAsync("/tmp/mem2.txt", "123".AsMemory(), Encoding.UTF8, CancellationToken.None);
                await txFileSystem.File.AppendAllTextAsync("/tmp/mem2.txt", "456".AsMemory(), Encoding.UTF8, CancellationToken.None);

                txFileSystem.File.WriteAllBytes("/tmp/bytes1.bin", SampleBytes.AsSpan());
                await txFileSystem.File.WriteAllBytesAsync("/tmp/bytes2.bin", SampleBytes.AsMemory(), CancellationToken.None);

                transactionScope.Complete();
            }

            Assert.Equal("hello world", mockFileSystem.File.ReadAllText("/tmp/span1.txt"));
            Assert.Equal("abcdef", mockFileSystem.File.ReadAllText("/tmp/span2.txt"));
            Assert.Equal("foobar", mockFileSystem.File.ReadAllText("/tmp/mem1.txt"));
            Assert.Equal("123456", mockFileSystem.File.ReadAllText("/tmp/mem2.txt"));
            Assert.Equal(SampleBytes, mockFileSystem.File.ReadAllBytes("/tmp/bytes1.bin"));
            Assert.Equal(SampleBytes, mockFileSystem.File.ReadAllBytes("/tmp/bytes2.bin"));
        }
#endif

#if NET11_0_OR_GREATER
        [Fact]
        public void TxFile_OpenNullHandle_DelegatesToWrappedFile()
        {
            var fileSystemMock = new Mock<IFileSystem>();
            using (var expectedHandle = new SafeFileHandle(IntPtr.Zero, ownsHandle: false))
            {
                fileSystemMock.Setup(f => f.File.OpenNullHandle()).Returns(expectedHandle);

                var txFileSystem = new TxFileSystem(fileSystemMock.Object);
                var actualHandle = txFileSystem.File.OpenNullHandle();

                Assert.Same(expectedHandle, actualHandle);
                fileSystemMock.Verify(f => f.File.OpenNullHandle(), Times.Once);
            }
        }
#endif
    }
}
