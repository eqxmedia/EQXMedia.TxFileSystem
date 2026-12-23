using System;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class SetLastWriteTimeOperation : DirectoryOperation, IExecutingOperation
    {
        private readonly bool _asUtc = false;
        private readonly DateTime _lastWriteTime;
        private DateTime _oldLastWriteTimeUtc;
        private DateTime _oldLastWriteTime;

        public SetLastWriteTimeOperation(TxDirectory directory, string path, DateTime lastWriteTime)
            : base(directory, path)
        {
            _lastWriteTime = lastWriteTime;
        }

        public SetLastWriteTimeOperation(TxDirectory directory, string path, DateTime lastWriteTime, bool asUtc)
            : this(directory, path, lastWriteTime)
        {
            _asUtc = asUtc;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public override void Backup()
        {
            _oldLastWriteTimeUtc = _directory.TxFileSystem.FileSystem.Directory.GetLastWriteTimeUtc(Path);
            _oldLastWriteTime = _directory.TxFileSystem.FileSystem.Directory.GetLastWriteTime(Path);
        }

        public void Execute()
        {
            if (_asUtc)
            {
                _directory.TxFileSystem.FileSystem.Directory.SetLastWriteTimeUtc(_path, _lastWriteTime);
            }
            else
            {
                _directory.TxFileSystem.FileSystem.Directory.SetLastWriteTime(_path, _lastWriteTime);
            }

            Journalize(this);
        }

        public override void Restore()
        {
            if (_asUtc)
            {
                _directory.TxFileSystem.FileSystem.Directory.SetLastWriteTimeUtc(_path, _oldLastWriteTimeUtc);
            }
            else
            {
                _directory.TxFileSystem.FileSystem.Directory.SetLastWriteTime(_path, _oldLastWriteTime);
            }

            Delete();
        }
    }
}
