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
    internal sealed class GetAccessControlOperation : FileOperation, IReturningOperation<FileSecurity>
    {
        private readonly AccessControlSections? _includeSections = null;

        public GetAccessControlOperation(TxFile file, string path)
            : base(file, path)
        {
        }

        public GetAccessControlOperation(TxFile file, string path, AccessControlSections includeSections)
            : this(file, path)
        {
            _includeSections = includeSections;
        }

        public override OperationType OperationType => OperationType.Info;

        public FileSecurity Execute()
        {
            Journalize(this);

            if (_includeSections.HasValue)
            {
                return _file.TxFileSystem.FileSystem.FileInfo.New(_path).GetAccessControl(_includeSections.Value);
            }

            return _file.TxFileSystem.FileSystem.FileInfo.New(_path).GetAccessControl();
        }
    }
}
