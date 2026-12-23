using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal abstract class DirectoryOperation : DirectoryBackupOperation, IEnlistmentOperation
    {
        protected readonly string _path = null;

        protected DirectoryOperation(TxDirectory directory, string path)
            : base(directory, path)
        {
            _path = path;

#pragma warning disable S1699
            Backup();
#pragma warning restore S1699
        }

        protected DirectoryOperation(TxDirectory directory)
            : this(directory, null)
        {
        }

        public abstract override OperationType OperationType { get; }

        public void Commit()
        {
            Delete();
        }

        public void Journalize(IOperation operation)
        {
            _directory.TxFileSystem.Journal.Add(operation);
        }

        public void Rollback()
        {
            if (OperationRollbackGuard.ShouldRollback(OperationType, _directory.TxFileSystem.Journal.State))
            {
                Restore();
            }
        }
    }
}
