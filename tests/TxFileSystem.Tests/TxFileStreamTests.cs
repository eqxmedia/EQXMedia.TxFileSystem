using System.IO.Abstractions.TestingHelpers;
using global::EQXMedia.TxFileSystem.Abstractions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests
{
    public sealed class TxFileStreamTests
    {
        [Fact]
        public void TxFileStream_FileSystem_SameFileSystemReturned()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);

            Assert.Equal(mockFileSystem, txFileSystem.FileStream.TxFileSystem.FileSystem);
        }
    }
}
