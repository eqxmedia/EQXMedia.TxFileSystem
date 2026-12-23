using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Transactions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests
{
    public sealed class TxDirectoryInfoTests
    {
        [Fact]
        public void TxDirectoryInfo_ReturnsDirectoryInfo()
        {
            var dirName = "/tmp/dirtogetdirinfoof";

            var mockFileSystem = new MockFileSystem();
            IDirectoryInfo dirInfo = null;

            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.CreateDirectory("/tmp");
                txFileSystem.Directory.CreateDirectory(dirName);
#pragma warning disable CS0618
                dirInfo = txFileSystem.DirectoryInfo.FromDirectoryName(dirName);
#pragma warning restore CS0618

                transactionScope.Complete();
            }

            Assert.IsType<MockDirectoryInfo>(dirInfo);
        }
    }
}
