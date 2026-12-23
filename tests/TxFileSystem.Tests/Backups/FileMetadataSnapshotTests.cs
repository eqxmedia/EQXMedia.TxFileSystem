using System;
using System.IO;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
#if NET7_0_OR_GREATER
using System.Runtime.Versioning;
#endif
using System.Security.AccessControl;
using System.Transactions;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Backups
{
    public sealed class FileMetadataSnapshotTests
    {
        [Fact]
        public void FileDelete_ExceptionThrown_RestoresAttributesAndPermissions()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var filePath = "/tmp/delete-metadata.txt";
            var originalAttributes = FileAttributes.Hidden | FileAttributes.Archive;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(filePath, "original content");
            mockFileSystem.File.SetAttributes(filePath, originalAttributes);

            FileSecurity originalSecurity = null;
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                originalSecurity = new FileSecurity();
                mockFileSystem.FileInfo.New(filePath).SetAccessControl(originalSecurity);
            }

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.Delete(filePath);

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.True(mockFileSystem.File.Exists(filePath));
            Assert.Equal("original content", mockFileSystem.File.ReadAllText(filePath));
            Assert.Equal(originalAttributes, mockFileSystem.File.GetAttributes(filePath));

#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                Assert.Equal(originalSecurity, mockFileSystem.FileInfo.New(filePath).GetAccessControl());
            }
        }

        [Fact]
        public void FileWriteAllText_ExceptionThrown_RestoresAttributesAndPermissions()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var filePath = "/tmp/write-metadata.txt";
            var originalAttributes = FileAttributes.Archive | FileAttributes.NotContentIndexed;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(filePath, "original");
            mockFileSystem.File.SetAttributes(filePath, originalAttributes);

            FileSecurity originalSecurity = null;
            FileSecurity modifiedSecurity = null;
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                originalSecurity = new FileSecurity();
                modifiedSecurity = new FileSecurity();
                mockFileSystem.FileInfo.New(filePath).SetAccessControl(originalSecurity);
            }

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.WriteAllText(filePath, "modified");
                    txFileSystem.File.SetAttributes(filePath, FileAttributes.Normal);

#if NET5_0_OR_GREATER
                    if (OperatingSystem.IsWindows())
#endif
                    {
                        txFileSystem.File.SetAccessControl(filePath, modifiedSecurity);
                    }

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.Equal("original", mockFileSystem.File.ReadAllText(filePath));
            Assert.Equal(originalAttributes, mockFileSystem.File.GetAttributes(filePath));

#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                Assert.Equal(originalSecurity, mockFileSystem.FileInfo.New(filePath).GetAccessControl());
            }
        }

        [Fact]
        public void FileCopyOverwrite_ExceptionThrown_RestoresDestinationAttributesAndPermissions()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var sourcePath = "/tmp/copy-src.txt";
            var destPath = "/tmp/copy-dst.txt";
            var originalDestAttributes = FileAttributes.Hidden | FileAttributes.Archive;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(sourcePath, "source content");
            mockFileSystem.File.WriteAllText(destPath, "dest content");
            mockFileSystem.File.SetAttributes(destPath, originalDestAttributes);

            FileSecurity originalDestSecurity = null;
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                originalDestSecurity = new FileSecurity();
                mockFileSystem.FileInfo.New(destPath).SetAccessControl(originalDestSecurity);
            }

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.Copy(sourcePath, destPath, overwrite: true);

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.Equal("dest content", mockFileSystem.File.ReadAllText(destPath));
            Assert.Equal(originalDestAttributes, mockFileSystem.File.GetAttributes(destPath));

#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                Assert.Equal(originalDestSecurity, mockFileSystem.FileInfo.New(destPath).GetAccessControl());
            }
        }

#if NET5_0_OR_GREATER
        [Fact]
        public void FileMoveOverwrite_ExceptionThrown_RestoresDestinationAttributesAndPermissions()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var sourcePath = "/tmp/move-src.txt";
            var destPath = "/tmp/move-dst.txt";
            var originalDestAttributes = FileAttributes.Archive | FileAttributes.NotContentIndexed;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(sourcePath, "source content");
            mockFileSystem.File.WriteAllText(destPath, "dest content");
            mockFileSystem.File.SetAttributes(destPath, originalDestAttributes);

            FileSecurity originalDestSecurity = null;
            if (OperatingSystem.IsWindows())
            {
                originalDestSecurity = new FileSecurity();
                mockFileSystem.FileInfo.New(destPath).SetAccessControl(originalDestSecurity);
            }

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.Move(sourcePath, destPath, overwrite: true);

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.True(mockFileSystem.File.Exists(sourcePath));
            Assert.Equal("source content", mockFileSystem.File.ReadAllText(sourcePath));
            Assert.Equal("dest content", mockFileSystem.File.ReadAllText(destPath));
            Assert.Equal(originalDestAttributes, mockFileSystem.File.GetAttributes(destPath));

            if (OperatingSystem.IsWindows())
            {
                Assert.Equal(originalDestSecurity, mockFileSystem.FileInfo.New(destPath).GetAccessControl());
            }
        }
