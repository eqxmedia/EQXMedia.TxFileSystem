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
    internal sealed class GetAccessControlOperation : DirectoryOperation, IReturningOperation<DirectorySecurity>
    {
        private readonly AccessControlSections? _includeSections;

        public GetAccessControlOperation(TxDirectory directory, string path)
            : base(directory, path)
        {
        }

        public GetAccessControlOperation(TxDirectory directory, string path,
            AccessControlSections includeSections)
            : this(directory, path)
        {
            _includeSections = includeSections;
        }

        public override OperationType OperationType => OperationType.Info;

        public DirectorySecurity Execute()
        {
            Journalize(this);

            if (_includeSections.HasValue)
            {
                return _directory.TxFileSystem.FileSystem.DirectoryInfo.New(_path).GetAccessControl(_includeSections.Value);
            }

            return _directory.TxFileSystem.FileSystem.DirectoryInfo.New(_path).GetAccessControl();
        }
    }
}
