using System;
using System.IO.Abstractions;
using System.Reflection;
using System.Security.AccessControl;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using Moq;
using Xunit;

#if SUPPORTED_OS_PLATFORM
using System.Runtime.Versioning;
#endif

namespace EQXMedia.TxFileSystem.Tests.Operations.Directories
{
    public sealed class GetAccessControlOperationTests
    {
#if SUPPORTED_OS_PLATFORM
        [SupportedOSPlatform("windows")]
#endif
        [WindowsOnlyFact, FsFact]
        public void GetAccessControlOperation_CalledOnce_ReturnsSameDirectorySecurity()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var dirName = "/tmp/dirtogetaccesscontrolof";
            var accessControl = new DirectorySecurity();

            var directoryInfoMock = new Mock<IDirectoryInfo>();
            var aclSupportMock = directoryInfoMock.As<IFileSystemAclSupport>();
            aclSupportMock.Setup(a => a.GetAccessControl())
                .Returns(accessControl);
            fileSystemMock.Setup(f => f.DirectoryInfo.New(It.Is<string>((s) => s == dirName)))
                .Returns(directoryInfoMock.Object);

            var txFileSystem = new TxFileSystem(fileSystemMock.Object);
            var accessControlReturned = txFileSystem.Directory.GetAccessControl(dirName);

            aclSupportMock.Verify(a => a.GetAccessControl(), Times.Once);

            Assert.IsType<DirectorySecurity>(accessControlReturned);
            Assert.Equal(accessControl, accessControlReturned);
        }

#if SUPPORTED_OS_PLATFORM
        [SupportedOSPlatform("windows")]
#endif
        [WindowsOnlyFact, FsFact]
        public void GetAccessControlOperation_AccassControlSections_CalledOnce_ReturnsSameDirectorySecurity()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var dirName = "/tmp/dirtogetaccesscontrolof";
            var accessControl = new DirectorySecurity();
            var includeSections = AccessControlSections.Owner;

            var directoryInfoMock = new Mock<IDirectoryInfo>();
            var aclSupportMock = directoryInfoMock.As<IFileSystemAclSupport>();
            aclSupportMock.Setup(a => a.GetAccessControl(It.Is<IFileSystemAclSupport.AccessControlSections>(
                (s) => s == (IFileSystemAclSupport.AccessControlSections)includeSections)))
                .Returns(accessControl);
            fileSystemMock.Setup(f => f.DirectoryInfo.New(It.Is<string>((s) => s == dirName)))
                .Returns(directoryInfoMock.Object);

            var txFileSystem = new TxFileSystem(fileSystemMock.Object);
            var accessControlReturned = txFileSystem.Directory.GetAccessControl(dirName, includeSections);

            aclSupportMock.Verify(a => a.GetAccessControl(It.Is<IFileSystemAclSupport.AccessControlSections>(
                (s) => s == (IFileSystemAclSupport.AccessControlSections)includeSections)), Times.Once);

            Assert.IsType<DirectorySecurity>(accessControlReturned);
            Assert.Equal(accessControl, accessControlReturned);
        }
    }
}
