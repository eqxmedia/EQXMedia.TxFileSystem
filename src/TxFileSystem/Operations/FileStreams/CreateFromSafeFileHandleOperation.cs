using System.IO;
using System.IO.Abstractions;
using global::EQXMedia.TxFileSystem.Abstractions;
using Microsoft.Win32.SafeHandles;

namespace EQXMedia.TxFileSystem.Operations.FileStreams
{
    internal sealed class CreateFromSafeFileHandleOperation : FileStreamOperation, IReturningOperation<FileSystemStream>
    {
        private readonly FileAccess _access;
        private readonly int? _bufferSize;
        private readonly bool? _isAsync;

        public CreateFromSafeFileHandleOperation(TxFileStream fileStream, SafeFileHandle handle, FileAccess access)
            : base(fileStream, handle)
        {
            _safeFileHandle = handle;
            _access = access;
        }

        public CreateFromSafeFileHandleOperation(TxFileStream fileStream, SafeFileHandle handle, FileAccess access,
            int bufferSize)
            : this(fileStream, handle, access)
        {
            _bufferSize = bufferSize;
        }

        public CreateFromSafeFileHandleOperation(TxFileStream fileStream, SafeFileHandle handle, FileAccess access,
            int bufferSize, bool isAsync)
            : this(fileStream, handle, access, bufferSize)
        {
            _isAsync = isAsync;
        }

        public override OperationType OperationType => OperationType.CreateFileStream;

        public FileSystemStream Execute()
        {
            Journalize(this);

            FileSystemStream fileSystemStream;
            if (_bufferSize.HasValue && _isAsync.HasValue)
            {
                fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_safeFileHandle, _access,
                    _bufferSize.Value, _isAsync.Value);
            }
            else if (_bufferSize.HasValue)
            {
                fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_safeFileHandle, _access,
                    _bufferSize.Value);
            }
            else
            {
                fileSystemStream = _fileStream.TxFileSystem.FileSystem.FileStream.New(_safeFileHandle, _access);
            }

            _stream = fileSystemStream;

            Backup();

            return fileSystemStream;
        }
    }
}
