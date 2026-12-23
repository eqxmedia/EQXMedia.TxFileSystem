using System.IO.Abstractions;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class OpenReadOperation : FileOperation, IReturningOperation<FileSystemStream>
    {
        public OpenReadOperation(TxFile file, string path)
            : base(file, path)
        {
        }

        public override OperationType OperationType => OperationType.Read;

        public FileSystemStream Execute()
        {
            Journalize(this);

            return _file.TxFileSystem.FileSystem.File.OpenRead(_path);
        }
    }
}
