using System;
using System.IO;
using System.IO.Abstractions;
using System.Reflection;
using System.Text;
using System.Transactions;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using global::EQXMedia.TxFileSystem.Tests.NativeMethods.Win32;
using global::EQXMedia.TxFileSystem.Tests.Operations.FileStreams.Utils;
using Microsoft.Win32.SafeHandles;
using Moq;
using Xunit;
using FileAttributes = EQXMedia.TxFileSystem.Tests.NativeMethods.Win32.FileAttributes;
using Win32NativeMethods = EQXMedia.TxFileSystem.Tests.NativeMethods.Win32.NativeMethods;

namespace EQXMedia.TxFileSystem.Tests.Operations.FileStreams
{
    public sealed class CreateFromSafeFileHandleOperationTests
    {
        [WindowsOnlyFact]
        public void CreateFromSafeFileHandleOperation_ContentsChanged()
        {
            var fileSystem = new FileSystem();
            var txFileSystem = new TxFileSystem(fileSystem);

            string fileName = UnitTestUtils.GetTempFileName(txFileSystem);

            var streamWriter = txFileSystem.File.CreateText(fileName);
            streamWriter.Write("Original contents" + Environment.NewLine);
            streamWriter.Flush();
            streamWriter.Close();

            var filePtr = Win32NativeMethods.CreateFile(fileName, FileAccess.ReadWrite, FileShare.ReadWrite, IntPtr.Zero,
                FileMode.OpenOrCreate, FileAttributes.Normal, IntPtr.Zero);
            using (var safeFileHandle = new SafeFileHandle(filePtr, ownsHandle: true))
            {
                Stream fileStream = null;

                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(fileSystem);
                    fileStream = txFileSystem.FileStream.Create(safeFileHandle, FileAccess.ReadWrite);
                    var data = Encoding.Default.GetBytes("Written" + Environment.NewLine);
                    fileStream.Seek(fileStream.Length, SeekOrigin.Begin);
                    fileStream.SetLength(fileStream.Length + data.Length);
                    fileStream.Write(data, 0, data.Length);
                    fileStream.Flush();

                    transactionScope.Complete();
                }

                fileStream.Close();
            }

            Assert.Equal("Original contents" + Environment.NewLine
                + "Written" + Environment.NewLine, txFileSystem.File.ReadAllText(fileName));

            txFileSystem.File.Delete(fileName);
        }

        [WindowsOnlyFact]
        public void CreateFromSafeFileHandleOperation_ExceptionThrown_ContentsUnchanged()
        {
            var fileSystem = new FileSystem();
            var txFileSystem = new TxFileSystem(fileSystem);

            string fileName = UnitTestUtils.GetTempFileName(txFileSystem);

            var streamWriter = txFileSystem.File.CreateText(fileName);
            streamWriter.Write("Original contents" + Environment.NewLine);
            streamWriter.Flush();
            streamWriter.Close();

            var filePtr = Win32NativeMethods.CreateFile(fileName, FileAccess.ReadWrite, FileShare.ReadWrite, IntPtr.Zero,
                FileMode.OpenOrCreate, FileAttributes.Normal, IntPtr.Zero);
            using (var safeFileHandle = new SafeFileHandle(filePtr, ownsHandle: true))
            {
                Stream fileStream = null;
                var data = Encoding.Default.GetBytes("Written" + Environment.NewLine);

                Assert.ThrowsAny<Exception>(() =>
                {
                    using (var transactionScope = new TransactionScope())
                    {
                        txFileSystem = new TxFileSystem(fileSystem);
                        fileStream = txFileSystem.FileStream.Create(safeFileHandle, FileAccess.ReadWrite);
                        fileStream.Seek(fileStream.Length, SeekOrigin.Begin);
                        fileStream.SetLength(fileStream.Length + data.Length);
                        fileStream.Write(data, 0, data.Length);
                        fileStream.Flush();
                    }

                    throw new Exception("Error occurred right after writing to stream");
                });

                fileStream.Close();
            }

            Assert.Equal("Original contents" + Environment.NewLine, txFileSystem.File.ReadAllText(fileName));

            txFileSystem.File.Delete(fileName);
        }

