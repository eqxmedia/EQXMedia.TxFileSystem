using System.Collections.Generic;
using global::EQXMedia.TxFileSystem.Journaling;

namespace EQXMedia.TxFileSystem.Operations
{
    internal static class OperationBackupGuard
    {
        public static IList<OperationType> NonBackupableOperationTypes => new List<OperationType>()
        {
            OperationType.Create,
            OperationType.Info,
            OperationType.ModifyInfo,
            OperationType.Navigate,
            OperationType.Read
        };

        public static bool ShouldBackup(TxJournal txJournal, OperationType operationType)
        {
            return (!NonBackupableOperationTypes.Contains(operationType) &&
                txJournal.EnlistedInsideTransaction && txJournal.State == JournalState.Initial);
        }

        public static bool ShouldRestore(TxJournal txJournal, OperationType operationType)
        {
            return (!NonBackupableOperationTypes.Contains(operationType) &&
                txJournal.EnlistedInsideTransaction &&
                (txJournal.State == JournalState.RollingBack || txJournal.State == JournalState.InDoubt));
        }
    }
}
