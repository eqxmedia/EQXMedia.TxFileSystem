using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Journaling
{
    internal sealed class TxJournalEntry
    {
        public TxJournalEntry(IOperation operation)
        {
            Operation = operation;
        }

        public IOperation Operation { get; }
    }
}
