using global::EQXMedia.TxFileSystem.Abstractions;
using System.IO.Abstractions;

#if NET6_0_OR_GREATER
namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class CreateSymbolicLinkOperation : DirectoryOperation, IReturningOperation<IFileSystemInfo>
    {
        private readonly string _pathToTarget;

        public CreateSymbolicLinkOperation(TxDirectory directory, string path, string pathToTarget)
            : base(directory, path)
        {
            _pathToTarget = pathToTarget;
        }

        public override OperationType OperationType => OperationType.Create;

        public IFileSystemInfo Execute()
        {
            var result = _directory.TxFileSystem.FileSystem.Directory.CreateSymbolicLink(_path, _pathToTarget);
            Journalize(this);

            return result;
        }

        public override void Restore()
        {
            if (_directory.TxFileSystem.FileSystem.Directory.Exists(_path))
            {
                new DeleteOperation(_directory, _path).Execute();
            }

            Delete();
        }
    }
}
#endif
