using System;
using System.IO;
using global::EQXMedia.TxFileSystem.Abstractions;
using global::EQXMedia.TxFileSystem.Backups;
using Microsoft.Win32.SafeHandles;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal abstract class FileStreamBackupOperation : IBackupOperation
    {
        protected readonly TxFileStream _fileStream = null;
        protected readonly string _path = null;

        private string _backupPath;
        private readonly Guid _tempFileUuid;
        protected bool _existedBefore = false;
        protected FileMetadataSnapshot _metadataSnapshot = null;

        protected IntPtr _handle = IntPtr.Zero;
        protected SafeFileHandle _safeFileHandle = null;

        protected Stream _stream;

        protected FileStreamBackupOperation(TxFileStream fileStream, string path)
        {
            _fileStream = fileStream;
            _path = path;

            _tempFileUuid = Guid.NewGuid();
        }

        protected FileStreamBackupOperation(TxFileStream fileStream, IntPtr handle)
        {
            _fileStream = fileStream;
            _handle = handle;

            _tempFileUuid = Guid.NewGuid();
        }

        protected FileStreamBackupOperation(TxFileStream fileStream, SafeFileHandle safeFileHandle)
        {
            _fileStream = fileStream;
            _safeFileHandle = safeFileHandle;

            _tempFileUuid = Guid.NewGuid();
        }

        public string BackupPath
        {
            get
            {
                if (_backupPath != null)
                {
                    return _backupPath;
                }

                if (_path != null)
                {
                    var directoryName = _fileStream.TxFileSystem.FileSystem.FileInfo.New(_path).DirectoryName;
                    var separator = _fileStream.TxFileSystem.FileSystem.Path.DirectorySeparatorChar;
                    var backupDirectory = directoryName.EndsWith(separator.ToString(), StringComparison.Ordinal)
                        ? directoryName
                        : directoryName + separator;
                    _backupPath = backupDirectory + "temp_" + _tempFileUuid + "_" + _fileStream.TxFileSystem.FileSystem.FileInfo.New(_path).Name;
                }
                else
                {
                    _backupPath = _fileStream.TxFileSystem.FileSystem.Path.Combine(
                        _fileStream.TxFileSystem.FileSystem.Path.GetTempPath(),
                        "temp_" + _tempFileUuid + ".bak");
                }

                return _backupPath;
            }
        }

        public abstract OperationType OperationType { get; }

        public virtual void Backup()
        {
            if (!OperationBackupGuard.ShouldBackup(_fileStream.TxFileSystem.Journal, OperationType))
            {
                return;
            }

            if (_path != null)
            {
                _existedBefore = _fileStream.TxFileSystem.FileSystem.File.Exists(_path);
                if (_existedBefore && !_fileStream.TxFileSystem.FileSystem.File.Exists(BackupPath))
                {
                    _metadataSnapshot = FileMetadataSnapshot.Capture(_fileStream.TxFileSystem.FileSystem, _path);
                    _fileStream.TxFileSystem.FileSystem.File.Copy(_path, BackupPath);
                    FileMetadataSnapshot.ClearRestrictiveAttributes(_fileStream.TxFileSystem.FileSystem, BackupPath);
                }

                return;
            }

            if (_stream == null || !_stream.CanRead || !_stream.CanSeek)
            {
                return;
            }

            _existedBefore = true;

            var oldPosition = _stream.Position;
            var length = (int)_stream.Length;
            var data = new byte[length];
            _stream.Seek(0, SeekOrigin.Begin);

            var totalRead = 0;
            while (totalRead < length)
            {
                var bytesRead = _stream.Read(data, totalRead, length - totalRead);
                if (bytesRead == 0)
                {
                    break;
                }

                totalRead += bytesRead;
            }

            using (var backupFileStream = _fileStream.TxFileSystem.FileSystem.File.Create(BackupPath))
            {
                backupFileStream.Write(data, 0, totalRead);
                backupFileStream.Flush();
            }

            _stream.Seek(oldPosition, SeekOrigin.Begin);
        }

        public void Delete()
        {
            if (_backupPath != null && _fileStream.TxFileSystem.FileSystem.File.Exists(_backupPath))
            {
                FileMetadataSnapshot.ClearRestrictiveAttributes(_fileStream.TxFileSystem.FileSystem, _backupPath);
                _fileStream.TxFileSystem.FileSystem.File.Delete(_backupPath);
            }
        }

        public void Restore()
        {
            if (_existedBefore && _backupPath != null && _fileStream.TxFileSystem.FileSystem.File.Exists(_backupPath))
            {
                RestoreExistingFile();
            }
            else if (!_existedBefore && _path != null && _fileStream.TxFileSystem.FileSystem.File.Exists(_path))
            {
                RemoveCreatedFile();
            }

            Delete();
        }

        private void RestoreExistingFile()
        {
            var originalData = _fileStream.TxFileSystem.FileSystem.File.ReadAllBytes(_backupPath);

            if (!TryRestoreViaStream(originalData) && _path != null)
            {
                FileMetadataSnapshot.ClearRestrictiveAttributes(_fileStream.TxFileSystem.FileSystem, _path);
                _fileStream.TxFileSystem.FileSystem.File.Copy(_backupPath, _path, overwrite: true);
            }

            if (_path != null)
            {
                _metadataSnapshot?.Apply(_fileStream.TxFileSystem.FileSystem, _path);
            }
        }

        private bool TryRestoreViaStream(byte[] originalData)
        {
            if (_stream == null)
            {
                return false;
            }

            try
            {
                if (_stream.CanSeek && _stream.CanWrite)
                {
                    _stream.Seek(0, SeekOrigin.Begin);
                    _stream.SetLength(originalData.Length);
                    _stream.Write(originalData, 0, originalData.Length);
                    _stream.Flush();
                    return true;
                }
            }
            catch (ObjectDisposedException)
            {
                // Stream was already disposed before rollback; fall back to file copy.
            }

            return false;
        }

        private void RemoveCreatedFile()
        {
            if (_stream != null)
            {
                try
                {
                    _stream.Dispose();
                }
                catch (ObjectDisposedException)
                {
                    // Stream was already disposed before rollback.
                }
            }

            FileMetadataSnapshot.ClearRestrictiveAttributes(_fileStream.TxFileSystem.FileSystem, _path);
            _fileStream.TxFileSystem.FileSystem.File.Delete(_path);
        }
    }
}
