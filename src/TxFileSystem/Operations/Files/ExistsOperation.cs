using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class ExistsOperation : FileOperation, IReturningOperation<bool>
    {
        public ExistsOperation(TxFile file, string path)
            : base(file, path)
        {
        }

        public override OperationType OperationType => OperationType.Info;

        public bool Execute()
        {
            Journalize(this);

            return _file.TxFileSystem.FileSystem.File.Exists(_path);
        }
    }
}
