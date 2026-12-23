using System;
using System.IO;
using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Backups;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal abstract class FileBackupOperation : IBackupOperation
    {
        protected readonly TxFile _file = null;
        protected readonly Guid _tempFileUuid;
        protected bool _existedBefore = false;
        protected bool _isBackedUp = false;
        protected FileMetadataSnapshot _metadataSnapshot = null;

        protected FileBackupOperation(TxFile file, string path)
        {
            _file = file;
            _tempFileUuid = Guid.NewGuid();

            Path = path;
        }

        public string BackupPath
        {
            get
            {
                return _file.GetBackupPath(Path, _tempFileUuid);
            }
        }

        public string Path { get; private set; }

        public abstract OperationType OperationType { get; }

        public virtual void Backup()
        {
            if (!OperationBackupGuard.ShouldBackup(_file.TxFileSystem.Journal, OperationType))
            {
                return;
            }

            _existedBefore = _file.TxFileSystem.FileSystem.File.Exists(Path);

            if (_existedBefore && !_file.TxFileSystem.FileSystem.File.Exists(BackupPath))
            {
                _metadataSnapshot = FileMetadataSnapshot.Capture(_file.TxFileSystem.FileSystem, Path);
                _file.TxFileSystem.FileSystem.File.Copy(Path, BackupPath);
                ClearReadOnlyAttribute(BackupPath);
                _isBackedUp = true;
            }
        }

        public virtual void Delete()
        {
            if (_isBackedUp && Path != null && _file.TxFileSystem.FileSystem.File.Exists(BackupPath))
            {
                ClearReadOnlyAttribute(BackupPath);
                _file.TxFileSystem.FileSystem.File.Delete(BackupPath);
            }
        }

        public virtual void Restore()
        {
            if (_existedBefore && _file.TxFileSystem.FileSystem.File.Exists(BackupPath))
            {
                ClearReadOnlyAttribute(Path);
                _file.TxFileSystem.FileSystem.File.Copy(BackupPath, Path, overwrite: true);
                _metadataSnapshot?.Apply(_file.TxFileSystem.FileSystem, Path);
            }
            else if (!_existedBefore && Path != null && _file.TxFileSystem.FileSystem.File.Exists(Path))
            {
                ClearReadOnlyAttribute(Path);
                _file.TxFileSystem.FileSystem.File.Delete(Path);
            }

            Delete();
        }

        protected void ClearReadOnlyAttribute(string filePath)
        {
            FileMetadataSnapshot.ClearRestrictiveAttributes(_file.TxFileSystem.FileSystem, filePath);
        }
    }
}
