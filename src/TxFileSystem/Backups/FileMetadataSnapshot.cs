using System;
using System.IO;
using System.IO.Abstractions;
#if !NETFRAMEWORK && !NET5_0_OR_GREATER
using System.Runtime.InteropServices;
#endif
using System.Security.AccessControl;

namespace EQXMedia.TxFileSystem.Backups
{
    internal sealed class FileMetadataSnapshot
    {
        private readonly bool _hasAttributes;
        private readonly FileAttributes _attributes;
        private readonly DateTime _creationTimeUtc;
        private readonly DateTime _lastWriteTimeUtc;
        private readonly DateTime _lastAccessTimeUtc;
        private readonly FileSecurity _accessControl;
#if NET7_0_OR_GREATER
        private readonly bool _hasUnixFileMode;
        private readonly UnixFileMode _unixFileMode;
#endif

        private FileMetadataSnapshot(
            bool hasAttributes,
            FileAttributes attributes,
            DateTime creationTimeUtc,
            DateTime lastWriteTimeUtc,
            DateTime lastAccessTimeUtc,
            FileSecurity accessControl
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

        public static FileMetadataSnapshot Capture(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.File.Exists(path))
            {
                return null;
            }

            var hasAttributes = false;
            var attributes = default(FileAttributes);
            try
            {
                attributes = fileSystem.File.GetAttributes(path);
                hasAttributes = attributes != 0;
            }
            catch (Exception ex) when (IsIgnorableMetadataException(ex))
            {
            }

            var creationTimeUtc = default(DateTime);
            var lastWriteTimeUtc = default(DateTime);
            var lastAccessTimeUtc = default(DateTime);
            try
            {
                creationTimeUtc = fileSystem.File.GetCreationTimeUtc(path);
                lastWriteTimeUtc = fileSystem.File.GetLastWriteTimeUtc(path);
                lastAccessTimeUtc = fileSystem.File.GetLastAccessTimeUtc(path);
            }
            catch (Exception ex) when (IsIgnorableMetadataException(ex))
            {
            }

            FileSecurity accessControl = null;
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#elif !NETFRAMEWORK
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#endif
            {
                try
                {
                    if (fileSystem.FileInfo != null)
                    {
                        var fileInfo = fileSystem.FileInfo.New(path);
                        if (fileInfo != null)
                        {
                            accessControl = fileInfo.GetAccessControl();
                        }
                    }
                }
                catch (Exception ex) when (IsIgnorableMetadataException(ex))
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
                catch (Exception ex) when (IsIgnorableMetadataException(ex))
                {
                }
            }
#endif

            return new FileMetadataSnapshot(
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
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.File.Exists(path))
            {
                return;
            }

            ClearRestrictiveAttributes(fileSystem, path);

            try
            {
                if (_creationTimeUtc != default(DateTime))
                {
                    fileSystem.File.SetCreationTimeUtc(path, _creationTimeUtc);
                }

                if (_lastWriteTimeUtc != default(DateTime))
                {
                    fileSystem.File.SetLastWriteTimeUtc(path, _lastWriteTimeUtc);
                }

                if (_lastAccessTimeUtc != default(DateTime))
                {
                    fileSystem.File.SetLastAccessTimeUtc(path, _lastAccessTimeUtc);
                }
            }
            catch (Exception ex) when (IsIgnorableMetadataException(ex))
            {
            }

            if (_hasAttributes)
            {
                try
                {
                    fileSystem.File.SetAttributes(path, _attributes);
                }
                catch (Exception ex) when (IsIgnorableMetadataException(ex))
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
                        if (fileSystem.FileInfo != null)
                        {
                            var fileInfo = fileSystem.FileInfo.New(path);
                            if (fileInfo != null)
                            {
                                fileInfo.SetAccessControl(_accessControl);
                            }
                        }
                    }
                    catch (Exception ex) when (IsIgnorableMetadataException(ex))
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
                catch (Exception ex) when (IsIgnorableMetadataException(ex))
                {
                }
            }
#endif
        }

        public static void ClearRestrictiveAttributes(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.File.Exists(path))
            {
                return;
            }

            try
            {
                var attributes = fileSystem.File.GetAttributes(path);
                var restrictive = FileAttributes.ReadOnly | FileAttributes.Hidden;
                if ((attributes & restrictive) != 0)
                {
                    fileSystem.File.SetAttributes(path, attributes & ~restrictive);
                }
            }
            catch (Exception ex) when (IsIgnorableMetadataException(ex))
            {
            }
        }

        internal static bool IsIgnorableMetadataException(Exception ex)
        {
            return ex is PlatformNotSupportedException
                || ex is NotSupportedException
                || ex is UnauthorizedAccessException
                || ex is PrivilegeNotHeldException;
        }
    }
}
