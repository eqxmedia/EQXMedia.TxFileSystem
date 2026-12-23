using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal abstract class FileOperation : FileBackupOperation, IEnlistmentOperation
    {
        protected readonly string _path = null;

        protected FileOperation(TxFile file, string path)
            : base(file, path)
        {
            _path = path;

#pragma warning disable S1699
            Backup();
#pragma warning restore S1699
        }

        public abstract override OperationType OperationType { get; }

        public void Commit()
        {
            Delete();
        }

        public virtual void Rollback()
        {
            if (OperationRollbackGuard.ShouldRollback(OperationType, _file.TxFileSystem.Journal.State))
            {
                Restore();
            }
        }

        public void Journalize(IOperation operation)
        {
            _file.TxFileSystem.Journal.Add(operation);
        }
    }
}
