using System.IO;
using System.IO.Abstractions;
using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Journaling;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class CreateOperation : FileOperation, IReturningOperation<FileSystemStream>
    {
        private readonly int? _bufferSize;
        private readonly FileOptions? _fileOptions;

        public CreateOperation(TxFile file, string path)
            : base(file, path)
        {
            BackupExistingFile();
        }

        public CreateOperation(TxFile file, string path, int bufferSize)
            : this(file, path)
        {
            _bufferSize = bufferSize;
        }

        public CreateOperation(TxFile file, string path, int bufferSize, FileOptions options)
            : this(file, path, bufferSize)
        {
            _fileOptions = options;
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

        public FileSystemStream Execute()
        {
            try
            {
                FileSystemStream stream;
                if (_fileOptions.HasValue)
                {
                    stream = _file.TxFileSystem.FileSystem.File.Create(_path, _bufferSize.Value, _fileOptions.Value);
                }
                else if (_bufferSize.HasValue)
                {
                    stream = _file.TxFileSystem.FileSystem.File.Create(_path, _bufferSize.Value);
                }
                else
                {
                    stream = _file.TxFileSystem.FileSystem.File.Create(_path);
                }

                Journalize(this);

                return stream;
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
