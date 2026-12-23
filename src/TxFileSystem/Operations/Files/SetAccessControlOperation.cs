using System.IO.Abstractions;
#if SUPPORTED_OS_PLATFORM
using System.Runtime.Versioning;
#endif
using System.Security.AccessControl;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
#if SUPPORTED_OS_PLATFORM
    [SupportedOSPlatform("windows")]
#endif
    internal sealed class SetAccessControlOperation : FileOperation, IExecutingOperation
    {
        private readonly FileSecurity _fileSecurity;
        private FileSecurity _previousFileSecurity;

        public SetAccessControlOperation(TxFile file, string path, FileSecurity fileSecurity)
            : base(file, path)
        {
            _fileSecurity = fileSecurity;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public void Execute()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                _previousFileSecurity = _file.TxFileSystem.FileSystem.FileInfo.New(_path).GetAccessControl();
            }

            _file.TxFileSystem.FileSystem.FileInfo.New(_path).SetAccessControl(_fileSecurity);
            Journalize(this);
        }

        public override void Rollback()
        {
            if (_previousFileSecurity != null && _file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                _file.TxFileSystem.FileSystem.FileInfo.New(_path).SetAccessControl(_previousFileSecurity);
            }

            Delete();
        }
    }
}
