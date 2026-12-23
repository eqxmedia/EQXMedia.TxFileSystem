using System;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class SetLastWriteTimeOperation : FileOperation, IExecutingOperation
    {
        private readonly bool _asUtc = false;
        private readonly DateTime _lastWriteTime;
        private DateTime _previousLastWriteTimeUtc;
        private DateTime _previousLastWriteTime;

        public SetLastWriteTimeOperation(TxFile file, string path, DateTime lastWriteTime)
            : base(file, path)
        {
            _lastWriteTime = lastWriteTime;
        }

        public SetLastWriteTimeOperation(TxFile file, string path, DateTime lastWriteTime, bool asUtc)
            : this(file, path, lastWriteTime)
        {
            _asUtc = asUtc;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public void Execute()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                _previousLastWriteTimeUtc = _file.TxFileSystem.FileSystem.File.GetLastWriteTimeUtc(_path);
                _previousLastWriteTime = _file.TxFileSystem.FileSystem.File.GetLastWriteTime(_path);
            }

            if (_asUtc)
            {
                _file.TxFileSystem.FileSystem.File.SetLastWriteTimeUtc(_path, _lastWriteTime);
            }
            else
            {
                _file.TxFileSystem.FileSystem.File.SetLastWriteTime(_path, _lastWriteTime);
            }

            Journalize(this);
        }

        public override void Rollback()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                if (_asUtc)
                {
                    _file.TxFileSystem.FileSystem.File.SetLastWriteTimeUtc(_path, _previousLastWriteTimeUtc);
                }
                else
                {
                    _file.TxFileSystem.FileSystem.File.SetLastWriteTime(_path, _previousLastWriteTime);
                }
            }

            Delete();
        }
    }
}
