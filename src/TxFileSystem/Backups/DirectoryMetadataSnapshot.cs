using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Abstractions;
#if !NETFRAMEWORK && !NET5_0_OR_GREATER
using System.Runtime.InteropServices;
#endif
using System.Security.AccessControl;

namespace EQXMedia.TxFileSystem.Backups
{
    internal sealed class DirectoryMetadataSnapshot
    {
        private bool _hasAttributes;
        private FileAttributes _attributes;
        private DateTime _creationTimeUtc;
        private DateTime _lastWriteTimeUtc;
        private DateTime _lastAccessTimeUtc;
        private DirectorySecurity _accessControl;
#if NET7_0_OR_GREATER
        private bool _hasUnixFileMode;
        private UnixFileMode _unixFileMode;
#endif

        private DirectoryMetadataSnapshot()
        {
        }

        public static DirectoryMetadataSnapshot Capture(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.Directory.Exists(path))
            {
                return null;
            }

            var snapshot = new DirectoryMetadataSnapshot();
            snapshot.CaptureAttributes(fileSystem, path);
            snapshot.CaptureTimestamps(fileSystem, path);
            snapshot.CaptureAccessControl(fileSystem, path);
            snapshot.CaptureUnixFileMode(fileSystem, path);
            return snapshot;
        }

        public void Apply(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.Directory.Exists(path))
            {
                return;
            }

            ClearRestrictiveAttributes(fileSystem, path);
            ApplyTimestamps(fileSystem, path);
            ApplyAttributes(fileSystem, path);
            ApplyAccessControl(fileSystem, path);
            ApplyUnixFileMode(fileSystem, path);
        }

        public static void ClearRestrictiveAttributes(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.Directory.Exists(path))
            {
                return;
            }

            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
                var dirInfo = fileSystem.DirectoryInfo?.New(path);
                if (dirInfo == null)
                {
                    return;
                }

                var attributes = dirInfo.Attributes;
                var restrictive = FileAttributes.ReadOnly | FileAttributes.Hidden;
                if (attributes != (FileAttributes)(-1) && (attributes & restrictive) != 0)
                {
                    dirInfo.Attributes = attributes & ~restrictive;
                }
            });
        }

        public static void ClearRestrictiveAttributesRecursive(IFileSystem fileSystem, string rootPath)
        {
            if (fileSystem == null || string.IsNullOrEmpty(rootPath) || !fileSystem.Directory.Exists(rootPath))
            {
                return;
            }

            ClearRestrictiveAttributes(fileSystem, rootPath);

            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
                foreach (var filePath in fileSystem.Directory.GetFiles(rootPath, "*", SearchOption.TopDirectoryOnly))
                {
                    FileMetadataSnapshot.ClearRestrictiveAttributes(fileSystem, filePath);
                }

                foreach (var subDirPath in fileSystem.Directory.GetDirectories(rootPath, "*", SearchOption.TopDirectoryOnly))
                {
                    ClearRestrictiveAttributesRecursive(fileSystem, subDirPath);
                }
            });
        }

        private void CaptureAttributes(IFileSystem fileSystem, string path)
        {
            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
                var dirInfo = fileSystem.DirectoryInfo?.New(path);
                if (dirInfo != null)
                {
                    _attributes = dirInfo.Attributes;
                    _hasAttributes = _attributes != 0 && _attributes != (FileAttributes)(-1);
                }
            });
        }

        private void CaptureTimestamps(IFileSystem fileSystem, string path)
        {
            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
                _creationTimeUtc = fileSystem.Directory.GetCreationTimeUtc(path);
                _lastWriteTimeUtc = fileSystem.Directory.GetLastWriteTimeUtc(path);
                _lastAccessTimeUtc = fileSystem.Directory.GetLastAccessTimeUtc(path);
            });
        }

        private void CaptureAccessControl(IFileSystem fileSystem, string path)
        {
            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
#if NET5_0_OR_GREATER
                if (OperatingSystem.IsWindows())
                {
                    _accessControl = fileSystem.DirectoryInfo?.New(path)?.GetAccessControl();
                }
#elif !NETFRAMEWORK
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    _accessControl = fileSystem.DirectoryInfo?.New(path)?.GetAccessControl();
                }
#else
                _accessControl = fileSystem.DirectoryInfo?.New(path)?.GetAccessControl();
#endif
            });
        }

        private void CaptureUnixFileMode(IFileSystem fileSystem, string path)
        {
#if NET7_0_OR_GREATER
            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
                if (!OperatingSystem.IsWindows())
                {
                    _unixFileMode = fileSystem.File.GetUnixFileMode(path);
                    _hasUnixFileMode = _unixFileMode != UnixFileMode.None;
                }
            });
