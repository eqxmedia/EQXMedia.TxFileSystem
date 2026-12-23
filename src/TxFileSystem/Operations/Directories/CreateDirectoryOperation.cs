using System;
using System.IO;
using System.IO.Abstractions;
using System.Security.AccessControl;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class CreateDirectoryOperation : DirectoryOperation, IReturningOperation<IDirectoryInfo>
    {
        private readonly DirectorySecurity _directorySecurity = null;
#if NET7_0_OR_GREATER
        private readonly UnixFileMode? _unixCreateMode = null;
#endif
        private bool _alreadyExisted = false;
        private string _firstCreatedAncestor = null;

        public CreateDirectoryOperation(TxDirectory directory, string path)
            : base(directory, path)
        {
        }

        public CreateDirectoryOperation(TxDirectory directory, string path, DirectorySecurity directorySecurity)
            : this(directory, path)
        {
            _directorySecurity = directorySecurity;
        }

#if NET7_0_OR_GREATER
        public CreateDirectoryOperation(TxDirectory directory, string path, UnixFileMode unixCreateMode)
            : this(directory, path)
        {
            _unixCreateMode = unixCreateMode;
        }
#endif

        public override OperationType OperationType => OperationType.Create;

        public IDirectoryInfo Execute()
        {
            if (_directory.TxFileSystem.FileSystem.Directory.Exists(_path))
            {
                _alreadyExisted = true;
            }
            else
            {
                _firstCreatedAncestor = FindFirstNonExistentAncestor(_path);
            }

            IDirectoryInfo result;
            if (_directorySecurity != null)
            {
#if NET5_0_OR_GREATER
                if (!OperatingSystem.IsWindows())
                {
                    throw new PlatformNotSupportedException();
                }
#endif
                var directoryInfo = _directory.TxFileSystem.FileSystem.DirectoryInfo.New(_path);
                directoryInfo.Create(_directorySecurity);

                result = directoryInfo;
            }
#if NET7_0_OR_GREATER
            else if (_unixCreateMode.HasValue)
            {
                result = _directory.TxFileSystem.FileSystem.Directory.CreateDirectory(_path, _unixCreateMode.Value);
            }
#endif
            else
            {
                result = _directory.TxFileSystem.FileSystem.Directory.CreateDirectory(_path);
            }

            Journalize(this);

            return result;
        }

        public override void Restore()
        {
            if (!_alreadyExisted)
            {
                var pathToDelete = _firstCreatedAncestor ?? _path;
                if (pathToDelete != null && _directory.TxFileSystem.FileSystem.Directory.Exists(pathToDelete))
                {
                    new DeleteOperation(_directory, pathToDelete, recursive: true).Execute();
                }
            }

            Delete();
        }

        private string FindFirstNonExistentAncestor(string path)
        {
            if (string.IsNullOrEmpty(path) || _directory.TxFileSystem.FileSystem.Path == null)
            {
                return path;
            }

            var current = _directory.TxFileSystem.FileSystem.Path.GetFullPath(path);
            string highestMissing = current;

            while (!string.IsNullOrEmpty(current))
            {
                if (_directory.TxFileSystem.FileSystem.Directory.Exists(current))
                {
                    break;
                }

                highestMissing = current;

                var parent = _directory.TxFileSystem.FileSystem.Path.GetDirectoryName(current);
                if (string.IsNullOrEmpty(parent) || parent == current)
                {
                    break;
                }

                current = parent;
            }

            return highestMissing;
        }
    }
}
