using System;
using System.IO.Abstractions;
using System.Reflection;
using System.Security.AccessControl;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using Moq;
using Xunit;

#if SUPPORTED_OS_PLATFORM
    using System.Runtime.Versioning;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    [SupportedOSPlatform("windows")]
#endif
    public sealed class GetAccessControlOperationTests
    {
        [WindowsOnlyFact, FsFact]
        public void GetAccessControlOperation_CalledOnce_ReturnsFileSecurity()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var fileName = "/tmp/filetogetaccesscontrolof.txt";
            var fileSecurity = new FileSecurity();

            var fileInfoMock = new Mock<IFileInfo>();
            var aclSupportMock = fileInfoMock.As<IFileSystemAclSupport>();
            aclSupportMock.Setup(a => a.GetAccessControl())
                .Returns(fileSecurity);
            fileSystemMock.Setup(f => f.FileInfo.New(It.Is<string>((s) => s == fileName)))
                .Returns(fileInfoMock.Object);

            var txFileSystem = new TxFileSystem(fileSystemMock.Object);
            var fileSecurityReturned = txFileSystem.File.GetAccessControl(fileName);

            aclSupportMock.Verify(a => a.GetAccessControl(), Times.Once);

            Assert.IsType<FileSecurity>(fileSecurityReturned);
        }

        [WindowsOnlyFact, FsFact]
        public void GetAccessControlOperation_WithAccessControlSection_CalledOnce_ReturnsFileSecurity()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var fileName = "/tmp/filetogetaccesscontrolof.txt";
            var fileSecurity = new FileSecurity();

            var fileInfoMock = new Mock<IFileInfo>();
            var aclSupportMock = fileInfoMock.As<IFileSystemAclSupport>();
            aclSupportMock.Setup(a => a.GetAccessControl(It.Is<IFileSystemAclSupport.AccessControlSections>(
                (s) => s == IFileSystemAclSupport.AccessControlSections.None)))
                .Returns(fileSecurity);
            fileSystemMock.Setup(f => f.FileInfo.New(It.Is<string>((s) => s == fileName)))
                .Returns(fileInfoMock.Object);

            var txFileSystem = new TxFileSystem(fileSystemMock.Object);
            var fileSecurityReturned = txFileSystem.File.GetAccessControl(fileName, AccessControlSections.None);

            aclSupportMock.Verify(a => a.GetAccessControl(It.Is<IFileSystemAclSupport.AccessControlSections>(
                (s) => s == IFileSystemAclSupport.AccessControlSections.None)), Times.Once);

            Assert.IsType<FileSecurity>(fileSecurityReturned);
        }
    }
}
