using System.IO.Abstractions;
#if SUPPORTED_OS_PLATFORM
using System.Runtime.Versioning;
#endif
using System.Security.AccessControl;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
#if SUPPORTED_OS_PLATFORM
    [SupportedOSPlatform("windows")]
#endif
    internal sealed class SetAccessControlOperation : DirectoryOperation, IExecutingOperation
    {
        private readonly DirectorySecurity _directorySecurity;
        private DirectorySecurity _previousDirectorySecurity;

        public SetAccessControlOperation(TxDirectory directory, string path, DirectorySecurity directorySecurity)
            : base(directory, path)
        {
            _directorySecurity = directorySecurity;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public void Execute()
        {
            if (_directory.TxFileSystem.FileSystem.Directory.Exists(_path))
            {
                _previousDirectorySecurity = _directory.TxFileSystem.FileSystem.DirectoryInfo.New(_path).GetAccessControl();
            }

            _directory.TxFileSystem.FileSystem.DirectoryInfo.New(_path).SetAccessControl(_directorySecurity);
            Journalize(this);
        }

        public override void Restore()
        {
            if (_previousDirectorySecurity != null && _directory.TxFileSystem.FileSystem.Directory.Exists(_path))
            {
                _directory.TxFileSystem.FileSystem.DirectoryInfo.New(_path).SetAccessControl(_previousDirectorySecurity);
            }

            Delete();
        }
    }
}
