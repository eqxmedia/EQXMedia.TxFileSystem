using System.IO.Abstractions.TestingHelpers;
using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Journaling;
using global::EQXMedia.TxFileSystem.Operations;
using global::EQXMedia.TxFileSystem.Tests.Operations;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Journaling
{
    public sealed class TxJournalEntryTests
    {
        [Fact]
        public void TxJournalEntry_Operation_EqualsOperationPassed()
        {
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            var unitTestOperation = new UnitTestDirectoryOperation(txFileSystem.Directory,
                "/var/journaltestdir");

            var txJournalEntry = new TxJournalEntry(unitTestOperation);

            Assert.Equal(unitTestOperation, txJournalEntry.Operation);
            Assert.Equal(OperationType.Delete, txJournalEntry.Operation.OperationType);
        }
    }
}
