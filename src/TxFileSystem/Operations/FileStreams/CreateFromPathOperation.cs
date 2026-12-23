using System.IO;
using System.IO.Abstractions;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.FileStreams
{
    internal sealed class CreateFromPathOperation : FileStreamOperation, IReturningOperation<FileSystemStream>
    {
        private readonly FileAccess? _fileAccess;
        private readonly FileMode _fileMode;
        private readonly FileShare? _fileShare;
        private readonly int? _bufferSize;
        private readonly FileOptions? _fileOptions;
        private readonly bool? _useAsync;
#if NET6_0_OR_GREATER
        private readonly FileStreamOptions _fileStreamOptions;
#endif

        public CreateFromPathOperation(TxFileStream fileStream, string path, FileMode mode)
            : base(fileStream, path)
        {
            _fileMode = mode;
        }

        public CreateFromPathOperation(TxFileStream fileStream, string path, FileMode mode, FileAccess fileAccess)
            : this(fileStream, path, mode)
        {
            _fileAccess = fileAccess;
        }

        public CreateFromPathOperation(TxFileStream fileStream, string path, FileMode mode, FileAccess fileAccess,
            FileShare fileShare)
            : this(fileStream, path, mode, fileAccess)
        {
            _fileShare = fileShare;
        }

        public CreateFromPathOperation(TxFileStream fileStream, string path, FileMode mode, FileAccess fileAccess,
            FileShare fileShare, int bufferSize)
            : this(fileStream, path, mode, fileAccess, fileShare)
        {
            _bufferSize = bufferSize;
        }

        public CreateFromPathOperation(TxFileStream fileStream, string path, FileMode mode, FileAccess fileAccess,
            FileShare fileShare, int bufferSize, FileOptions options)
            : this(fileStream, path, mode, fileAccess, fileShare, bufferSize)
        {
            _fileOptions = options;
        }

        public CreateFromPathOperation(TxFileStream fileStream, string path, FileMode mode, FileAccess fileAccess,
            FileShare fileShare, int bufferSize, bool useAsync)
            : this(fileStream, path, mode, fileAccess, fileShare, bufferSize)
        {
            _useAsync = useAsync;
        }

#if NET6_0_OR_GREATER
        public CreateFromPathOperation(TxFileStream fileStream, string path, FileStreamOptions options)
            : base(fileStream, path)
        {
            _fileStreamOptions = options;
        }
#endif

        public override OperationType OperationType => OperationType.CreateFileStream;

        public FileSystemStream Execute()
        {
            Backup();

            try
            {
                FileSystemStream fileSystemStream;
#if NET6_0_OR_GREATER
                if (_fileStreamOptions != null)
                {
                    fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_path, _fileStreamOptions);
                }
                else if (_fileAccess.HasValue && _fileShare.HasValue && _bufferSize.HasValue &&
                    !_fileOptions.HasValue && _useAsync.HasValue)
#else
                if (_fileAccess.HasValue && _fileShare.HasValue && _bufferSize.HasValue &&
                    !_fileOptions.HasValue && _useAsync.HasValue)
#endif
                {
                    fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_path, _fileMode,
                        _fileAccess.Value, _fileShare.Value, _bufferSize.Value, _useAsync.Value);
                }
                else if (_fileAccess.HasValue && _fileShare.HasValue && _bufferSize.HasValue &&
                    _fileOptions.HasValue)
                {
                    fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_path, _fileMode,
                        _fileAccess.Value, _fileShare.Value, _bufferSize.Value, _fileOptions.Value);
                }
                else if (_fileAccess.HasValue && _fileShare.HasValue && _bufferSize.HasValue)
                {
                    fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_path, _fileMode,
                        _fileAccess.Value, _fileShare.Value, _bufferSize.Value);
                }
                else if (_fileAccess.HasValue && _fileShare.HasValue)
                {
                    fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_path, _fileMode,
                        _fileAccess.Value, _fileShare.Value);
                }
                else if (_fileAccess.HasValue)
                {
                    fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_path, _fileMode,
                        _fileAccess.Value);
                }
                else
                {
                    fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_path, _fileMode);
                }

                _stream = fileSystemStream;
                Journalize(this);

                return fileSystemStream;
            }
            catch
            {
                Delete();
                throw;
            }
        }
    }
}