#endif
        }

        private void ApplyTimestamps(IFileSystem fileSystem, string path)
        {
            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
                if (_creationTimeUtc != default(DateTime))
                {
                    fileSystem.Directory.SetCreationTimeUtc(path, _creationTimeUtc);
                }

                if (_lastWriteTimeUtc != default(DateTime))
                {
                    fileSystem.Directory.SetLastWriteTimeUtc(path, _lastWriteTimeUtc);
                }

                if (_lastAccessTimeUtc != default(DateTime))
                {
                    fileSystem.Directory.SetLastAccessTimeUtc(path, _lastAccessTimeUtc);
                }
            });
        }

        private void ApplyAttributes(IFileSystem fileSystem, string path)
        {
            if (!_hasAttributes)
            {
                return;
            }

            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
                var dirInfo = fileSystem.DirectoryInfo?.New(path);
                if (dirInfo != null)
                {
                    dirInfo.Attributes = _attributes;
                }
            });
        }

        private void ApplyAccessControl(IFileSystem fileSystem, string path)
        {
            if (_accessControl == null)
            {
                return;
            }

            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
#if NET5_0_OR_GREATER
                if (OperatingSystem.IsWindows())
                {
                    fileSystem.DirectoryInfo?.New(path)?.SetAccessControl(_accessControl);
                }
#elif !NETFRAMEWORK
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    fileSystem.DirectoryInfo?.New(path)?.SetAccessControl(_accessControl);
                }
#else
                fileSystem.DirectoryInfo?.New(path)?.SetAccessControl(_accessControl);
#endif
            });
        }

        private void ApplyUnixFileMode(IFileSystem fileSystem, string path)
        {
#if NET7_0_OR_GREATER
            if (!_hasUnixFileMode)
            {
                return;
            }

            FileMetadataSnapshot.TryMetadataOperation(() =>
            {
                if (!OperatingSystem.IsWindows())
                {
                    fileSystem.File.SetUnixFileMode(path, _unixFileMode);
                }
            });
#endif
        }
    }

    internal sealed class DirectoryTreeMetadataSnapshot
    {
        private readonly DirectoryMetadataSnapshot _rootMetadata;
        private readonly List<KeyValuePair<string, FileMetadataSnapshot>> _fileMetadata;
        private readonly List<KeyValuePair<string, DirectoryTreeMetadataSnapshot>> _subDirectoryMetadata;

        private DirectoryTreeMetadataSnapshot(
            DirectoryMetadataSnapshot rootMetadata,
            List<KeyValuePair<string, FileMetadataSnapshot>> fileMetadata,
            List<KeyValuePair<string, DirectoryTreeMetadataSnapshot>> subDirectoryMetadata)
        {
            _rootMetadata = rootMetadata;
            _fileMetadata = fileMetadata;
            _subDirectoryMetadata = subDirectoryMetadata;
        }

        public static DirectoryTreeMetadataSnapshot Capture(IFileSystem fileSystem, string rootPath)
        {
            if (fileSystem == null || string.IsNullOrEmpty(rootPath) || !fileSystem.Directory.Exists(rootPath))
            {
                return null;
            }

            var rootMetadata = DirectoryMetadataSnapshot.Capture(fileSystem, rootPath);
            var files = new List<KeyValuePair<string, FileMetadataSnapshot>>();
            var subDirs = new List<KeyValuePair<string, DirectoryTreeMetadataSnapshot>>();

            foreach (var filePath in fileSystem.Directory.GetFiles(rootPath, "*", SearchOption.TopDirectoryOnly))
            {
                var fileName = fileSystem.Path.GetFileName(filePath);
                var fileSnapshot = FileMetadataSnapshot.Capture(fileSystem, filePath);
                if (fileSnapshot != null)
                {
                    files.Add(new KeyValuePair<string, FileMetadataSnapshot>(fileName, fileSnapshot));
                }
            }

            foreach (var subDirPath in fileSystem.Directory.GetDirectories(rootPath, "*", SearchOption.TopDirectoryOnly))
            {
                var subDirName = fileSystem.Path.GetFileName(subDirPath);
                var subDirSnapshot = Capture(fileSystem, subDirPath);
                if (subDirSnapshot != null)
                {
                    subDirs.Add(new KeyValuePair<string, DirectoryTreeMetadataSnapshot>(subDirName, subDirSnapshot));
                }
            }

            return new DirectoryTreeMetadataSnapshot(rootMetadata, files, subDirs);
        }

        public void Apply(IFileSystem fileSystem, string rootPath)
        {
            if (fileSystem == null || string.IsNullOrEmpty(rootPath) || !fileSystem.Directory.Exists(rootPath))
            {
                return;
            }

            foreach (var subDirEntry in _subDirectoryMetadata)
            {
                var subDirPath = fileSystem.Path.Combine(rootPath, subDirEntry.Key);
                subDirEntry.Value.Apply(fileSystem, subDirPath);
            }

            foreach (var fileEntry in _fileMetadata)
            {
                var filePath = fileSystem.Path.Combine(rootPath, fileEntry.Key);
                fileEntry.Value.Apply(fileSystem, filePath);
            }

            _rootMetadata?.Apply(fileSystem, rootPath);
        }
    }
}
