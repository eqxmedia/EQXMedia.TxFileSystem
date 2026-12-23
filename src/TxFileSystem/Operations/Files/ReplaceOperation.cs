using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Backups;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal class ReplaceOperation : FileOperation, IExecutingOperation
    {
        private readonly string _destPath = null;
        private readonly string _destBackupFileName = null;
        private readonly bool? _ignoreMetadataErrors = null;
        private bool _destExistedBefore = false;
        private bool _destBackupFileExistedBefore = false;
        private FileMetadataSnapshot _destMetadataSnapshot = null;
        private FileMetadataSnapshot _destBackupFileMetadataSnapshot = null;

        public ReplaceOperation(TxFile file, string path, string destPath, string destPathBackupFileName)
            : base(file, path)
        {
            _destPath = destPath;
            _destBackupFileName = destPathBackupFileName;

            BackupDestinationFiles();
        }

        public ReplaceOperation(TxFile file, string path, string destPath, string destPathBackupFileName,
            bool ignoreMetadataErrors)
            : this(file, path, destPath, destPathBackupFileName)
        {
            _ignoreMetadataErrors = ignoreMetadataErrors;
        }

        public override OperationType OperationType => OperationType.Modify;

        private void BackupDestinationFiles()
        {
            if (!OperationBackupGuard.ShouldBackup(_file.TxFileSystem.Journal, OperationType))
            {
                return;
            }

            if (_destPath != null)
            {
                _destExistedBefore = _file.TxFileSystem.FileSystem.File.Exists(_destPath);
                if (_destExistedBefore)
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

            if (_destBackupFileName != null)
            {
                _destBackupFileExistedBefore = _file.TxFileSystem.FileSystem.File.Exists(_destBackupFileName);
                if (_destBackupFileExistedBefore)
                {
                    var preExistingBackupPath = _file.GetBackupPath(_destBackupFileName, _tempFileUuid);
                    if (!_file.TxFileSystem.FileSystem.File.Exists(preExistingBackupPath))
                    {
                        _destBackupFileMetadataSnapshot = FileMetadataSnapshot.Capture(_file.TxFileSystem.FileSystem, _destBackupFileName);
                        _file.TxFileSystem.FileSystem.File.Copy(_destBackupFileName, preExistingBackupPath);
                        ClearReadOnlyAttribute(preExistingBackupPath);
                    }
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

            if (_destBackupFileName != null)
            {
                var preExistingBackupPath = _file.GetBackupPath(_destBackupFileName, _tempFileUuid);
                if (_file.TxFileSystem.FileSystem.File.Exists(preExistingBackupPath))
                {
                    ClearReadOnlyAttribute(preExistingBackupPath);
                    _file.TxFileSystem.FileSystem.File.Delete(preExistingBackupPath);
                }
            }
        }

        public void Execute()
        {
            try
            {
                if (!_ignoreMetadataErrors.HasValue)
                {
                    _file.TxFileSystem.FileSystem.File.Replace(_path, _destPath, _destBackupFileName);
                }
                else
                {
                    _file.TxFileSystem.FileSystem.File.Replace(_path, _destPath, _destBackupFileName, _ignoreMetadataErrors.Value);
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
            RestoreSourceFile();
            RestoreDestinationFile();
            RestorePreExistingBackupFile();
            Delete();
        }

        private void RestoreSourceFile()
        {
            if (_existedBefore && _file.TxFileSystem.FileSystem.File.Exists(BackupPath))
            {
                ClearReadOnlyAttribute(_path);
                _file.TxFileSystem.FileSystem.File.Copy(BackupPath, _path, overwrite: true);
                _metadataSnapshot?.Apply(_file.TxFileSystem.FileSystem, _path);
            }
            else if (_destPath != null && _file.TxFileSystem.FileSystem.File.Exists(_destPath))
            {
                new MoveOperation(_file, _destPath, _path).Execute();
            }
        }

        private void RestoreDestinationFile()
        {
            if (_destPath == null)
            {
                return;
            }

            var destBackupPath = _file.GetBackupPath(_destPath, _tempFileUuid);
            if (_destExistedBefore && _file.TxFileSystem.FileSystem.File.Exists(destBackupPath))
            {
                ClearReadOnlyAttribute(_destPath);
                _file.TxFileSystem.FileSystem.File.Copy(destBackupPath, _destPath, overwrite: true);
                _destMetadataSnapshot?.Apply(_file.TxFileSystem.FileSystem, _destPath);
            }
            else if (!_destExistedBefore && _file.TxFileSystem.FileSystem.File.Exists(_destPath))
            {
                ClearReadOnlyAttribute(_destPath);
                _file.TxFileSystem.FileSystem.File.Delete(_destPath);
            }
        }

        private void RestorePreExistingBackupFile()
        {
            if (_destBackupFileName == null)
            {
                return;
            }

            var preExistingBackupPath = _file.GetBackupPath(_destBackupFileName, _tempFileUuid);
            if (_destBackupFileExistedBefore && _file.TxFileSystem.FileSystem.File.Exists(preExistingBackupPath))
            {
                ClearReadOnlyAttribute(_destBackupFileName);
                _file.TxFileSystem.FileSystem.File.Copy(preExistingBackupPath, _destBackupFileName, overwrite: true);
                _destBackupFileMetadataSnapshot?.Apply(_file.TxFileSystem.FileSystem, _destBackupFileName);
            }
            else if (!_destBackupFileExistedBefore && _file.TxFileSystem.FileSystem.File.Exists(_destBackupFileName))
            {
                ClearReadOnlyAttribute(_destBackupFileName);
                _file.TxFileSystem.FileSystem.File.Delete(_destBackupFileName);
            }
        }
    }
}