        [WindowsOnlyFact]
        public void CreateFromSafeFileHandleOperation_DoesntOwnHandle_ContentsChanged()
        {
            var fileSystem = new FileSystem();
            var txFileSystem = new TxFileSystem(fileSystem);

            string fileName = UnitTestUtils.GetTempFileName(txFileSystem);

            var streamWriter = txFileSystem.File.CreateText(fileName);
            streamWriter.Write("Original contents" + Environment.NewLine);
            streamWriter.Flush();
            streamWriter.Close();

            var filePtr = Win32NativeMethods.CreateFile(fileName, FileAccess.ReadWrite, FileShare.ReadWrite, IntPtr.Zero,
                FileMode.OpenOrCreate, FileAttributes.Normal, IntPtr.Zero);
            using (var safeFileHandle = new SafeFileHandle(filePtr, ownsHandle: false))
            {
                Stream fileStream = null;

                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(fileSystem);
                    fileStream = txFileSystem.FileStream.Create(safeFileHandle, FileAccess.ReadWrite);
                    var data = Encoding.Default.GetBytes("Written" + Environment.NewLine);
                    fileStream.Seek(fileStream.Length, SeekOrigin.Begin);
                    fileStream.SetLength(fileStream.Length + data.Length);
                    fileStream.Write(data, 0, data.Length);
                    fileStream.Flush();

                    transactionScope.Complete();
                }

                fileStream.Close();
            }

            Win32NativeMethods.CloseHandle(filePtr);

            Assert.Equal("Original contents" + Environment.NewLine
                + "Written" + Environment.NewLine, txFileSystem.File.ReadAllText(fileName));

