using System;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class SetLastAccessTimeOperation : FileOperation, IExecutingOperation
    {
        private readonly bool _asUtc = false;
        private readonly DateTime _lastAccessTime;
        private DateTime _previousLastAccessTimeUtc;
        private DateTime _previousLastAccessTime;

        public SetLastAccessTimeOperation(TxFile file, string path, DateTime lastAccessTime)
            : base(file, path)
        {
            _lastAccessTime = lastAccessTime;
        }

        public SetLastAccessTimeOperation(TxFile file, string path, DateTime lastAccessTime, bool asUtc)
            : this(file, path, lastAccessTime)
        {
            _asUtc = asUtc;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public void Execute()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                _previousLastAccessTimeUtc = _file.TxFileSystem.FileSystem.File.GetLastAccessTimeUtc(_path);
                _previousLastAccessTime = _file.TxFileSystem.FileSystem.File.GetLastAccessTime(_path);
            }

            if (_asUtc)
            {
                _file.TxFileSystem.FileSystem.File.SetLastAccessTimeUtc(_path, _lastAccessTime);
            }
            else
            {
                _file.TxFileSystem.FileSystem.File.SetLastAccessTime(_path, _lastAccessTime);
            }

            Journalize(this);
        }

        public override void Rollback()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                if (_asUtc)
                {
                    _file.TxFileSystem.FileSystem.File.SetLastAccessTimeUtc(_path, _previousLastAccessTimeUtc);
                }
                else
                {
                    _file.TxFileSystem.FileSystem.File.SetLastAccessTime(_path, _previousLastAccessTime);
                }
            }

            Delete();
        }
    }
}
