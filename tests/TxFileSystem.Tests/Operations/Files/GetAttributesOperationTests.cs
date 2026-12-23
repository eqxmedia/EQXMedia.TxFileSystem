using System;
using System.IO;
using System.IO.Abstractions;
using System.Reflection;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using Moq;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Files
{
    public sealed class GetAttributesOperationTests
    {
        [Fact, FsFact]
        public void GetAttributesOperation_CalledOnce_ReturnsFileAttributes()
        {
            var attr = (FsFactAttribute)Attribute.GetCustomAttribute(MethodBase.GetCurrentMethod(),
                typeof(FsFactAttribute));
            var fileSystemMock = attr.GetMock<IFileSystem>();

            var fileName = "/tmp/filetogetattributesof.txt";
            var fileAttributes = new FileAttributes();

            fileSystemMock.Setup(f => f.File.GetAttributes(It.Is<string>((s) => s == fileName)))
                .Returns(fileAttributes);

            var txFileSystem = new TxFileSystem(fileSystemMock.Object);
            var fileAttributesReturned = txFileSystem.File.GetAttributes(fileName);

            fileSystemMock.Verify(f => f.File.GetAttributes(It.Is<string>((s) => s == fileName)), Times.Once);

            Assert.IsType<FileAttributes>(fileAttributesReturned);
        }
    }
}
