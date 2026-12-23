using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Operations;

namespace EQXMedia.TxFileSystem.Journaling
{
    internal sealed class TxJournal : IEnlistmentNotification
    {
        internal readonly TxJournalEntryCollection _txJournalEntries;

        public TxJournal()
            : base()
        {
            _txJournalEntries = new TxJournalEntryCollection();

            if (Transaction.Current != null)
            {
                Transaction.Current.EnlistVolatile(this, EnlistmentOptions.EnlistDuringPrepareRequired);

                EnlistedInsideTransaction = true;
            }
        }

        internal bool EnlistedInsideTransaction { get; } = false;

        internal bool IsRolledBack { get { return (State == JournalState.RolledBack); } }

        internal JournalState State { get; private set; } = JournalState.Initial;

        internal void Add(IOperation operation)
        {
            if (State != JournalState.Initial)
            {
                return;
            }

            if (!_txJournalEntries.Any(e => e.Operation.Equals(operation)) && EnlistedInsideTransaction &&
                OperationRollbackGuard.ShouldRollback(operation.OperationType, State))
            {
                _txJournalEntries.Add(new TxJournalEntry(operation));
            }
        }

        public void Commit(Enlistment enlistment)
        {
            State = JournalState.Committing;
            try
            {
                foreach (var journalEntry in _txJournalEntries)
                {
                    ((IEnlistmentOperation)journalEntry.Operation).Commit();
                }

                _txJournalEntries.Clear();
                State = JournalState.Committed;
            }
            finally
            {
                enlistment?.Done();
            }
        }

        public void InDoubt(Enlistment enlistment)
        {
            try
            {
                Rollback(JournalState.InDoubt);
            }
            finally
            {
                enlistment?.Done();
            }
        }

        public void Prepare(PreparingEnlistment preparingEnlistment)
        {
            State = JournalState.Preparing;

            preparingEnlistment.Prepared();
        }

        public void Rollback(Enlistment enlistment)
        {
            try
            {
                Rollback(JournalState.RollingBack);
            }
            finally
            {
                enlistment?.Done();
            }
        }

        internal void Rollback(JournalState journalState)
        {
            State = journalState;
            var rollbackExceptions = new List<Exception>();

            foreach (var journalEntry in _txJournalEntries.Reverse())
            {
                try
                {
                    ((IEnlistmentOperation)journalEntry.Operation).Rollback();
                }
                catch (Exception ex)
                {
                    rollbackExceptions.Add(ex);
                }
            }

            _txJournalEntries.Clear();
            State = JournalState.RolledBack;

            if (rollbackExceptions.Count == 1)
            {
                throw rollbackExceptions[0];
            }

            if (rollbackExceptions.Count > 1)
            {
                throw new AggregateException("One or more errors occurred while rolling back file system operations.",
                    rollbackExceptions);
            }
        }
    }
}
