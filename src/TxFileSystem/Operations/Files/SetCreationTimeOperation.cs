using System;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class SetCreationTimeOperation : FileOperation, IExecutingOperation
    {
        private readonly bool _asUtc = false;
        private readonly DateTime _creationTime;
        private DateTime _previousCreationTimeUtc;
        private DateTime _previousCreationTime;

        public SetCreationTimeOperation(TxFile file, string path, DateTime creationTime)
            : base(file, path)
        {
            _creationTime = creationTime;
        }

        public SetCreationTimeOperation(TxFile file, string path, DateTime creationTime, bool asUtc)
            : this(file, path, creationTime)
        {
            _asUtc = asUtc;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public void Execute()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                _previousCreationTimeUtc = _file.TxFileSystem.FileSystem.File.GetCreationTimeUtc(_path);
                _previousCreationTime = _file.TxFileSystem.FileSystem.File.GetCreationTime(_path);
            }

            if (_asUtc)
            {
                _file.TxFileSystem.FileSystem.File.SetCreationTimeUtc(_path, _creationTime);
            }
            else
            {
                _file.TxFileSystem.FileSystem.File.SetCreationTime(_path, _creationTime);
            }

            Journalize(this);
        }

        public override void Rollback()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                if (_asUtc)
                {
                    _file.TxFileSystem.FileSystem.File.SetCreationTimeUtc(_path, _previousCreationTimeUtc);
                }
                else
                {
                    _file.TxFileSystem.FileSystem.File.SetCreationTime(_path, _previousCreationTime);
                }
            }

            Delete();
        }
    }
}
