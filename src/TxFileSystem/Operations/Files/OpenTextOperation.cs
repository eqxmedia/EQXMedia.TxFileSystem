using System.IO;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class OpenTextOperation : FileOperation, IReturningOperation<StreamReader>
    {
        public OpenTextOperation(TxFile file, string path)
            : base(file, path)
        {
        }

        public override OperationType OperationType => OperationType.Read;

        public StreamReader Execute()
        {
            Journalize(this);

            return _file.TxFileSystem.FileSystem.File.OpenText(_path);
        }
    }
}
