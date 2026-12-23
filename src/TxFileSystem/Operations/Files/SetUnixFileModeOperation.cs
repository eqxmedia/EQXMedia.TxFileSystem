using System.IO;
using System.Runtime.Versioning;
using global::EQXMedia.TxFileSystem.Abstractions;

#if NET7_0_OR_GREATER
namespace EQXMedia.TxFileSystem.Operations.Files
{
    [UnsupportedOSPlatform("windows")]
    internal sealed class SetUnixFileModeOperation : FileOperation, IExecutingOperation
    {
        private readonly UnixFileMode _mode;
        private UnixFileMode _previousMode;

        public SetUnixFileModeOperation(TxFile file, string path, UnixFileMode mode)
            : base(file, path)
        {
            _mode = mode;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public void Execute()
        {
            _previousMode = _file.TxFileSystem.FileSystem.File.GetUnixFileMode(_path);
            _file.TxFileSystem.FileSystem.File.SetUnixFileMode(_path, _mode);

            Journalize(this);
        }

        public override void Rollback()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                _file.TxFileSystem.FileSystem.File.SetUnixFileMode(_path, _previousMode);
            }

            Delete();
        }
    }
}
#endif
