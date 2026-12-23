using System.IO;
using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Journaling;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class CreateTextOperation : FileOperation, IReturningOperation<StreamWriter>
    {
        public CreateTextOperation(TxFile file, string path)
            : base(file, path)
        {
            BackupExistingFile();
        }

        public override OperationType OperationType => OperationType.Create;

        private void BackupExistingFile()
        {
            if (!_file.TxFileSystem.Journal.EnlistedInsideTransaction ||
                _file.TxFileSystem.Journal.State != JournalState.Initial)
            {
                return;
            }

            _existedBefore = _file.TxFileSystem.FileSystem.File.Exists(_path);
            if (_existedBefore && !_file.TxFileSystem.FileSystem.File.Exists(BackupPath))
            {
                _file.TxFileSystem.FileSystem.File.Copy(_path, BackupPath);
                _isBackedUp = true;
            }
        }

        public StreamWriter Execute()
        {
            try
            {
                var writer = _file.TxFileSystem.FileSystem.File.CreateText(_path);

                Journalize(this);

                return writer;
            }
            catch
            {
                Delete();
                throw;
            }
        }

        public override void Rollback()
        {
            if (_existedBefore)
            {
                Restore();
                return;
            }

            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                new DeleteOperation(_file, _path).Execute();
            }

            Delete();
        }
    }
}
