using System;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class SetLastAccessTimeOperation : DirectoryOperation, IExecutingOperation
    {
        private readonly bool _asUtc = false;
        private readonly DateTime _lastAccessTime;
        private DateTime _oldLastAccessTimeUtc;
        private DateTime _oldLastAccessTime;

        public SetLastAccessTimeOperation(TxDirectory directory, string path, DateTime lastAcccesTime)
            : base(directory, path)
        {
            _lastAccessTime = lastAcccesTime;
        }

        public SetLastAccessTimeOperation(TxDirectory directory, string path, DateTime lastAccessTime, bool asUtc)
            : this(directory, path, lastAccessTime)
        {
            _asUtc = asUtc;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public override void Backup()
        {
            _oldLastAccessTimeUtc = _directory.TxFileSystem.FileSystem.Directory.GetLastAccessTimeUtc(Path);
            _oldLastAccessTime = _directory.TxFileSystem.FileSystem.Directory.GetLastAccessTime(Path);
        }

        public void Execute()
        {
            if (_asUtc)
            {
                _directory.TxFileSystem.FileSystem.Directory.SetLastAccessTimeUtc(_path, _lastAccessTime);
            }
            else
            {
                _directory.TxFileSystem.FileSystem.Directory.SetLastAccessTime(_path, _lastAccessTime);
            }

            Journalize(this);
        }

        public override void Restore()
        {
            if (_asUtc)
            {
                _directory.TxFileSystem.FileSystem.Directory.SetLastAccessTimeUtc(_path, _oldLastAccessTimeUtc);
            }
            else
            {
                _directory.TxFileSystem.FileSystem.Directory.SetLastAccessTime(_path, _oldLastAccessTime);
            }

            Delete();
        }
    }
}
