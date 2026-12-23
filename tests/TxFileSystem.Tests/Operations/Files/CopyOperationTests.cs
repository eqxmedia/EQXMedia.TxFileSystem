using System;
using System.IO;
using System.IO.Abstractions.TestingHelpers;
using System.Transactions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class CopyOperationTests
    {
        [Fact]
        public void CopyOperation_Creates_EqualFile()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");

            using (var transactionScope = new TransactionScope())
            {
                var textFileStream = txFileSystem.File.CreateText("/tmp/createdfile.txt");
                textFileStream.Write("Newly created file which is going to be copied");
                textFileStream.Flush();
                textFileStream.Close();

                txFileSystem.File.Copy("/tmp/createdfile.txt", "/tmp/copied.txt");

                transactionScope.Complete();
            }

            Assert.Equal(txFileSystem.File.ReadAllText("/tmp/createdfile.txt"),
                txFileSystem.File.ReadAllText("/tmp/copied.txt"));
        }

        [Fact]
        public void CopyOperation_ExceptionThrown_DestitionFileFound_ReturnsFalse()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");

            var textFileStream = txFileSystem.File.CreateText("/tmp/createdfile.txt");
            textFileStream.Write("Newly created file which is going to be copied");
            textFileStream.Flush();
            textFileStream.Close();

            Assert.ThrowsAsync<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.Copy("/tmp/createdfile.txt", "/tmp/copied.txt");

                    throw new Exception("Error right after copying file.");
                }
            });

            Assert.True(txFileSystem.File.Exists("/tmp/createdfile.txt"));
            Assert.False(txFileSystem.File.Exists("/tmp/copied.txt"));
        }

        [Fact]
        public void CopyOperation_Overwrites_DestFile()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem.File.CreateText("/tmp/destfile.txt");

                var textFileStream = txFileSystem.File.CreateText("/tmp/createdfile.txt");
                textFileStream.Write("Newly created file which is going to be copied");
                textFileStream.Flush();
                textFileStream.Close();

                txFileSystem.File.Copy("/tmp/createdfile.txt", "/tmp/destfile.txt", overwrite: true);

                transactionScope.Complete();
            }

            Assert.Equal(txFileSystem.File.ReadAllText("/tmp/createdfile.txt"),
                txFileSystem.File.ReadAllText("/tmp/destfile.txt"));
        }

        [Fact]
        public void CopyOperation_ExceptionThrown_RestoresDestfile()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");

            var textFileStream = txFileSystem.File.CreateText("/tmp/destfile.txt");
            textFileStream.Write("Dest file contents");
            textFileStream.Flush();
            textFileStream.Close();

            textFileStream = txFileSystem.File.CreateText("/tmp/createdfile.txt");
            textFileStream.Write("Newly created file which is going to be copied");
            textFileStream.Flush();
            textFileStream.Close();

            Assert.ThrowsAsync<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);

                    txFileSystem.File.Copy("/tmp/createdfile.txt", "/tmp/destfile.txt", overwrite: true);

                    throw new Exception("Error occurred right after copy");
                }
            });

            Assert.NotEqual(txFileSystem.File.ReadAllText("/tmp/createdfile.txt"),
                txFileSystem.File.ReadAllText("/tmp/destfile.txt"));
            Assert.Equal("Dest file contents", txFileSystem.File.ReadAllText("/tmp/destfile.txt"));
        }

        [Fact]
        public void CopyOperation_ExceptionThrown_DeletesDestfile()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");

            var textFileStream = txFileSystem.File.CreateText("/tmp/createdfile.txt");
            textFileStream.Write("Newly created file which is going to be copied");
            textFileStream.Flush();
            textFileStream.Close();

            Assert.ThrowsAsync<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);

                    txFileSystem.File.Copy("/tmp/createdfile.txt", "/tmp/destfile.txt", overwrite: true);

                    throw new Exception("Error occurred right after copy");
                }
            });

            Assert.True(txFileSystem.File.Exists("/tmp/createdfile.txt"));
            Assert.False(txFileSystem.File.Exists("/tmp/destfile.txt"));
        }

        [Fact]
        public void CopyOperation_FailingWithoutOverwrite_DoesNotDeletePreExistingDestinationOnRollback()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText("/tmp/source.txt", "source");
            mockFileSystem.File.WriteAllText("/tmp/dest.txt", "important destination");

            // Act
            Assert.Throws<IOException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.Copy("/tmp/source.txt", "/tmp/dest.txt", overwrite: false);
                    transactionScope.Complete();
                }
            }));

            // Assert
            Assert.True(mockFileSystem.File.Exists("/tmp/dest.txt"));
            Assert.Equal("important destination", mockFileSystem.File.ReadAllText("/tmp/dest.txt"));
            Assert.Equal(2, mockFileSystem.Directory.GetFiles("/tmp").Length);
        }

        [Fact]
        public void CopyOperation_OverwriteCommitted_DeletesAllBackupFiles()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText("/tmp/source.txt", "source");
            mockFileSystem.File.WriteAllText("/tmp/dest.txt", "old dest");

            // Act
            using (var transactionScope = new TransactionScope())
            {
                var txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.File.Copy("/tmp/source.txt", "/tmp/dest.txt", overwrite: true);
                transactionScope.Complete();
            }

            // Assert
            Assert.Equal("source", mockFileSystem.File.ReadAllText("/tmp/dest.txt"));
            Assert.Equal(2, mockFileSystem.Directory.GetFiles("/tmp").Length);
        }
    }
}
