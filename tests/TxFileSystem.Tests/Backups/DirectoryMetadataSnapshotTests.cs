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
    public sealed class DirectoryMetadataSnapshotTests
    {
        [Fact]
        public void DirectoryDeleteRecursive_ExceptionThrown_RestoresDirectoryAndNestedAttributesAndPermissions()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var rootDir = "/tmp/root-dir";
            var subDir = "/tmp/root-dir/sub-dir";
            var rootFile = "/tmp/root-dir/root-file.txt";
            var nestedFile = "/tmp/root-dir/sub-dir/nested-file.txt";

            var rootDirAttributes = FileAttributes.Directory | FileAttributes.Hidden;
            var subDirAttributes = FileAttributes.Directory | FileAttributes.NotContentIndexed;
            var rootFileAttributes = FileAttributes.Hidden | FileAttributes.Archive;
            var nestedFileAttributes = FileAttributes.Archive | FileAttributes.NotContentIndexed;

            mockFileSystem.Directory.CreateDirectory(subDir);
            mockFileSystem.File.WriteAllText(rootFile, "root content");
            mockFileSystem.File.WriteAllText(nestedFile, "nested content");

            mockFileSystem.File.SetAttributes(rootFile, rootFileAttributes);
            mockFileSystem.File.SetAttributes(nestedFile, nestedFileAttributes);
            mockFileSystem.DirectoryInfo.New(subDir).Attributes = subDirAttributes;
            mockFileSystem.DirectoryInfo.New(rootDir).Attributes = rootDirAttributes;

            DirectorySecurity rootDirSecurity = null;
            DirectorySecurity subDirSecurity = null;
            FileSecurity rootFileSecurity = null;
            FileSecurity nestedFileSecurity = null;

#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                rootDirSecurity = new DirectorySecurity();
                subDirSecurity = new DirectorySecurity();
                rootFileSecurity = new FileSecurity();
                nestedFileSecurity = new FileSecurity();

                mockFileSystem.FileInfo.New(rootFile).SetAccessControl(rootFileSecurity);
                mockFileSystem.FileInfo.New(nestedFile).SetAccessControl(nestedFileSecurity);
                mockFileSystem.DirectoryInfo.New(subDir).SetAccessControl(subDirSecurity);
                mockFileSystem.DirectoryInfo.New(rootDir).SetAccessControl(rootDirSecurity);
            }

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.Directory.Delete(rootDir, recursive: true);

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.True(mockFileSystem.Directory.Exists(rootDir));
            Assert.True(mockFileSystem.Directory.Exists(subDir));
            Assert.True(mockFileSystem.File.Exists(rootFile));
            Assert.True(mockFileSystem.File.Exists(nestedFile));

            Assert.Equal("root content", mockFileSystem.File.ReadAllText(rootFile));
            Assert.Equal("nested content", mockFileSystem.File.ReadAllText(nestedFile));

            Assert.Equal(rootFileAttributes, mockFileSystem.File.GetAttributes(rootFile));
            Assert.Equal(nestedFileAttributes, mockFileSystem.File.GetAttributes(nestedFile));
            Assert.Equal(rootDirAttributes, mockFileSystem.DirectoryInfo.New(rootDir).Attributes);
            Assert.Equal(subDirAttributes, mockFileSystem.DirectoryInfo.New(subDir).Attributes);

#if NET5_0_OR_GREATER
            if (OperatingSystem.IsWindows())
#endif
            {
                Assert.Equal(rootFileSecurity, mockFileSystem.FileInfo.New(rootFile).GetAccessControl());
                Assert.Equal(nestedFileSecurity, mockFileSystem.FileInfo.New(nestedFile).GetAccessControl());
                Assert.Equal(rootDirSecurity, mockFileSystem.DirectoryInfo.New(rootDir).GetAccessControl());
                Assert.Equal(subDirSecurity, mockFileSystem.DirectoryInfo.New(subDir).GetAccessControl());
            }
        }

#if NET7_0_OR_GREATER
        [UnsupportedOSPlatform("windows")]
        [LinuxOnlyFact]
        public void DirectoryDeleteRecursive_ExceptionThrown_RestoresUnixFileModes()
        {
            // Arrange
            var mockFileSystem = new MockFileSystem();
            var rootDir = "/tmp/unix-root-dir";
            var subDir = "/tmp/unix-root-dir/sub-dir";
            var nestedFile = "/tmp/unix-root-dir/sub-dir/nested.txt";

            var dirMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;
            var fileMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupRead;

            mockFileSystem.Directory.CreateDirectory(subDir);
            mockFileSystem.File.WriteAllText(nestedFile, "nested content");
            mockFileSystem.File.SetUnixFileMode(nestedFile, fileMode);
            mockFileSystem.File.SetUnixFileMode(subDir, dirMode);
            mockFileSystem.File.SetUnixFileMode(rootDir, dirMode);

            // Act
            Assert.Throws<InvalidOperationException>((Action)(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    var txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.Directory.Delete(rootDir, recursive: true);

                    throw new InvalidOperationException("Force rollback");
                }
            }));

            // Assert
            Assert.True(mockFileSystem.Directory.Exists(rootDir));
            Assert.True(mockFileSystem.Directory.Exists(subDir));
            Assert.True(mockFileSystem.File.Exists(nestedFile));
            Assert.Equal(dirMode, mockFileSystem.File.GetUnixFileMode(rootDir));
            Assert.Equal(dirMode, mockFileSystem.File.GetUnixFileMode(subDir));
            Assert.Equal(fileMode, mockFileSystem.File.GetUnixFileMode(nestedFile));
        }
#endif
    }
}
