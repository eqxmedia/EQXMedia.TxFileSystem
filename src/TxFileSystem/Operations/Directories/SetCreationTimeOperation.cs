using System;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class SetCreationTimeOperation : DirectoryOperation, IExecutingOperation
    {
        private readonly bool _asUtc = false;
        private readonly DateTime _creationTime;
        private DateTime _oldCreationTimeUtc;
        private DateTime _oldCreationTime;

        public SetCreationTimeOperation(TxDirectory directory, string path, DateTime creationTime)
            : base(directory, path)
        {
            _creationTime = creationTime;
        }

        public SetCreationTimeOperation(TxDirectory directory, string path, DateTime creationTime, bool asUtc)
            : this(directory, path, creationTime)
        {
            _asUtc = asUtc;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public override void Backup()
        {
            _oldCreationTimeUtc = _directory.TxFileSystem.FileSystem.Directory.GetCreationTimeUtc(Path);
            _oldCreationTime = _directory.TxFileSystem.FileSystem.Directory.GetCreationTime(Path);
        }

        public void Execute()
        {
            if (_asUtc)
            {
                _directory.TxFileSystem.FileSystem.Directory.SetCreationTimeUtc(_path, _creationTime);
            }
            else
            {
                _directory.TxFileSystem.FileSystem.Directory.SetCreationTime(_path, _creationTime);
            }

            Journalize(this);
        }

        public override void Restore()
        {
            if (_asUtc)
            {
                _directory.TxFileSystem.FileSystem.Directory.SetCreationTimeUtc(_path, _oldCreationTimeUtc);
            }
            else
            {
                _directory.TxFileSystem.FileSystem.Directory.SetCreationTime(_path, _oldCreationTime);
            }

            Delete();
        }
    }
}
