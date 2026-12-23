using global::EQXMedia.TxFileSystem.Abstractions;
using System.IO.Abstractions;

#if NET6_0_OR_GREATER
namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class ResolveLinkTargetOperation : FileOperation, IReturningOperation<IFileSystemInfo>
    {
        private readonly bool _returnFinalTarget;

        public ResolveLinkTargetOperation(TxFile file, string linkPath, bool returnFinalTarget)
            : base(file, linkPath)
        {
            _returnFinalTarget = returnFinalTarget;
        }

        public override OperationType OperationType => OperationType.Info;

        public IFileSystemInfo Execute()
        {
            return _file.TxFileSystem.FileSystem.File.ResolveLinkTarget(_path, _returnFinalTarget);
        }
    }
}
#endif
