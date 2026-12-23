using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal class DeleteOperation : DirectoryOperation, IExecutingOperation
    {
        private readonly bool? _recursive = null;

        public DeleteOperation(TxDirectory directory, string path)
            : base(directory, path)
        {
        }

        public DeleteOperation(TxDirectory directory, string path, bool recursive)
            : this(directory, path)
        {
            _recursive = recursive;
        }

        public override OperationType OperationType => OperationType.Delete;

        public void Execute()
        {
            try
            {
                if (!_recursive.HasValue)
                {
                    _directory.TxFileSystem.FileSystem.Directory.Delete(_path);
                }
                else
                {
                    _directory.TxFileSystem.FileSystem.Directory.Delete(_path, _recursive.Value);
                }

                Journalize(this);
            }
            catch
            {
                Delete();
                throw;
            }
        }
    }
}
