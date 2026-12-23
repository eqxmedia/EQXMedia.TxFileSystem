using System;
using System.IO.Abstractions.TestingHelpers;
using System.Transactions;
using global::EQXMedia.TxFileSystem.Abstractions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class DeleteOperationTests
    {
        [Fact]
        public void DeleteOperation_File_DoesntExistAfterDeletion()
        {
            var fileName = "/tmp/filetobedeleted.txt";

            var mockFileSystem = new MockFileSystem();
            TxFileSystem txFileSystem = null;

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.CreateDirectory("/tmp");
                txFileSystem.File.Create(fileName).Dispose();
                txFileSystem.File.Delete(fileName);

                transactionScope.Complete();
            }

            Assert.False(txFileSystem.File.Exists(fileName));
        }

        [Fact]
        public void DeleteOperation_File_AddedToJournal()
        {
            var fileName = "/tmp/filetobedeleted.txt";

            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.Create(fileName).Dispose();

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.File.Delete(fileName);

                Assert.NotEmpty(txFileSystem.Journal._txJournalEntries);
            }
        }

        [Fact]
        public void DeleteOperation_ExceptionThrown_FileExists()
        {
            var fileName = "/tmp/filetobedeleted.txt";

            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.Create(fileName).Dispose();

            Assert.ThrowsAsync<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.Delete(fileName);

                    throw new Exception("Error right after deleting file");
                }
            });

            Assert.True(txFileSystem.File.Exists(fileName));
        }
    }
}