#endif

        [Fact]
        public void FileReplace_ExceptionThrown_RestoresAllFilesAttributesAndPermissions()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var sourcePath = "/tmp/replace-src.txt";
            var destPath = "/tmp/replace-dst.txt";
            var backupPath = "/tmp/replace-bak.txt";
            var srcAttributes = FileAttributes.Hidden | FileAttributes.Archive;
            var dstAttributes = FileAttributes.System | FileAttributes.Archive;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(sourcePath, "src");
            mockFileSystem.File.WriteAllText(destPath, "dst");
            mockFileSystem.File.SetAttributes(sourcePath, srcAttributes);
            mockFileSystem.File.SetAttributes(destPath, dstAttributes);

            FileSecurity srcSecurity = null;
            FileSecurity dstSecurity = null;
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                srcSecurity = new FileSecurity();
                dstSecurity = new FileSecurity();
                mockFileSystem.FileInfo.New(sourcePath).SetAccessControl(srcSecurity);
                mockFileSystem.FileInfo.New(destPath).SetAccessControl(dstSecurity);
            }

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.Replace(sourcePath, destPath, backupPath);

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.Equal("src", mockFileSystem.File.ReadAllText(sourcePath));
            Assert.Equal("dst", mockFileSystem.File.ReadAllText(destPath));
            Assert.False(mockFileSystem.File.Exists(backupPath));
            Assert.Equal(srcAttributes, mockFileSystem.File.GetAttributes(sourcePath));
            Assert.Equal(dstAttributes, mockFileSystem.File.GetAttributes(destPath));

#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                Assert.Equal(srcSecurity, mockFileSystem.FileInfo.New(sourcePath).GetAccessControl());
                Assert.Equal(dstSecurity, mockFileSystem.FileInfo.New(destPath).GetAccessControl());
            }
        }

        [Fact]
        public void FileStreamCreate_ExceptionThrown_RestoresAttributesAndPermissions()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var filePath = "/tmp/stream-metadata.txt";
            var originalAttributes = FileAttributes.Hidden | FileAttributes.Archive;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(filePath, "original stream content");
            mockFileSystem.File.SetAttributes(filePath, originalAttributes);

            FileSecurity originalSecurity = null;
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                originalSecurity = new FileSecurity();
                mockFileSystem.FileInfo.New(filePath).SetAccessControl(originalSecurity);
            }

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    using (var stream = txFileSystem.FileStream.New(filePath, FileMode.Create, FileAccess.Write))
                    {
                        var bytes = System.Text.Encoding.UTF8.GetBytes("overwritten");
                        stream.Write(bytes, 0, bytes.Length);
                    }

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.Equal("original stream content", mockFileSystem.File.ReadAllText(filePath));
            Assert.Equal(originalAttributes, mockFileSystem.File.GetAttributes(filePath));

#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                Assert.Equal(originalSecurity, mockFileSystem.FileInfo.New(filePath).GetAccessControl());
            }
        }

#if NET7_0_OR_GREATER
        [UnsupportedOSPlatform("windows")]
        [LinuxOnlyFact]
        public void FileDelete_ExceptionThrown_RestoresUnixFileMode()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var filePath = "/tmp/delete-unix-mode.txt";
            var originalMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;

            mockFileSystem.Directory.CreateDirectory("/tmp");
            mockFileSystem.File.WriteAllText(filePath, "original content");
            mockFileSystem.File.SetUnixFileMode(filePath, originalMode);

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.File.Delete(filePath);

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.True(mockFileSystem.File.Exists(filePath));
            Assert.Equal("original content", mockFileSystem.File.ReadAllText(filePath));
            Assert.Equal(originalMode, mockFileSystem.File.GetUnixFileMode(filePath));
        }
#endif
    }
}
