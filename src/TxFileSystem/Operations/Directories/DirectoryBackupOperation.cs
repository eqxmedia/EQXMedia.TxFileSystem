using System;
using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Backups;
using global::EQXMedia.TxFileSystem.IO.Extensions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal abstract class DirectoryBackupOperation : IBackupOperation
    {
        protected TxDirectory _directory;
        private readonly Guid _tempFileUuid;
        protected DirectoryTreeMetadataSnapshot _treeMetadataSnapshot = null;

        protected DirectoryBackupOperation(TxDirectory directory, string path)
        {
            _directory = directory;
            _tempFileUuid = Guid.NewGuid();

            Path = path;
        }

        public string BackupPath
        {
            get
            {
                if (Path == null)
                {
                    return null;
                }

                var parent = _directory.FileSystem.DirectoryInfo?.New(Path)?.Parent;
                if (parent == null)
                {
                    return null;
                }

                var separator = _directory.FileSystem.Path.DirectorySeparatorChar;
                var parentDirectory = parent.FullName.EndsWith(separator.ToString(), StringComparison.Ordinal)
                    ? parent.FullName
                    : parent.FullName + separator;
                var backupDir = parentDirectory + "tempdir_" + _tempFileUuid + "_" + _directory.FileSystem
                    .FileInfo.New(Path).Name;

                return backupDir;
            }
        }

        public bool IsBackedUp { get; private set; } = false;

        public abstract OperationType OperationType { get; }

        public string Path { get; private set; }

        public virtual void Backup()
        {
            if (Path == null || !OperationBackupGuard.ShouldBackup(_directory.TxFileSystem.Journal, OperationType))
            {
                return;
            }

            if (_directory.TxFileSystem.FileSystem.Directory.Exists(Path))
            {
                _treeMetadataSnapshot = DirectoryTreeMetadataSnapshot.Capture(_directory.TxFileSystem.FileSystem, Path);
                _directory.CopyRecursive(Path, BackupPath, preserveProperties: false);
            }

            IsBackedUp = true;
        }

        public virtual void Delete()
        {
            if (!IsBackedUp || Path == null)
            {
                return;
            }

            var backupPath = BackupPath;
            if (backupPath != null && _directory.TxFileSystem.FileSystem.Directory.Exists(backupPath))
            {
                DirectoryMetadataSnapshot.ClearRestrictiveAttributesRecursive(_directory.TxFileSystem.FileSystem, backupPath);
                _directory.TxFileSystem.FileSystem.Directory.Delete(backupPath, recursive: true);
            }
        }

        public virtual void Restore()
        {
            if (Path != null)
            {
                var backupPath = BackupPath;
                if (backupPath != null && _directory.TxFileSystem.FileSystem.Directory.Exists(backupPath))
                {
                    DirectoryMetadataSnapshot.ClearRestrictiveAttributesRecursive(_directory.TxFileSystem.FileSystem, Path);
                    _directory.CopyRecursive(backupPath, Path, preserveProperties: false);
                    _treeMetadataSnapshot?.Apply(_directory.TxFileSystem.FileSystem, Path);
                }
            }

            Delete();
        }
    }
}
