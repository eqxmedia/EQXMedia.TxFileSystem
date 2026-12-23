using System;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class GetCreationTimeOperation : DirectoryOperation, IReturningOperation<DateTime>
    {
        private readonly bool _asUtc = false;

        public GetCreationTimeOperation(TxDirectory directory, string path)
            : base(directory, path)
        {
        }

        public GetCreationTimeOperation(TxDirectory directory, string path, bool asUtc)
            : this(directory, path)
        {
            _asUtc = asUtc;
        }

        public override OperationType OperationType => OperationType.Info;

        public DateTime Execute()
        {
            Journalize(this);

            if (_asUtc)
            {
                return _directory.TxFileSystem.FileSystem.Directory.GetCreationTimeUtc(_path);
            }

            return _directory.TxFileSystem.FileSystem.Directory.GetCreationTime(_path);
        }
    }
}
