using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class GetLogicalDrivesOperation : DirectoryOperation, IReturningOperation<string[]>
    {
        public GetLogicalDrivesOperation(TxDirectory directory)
            : base(directory)
        {
        }

        public override OperationType OperationType => OperationType.Info;

        public string[] Execute()
        {
            Journalize(this);

            return _directory.TxFileSystem.FileSystem.Directory.GetLogicalDrives();
        }
    }
}
