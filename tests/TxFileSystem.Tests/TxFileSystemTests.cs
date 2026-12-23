using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using EQXMedia.TxFileSystem.Exceptions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests
{
    public sealed class TxFileSystemTests
    {
        [Fact]
        public void TxFileSystem_FileSystemPassed_Internally_ReturnsWrappedFileSystem()
        {
            var txFileSystem = new TxFileSystem(new FileSystem());

            Assert.IsType<FileSystem>(txFileSystem.FileSystem);
        }

        [Fact]
        public void TxFileSystem_FileSystemPassed_Directory_FileSystem_ReturnsParentTxFileSystem()
        {
            var txFileSystem = new TxFileSystem(new FileSystem());

            Assert.IsType<TxFileSystem>(txFileSystem.Directory.FileSystem);
            Assert.Equal(txFileSystem, txFileSystem.Directory.FileSystem);
        }

        [Fact]
        public void TxFileSystem_FileSystemPassed_File_FileSystem_ReturnsParentTxFileSystem()
        {
            var txFileSystem = new TxFileSystem(new FileSystem());

            Assert.IsType<TxFileSystem>(txFileSystem.File.FileSystem);
            Assert.Equal(txFileSystem, txFileSystem.File.FileSystem);
        }

        [Fact]
        public void TxFileSystem_FileSystemPassed_FileStream_FileSystem_ReturnsParentTxFileSystem()
        {
            var txFileSystem = new TxFileSystem(new FileSystem());

            Assert.IsType<TxFileSystem>(txFileSystem.FileStream.FileSystem);
            Assert.Equal(txFileSystem, txFileSystem.FileStream.FileSystem);
        }

        [Fact]
        public void TxFileSystem_FileSystemPassed_Path_FileSystem_ReturnsParentTxFileSystem()
        {
            var txFileSystem = new TxFileSystem(new FileSystem());

            Assert.IsType<TxFileSystem>(txFileSystem.Path.FileSystem);
            Assert.Equal(txFileSystem, txFileSystem.Path.FileSystem);
        }

        [Fact]
        public void TxFileSystem_TxFileSystemPassed_ThrowsUnsupportedFileSystemImplementationException()
        {
            Assert.Throws<UnsupportedFileSystemImplementationException>(() =>
            {
                new TxFileSystem(new TxFileSystem());
            });
        }

        [Fact]
        public void TxFileSystem_InterfaceProperties_ReturnTxWrappers()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            IFileSystem fs = txFileSystem;

            Assert.Same(txFileSystem.File, fs.File);
            Assert.Same(txFileSystem.Directory, fs.Directory);
            Assert.Same(txFileSystem.FileInfo, fs.FileInfo);
            Assert.Same(txFileSystem.FileStream, fs.FileStream);
            Assert.Same(txFileSystem.Path, fs.Path);
            Assert.Same(txFileSystem.DirectoryInfo, fs.DirectoryInfo);
            Assert.Same(txFileSystem.DriveInfo, fs.DriveInfo);
            Assert.Same(txFileSystem.FileSystemWatcher, fs.FileSystemWatcher);

            Assert.Same(txFileSystem, txFileSystem.DirectoryInfo.FileSystem);
            Assert.Same(txFileSystem, txFileSystem.DriveInfo.FileSystem);
            Assert.Same(txFileSystem, txFileSystem.FileInfo.FileSystem);
            Assert.Same(txFileSystem, txFileSystem.FileSystemWatcher.FileSystem);

#if ABSTRACTIONS_23
            Assert.Same(txFileSystem.FileVersionInfo, fs.FileVersionInfo);
#endif
#if ABSTRACTIONS_23 && NET6_0_OR_GREATER
            Assert.Same(mockFileSystem.RandomAccess, txFileSystem.RandomAccess);
#endif
        }
    }
}
