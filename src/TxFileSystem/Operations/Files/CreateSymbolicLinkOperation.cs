using global::EQXMedia.TxFileSystem.Abstractions;
using System.IO.Abstractions;

#if NET6_0_OR_GREATER
namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class CreateSymbolicLinkOperation : FileOperation, IReturningOperation<IFileSystemInfo>
    {
        private readonly string _pathToTarget;

        public CreateSymbolicLinkOperation(TxFile file, string path, string pathToTarget)
            : base(file, path)
        {
            _pathToTarget = pathToTarget;
        }

        public override OperationType OperationType => OperationType.Create;

        public IFileSystemInfo Execute()
        {
            var result = _file.TxFileSystem.FileSystem.File.CreateSymbolicLink(_path, _pathToTarget);
            Journalize(this);

            return result;
        }

        public override void Rollback()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                new DeleteOperation(_file, _path).Execute();
            }

            Delete();
        }
    }
}
#endif
