using System.IO.Abstractions;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class OpenWriteOperation : FileOperation, IReturningOperation<FileSystemStream>
    {
        public OpenWriteOperation(TxFile file, string path)
            : base(file, path)
        {
        }

        public override OperationType OperationType => OperationType.Open;

        public FileSystemStream Execute()
        {
            Journalize(this);

            return _file.TxFileSystem.FileSystem.File.OpenWrite(_path);
        }
    }
}
