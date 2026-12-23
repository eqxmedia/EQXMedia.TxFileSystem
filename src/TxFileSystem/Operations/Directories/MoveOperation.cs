using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class MoveOperation : DirectoryOperation, IExecutingOperation
    {
        private readonly string _destPath;

        public MoveOperation(TxDirectory directory, string path, string destPath)
            : base(directory, path)
        {
            _destPath = destPath;
        }

        public override OperationType OperationType => OperationType.Move;

        public void Execute()
        {
            try
            {
                _directory.TxFileSystem.FileSystem.Directory.Move(_path, _destPath);
                Journalize(this);
            }
            catch
            {
                Delete();
                throw;
            }
        }

        public override void Restore()
        {
            if (_directory.TxFileSystem.FileSystem.Directory.Exists(_destPath))
            {
                new MoveOperation(_directory, _destPath, _path).Execute();
            }

            Delete();
        }
    }
}
