using System.IO.Abstractions.TestingHelpers;
using global::EQXMedia.TxFileSystem.Abstractions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests
{
    public sealed class TxFileTests
    {
        [Fact]
        public void TxFile_FileSystem_SameFileSystemReturned()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);

            Assert.Equal(mockFileSystem, txFileSystem.File.TxFileSystem.FileSystem);
        }
    }
}
