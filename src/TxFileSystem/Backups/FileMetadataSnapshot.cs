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
        private bool _hasAttributes;
        private FileAttributes _attributes;
        private DateTime _creationTimeUtc;
        private DateTime _lastWriteTimeUtc;
        private DateTime _lastAccessTimeUtc;
        private FileSecurity _accessControl;
#if NET7_0_OR_GREATER
        private bool _hasUnixFileMode;
        private UnixFileMode _unixFileMode;
#endif

        private FileMetadataSnapshot()
        {
        }

        public static FileMetadataSnapshot Capture(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.File.Exists(path))
            {
                return null;
            }

            var snapshot = new FileMetadataSnapshot();
            snapshot.CaptureAttributes(fileSystem, path);
            snapshot.CaptureTimestamps(fileSystem, path);
            snapshot.CaptureAccessControl(fileSystem, path);
            snapshot.CaptureUnixFileMode(fileSystem, path);
            return snapshot;
        }

        public void Apply(IFileSystem fileSystem, string path)
        {
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.File.Exists(path))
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
            if (fileSystem == null || string.IsNullOrEmpty(path) || !fileSystem.File.Exists(path))
            {
                return;
            }

            TryMetadataOperation(() =>
            {
                var attributes = fileSystem.File.GetAttributes(path);
                var restrictive = FileAttributes.ReadOnly | FileAttributes.Hidden;
                if ((attributes & restrictive) != 0)
                {
                    fileSystem.File.SetAttributes(path, attributes & ~restrictive);
                }
            });
        }

        internal static void TryMetadataOperation(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex) when (IsIgnorableMetadataException(ex))
            {
                // Platform or mock implementation does not support this metadata operation.
            }
        }

        internal static bool IsIgnorableMetadataException(Exception ex)
        {
            return ex is PlatformNotSupportedException
                || ex is NotSupportedException
                || ex is UnauthorizedAccessException
                || ex is PrivilegeNotHeldException;
        }

        private void CaptureAttributes(IFileSystem fileSystem, string path)
        {
            TryMetadataOperation(() =>
            {
                _attributes = fileSystem.File.GetAttributes(path);
                _hasAttributes = _attributes != 0;
            });
        }

        private void CaptureTimestamps(IFileSystem fileSystem, string path)
        {
            TryMetadataOperation(() =>
            {
                _creationTimeUtc = fileSystem.File.GetCreationTimeUtc(path);
                _lastWriteTimeUtc = fileSystem.File.GetLastWriteTimeUtc(path);
                _lastAccessTimeUtc = fileSystem.File.GetLastAccessTimeUtc(path);
            });
        }

        private void CaptureAccessControl(IFileSystem fileSystem, string path)
        {
            TryMetadataOperation(() =>
            {
#if NET5_0_OR_GREATER
                if (OperatingSystem.IsWindows())
                {
                    _accessControl = fileSystem.FileInfo?.New(path)?.GetAccessControl();
                }
#elif !NETFRAMEWORK
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    _accessControl = fileSystem.FileInfo?.New(path)?.GetAccessControl();
                }
#else
                _accessControl = fileSystem.FileInfo?.New(path)?.GetAccessControl();
#endif
            });
        }

        private void CaptureUnixFileMode(IFileSystem fileSystem, string path)
        {
#if NET7_0_OR_GREATER
            TryMetadataOperation(() =>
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
            TryMetadataOperation(() =>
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
            });
        }

        private void ApplyAttributes(IFileSystem fileSystem, string path)
        {
            if (!_hasAttributes)
            {
                return;
            }

            TryMetadataOperation(() => fileSystem.File.SetAttributes(path, _attributes));
        }

        private void ApplyAccessControl(IFileSystem fileSystem, string path)
        {
            if (_accessControl == null)
            {
                return;
            }

            TryMetadataOperation(() =>
            {
#if NET5_0_OR_GREATER
                if (OperatingSystem.IsWindows())
                {
                    fileSystem.FileInfo?.New(path)?.SetAccessControl(_accessControl);
                }
#elif !NETFRAMEWORK
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    fileSystem.FileInfo?.New(path)?.SetAccessControl(_accessControl);
                }
#else
                fileSystem.FileInfo?.New(path)?.SetAccessControl(_accessControl);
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

            TryMetadataOperation(() =>
            {
                if (!OperatingSystem.IsWindows())
                {
                    fileSystem.File.SetUnixFileMode(path, _unixFileMode);
                }
            });
#endif
        }
    }
}
