using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Backups;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class CopyOperation : FileOperation, IExecutingOperation
    {
        private readonly string _destPath = null;
        private readonly bool? _overwrite = null;
        private FileMetadataSnapshot _destMetadataSnapshot = null;

        public CopyOperation(TxFile file, string path, string destPath)
            : base(file, path)
        {
            _destPath = destPath;
        }

        public CopyOperation(TxFile file, string path, string destPath, bool overwrite)
            : base(file, path)
        {
            _destPath = destPath;
            _overwrite = overwrite;

            Backup();
        }

        public override OperationType OperationType => OperationType.Duplicate;

        public override void Backup()
        {
            base.Backup();

            if (!OperationBackupGuard.ShouldBackup(_file.TxFileSystem.Journal, OperationType))
            {
                return;
            }

            if (_destPath != null && _overwrite.HasValue && _overwrite.Value &&
                _file.TxFileSystem.FileSystem.File.Exists(_destPath))
            {
                var destBackupPath = _file.GetBackupPath(_destPath, _tempFileUuid);
                if (!_file.TxFileSystem.FileSystem.File.Exists(destBackupPath))
                {
                    _destMetadataSnapshot = FileMetadataSnapshot.Capture(_file.TxFileSystem.FileSystem, _destPath);
                    _file.TxFileSystem.FileSystem.File.Copy(_destPath, destBackupPath);
                    ClearReadOnlyAttribute(destBackupPath);
                }
            }
        }

        public override void Delete()
        {
            base.Delete();

            if (_destPath != null)
            {
                var destBackupPath = _file.GetBackupPath(_destPath, _tempFileUuid);
                if (_file.TxFileSystem.FileSystem.File.Exists(destBackupPath))
                {
                    ClearReadOnlyAttribute(destBackupPath);
                    _file.TxFileSystem.FileSystem.File.Delete(destBackupPath);
                }
            }
        }

        public void Execute()
        {
            try
            {
                if (!_overwrite.HasValue)
                {
                    _file.TxFileSystem.FileSystem.File.Copy(_path, _destPath);
                }
                else
                {
                    _file.TxFileSystem.FileSystem.File.Copy(_path, _destPath, _overwrite.Value);
                }

                Journalize(this);
            }
            catch
            {
                Delete();
                throw;
            }
        }

        public override void Rollback()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_destPath))
            {
                new DeleteOperation(_file, _destPath).Execute();
            }

            RestoreOverwrittenDestinationFile();
            Delete();
        }

        private void RestoreOverwrittenDestinationFile()
        {
            if (_destPath == null)
            {
                return;
            }

            var backupFile = _file.GetBackupPath(_destPath, _tempFileUuid);
            if (_overwrite.HasValue && _overwrite.Value && _file.TxFileSystem.FileSystem.File.Exists(backupFile))
            {
                ClearReadOnlyAttribute(_destPath);
                _file.TxFileSystem.FileSystem.File.Copy(backupFile, _destPath, overwrite: true);
                _destMetadataSnapshot?.Apply(_file.TxFileSystem.FileSystem, _destPath);
                ClearReadOnlyAttribute(backupFile);
                _file.TxFileSystem.FileSystem.File.Delete(backupFile);
            }
        }
    }
}
