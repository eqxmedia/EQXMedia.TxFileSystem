using global::EQXMedia.TxFileSystem.Abstractions;
#if NET5_0_OR_GREATER
using global::EQXMedia.TxFileSystem.Backups;
#endif

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class MoveOperation : FileOperation, IExecutingOperation
    {
        private readonly string _destPath = null;
#if NET5_0_OR_GREATER
        private readonly bool? _overwrite;
        private FileMetadataSnapshot _destMetadataSnapshot = null;
#endif

        public MoveOperation(TxFile file, string path, string destPath)
            : base(file, path)
        {
            _destPath = destPath;
        }

#if NET5_0_OR_GREATER
        public MoveOperation(TxFile file, string path, string destPath, bool overwrite)
            : base(file, path)
        {
            _destPath = destPath;
            _overwrite = overwrite;

            Backup();
        }
#endif

        public override OperationType OperationType => OperationType.Move;

#if NET5_0_OR_GREATER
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
#endif

        public void Execute()
        {
            try
            {
#if NET5_0_OR_GREATER
                if (_overwrite.HasValue)
                {
                    _file.TxFileSystem.FileSystem.File.Move(_path, _destPath, _overwrite.Value);
                    Journalize(this);

                    return;
                }
#endif
                _file.TxFileSystem.FileSystem.File.Move(_path, _destPath);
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
                new MoveOperation(_file, _destPath, _path).Execute();
            }

#if NET5_0_OR_GREATER
            RestoreOverwrittenDestinationFile();
#endif
            Delete();
        }

#if NET5_0_OR_GREATER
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
#endif
    }
}
