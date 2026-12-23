using global::EQXMedia.TxFileSystem.Abstractions;
using System.IO.Abstractions;

#if NET6_0_OR_GREATER
namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class ResolveLinkTargetOperation : DirectoryOperation, IReturningOperation<IFileSystemInfo>
    {
        private readonly bool _returnFinalTarget;

        public ResolveLinkTargetOperation(TxDirectory directory, string linkPath, bool returnFinalTarget)
            : base(directory, linkPath)
        {
            _returnFinalTarget = returnFinalTarget;
        }

        public override OperationType OperationType => OperationType.Info;

        public IFileSystemInfo Execute()
        {
            return _directory.TxFileSystem.FileSystem.Directory.ResolveLinkTarget(_path, _returnFinalTarget);
        }
    }
}
#endif