            txFileSystem.File.Delete(fileName);
        }

        [WindowsOnlyFact]
        public void CreateFromSafeFileHandleOperation_DoesntOwnHandle_ExceptionThrown_ContentsUnchanged()
        {
            var fileSystem = new FileSystem();
            var txFileSystem = new TxFileSystem(fileSystem);

            string fileName = UnitTestUtils.GetTempFileName(txFileSystem);

            var streamWriter = txFileSystem.File.CreateText(fileName);
            streamWriter.Write("Original contents" + Environment.NewLine);
            streamWriter.Flush();
            streamWriter.Close();

            var filePtr = Win32NativeMethods.CreateFile(fileName, FileAccess.ReadWrite, FileShare.ReadWrite, IntPtr.Zero,
                FileMode.OpenOrCreate, FileAttributes.Normal, IntPtr.Zero);
            using (var safeFileHandle = new SafeFileHandle(filePtr, ownsHandle: false))
            {
                Stream fileStream = null;
                var data = Encoding.Default.GetBytes("Written" + Environment.NewLine);

                Assert.ThrowsAny<Exception>(() =>
                {
                    using (var transactionScope = new TransactionScope())
                    {
                        txFileSystem = new TxFileSystem(fileSystem);
                        fileStream = txFileSystem.FileStream.Create(safeFileHandle, FileAccess.ReadWrite);
                        fileStream.Seek(fileStream.Length, SeekOrigin.Begin);
                        fileStream.SetLength(fileStream.Length + data.Length);
                        fileStream.Write(data, 0, data.Length);
                        fileStream.Flush();

                        throw new Exception("Error occurred right after writing to stream");
                    }
                });

                fileStream.Close();
            }

            Win32NativeMethods.CloseHandle(filePtr);

            Assert.Equal("Original contents" + Environment.NewLine, txFileSystem.File.ReadAllText(fileName));

            txFileSystem.File.Delete(fileName);
        }

        [WindowsOnlyFact, FsFact]
        public void CreateFromSafeFileHandleOperation_DoesntOwnHandle_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var ownsHandle = false;
            var fileAccess = FileAccess.ReadWrite;
            var fileName = UnitTestUtils.GetTempFileName(txFileSystem);
            var filePtr = Win32NativeMethods.CreateFile(fileName, fileAccess, FileShare.ReadWrite, IntPtr.Zero,
                FileMode.OpenOrCreate, FileAttributes.Normal, IntPtr.Zero);
            using (var safeFileHandle = new SafeFileHandle(filePtr, ownsHandle: ownsHandle))
            {
                var fileStreamMock = new Mock<FileStream>(MockBehavior.Loose, safeFileHandle, fileAccess);
                var wrappedStream = new Mock<FileSystemStream>(fileStreamMock.Object, fileName, false).Object;

                fileSystemMock.Setup(f => f.FileStream.New(It.Is<SafeFileHandle>((p) => p == safeFileHandle),
                    It.Is<FileAccess>((a) => a == fileAccess)))
                    .Returns(wrappedStream);

                var fileStreamReturned = txFileSystem.FileStream.New(safeFileHandle, fileAccess);

                fileSystemMock.Verify(f => f.FileStream.New(It.Is<SafeFileHandle>((p) => p == safeFileHandle),
                    It.Is<FileAccess>((a) => a == fileAccess)), Times.Once);

                Assert.Equal(wrappedStream, fileStreamReturned);

                fileStreamMock.Object.Dispose();
            }

            Win32NativeMethods.CloseHandle(filePtr);
            new TxFileSystem().File.Delete(fileName);
        }

        [WindowsOnlyFact, FsFact]
        public void CreateFromSafeFileHandleOperation_BufferSize_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var ownsHandle = true;
            var fileAccess = FileAccess.ReadWrite;
            var fileName = UnitTestUtils.GetTempFileName(new TxFileSystem());
            var filePtr = Win32NativeMethods.CreateFile(fileName, fileAccess, FileShare.ReadWrite, IntPtr.Zero,
                FileMode.OpenOrCreate, FileAttributes.Normal, IntPtr.Zero);
            using (var safeFileHandle = new SafeFileHandle(filePtr, ownsHandle: ownsHandle))
            {
                var bufferSize = 512;

                var fileStreamMock = new Mock<FileStream>(MockBehavior.Loose, safeFileHandle, fileAccess, bufferSize);
                var wrappedStream = new Mock<FileSystemStream>(fileStreamMock.Object, fileName, false).Object;

                fileSystemMock.Setup(f => f.FileStream.New(It.Is<SafeFileHandle>((p) => p == safeFileHandle),
                    It.Is<FileAccess>((a) => a == fileAccess), It.Is<int>((s) => s == bufferSize)))
                    .Returns(wrappedStream);

                var fileStreamReturned = txFileSystem.FileStream.New(safeFileHandle, fileAccess, bufferSize);

                fileSystemMock.Verify(f => f.FileStream.New(It.Is<SafeFileHandle>((p) => p == safeFileHandle),
                    It.Is<FileAccess>((a) => a == fileAccess), It.Is<int>((s) => s == bufferSize)), Times.Once);

                Assert.Equal(wrappedStream, fileStreamReturned);

                fileStreamMock.Object.Dispose();
            }

            new TxFileSystem().File.Delete(fileName);
        }

        [WindowsOnlyFact, FsFact]
        public void CreateFromSafeFileHandleOperation_BufferSizeAndIsAsync_CalledOnce()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();
            var txFileSystem = new TxFileSystem(fileSystemMock.Object);

            var ownsHandle = true;
            var fileAccess = FileAccess.ReadWrite;
            var fileName = UnitTestUtils.GetTempFileName(new TxFileSystem());
            var filePtr = Win32NativeMethods.CreateFile(fileName, fileAccess, FileShare.ReadWrite, IntPtr.Zero,
                FileMode.OpenOrCreate, FileAttributes.Normal, IntPtr.Zero);
            using (var safeFileHandle = new SafeFileHandle(filePtr, ownsHandle: ownsHandle))
            {
                var bufferSize = 512;
                var isAsync = false;

                var fileStreamMock = new Mock<FileStream>(MockBehavior.Loose, safeFileHandle, fileAccess,
                    bufferSize, isAsync);
                var wrappedStream = new Mock<FileSystemStream>(fileStreamMock.Object, fileName, false).Object;

                fileSystemMock.Setup(f => f.FileStream.New(It.Is<SafeFileHandle>((p) => p == safeFileHandle),
                    It.Is<FileAccess>((a) => a == fileAccess), It.Is<int>((s) => s == bufferSize),
                    It.Is<bool>((a) => a == isAsync)))
                    .Returns(wrappedStream);

                var fileStreamReturned = txFileSystem.FileStream.New(safeFileHandle, fileAccess, bufferSize, isAsync);

                fileSystemMock.Verify(f => f.FileStream.New(It.Is<SafeFileHandle>((p) => p == safeFileHandle),
                    It.Is<FileAccess>((a) => a == fileAccess), It.Is<int>((s) => s == bufferSize),
                    It.Is<bool>((a) => a == isAsync)), Times.Once);

                Assert.Equal(wrappedStream, fileStreamReturned);

                fileStreamMock.Object.Dispose();
            }

            new TxFileSystem().File.Delete(fileName);
        }
    }
}
