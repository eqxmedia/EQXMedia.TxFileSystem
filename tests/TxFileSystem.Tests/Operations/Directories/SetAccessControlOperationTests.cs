using System;
using System.IO.Abstractions.TestingHelpers;
#if SUPPORTED_OS_PLATFORM
using System.Runtime.Versioning;
#endif
using System.Security.AccessControl;
using System.Transactions;
using global::EQXMedia.TxFileSystem.Tests.Attributes;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Operations.Directories
{
#if SUPPORTED_OS_PLATFORM
    [SupportedOSPlatform("windows")]
#endif
    public sealed class SetAccessControlOperationTests
    {
        [WindowsOnlyFact]
        public void SetAccessControlOperation_AccessControlChanged()
        {
            var dirName = "/tmp/dirtochangeaccesscontrolof";

            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory(dirName);

            var originalAccessControl = txFileSystem.Directory.GetAccessControl(dirName);
            var modifiedAccessControl = new DirectorySecurity();

            using (var transactionScope = new TransactionScope())
            {
                txFileSystem = new TxFileSystem(mockFileSystem);
                txFileSystem.Directory.SetAccessControl(dirName, modifiedAccessControl);

                transactionScope.Complete();
            }

            Assert.NotEqual(originalAccessControl, txFileSystem.Directory.GetAccessControl(dirName));
            Assert.Equal(modifiedAccessControl, txFileSystem.Directory.GetAccessControl(dirName));
        }

        [WindowsOnlyFact]
        public void SetAccessControlOperation_ExceptionThrown_AccessControlUnchanged()
        {
            var dirName = "/tmp/dirtochangeaccesscontrolof";
            var mockFileSystem = new MockFileSystem();
            var txFileSystem = new TxFileSystem(mockFileSystem);
            txFileSystem.Directory.CreateDirectory(dirName);

            var originalAccessControl = txFileSystem.Directory.GetAccessControl(dirName);
            var modifiedAccessControl = new DirectorySecurity();

            Assert.ThrowsAsync<Exception>(() =>
            {
                using (var transactionScope = new TransactionScope())
                {
                    txFileSystem = new TxFileSystem(mockFileSystem);
                    txFileSystem.Directory.SetAccessControl(dirName, modifiedAccessControl);

                    throw new Exception("Error occurred right after changing accesscontrol");
                }
            });

            Assert.NotEqual(modifiedAccessControl, txFileSystem.Directory.GetAccessControl(dirName));
            Assert.Equal(originalAccessControl, txFileSystem.Directory.GetAccessControl(dirName));
        }
    }
}
