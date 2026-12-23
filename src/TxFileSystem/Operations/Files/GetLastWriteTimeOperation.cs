using System;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class GetLastWriteTimeOperation : FileOperation, IReturningOperation<DateTime>
    {
        private readonly bool _asUtc;

        public GetLastWriteTimeOperation(TxFile file, string path, bool asUtc = false)
            : base(file, path)
        {
            _asUtc = asUtc;
        }

        public override OperationType OperationType => OperationType.Info;

        public DateTime Execute()
        {
            Journalize(this);

            if (_asUtc)
            {
                return _file.TxFileSystem.FileSystem.File.GetLastWriteTimeUtc(_path);
            }

            return _file.TxFileSystem.FileSystem.File.GetLastWriteTime(_path);
        }
    }
}
