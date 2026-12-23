using System.IO;
using System.IO.Abstractions;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class OpenOperation : FileOperation, IReturningOperation<FileSystemStream>
    {
        private readonly FileMode _mode;
        private readonly FileAccess? _access;
        private readonly FileShare? _share;
#if NET6_0_OR_GREATER
        private readonly FileStreamOptions _options;
#endif

        public OpenOperation(TxFile file, string path, FileMode mode)
            : base(file, path)
        {
            _mode = mode;
        }

        public OpenOperation(TxFile file, string path, FileMode mode, FileAccess access)
            : this(file, path, mode)
        {
            _access = access;
        }

        public OpenOperation(TxFile file, string path, FileMode mode, FileAccess access, FileShare share)
            : this(file, path, mode, access)
        {
            _share = share;
        }

#if NET6_0_OR_GREATER
        public OpenOperation(TxFile file, string path, FileStreamOptions options)
            : base(file, path)
        {
            _options = options;
        }
#endif

        public override OperationType OperationType => OperationType.Open;

        public FileSystemStream Execute()
        {
            Journalize(this);

#if NET6_0_OR_GREATER
            if (_options != null)
            {
                return _file.TxFileSystem.FileSystem.File.Open(_path, _options);
            }
#endif

            if (_access.HasValue && _share.HasValue)
            {
                return _file.TxFileSystem.FileSystem.File.Open(_path, _mode, _access.Value, _share.Value);
            }

            if (_access.HasValue)
            {
                return _file.TxFileSystem.FileSystem.File.Open(_path, _mode, _access.Value);
            }

            return _file.TxFileSystem.FileSystem.File.Open(_path, _mode);
        }
    }
}
