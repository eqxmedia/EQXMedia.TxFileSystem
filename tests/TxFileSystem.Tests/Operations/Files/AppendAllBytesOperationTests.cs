#if NET9_0_OR_GREATER
using System;
using System.IO.Abstractions.TestingHelpers;
using System.Threading.Tasks;
using System.Transactions;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class AppendAllBytesOperationTests
    {
        private static readonly byte[] InitialBytes = new byte[] { 1, 2, 3 };
        private static readonly byte[] AppendedBytes = new byte[] { 4, 5, 6 };
        private static readonly byte[] ExpectedCombinedBytes = new byte[] { 1, 2, 3, 4, 5, 6 };

        [Fact]
        public void AppendAllBytesOperation_TransactionCompleted_AppendsBytes()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.WriteAllBytes("/tmp/bytes.bin", InitialBytes);

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.File.AppendAllBytes("/tmp/bytes.bin", AppendedBytes);
                transactionScope.Complete();
            }

            Assert.Equal(ExpectedCombinedBytes, mockFileSystem.File.ReadAllBytes("/tmp/bytes.bin"));
        }

        [Fact]
        public void AppendAllBytesOperation_ReadOnlySpan_TransactionCompleted_AppendsBytes()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.WriteAllBytes("/tmp/bytes.bin", InitialBytes);

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.File.AppendAllBytes("/tmp/bytes.bin", AppendedBytes.AsSpan());
                transactionScope.Complete();
            }

            Assert.Equal(ExpectedCombinedBytes, mockFileSystem.File.ReadAllBytes("/tmp/bytes.bin"));
        }

        [Fact]
        public void AppendAllBytesOperation_ExceptionThrown_RestoresOriginalBytes()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.WriteAllBytes("/tmp/bytes.bin", InitialBytes);

            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.AppendAllBytes("/tmp/bytes.bin", AppendedBytes);
                    throw new InvalidOperationException("Simulated failure");
                }
            }));

            Assert.True(txFileSystem.Journal.IsRolledBack);
            Assert.Equal(InitialBytes, mockFileSystem.File.ReadAllBytes("/tmp/bytes.bin"));
        }

        [Fact]
        public async Task AppendAllBytesOperationAsync_ByteArray_TransactionCompleted_AppendsBytes()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.WriteAllBytes("/tmp/bytes.bin", InitialBytes);

            using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                await txFileSystem.File.AppendAllBytesAsync("/tmp/bytes.bin", AppendedBytes);
                transactionScope.Complete();
            }

            Assert.Equal(ExpectedCombinedBytes, mockFileSystem.File.ReadAllBytes("/tmp/bytes.bin"));
        }

        [Fact]
        public async Task AppendAllBytesOperationAsync_ReadOnlyMemory_TransactionCompleted_AppendsBytes()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.WriteAllBytes("/tmp/bytes.bin", InitialBytes);

            using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                await txFileSystem.File.AppendAllBytesAsync("/tmp/bytes.bin", AppendedBytes.AsMemory());
                transactionScope.Complete();
            }

            Assert.Equal(ExpectedCombinedBytes, mockFileSystem.File.ReadAllBytes("/tmp/bytes.bin"));
        }

        [Fact]
        public async Task AppendAllBytesOperationAsync_ExceptionThrown_RestoresOriginalBytes()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory("/tmp");
            txFileSystem.File.WriteAllBytes("/tmp/bytes.bin", InitialBytes);

            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);
                    await txFileSystem.File.AppendAllBytesAsync("/tmp/bytes.bin", AppendedBytes.AsMemory());
                    throw new InvalidOperationException("Simulated failure");
                }
            });

            Assert.True(txFileSystem.Journal.IsRolledBack);
            Assert.Equal(InitialBytes, mockFileSystem.File.ReadAllBytes("/tmp/bytes.bin"));
        }
    }
}
#endif
