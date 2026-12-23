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
        private readonly bool _hasAttributes;
        private readonly FileAttributes _attributes;
        private readonly DateTime _creationTimeUtc;
        private readonly DateTime _lastWriteTimeUtc;
        private readonly DateTime _lastAccessTimeUtc;
        private readonly DirectorySecurity _accessControl;
#if NET7_0_OR_GREATER
        private readonly bool _hasUnixFileMode;
        private readonly UnixFileMode _unixFileMode;
#endif

        private DirectoryMetadataSnapshot(
            bool hasAttributes,
            FileAttributes attributes,
            DateTime creationTimeUtc,
            DateTime lastWriteTimeUtc,
            DateTime lastAccessTimeUtc,
            DirectorySecurity accessControl
#if NET7_0_OR_GREATER
            , bool hasUnixFileMode,
            UnixFileMode unixFileMode
#endif
            )
        {
            _hasAttributes = hasAttributes;
            _attributes = attributes;
            _creationTimeUtc = creationTimeUtc;
            _lastWriteTimeUtc = lastWriteTimeUtc;
            _lastAccessTimeUtc = lastAccessTimeUtc;
            _accessControl = accessControl;
#if NET7_0_OR_GREATER
            _hasUnixFileMode = hasUnixFileMode;
            _unixFileMode = unixFileMode;
#endif
        }

        public static DirectoryMetadataSnapshot Capture(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.Directory.Exists(path))
            {
                return null;
            }

            var hasAttributes = false;
            var attributes = default(FileAttributes);
            try
            {
                if (fileSystem.DirectoryInfo != null)
                {
                    var dirInfo = fileSystem.DirectoryInfo.New(path);
                    if (dirInfo != null)
                    {
                        attributes = dirInfo.Attributes;
                        hasAttributes = attributes != 0 && attributes != (FileAttributes)(-1);
                    }
                }
            }
            catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
            {
            }

            var creationTimeUtc = default(DateTime);
            var lastWriteTimeUtc = default(DateTime);
            var lastAccessTimeUtc = default(DateTime);
            try
            {
                creationTimeUtc = fileSystem.Directory.GetCreationTimeUtc(path);
                lastWriteTimeUtc = fileSystem.Directory.GetLastWriteTimeUtc(path);
                lastAccessTimeUtc = fileSystem.Directory.GetLastAccessTimeUtc(path);
            }
            catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
            {
            }

            DirectorySecurity accessControl = null;
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#elif !NETFRAMEWORK
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#endif
            {
                try
                {
                    if (fileSystem.DirectoryInfo != null)
                    {
                        var dirInfo = fileSystem.DirectoryInfo.New(path);
                        if (dirInfo != null)
                        {
                            accessControl = dirInfo.GetAccessControl();
                        }
                    }
                }
                catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
                {
                }
            }

#if NET7_0_OR_GREATER
            var hasUnixFileMode = false;
            var unixFileMode = UnixFileMode.None;
            if (!OperatingSystem.IsWindows())
            {
                try
                {
                    unixFileMode = fileSystem.File.GetUnixFileMode(path);
                    hasUnixFileMode = unixFileMode != UnixFileMode.None;
                }
                catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
                {
                }
            }
#endif

            return new DirectoryMetadataSnapshot(
                hasAttributes,
                attributes,
                creationTimeUtc,
                lastWriteTimeUtc,
                lastAccessTimeUtc,
                accessControl
#if NET7_0_OR_GREATER
                , hasUnixFileMode,
                unixFileMode
#endif
                );
        }

        public void Apply(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.Directory.Exists(path))
            {
                return;
            }

            ClearRestrictiveAttributes(fileSystem, path);

            try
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
            }
            catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
            {
            }

            if (_hasAttributes)
            {
                try
                {
                    if (fileSystem.DirectoryInfo != null)
                    {
                        var dirInfo = fileSystem.DirectoryInfo.New(path);
                        if (dirInfo != null)
                        {
                            dirInfo.Attributes = _attributes;
                        }
                    }
                }
                catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
                {
                }
            }

            if (_accessControl != null)
            {
#if NET5_0_OR_GREATER
                if (OperatingSystem.IsWindows())
#elif !NETFRAMEWORK
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#endif
                {
                    try
                    {
                        if (fileSystem.DirectoryInfo != null)
                        {
                            var dirInfo = fileSystem.DirectoryInfo.New(path);
                            if (dirInfo != null)
                            {
                                dirInfo.SetAccessControl(_accessControl);
                            }
                        }
                    }
                    catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
                    {
                    }
                }
            }

#if NET7_0_OR_GREATER
            if (_hasUnixFileMode && !OperatingSystem.IsWindows())
            {
                try
                {
                    fileSystem.File.SetUnixFileMode(path, _unixFileMode);
                }
                catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
                {
                }
            }
#endif
        }

        public static void ClearRestrictiveAttributes(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.Directory.Exists(path))
            {
                return;
            }

            try
            {
                if (fileSystem.DirectoryInfo != null)
                {
                    var dirInfo = fileSystem.DirectoryInfo.New(path);
                    if (dirInfo != null)
                    {
                        var attributes = dirInfo.Attributes;
                        var restrictive = FileAttributes.ReadOnly | FileAttributes.Hidden;
                        if (attributes != (FileAttributes)(-1) && (attributes & restrictive) != 0)
                        {
                            dirInfo.Attributes = attributes & ~restrictive;
                        }
                    }
                }
            }
            catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
            {
            }
        }

        public static void ClearRestrictiveAttributesRecursive(IFileSystem fileSystem, string rootPath)
        {
            if (fileSystem == null || string.IsNullOrEmpty(rootPath) || !fileSystem.Directory.Exists(rootPath))
            {
                return;
            }

            ClearRestrictiveAttributes(fileSystem, rootPath);

            try
            {
                foreach (var filePath in fileSystem.Directory.GetFiles(rootPath, "*", SearchOption.TopDirectoryOnly))
                {
                    FileMetadataSnapshot.ClearRestrictiveAttributes(fileSystem, filePath);
                }

                foreach (var subDirPath in fileSystem.Directory.GetDirectories(rootPath, "*", SearchOption.TopDirectoryOnly))
                {
                    ClearRestrictiveAttributesRecursive(fileSystem, subDirPath);
                }
            }
            catch (Exception ex) when (FileMetadataSnapshot.IsIgnorableMetadataException(ex))
            {
            }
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
